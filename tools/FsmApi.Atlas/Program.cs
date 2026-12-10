using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

const string extractorVersion = "0.1.0";
var arguments = ParseArguments(args);
if (!arguments.TryGetValue("assembly", out var assemblyPath) || !File.Exists(assemblyPath))
{
    Console.Error.WriteLine("Usage: FsmApi.Atlas --assembly <built-dll> [--output <manifest.json>] [--source-repository <owner/repo>] [--source-commit <sha>] [--workflow-run <url>] [--classification <json>]");
    return 2;
}

var fullAssemblyPath = Path.GetFullPath(assemblyPath);
var assemblyBytes = File.ReadAllBytes(fullAssemblyPath);
var assemblyHash = Convert.ToHexString(SHA256.HashData(assemblyBytes)).ToLowerInvariant();
var classificationPath = arguments.GetValueOrDefault("classification");
var classifications = LoadClassifications(classificationPath);
var classificationHash = classificationPath is not null
    ? Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(classificationPath))).ToLowerInvariant()
    : null;

using var stream = new MemoryStream(assemblyBytes, writable: false);
using var peReader = new PEReader(stream);
if (!peReader.HasMetadata)
{
    Console.Error.WriteLine("The supplied file is not a managed PE assembly.");
    return 3;
}

var metadata = peReader.GetMetadataReader();
var assembly = metadata.GetAssemblyDefinition();
var module = metadata.GetModuleDefinition();
var mvid = metadata.GetGuid(module.Mvid).ToString("D");
var types = new List<TypeRecord>();
var matchedClassifications = new HashSet<string>(StringComparer.Ordinal);

foreach (var typeHandle in metadata.TypeDefinitions)
{
    var type = metadata.GetTypeDefinition(typeHandle);
    var name = metadata.GetString(type.Name);
    if (name == "<Module>")
    {
        continue;
    }

    var fullName = GetTypeFullName(metadata, typeHandle);
    classifications.TryGetValue(fullName, out var classification);
    if (classification is not null)
    {
        matchedClassifications.Add(fullName);
    }

    var fields = type.GetFields()
        .Select(handle =>
        {
            var field = metadata.GetFieldDefinition(handle);
            return new MemberRecord(
                MetadataTokens.GetToken(handle),
                metadata.GetString(field.Name),
                field.Attributes.ToString(),
                HashBlob(metadata, field.Signature),
                null);
        })
        .OrderBy(member => member.MetadataToken)
        .ToArray();

    var methods = type.GetMethods()
        .Select(handle =>
        {
            var method = metadata.GetMethodDefinition(handle);
            return new MemberRecord(
                MetadataTokens.GetToken(handle),
                metadata.GetString(method.Name),
                method.Attributes.ToString(),
                HashBlob(metadata, method.Signature),
                method.RelativeVirtualAddress == 0 ? null : method.RelativeVirtualAddress);
        })
        .OrderBy(member => member.MetadataToken)
        .ToArray();

    var interfaces = type.GetInterfaceImplementations()
        .Select(handle => MetadataTokens.GetToken(metadata.GetInterfaceImplementation(handle).Interface))
        .OrderBy(token => token)
        .ToArray();

    int? baseTypeToken = type.BaseType.IsNil ? null : MetadataTokens.GetToken(type.BaseType);
    var semanticId = StableId(assemblyHash, MetadataTokens.GetToken(typeHandle));

    types.Add(new TypeRecord(
        semanticId,
        MetadataTokens.GetToken(typeHandle),
        fullName,
        metadata.GetString(type.Namespace),
        type.Attributes.ToString(),
        baseTypeToken,
        interfaces,
        classification?.Realm,
        classification?.Evidence ?? Array.Empty<string>(),
        classification is null ? "unclassified" : "classified",
        fields,
        methods));
}

var unmatchedClassifications = classifications.Keys.Except(matchedClassifications, StringComparer.Ordinal).OrderBy(name => name, StringComparer.Ordinal).ToArray();
if (unmatchedClassifications.Length > 0)
{
    throw new InvalidDataException("Classification file contains type names absent from this assembly: " + string.Join(", ", unmatchedClassifications));
}

types = types.OrderBy(type => type.MetadataToken).ToList();
var assemblyReferences = metadata.AssemblyReferences
    .Select(handle =>
    {
        var reference = metadata.GetAssemblyReference(handle);
        return new AssemblyReferenceRecord(
            metadata.GetString(reference.Name),
            reference.Version.ToString(),
            reference.Culture.IsNil ? null : metadata.GetString(reference.Culture));
    })
    .OrderBy(reference => reference.Name, StringComparer.Ordinal)
    .ThenBy(reference => reference.Version, StringComparer.Ordinal)
    .ToArray();

var manifest = new AtlasManifest(
    "fsm-api.atlas.v1",
    new ArtifactRecord(
        Path.GetFileName(fullAssemblyPath),
        assembly.Name.IsNil ? string.Empty : metadata.GetString(assembly.Name),
        assembly.Version.ToString(),
        mvid,
        assemblyHash,
        arguments.GetValueOrDefault("source-repository"),
        arguments.GetValueOrDefault("source-commit"),
        arguments.GetValueOrDefault("workflow-run")),
    new ToolRecord(extractorVersion, classificationPath is null ? null : Path.GetFileName(classificationPath), classificationHash),
    new SummaryRecord(
        types.Count,
        types.Count(type => type.ClassificationStatus == "classified"),
        types.Count(type => type.ClassificationStatus == "unclassified"),
        types.Sum(type => type.Fields.Count),
        types.Sum(type => type.Methods.Count)),
    types,
    assemblyReferences);

var jsonOptions = new JsonSerializerOptions
{
    WriteIndented = true,
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
};
var json = JsonSerializer.Serialize(manifest, jsonOptions) + "\n";
if (arguments.TryGetValue("output", out var outputPath))
{
    var destination = Path.GetFullPath(outputPath);
    Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
    File.WriteAllText(destination, json, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
}
else
{
    Console.Write(json);
}

return 0;

static Dictionary<string, string> ParseArguments(string[] args)
{
    var values = new Dictionary<string, string>(StringComparer.Ordinal);
    for (var index = 0; index < args.Length; index++)
    {
        if (!args[index].StartsWith("--", StringComparison.Ordinal) || index + 1 >= args.Length)
        {
            throw new ArgumentException($"Invalid argument near '{args[index]}'.");
        }

        values[args[index][2..]] = args[++index];
    }

    return values;
}

static Dictionary<string, ClassificationInput> LoadClassifications(string? path)
{
    if (path is null)
    {
        return new Dictionary<string, ClassificationInput>(StringComparer.Ordinal);
    }

    var result = JsonSerializer.Deserialize<Dictionary<string, ClassificationInput>>(
        File.ReadAllText(path),
        new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
        ?? throw new InvalidDataException("Classification file must contain a JSON object.");

    foreach (var (typeName, classification) in result)
    {
        if (string.IsNullOrWhiteSpace(typeName) ||
            classification is null ||
            !new[] { "Creatonia", "Erroratia", "Internaly", "Updatia" }.Contains(classification.Realm, StringComparer.Ordinal) ||
            classification.Evidence is null ||
            classification.Evidence.Length == 0 ||
            classification.Evidence.Any(string.IsNullOrWhiteSpace))
        {
            throw new InvalidDataException($"Classification for '{typeName}' must name one of the four realms and provide non-empty evidence.");
        }
    }

    return result;
}

static string GetTypeFullName(MetadataReader metadata, TypeDefinitionHandle handle)
{
    var type = metadata.GetTypeDefinition(handle);
    var name = metadata.GetString(type.Name);
    var declaringType = type.GetDeclaringType();
    if (!declaringType.IsNil)
    {
        return GetTypeFullName(metadata, declaringType) + "+" + name;
    }

    var ns = metadata.GetString(type.Namespace);
    return string.IsNullOrEmpty(ns) ? name : ns + "." + name;
}

static string HashBlob(MetadataReader metadata, BlobHandle handle)
{
    if (handle.IsNil)
    {
        return string.Empty;
    }

    return Convert.ToHexString(SHA256.HashData(metadata.GetBlobBytes(handle))).ToLowerInvariant();
}

static string StableId(string assemblyHash, int metadataToken)
{
    var identity = Encoding.UTF8.GetBytes(assemblyHash + ":" + metadataToken.ToString("x8", System.Globalization.CultureInfo.InvariantCulture));
    return Convert.ToHexString(SHA256.HashData(identity)).ToLowerInvariant();
}

sealed record AtlasManifest(
    string Schema,
    ArtifactRecord Artifact,
    ToolRecord Tool,
    SummaryRecord Summary,
    IReadOnlyList<TypeRecord> Types,
    IReadOnlyList<AssemblyReferenceRecord> AssemblyReferences);

sealed record ArtifactRecord(
    string FileName,
    string AssemblyName,
    string AssemblyVersion,
    string Mvid,
    string Sha256,
    string? SourceRepository,
    string? SourceCommit,
    string? WorkflowRun);

sealed record ToolRecord(string ExtractorVersion, string? ClassificationFile, string? ClassificationSha256);
sealed record SummaryRecord(int TypeCount, int ClassifiedTypeCount, int UnclassifiedTypeCount, int FieldCount, int MethodCount);
sealed record TypeRecord(
    string SemanticId,
    int MetadataToken,
    string FullName,
    string Namespace,
    string Attributes,
    int? BaseTypeMetadataToken,
    IReadOnlyList<int> InterfaceMetadataTokens,
    string? Realm,
    IReadOnlyList<string> ClassificationEvidence,
    string ClassificationStatus,
    IReadOnlyList<MemberRecord> Fields,
    IReadOnlyList<MemberRecord> Methods);
sealed record MemberRecord(int MetadataToken, string Name, string Attributes, string SignatureSha256, int? RelativeVirtualAddress);
sealed record AssemblyReferenceRecord(string Name, string Version, string? Culture);
sealed record ClassificationInput(string Realm, string[] Evidence);

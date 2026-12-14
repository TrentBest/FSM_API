using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.Emit;
using System.Buffers.Binary;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

const string extractorVersion = "0.3.0";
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
var methodReferences = metadata.MethodDefinitions
    .SelectMany(handle => DecodeMethodReferences(metadata, peReader, handle))
    .OrderBy(reference => reference.SourceMethodMetadataToken)
    .ThenBy(reference => reference.IlOffset)
    .ThenBy(reference => reference.TargetMetadataToken)
    .ToArray();

var peSections = peReader.PEHeaders.SectionHeaders
    .Select(section => new PeSectionRecord(
        section.Name,
        section.VirtualAddress,
        section.VirtualSize,
        section.PointerToRawData,
        section.SizeOfRawData))
    .OrderBy(section => section.RelativeVirtualAddress)
    .ThenBy(section => section.Name, StringComparer.Ordinal)
    .ToArray();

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
    methodReferences,
    assemblyReferences,
    peSections);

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


static IReadOnlyList<MethodReferenceRecord> DecodeMethodReferences(
    MetadataReader metadata,
    PEReader peReader,
    MethodDefinitionHandle methodHandle)
{
    var method = metadata.GetMethodDefinition(methodHandle);
    if (method.RelativeVirtualAddress == 0)
    {
        return Array.Empty<MethodReferenceRecord>();
    }

    var body = peReader.GetMethodBody(method.RelativeVirtualAddress);
    var il = body.GetILBytes();
    if (il is null)
    {
        throw new InvalidDataException($"Method body for token 0x{MetadataTokens.GetToken(methodHandle):X8} has no readable IL byte stream.");
    }

    var references = new List<MethodReferenceRecord>();
    var instructionOffsets = new HashSet<int>();
    var branchTargets = new List<(int SourceOffset, int TargetOffset)>();
    var opCodes = GetOpCodesByValue();
    var offset = 0;

    while (offset < il.Length)
    {
        var instructionOffset = offset;
        instructionOffsets.Add(instructionOffset);
        ushort value = il[offset++];
        if (value == 0xFE)
        {
            if (offset >= il.Length)
            {
                throw new InvalidDataException($"Truncated two-byte IL opcode in method 0x{MetadataTokens.GetToken(methodHandle):X8}.");
            }

            value = (ushort)(0xFE00 | il[offset++]);
        }

        if (!opCodes.TryGetValue(value, out var opcode))
        {
            throw new InvalidDataException($"Unknown IL opcode 0x{value:X4} in method 0x{MetadataTokens.GetToken(methodHandle):X8}.");
        }

        if (opcode.OperandType is OperandType.InlineMethod or OperandType.InlineTok)
        {
            EnsureRemaining(il.Length, offset, 4, methodHandle);
            var targetToken = BinaryPrimitives.ReadInt32LittleEndian(il.AsSpan(offset, 4));
            var targetHandle = MetadataTokens.EntityHandle(targetToken);
            if (targetHandle.Kind is not (HandleKind.MethodDefinition or HandleKind.MemberReference or HandleKind.MethodSpecification))
            {
                if (opcode.OperandType == OperandType.InlineMethod)
                {
                    throw new InvalidDataException($"IL opcode '{opcode.Name}' in method 0x{MetadataTokens.GetToken(methodHandle):X8} references non-method metadata token 0x{targetToken:X8}.");
                }
            }
            else
            {
                var targetName = GetMethodReferenceName(metadata, targetHandle);
                int? resolvedMethodDefinitionToken = GetResolvedMethodDefinitionToken(metadata, targetHandle);
                int? targetParentToken = GetMethodReferenceParentToken(metadata, targetHandle);

                references.Add(new MethodReferenceRecord(
                    MetadataTokens.GetToken(methodHandle),
                    instructionOffset,
                    targetToken,
                    resolvedMethodDefinitionToken,
                    targetHandle.Kind.ToString(),
                    opcode.Name ?? "unknown",
                    opcode.Name switch
                    {
                        "call" or "callvirt" or "newobj" => "static-call",
                        "ldftn" or "ldvirtftn" => "static-function-pointer",
                        "jmp" => "static-jump",
                        _ => "static-method-reference"
                    },
                    targetName,
                    targetParentToken));
            }
        }

        var operandSize = GetOperandSize(opcode.OperandType, il, offset, methodHandle);
        EnsureRemaining(il.Length, offset, operandSize, methodHandle);
        branchTargets.AddRange(GetBranchTargets(opcode.OperandType, il, offset, operandSize, instructionOffset, methodHandle));
        offset += operandSize;
    }

    foreach (var branch in branchTargets)
    {
        if (branch.TargetOffset < 0 || branch.TargetOffset >= il.Length || !instructionOffsets.Contains(branch.TargetOffset))
        {
            throw new InvalidDataException(
                $"Invalid IL branch target IL_{branch.TargetOffset:X4} from IL_{branch.SourceOffset:X4} in method 0x{MetadataTokens.GetToken(methodHandle):X8}; targets must land on an instruction boundary.");
        }
    }

    return references;
}

static IReadOnlyList<(int SourceOffset, int TargetOffset)> GetBranchTargets(
    OperandType operandType,
    byte[] il,
    int operandOffset,
    int operandSize,
    int instructionOffset,
    MethodDefinitionHandle methodHandle)
{
    if (operandType == OperandType.ShortInlineBrTarget)
    {
        var displacement = unchecked((sbyte)il[operandOffset]);
        return new[] { (instructionOffset, checked(operandOffset + operandSize + displacement)) };
    }

    if (operandType == OperandType.InlineBrTarget)
    {
        var displacement = BinaryPrimitives.ReadInt32LittleEndian(il.AsSpan(operandOffset, 4));
        return new[] { (instructionOffset, checked(operandOffset + operandSize + displacement)) };
    }

    if (operandType == OperandType.InlineSwitch)
    {
        var count = BinaryPrimitives.ReadInt32LittleEndian(il.AsSpan(operandOffset, 4));
        var nextInstructionOffset = checked(operandOffset + operandSize);
        var targets = new (int SourceOffset, int TargetOffset)[count];
        for (var index = 0; index < count; index++)
        {
            var displacement = BinaryPrimitives.ReadInt32LittleEndian(il.AsSpan(operandOffset + 4 + (index * 4), 4));
            targets[index] = (instructionOffset, checked(nextInstructionOffset + displacement));
        }

        return targets;
    }

    return Array.Empty<(int SourceOffset, int TargetOffset)>();
}

static IReadOnlyDictionary<ushort, OpCode> GetOpCodesByValue() =>
    typeof(OpCodes).GetFields(BindingFlags.Public | BindingFlags.Static)
        .Where(field => field.FieldType == typeof(OpCode))
        .Select(field => (OpCode)field.GetValue(null)!)
        .GroupBy(opcode => unchecked((ushort)opcode.Value))
        .ToDictionary(group => group.Key, group => group.First());

static int GetOperandSize(OperandType operandType, byte[] il, int offset, MethodDefinitionHandle methodHandle)
{
    return operandType switch
    {
        OperandType.InlineNone => 0,
        OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar => 1,
        OperandType.InlineVar => 2,
        OperandType.InlineI or OperandType.InlineBrTarget or OperandType.InlineField or
        OperandType.InlineMethod or OperandType.InlineSig or OperandType.InlineString or
        OperandType.InlineTok or OperandType.InlineType or OperandType.ShortInlineR => 4,
        OperandType.InlineI8 or OperandType.InlineR => 8,
        OperandType.InlineSwitch => GetSwitchOperandSize(il, offset, methodHandle),
        _ => throw new InvalidDataException($"Unsupported IL operand type '{operandType}' in method 0x{MetadataTokens.GetToken(methodHandle):X8}.")
    };
}

static int GetSwitchOperandSize(byte[] il, int offset, MethodDefinitionHandle methodHandle)
{
    EnsureRemaining(il.Length, offset, 4, methodHandle);
    var count = BinaryPrimitives.ReadInt32LittleEndian(il.AsSpan(offset, 4));
    if (count < 0 || count > (il.Length - offset - 4) / 4)
    {
        throw new InvalidDataException($"Invalid IL switch table in method 0x{MetadataTokens.GetToken(methodHandle):X8}.");
    }

    return checked(4 + count * 4);
}

static void EnsureRemaining(int length, int offset, int required, MethodDefinitionHandle methodHandle)
{
    if (required < 0 || offset < 0 || offset > length - required)
    {
        throw new InvalidDataException($"Truncated IL operand in method 0x{MetadataTokens.GetToken(methodHandle):X8}.");
    }
}

static string GetMethodReferenceName(MetadataReader metadata, EntityHandle handle)
{
    return handle.Kind switch
    {
        HandleKind.MethodDefinition => metadata.GetString(metadata.GetMethodDefinition((MethodDefinitionHandle)handle).Name),
        HandleKind.MemberReference => metadata.GetString(metadata.GetMemberReference((MemberReferenceHandle)handle).Name),
        HandleKind.MethodSpecification => GetMethodReferenceName(metadata, metadata.GetMethodSpecification((MethodSpecificationHandle)handle).Method),
        _ => "non-method metadata target"
    };
}

static int? GetResolvedMethodDefinitionToken(MetadataReader metadata, EntityHandle handle)
{
    if (handle.Kind == HandleKind.MethodDefinition)
    {
        return MetadataTokens.GetToken(handle);
    }

    if (handle.Kind == HandleKind.MethodSpecification)
    {
        var method = metadata.GetMethodSpecification((MethodSpecificationHandle)handle).Method;
        return method.Kind == HandleKind.MethodDefinition ? MetadataTokens.GetToken(method) : null;
    }

    return null;
}

static int? GetMethodReferenceParentToken(MetadataReader metadata, EntityHandle handle)
{
    if (handle.Kind == HandleKind.MemberReference)
    {
        var parent = metadata.GetMemberReference((MemberReferenceHandle)handle).Parent;
        return parent.IsNil ? null : MetadataTokens.GetToken(parent);
    }

    if (handle.Kind == HandleKind.MethodSpecification)
    {
        return GetMethodReferenceParentToken(metadata, metadata.GetMethodSpecification((MethodSpecificationHandle)handle).Method);
    }

    return null;
}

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
    IReadOnlyList<MethodReferenceRecord> MethodReferences,
    IReadOnlyList<AssemblyReferenceRecord> AssemblyReferences,
    IReadOnlyList<PeSectionRecord> PeSections);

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
sealed record MethodReferenceRecord(int SourceMethodMetadataToken, int IlOffset, int TargetMetadataToken, int? ResolvedMethodDefinitionToken, string TargetHandleKind, string OpCode, string RelationshipKind, string TargetName, int? TargetParentMetadataToken);
sealed record PeSectionRecord(string Name, int RelativeVirtualAddress, int VirtualSize, int RawDataPointer, int RawDataSize);
sealed record AssemblyReferenceRecord(string Name, string Version, string? Culture);
sealed record ClassificationInput(string Realm, string[] Evidence);

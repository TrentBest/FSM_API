const assert = require("node:assert/strict");
const fs = require("node:fs");
const atlas = require("../Documentation/Experience/four-realms-atlas-core.js");

const manifest = {
    schema: "fsm-api.atlas.v1",
    artifact: {
        sha256: "a".repeat(64),
        mvid: "00000000-0000-0000-0000-000000000001",
        sourceCommit: "test-commit"
    },
    summary: {
        typeCount: 2,
        classifiedTypeCount: 1,
        unclassifiedTypeCount: 1,
        fieldCount: 1,
        methodCount: 2
    },
    peSections: [{ name: ".text", relativeVirtualAddress: 8192, virtualSize: 4096, rawDataPointer: 1024, rawDataSize: 4096 }],
    methodReferences: [
        { sourceMethodMetadataToken: 100663298, ilOffset: 4, targetMetadataToken: 100663297, resolvedMethodDefinitionToken: 100663297, targetHandleKind: "MethodDefinition", opCode: "call", relationshipKind: "static-call", targetName: "Read", targetParentMetadataToken: null },
        { sourceMethodMetadataToken: 100663298, ilOffset: 9, targetMetadataToken: 16777217, resolvedMethodDefinitionToken: null, targetHandleKind: "MemberReference", opCode: "callvirt", relationshipKind: "static-call", targetName: "ToString", targetParentMetadataToken: 16777218 },
        { sourceMethodMetadataToken: 100663298, ilOffset: 14, targetMetadataToken: 452984833, resolvedMethodDefinitionToken: 100663297, targetHandleKind: "MethodSpecification", opCode: "call", relationshipKind: "static-call", targetName: "Read", targetParentMetadataToken: null }
    ],
    types: [
        {
            semanticId: "a".repeat(64),
            metadataToken: 33554434,
            fullName: "Example.SharedContract",
            realm: null,
            classificationStatus: "unclassified",
            classificationEvidence: [],
            baseTypeMetadataToken: null,
            interfaceMetadataTokens: [],
            fields: [],
            methods: [{ name: "Read", metadataToken: 100663297 }]
        },
        {
            semanticId: "b".repeat(64),
            metadataToken: 33554435,
            fullName: "Example.RuntimeHandle",
            realm: "Updatia",
            classificationStatus: "classified",
            classificationEvidence: ["Source: Example/RuntimeHandle.cs; Update()"],
            baseTypeMetadataToken: 33554434,
            interfaceMetadataTokens: [33554434],
            fields: [{ name: "_state", metadataToken: 67108865 }],
            methods: [{ name: "Update", metadataToken: 100663298 }]
        }
    ]
};

assert.equal(atlas.validateManifest(manifest), true);
assert.deepEqual(atlas.summarizePeSections(manifest.peSections), [{
    name: ".text",
    relativeVirtualAddress: 8192,
    virtualSize: 4096,
    virtualEndExclusive: 12288,
    rawDataPointer: 1024,
    rawDataSize: 4096,
    rawDataEndExclusive: 5120
}]);

const invalidSection = structuredClone(manifest);
invalidSection.peSections[0].rawDataPointer = -1;
assert.throws(() => atlas.validateManifest(invalidSection), /PE section evidence/);

const firstLayout = atlas.computeLayout(manifest.types);
const secondLayout = atlas.computeLayout(manifest.types);
assert.deepEqual([...firstLayout.entries()], [...secondLayout.entries()]);
assert.equal(firstLayout.size, 2);
for (const point of firstLayout.values()) {
    assert.ok(Number.isFinite(point.x) && Number.isFinite(point.y));
}

assert.deepEqual(atlas.resolveMethodReferences(manifest.types, manifest.methodReferences), [
    { from: "b".repeat(64), to: "a".repeat(64), kind: "static-call", referenceCount: 2 }
]);

assert.deepEqual(atlas.resolveRelationships(manifest.types), [
    { from: "b".repeat(64), to: "a".repeat(64), kind: "base-type" },
    { from: "b".repeat(64), to: "a".repeat(64), kind: "implements" }
]);

assert.deepEqual(atlas.summarizeManifest(manifest), {
    Creatonia: 0,
    Erroratia: 0,
    Internaly: 0,
    Updatia: 1,
    unclassified: 1,
    typeCount: 2,
    fieldCount: 1,
    methodCount: 2,
    classifiedTypeCount: 1,
    unclassifiedTypeCount: 1
});

const invalid = structuredClone(manifest);
invalid.types[0].realm = "Creatonia";
assert.throws(() => atlas.validateManifest(invalid), /Unclassified types/);

const duplicate = structuredClone(manifest);
duplicate.types[1].semanticId = duplicate.types[0].semanticId;
assert.throws(() => atlas.validateManifest(duplicate), /unique/);

const inconsistent = structuredClone(manifest);
inconsistent.summary.methodCount = 99;
assert.throws(() => atlas.validateManifest(inconsistent), /does not reconcile/);

const invalidIl = structuredClone(manifest);
invalidIl.methodReferences[0].sourceMethodMetadataToken = 123;
assert.throws(() => atlas.validateManifest(invalidIl), /Static IL method-reference evidence/);

const atlasHtml = fs.readFileSync("Documentation/Experience/four-realms-atlas.html", "utf8");
const atlasScript = fs.readFileSync("Documentation/Experience/four-realms-atlas.js", "utf8");
assert.match(atlasHtml, /id="pe-section-list"/, "The visitor page should expose the PE strata inspector.");
assert.match(atlasScript, /renderPeSections\(\)/, "The visitor script should render extracted PE section records.");

if (process.argv[2]) {
    const builtManifest = JSON.parse(fs.readFileSync(process.argv[2], "utf8"));
    assert.equal(atlas.validateManifest(builtManifest), true);
    assert.ok(builtManifest.methodReferences.length > 0, "The compiled assembly should expose decoded IL method-reference evidence.");
    assert.ok(builtManifest.peSections.length > 0, "The compiled assembly should expose PE section-header evidence.");
    const summary = atlas.summarizeManifest(builtManifest);
    assert.equal(summary.classifiedTypeCount + summary.unclassifiedTypeCount, summary.typeCount);
    console.log("Built atlas verified:", summary.typeCount, "types;", summary.classifiedTypeCount, "classified;", summary.unclassifiedTypeCount, "unclassified.");
}

console.log("Four Realms atlas core: deterministic layout, metadata relationships, and fail-closed manifest checks passed.");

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

const firstLayout = atlas.computeLayout(manifest.types);
const secondLayout = atlas.computeLayout(manifest.types);
assert.deepEqual([...firstLayout.entries()], [...secondLayout.entries()]);
assert.equal(firstLayout.size, 2);
for (const point of firstLayout.values()) {
    assert.ok(Number.isFinite(point.x) && Number.isFinite(point.y));
}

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

if (process.argv[2]) {
    const builtManifest = JSON.parse(fs.readFileSync(process.argv[2], "utf8"));
    assert.equal(atlas.validateManifest(builtManifest), true);
    const summary = atlas.summarizeManifest(builtManifest);
    assert.equal(summary.classifiedTypeCount + summary.unclassifiedTypeCount, summary.typeCount);
    console.log("Built atlas verified:", summary.typeCount, "types;", summary.classifiedTypeCount, "classified;", summary.unclassifiedTypeCount, "unclassified.");
}

console.log("Four Realms atlas core: deterministic layout, metadata relationships, and fail-closed manifest checks passed.");

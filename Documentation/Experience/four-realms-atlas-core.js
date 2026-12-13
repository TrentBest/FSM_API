(function (root, factory) {
    const api = factory();
    if (typeof module === "object" && module.exports) module.exports = api;
    if (root) root.FsmApiAtlasCore = api;
})(typeof globalThis !== "undefined" ? globalThis : this, function () {
    "use strict";

    const REALMS = Object.freeze(["Creatonia", "Erroratia", "Internaly", "Updatia"]);
    const CENTERS = Object.freeze({
        Creatonia: [300, 220],
        Erroratia: [900, 220],
        Internaly: [300, 590],
        Updatia: [900, 590],
        unclassified: [600, 410]
    });
    const GOLDEN_ANGLE = Math.PI * (3 - Math.sqrt(5));

    function compareOrdinal(left, right) {
        return left < right ? -1 : left > right ? 1 : 0;
    }

    function hashString(value) {
        let hash = 2166136261;
        for (let index = 0; index < value.length; index += 1) {
            hash ^= value.charCodeAt(index);
            hash = Math.imul(hash, 16777619);
        }
        return hash >>> 0;
    }

    function validateManifest(manifest) {
        if (!manifest || manifest.schema !== "fsm-api.atlas.v1") {
            throw new Error("Unsupported or missing atlas schema.");
        }
        if (!manifest.artifact || !/^[a-f0-9]{64}$/.test(manifest.artifact.sha256 || "") ||
            !manifest.artifact.mvid || !manifest.artifact.sourceCommit) {
            throw new Error("Atlas artifact provenance is incomplete.");
        }
        if (!Array.isArray(manifest.types) || !Array.isArray(manifest.methodReferences) || !Array.isArray(manifest.peSections) || !manifest.summary) {
            throw new Error("Atlas type inventory or summary is missing.");
        }

        const ids = new Set();
        const tokens = new Set();
        const methodTokens = new Set();
        let classified = 0;
        let unclassified = 0;
        let fields = 0;
        let methods = 0;

        for (const type of manifest.types) {
            if (!type.semanticId || ids.has(type.semanticId)) {
                throw new Error("Atlas semantic IDs must be present and unique.");
            }
            if (!Number.isInteger(type.metadataToken) || tokens.has(type.metadataToken)) {
                throw new Error("Atlas TypeDef metadata tokens must be present and unique.");
            }
            if (!Array.isArray(type.fields) || !Array.isArray(type.methods) ||
                !Array.isArray(type.interfaceMetadataTokens) || !Array.isArray(type.classificationEvidence)) {
                throw new Error("Atlas member, relationship, or evidence collections are malformed.");
            }

            ids.add(type.semanticId);
            tokens.add(type.metadataToken);
            fields += type.fields.length;
            methods += type.methods.length;
            for (const member of type.methods) {
                if (!Number.isInteger(member.metadataToken) || methodTokens.has(member.metadataToken)) {
                    throw new Error("Atlas method metadata tokens must be present and unique.");
                }
                methodTokens.add(member.metadataToken);
            }

            if (type.classificationStatus === "classified") {
                if (!REALMS.includes(type.realm) || type.classificationEvidence.length === 0) {
                    throw new Error("Classified types require a recognized realm and evidence.");
                }
                classified += 1;
            } else if (type.classificationStatus === "unclassified") {
                if (type.realm !== null || type.classificationEvidence.length !== 0) {
                    throw new Error("Unclassified types must not carry an inferred realm.");
                }
                unclassified += 1;
            } else {
                throw new Error("Unknown atlas classification status.");
            }
        }

        for (const section of manifest.peSections) {
            if (typeof section.name !== "string" || !section.name ||
                !Number.isInteger(section.relativeVirtualAddress) || section.relativeVirtualAddress < 0 ||
                !Number.isInteger(section.virtualSize) || section.virtualSize < 0 ||
                !Number.isInteger(section.rawDataPointer) || section.rawDataPointer < 0 ||
                !Number.isInteger(section.rawDataSize) || section.rawDataSize < 0) {
                throw new Error("PE section evidence is malformed.");
            }
        }

        const summary = manifest.summary;
        if (summary.typeCount !== manifest.types.length ||
            summary.classifiedTypeCount !== classified ||
            summary.unclassifiedTypeCount !== unclassified ||
            summary.fieldCount !== fields ||
            summary.methodCount !== methods ||
            classified + unclassified !== manifest.types.length) {
            throw new Error("Atlas summary does not reconcile with the extracted metadata.");
        }

        for (const reference of manifest.methodReferences) {
            if (!Number.isInteger(reference.sourceMethodMetadataToken) ||
                !methodTokens.has(reference.sourceMethodMetadataToken) ||
                !Number.isInteger(reference.targetMetadataToken) ||
                (reference.resolvedMethodDefinitionToken !== null &&
                    (!Number.isInteger(reference.resolvedMethodDefinitionToken) || !methodTokens.has(reference.resolvedMethodDefinitionToken))) ||
                (reference.targetHandleKind === "MethodDefinition" && reference.resolvedMethodDefinitionToken !== reference.targetMetadataToken) ||
                !Number.isInteger(reference.ilOffset) || reference.ilOffset < 0 ||
                !["MethodDefinition", "MemberReference", "MethodSpecification"].includes(reference.targetHandleKind) ||
                !["static-call", "static-function-pointer", "static-jump", "static-method-reference"].includes(reference.relationshipKind) ||
                typeof reference.opCode !== "string" || typeof reference.targetName !== "string") {
                throw new Error("Static IL method-reference evidence is malformed or has no local source method.");
            }
        }

        return true;
    }

    function summarizeManifest(manifest) {
        const counts = { Creatonia: 0, Erroratia: 0, Internaly: 0, Updatia: 0, unclassified: 0 };
        for (const type of manifest.types) {
            counts[type.realm || "unclassified"] += 1;
        }
        return {
            ...counts,
            typeCount: manifest.types.length,
            fieldCount: manifest.summary.fieldCount,
            methodCount: manifest.summary.methodCount,
            classifiedTypeCount: manifest.summary.classifiedTypeCount,
            unclassifiedTypeCount: manifest.summary.unclassifiedTypeCount
        };
    }

    function computeLayout(types) {
        const groups = new Map();
        for (const type of types) {
            const group = REALMS.includes(type.realm) ? type.realm : "unclassified";
            if (!groups.has(group)) groups.set(group, []);
            groups.get(group).push(type);
        }

        const positions = new Map();
        for (const [group, members] of groups.entries()) {
            const [centerX, centerY] = CENTERS[group];
            const angleOffset = (hashString(group) % 360) * Math.PI / 180;
            const ordered = members.slice().sort((left, right) => compareOrdinal(left.fullName, right.fullName));
            ordered.forEach((type, index) => {
                const angle = angleOffset + index * GOLDEN_ANGLE;
                const radius = group === "unclassified"
                    ? 44 + Math.sqrt(index + 1) * 24
                    : 28 + Math.sqrt(index + 1) * 28;
                positions.set(type.semanticId, {
                    x: Math.round((centerX + Math.cos(angle) * radius) * 100) / 100,
                    y: Math.round((centerY + Math.sin(angle) * radius) * 100) / 100,
                    realm: group
                });
            });
        }

        return positions;
    }

    function resolveMethodReferences(types, references) {
        const ownerByMethodToken = new Map();
        for (const type of types) {
            for (const method of type.methods) ownerByMethodToken.set(method.metadataToken, type.semanticId);
        }

        const edges = new Map();
        for (const reference of references) {
            if (reference.resolvedMethodDefinitionToken === null) continue;
            const from = ownerByMethodToken.get(reference.sourceMethodMetadataToken);
            const to = ownerByMethodToken.get(reference.resolvedMethodDefinitionToken);
            if (!from || !to) continue;
            const key = from + ":" + to + ":" + reference.relationshipKind;
            const existing = edges.get(key);
            if (existing) existing.referenceCount += 1;
            else edges.set(key, { from, to, kind: reference.relationshipKind, referenceCount: 1 });
        }
        return [...edges.values()].sort((left, right) =>
            compareOrdinal(left.from, right.from) ||
            compareOrdinal(left.to, right.to) ||
            compareOrdinal(left.kind, right.kind));
    }

    function resolveRelationships(types) {
        const byToken = new Map(types.map(type => [type.metadataToken, type.semanticId]));
        const edges = [];

        for (const type of types) {
            if (type.baseTypeMetadataToken && byToken.has(type.baseTypeMetadataToken)) {
                edges.push({
                    from: type.semanticId,
                    to: byToken.get(type.baseTypeMetadataToken),
                    kind: "base-type"
                });
            }
            for (const token of type.interfaceMetadataTokens) {
                if (byToken.has(token)) {
                    edges.push({
                        from: type.semanticId,
                        to: byToken.get(token),
                        kind: "implements"
                    });
                }
            }
        }

        return edges.sort((left, right) =>
            compareOrdinal(left.from, right.from) ||
            compareOrdinal(left.to, right.to) ||
            compareOrdinal(left.kind, right.kind));
    }

    function summarizePeSections(sections) {
        return sections.map(section => ({
            name: section.name,
            relativeVirtualAddress: section.relativeVirtualAddress,
            virtualSize: section.virtualSize,
            virtualEndExclusive: section.relativeVirtualAddress + section.virtualSize,
            rawDataPointer: section.rawDataPointer,
            rawDataSize: section.rawDataSize,
            rawDataEndExclusive: section.rawDataPointer + section.rawDataSize
        }));
    }

    return Object.freeze({
        REALMS,
        validateManifest,
        summarizeManifest,
        computeLayout,
        resolveRelationships,
        resolveMethodReferences,
        summarizePeSections
    });
});

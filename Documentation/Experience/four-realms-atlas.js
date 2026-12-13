(function () {
    "use strict";

    const core = window.FsmApiAtlasCore;
    const svgNamespace = "http://www.w3.org/2000/svg";
    const byId = id => document.getElementById(id);
    const status = byId("atlas-status");
    let manifest;
    let positions;
    let selectedId = null;

    const realmDetails = {
        Creatonia: { title: "CREATONIA", subtitle: "CREATION · DEFINITION", color: "#e4b968" },
        Erroratia: { title: "ERRORATIA", subtitle: "FAILURE · DIAGNOSTICS", color: "#dc7d72" },
        Internaly: { title: "INTERNALY", subtitle: "HIDDEN MECHANISMS", color: "#ad9be4" },
        Updatia: { title: "UPDATIA", subtitle: "TIME · EXECUTION", color: "#79b9d1" },
        unclassified: { title: "THE BORDERLANDS", subtitle: "SHARED · UNRESOLVED · GENERATED", color: "#a5adb5" }
    };

    function svgElement(name, attributes, parent) {
        const element = document.createElementNS(svgNamespace, name);
        for (const [key, value] of Object.entries(attributes || {})) {
            element.setAttribute(key, String(value));
        }
        if (parent) parent.appendChild(element);
        return element;
    }

    function htmlElement(name, className, text) {
        const element = document.createElement(name);
        if (className) element.className = className;
        if (text !== undefined) element.textContent = text;
        return element;
    }

    function formatToken(token) {
        return token === null || token === undefined
            ? "—"
            : "0x" + token.toString(16).toUpperCase().padStart(8, "0");
    }

    function shortTypeName(fullName) {
        const parts = fullName.split(/[.+]/);
        return parts[parts.length - 1] || fullName;
    }

    function setStatus(message, isError) {
        status.textContent = message;
        status.classList.toggle("error", Boolean(isError));
    }

    function drawRegions() {
        const layer = byId("region-layer");
        const regions = [
            ["Creatonia", "M 72 85 C 160 54 372 63 474 143 C 528 188 491 326 402 356 C 300 393 124 344 74 259 C 39 199 25 119 72 85 Z"],
            ["Erroratia", "M 722 90 C 827 44 1050 67 1123 145 C 1177 204 1125 326 1047 355 C 942 394 764 358 715 267 C 680 203 670 124 722 90 Z"],
            ["Internaly", "M 76 485 C 143 414 343 407 449 477 C 523 527 514 678 430 737 C 331 806 135 769 72 680 C 34 626 30 535 76 485 Z"],
            ["Updatia", "M 724 476 C 819 406 1048 414 1121 495 C 1182 562 1143 697 1047 747 C 946 799 769 759 716 670 C 678 606 675 516 724 476 Z"],
            ["unclassified", "M 443 253 C 510 203 683 204 758 267 C 824 324 817 508 745 565 C 675 622 510 621 445 557 C 383 497 379 316 443 253 Z"]
        ];

        for (const [realm, path] of regions) {
            svgElement("path", { d: path, class: "region-shape " + realm.toLowerCase() }, layer);
        }

        const contours = [
            "M 98 164 C 183 111 331 121 418 189",
            "M 102 235 C 188 189 317 199 405 257",
            "M 770 160 C 852 110 1017 122 1090 185",
            "M 767 245 C 863 196 1007 211 1090 269",
            "M 104 567 C 190 512 330 521 422 585",
            "M 105 647 C 201 592 324 603 416 667",
            "M 765 560 C 862 508 1013 521 1094 589",
            "M 766 645 C 860 592 1013 607 1094 671"
        ];
        for (const path of contours) svgElement("path", { d: path, class: "contour" }, layer);

        svgElement("path", {
            d: "M 80 405 C 230 370 343 455 478 416 S 710 357 837 416 S 1048 472 1122 398",
            class: "river"
        }, layer);
        svgElement("path", {
            d: "M 80 405 C 230 370 343 455 478 416 S 710 357 837 416 S 1048 472 1122 398",
            class: "river-edge"
        }, layer);
        svgElement("circle", { cx: 600, cy: 410, r: 112, class: "observatory-ring" }, layer);
        svgElement("circle", { cx: 600, cy: 410, r: 76, class: "observatory-ring" }, layer);

        const labels = byId("map-label-layer");
        const labelPositions = {
            Creatonia: [255, 112],
            Erroratia: [900, 112],
            Internaly: [250, 490],
            Updatia: [900, 482],
            unclassified: [600, 284]
        };
        for (const [realm, details] of Object.entries(realmDetails)) {
            const [x, y] = labelPositions[realm];
            svgElement("text", { x, y, class: "region-title", "text-anchor": "middle" }, labels).textContent = details.title;
            svgElement("text", { x, y: y + 18, class: "region-subtitle", "text-anchor": "middle" }, labels).textContent = details.subtitle;
        }
        svgElement("text", { x: 600, y: 414, class: "observatory-label" }, labels).textContent = "THE OBSERVATORY";
    }

    function drawRelationships() {
        const layer = byId("relationship-layer");
        const edges = core.resolveRelationships(manifest.types);
        for (const edge of edges) {
            const from = positions.get(edge.from);
            const to = positions.get(edge.to);
            if (!from || !to) continue;
            svgElement("line", {
                x1: from.x,
                y1: from.y,
                x2: to.x,
                y2: to.y,
                class: "edge " + (edge.kind === "implements" ? "implements" : "base-type")
            }, layer);
        }

        const methodEdges = core.resolveMethodReferences(manifest.types, manifest.methodReferences);
        for (const edge of methodEdges) {
            const from = positions.get(edge.from);
            const to = positions.get(edge.to);
            if (!from || !to) continue;
            const road = svgElement("line", {
                x1: from.x,
                y1: from.y,
                x2: to.x,
                y2: to.y,
                class: "edge static-reference"
            }, layer);
            svgElement("title", {}, road).textContent = edge.referenceCount + " static IL method reference(s)";
        }
    }

    function drawNodes() {
        const layer = byId("node-layer");
        for (const type of manifest.types) {
            const point = positions.get(type.semanticId);
            if (!point) continue;
            const realm = point.realm;
            const node = svgElement("g", {
                class: "node " + realm.toLowerCase(),
                tabindex: "0",
                role: "button",
                "aria-label": type.fullName + ", " + (type.realm || "unclassified"),
                "data-semantic-id": type.semanticId
            }, layer);
            const radius = realm === "unclassified" ? 5.2 : 8;
            svgElement("circle", { cx: point.x, cy: point.y, r: radius }, node);
            svgElement("title", {}, node).textContent = type.fullName + " — " + (type.realm || "Unclassified");
            if (realm !== "unclassified") {
                const label = svgElement("text", {
                    x: point.x + 12,
                    y: point.y - 7,
                    class: "node-label"
                }, node);
                label.textContent = shortTypeName(type.fullName);
            }
            node.addEventListener("click", () => selectType(type.semanticId));
            node.addEventListener("keydown", event => {
                if (event.key === "Enter" || event.key === " ") {
                    event.preventDefault();
                    selectType(type.semanticId);
                }
            });
        }
    }

    function renderLegend(summary) {
        const target = byId("map-legend");
        target.replaceChildren();
        for (const realm of ["Creatonia", "Erroratia", "Internaly", "Updatia", "unclassified"]) {
            const item = htmlElement("span", "legend-item");
            const dot = htmlElement("span", "legend-dot");
            dot.style.backgroundColor = realmDetails[realm].color;
            const label = htmlElement("span", "", realmDetails[realm].title + " · " + summary[realm]);
            item.append(dot, label);
            target.appendChild(item);
        }
    }

    function renderMemberList(target, members, kind) {
        target.replaceChildren();
        if (members.length === 0) {
            target.appendChild(htmlElement("li", "", "No " + kind + " metadata recorded."));
            return;
        }
        for (const member of members) {
            const detail = member.relativeVirtualAddress === null || member.relativeVirtualAddress === undefined
                ? ""
                : " · RVA " + formatToken(member.relativeVirtualAddress);
            const signature = member.signatureSha256 ? " · sig " + member.signatureSha256.slice(0, 12) : "";
            target.appendChild(htmlElement("li", "", member.name + " · " + formatToken(member.metadataToken) + detail + signature));
        }
    }

    function selectType(semanticId) {
        const type = manifest.types.find(item => item.semanticId === semanticId);
        if (!type) return;
        selectedId = semanticId;
        for (const node of byId("node-layer").querySelectorAll(".node")) {
            node.classList.toggle("selected", node.getAttribute("data-semantic-id") === semanticId);
        }
        for (const button of byId("type-index-list").querySelectorAll("button")) {
            button.setAttribute("aria-pressed", String(button.getAttribute("data-semantic-id") === semanticId));
        }

        byId("selection-hint").hidden = true;
        byId("type-inspector").hidden = false;
        const realm = type.realm || "unclassified";
        const realmTag = byId("type-realm");
        realmTag.className = "realm-tag " + realm.toLowerCase();
        realmTag.textContent = type.realm || "Unclassified";
        byId("type-name").textContent = type.fullName;
        byId("type-namespace").textContent = type.namespace || "(global namespace)";
        byId("type-token").textContent = formatToken(type.metadataToken);
        byId("type-id").textContent = type.semanticId;
        byId("type-base").textContent = formatToken(type.baseTypeMetadataToken);
        byId("type-interfaces").textContent = type.interfaceMetadataTokens.length
            ? type.interfaceMetadataTokens.map(formatToken).join(", ")
            : "None recorded";

        const evidenceSection = byId("evidence-section");
        const evidence = byId("type-evidence");
        evidence.replaceChildren();
        evidenceSection.hidden = type.classificationEvidence.length === 0;
        for (const item of type.classificationEvidence) evidence.appendChild(htmlElement("li", "", item));

        byId("field-count-label").textContent = "(" + type.fields.length + ")";
        byId("method-count-label").textContent = "(" + type.methods.length + ")";
        renderMemberList(byId("type-fields"), type.fields, "field");
        renderMemberList(byId("type-methods"), type.methods, "method");
    }

    function renderIndex(filter) {
        const target = byId("type-index-list");
        target.replaceChildren();
        const query = (filter || "").trim().toLowerCase();
        const filtered = manifest.types
            .filter(type => {
                if (!query) return true;
                return type.fullName.toLowerCase().includes(query) ||
                    (type.realm || "unclassified").toLowerCase().includes(query) ||
                    type.methods.some(method => method.name.toLowerCase().includes(query));
            })
            .sort((left, right) => left.fullName < right.fullName ? -1 : left.fullName > right.fullName ? 1 : 0);

        if (filtered.length === 0) {
            target.appendChild(htmlElement("li", "empty-index", "No types match that search."));
            return;
        }

        for (const type of filtered) {
            const item = htmlElement("li");
            const button = htmlElement("button");
            button.type = "button";
            button.setAttribute("data-semantic-id", type.semanticId);
            button.setAttribute("aria-pressed", String(type.semanticId === selectedId));
            button.append(
                htmlElement("span", "", type.fullName),
                htmlElement("span", "", type.realm || "unclassified")
            );
            button.addEventListener("click", () => selectType(type.semanticId));
            item.appendChild(button);
            target.appendChild(item);
        }
    }

    function renderPeSections() {
        const target = byId("pe-section-list");
        target.replaceChildren();
        const sections = core.summarizePeSections(manifest.peSections);
        if (sections.length === 0) {
            target.appendChild(htmlElement("li", "pe-section-empty", "No PE section headers were recorded."));
            return;
        }

        for (const section of sections) {
            const item = htmlElement("li", "pe-section");
            const heading = htmlElement("div", "pe-section-title");
            heading.append(
                htmlElement("strong", "", section.name),
                htmlElement("span", "", "RVA " + formatToken(section.relativeVirtualAddress) +
                    " – " + formatToken(section.virtualEndExclusive))
            );
            const details = htmlElement("dl", "pe-section-details");
            for (const [label, value] of [
                ["Virtual size", section.virtualSize],
                ["Raw file offset", formatToken(section.rawDataPointer)],
                ["Raw data size", section.rawDataSize],
                ["Raw file end", formatToken(section.rawDataEndExclusive)]
            ]) {
                details.append(
                    htmlElement("dt", "", label),
                    htmlElement("dd", "", typeof value === "number" ? value.toLocaleString("en-US") + " bytes" : value)
                );
            }
            item.append(heading, details);
            target.appendChild(item);
        }
    }

    function populateProvenance(summary) {
        byId("assembly-name").textContent = manifest.artifact.assemblyName;
        byId("assembly-version").textContent = manifest.artifact.assemblyVersion;
        byId("type-count").textContent = summary.typeCount + " · " + summary.classifiedTypeCount + " placed";
        byId("member-count").textContent = summary.methodCount + " / " + summary.fieldCount;
        byId("artifact-hash").textContent = manifest.artifact.sha256;
        byId("artifact-hash").title = manifest.artifact.sha256;
        byId("artifact-mvid").textContent = "MVID " + manifest.artifact.mvid;
        byId("source-commit").textContent = manifest.artifact.sourceCommit.slice(0, 12);
        byId("source-commit").title = manifest.artifact.sourceCommit;
        if (manifest.artifact.workflowRun) {
            const buildLink = byId("build-run");
            buildLink.href = manifest.artifact.workflowRun;
            buildLink.hidden = false;
        }
    }

    async function start() {
        if (!core) throw new Error("Atlas layout core failed to load.");
        const response = await fetch("./fsm-api-atlas.json", { cache: "no-store" });
        if (!response.ok) throw new Error("Atlas manifest request failed (" + response.status + ").");
        manifest = await response.json();
        core.validateManifest(manifest);
        const summary = core.summarizeManifest(manifest);
        positions = core.computeLayout(manifest.types);

        populateProvenance(summary);
        drawRegions();
        drawRelationships();
        drawNodes();
        renderLegend(summary);
        renderPeSections();
        renderIndex("");
        byId("type-search").addEventListener("input", event => renderIndex(event.target.value));

        const source = manifest.artifact.sourceCommit;
        const run = manifest.artifact.workflowRun;
        const runLabel = run ? " · build run available" : "";
        setStatus(
            summary.typeCount + " types mapped · " + summary.classifiedTypeCount +
            " assigned by explicit evidence · " + summary.unclassifiedTypeCount +
            " retained in the Borderlands · " + manifest.methodReferences.length +
            " static IL references (not runtime traces) · source " + source.slice(0, 12) + runLabel
        );

        const firstPlaced = manifest.types.find(type => type.classificationStatus === "classified") || manifest.types[0];
        if (firstPlaced) selectType(firstPlaced.semanticId);
    }

    start().catch(error => {
        console.error("Four Realms atlas failed to load:", error);
        setStatus("Atlas unavailable: " + error.message, true);
    });
})();

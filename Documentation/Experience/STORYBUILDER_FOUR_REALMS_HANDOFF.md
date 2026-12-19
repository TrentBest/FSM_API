# StoryBuilder Handoff — FSM_API Four Realms

**Destination ID:** `fsm-api-behavior-laboratory`  
**Domain owner:** FSM_API  
**Narrative owner:** StoryBuilder  
**Status:** Partial / implemented five-beat silent, skippable, replayable cinematic; interactive browser-side Behavior Control Room; and static, artifact-derived Four Realms metadata atlas. A spatial first-person exploration world and its accessible alternate path remain future work. Exact-head FSM_API development checkpoint [`4ca4eb7de9ad97d5c5f4aaf4ff1345a0622798ff`](https://github.com/TrentBest/FSM_API/commit/4ca4eb7de9ad97d5c5f4aaf4ff1345a0622798ff) passed [.NET #50547931738](https://github.com/TrentBest/FSM_API/actions/runs/50547931738) with 568/568 tests, 0 failed/skipped and 0 warnings/errors; [Pages artifact #50547931959](https://github.com/TrentBest/FSM_API/actions/runs/50547931959) passed DocFX, browser behavior, atlas/provenance, Jazz Hands, and artifact upload; [Sith Policy #50547931741](https://github.com/TrentBest/FSM_API/actions/runs/50547931741) passed its evaluator. The Pages deployment gate still requires exactly `development` and `master`; 16 refs remain, including 13 open-PR heads, so no public deployment is claimed. NuGet publication and `master` changes remain untouched.
**Canonical Pages route:** Not assigned; no deployment is claimed.

## Shared authority

This experience consumes two distinct authorities:

1. **FSM_API atlas manifest** — technical facts extracted from one exact compiled assembly. The manifest schema is [`fsm-api-atlas.schema.json`](fsm-api-atlas.schema.json). Its artifact SHA-256, MVID, source commit, and workflow run identify the edition.
2. **StoryBuilder-authored narrative records** — realm names, place identities, scene order, beats, captions, visitor choices, chronology, and continuity.

The atlas must never become a story database, and StoryBuilder must never infer code facts from a scene description. A story record may refer to an atlas entity by `semanticId`; it must not copy or silently rewrite the entity's metadata identity.

The atlas is also not an application memory or persistence system. FSM_API owns only its source-derived technical manifest; consuming applications own their data and use **DataWarehouse** for Workshop memory where appropriate. **SingularityWarehouse** remains the separate AEC-facing external software/API adapter layer. Neither belongs in the FSM_API runtime or in the atlas as a substitute memory store.

## Visitor journey contract

Use the shared StoryBuilder [Cinematic Pages Experience Contract](https://github.com/TrentBest/StoryBuilder/blob/development/docs/CINEMATIC_PAGES_EXPERIENCE_CONTRACT.md). The opening should be repository-specific, user-paced, caption-complete, skippable, replayable, and followed by a real exploration mode.

| Scene | Story purpose | Evidence boundary |
|---|---|---|
| The Assembly Awakens | Reveal the exact built assembly as the source of the atlas edition. | Verified only when the manifest is generated from the same pinned build; otherwise planned. |
| The Four Banners | Introduce Creatonia, Erroratia, Internaly, and Updatia as the four authored regions. | Their names are owner-authored narrative; technical membership is classified only by explicit evidence-bearing rules. |
| Choose a Gate | Let the visitor enter a region and reach a real type identity. | A city must resolve to a TypeDef in the pinned manifest. |
| Inside the Machine | Inspect methods, fields, base types, and interfaces. | Display metadata tokens and signatures as artifact-specific facts; do not imply source lines or execution where they are absent. |
| The Observatory | Compare the fantasy projection with the raw manifest and provenance. | Show the artifact hash, MVID, source revision, and extraction tool version. |

The cinematic-to-FPS handoff is a planned visitor experience, not a capability of the current extractor. A keyboard-accessible non-FPS inspection path is required alongside the playable mode.

## Latest extractor evidence

The Atlas now includes a visitor-facing PE section strata inspector. It shows section name, RVA range, virtual size, raw-file offset, raw data size, and raw-file end; RVA and file-offset address spaces are explicitly distinct. These are PE section-header facts, not semantic terrain or runtime execution traces.

The IL decoder also validates branch and switch destinations against decoded instruction boundaries. Invalid destinations fail closed rather than being treated as valid paths. This is static IL structural validation, not a runtime trace or proof that a branch is taken.

## Atlas consumption rules

- Pin the exact atlas artifact and source revision used by each destination edition.
- Validate the manifest against the versioned schema before importing it.
- Use `semanticId` as the reference from narrative places/scenes to metadata entities.
- Preserve `metadataToken` as an artifact-local locator only. Never treat it as a durable identity across builds.
- Preserve `classificationStatus`, `realm`, and `classificationEvidence`. Unclassified types remain visible in the Observatory and must not be silently assigned.
- Treat base-type and interface metadata tokens as metadata relationships. Do not label them as runtime calls.
- Static IL method-reference records are already emitted for `InlineMethod` and method-valued `InlineTok` operands, with source method token, IL offset, target token/kind, opcode, relationship kind, target name, and parent token where available. They must be labelled static references, not observed execution. External/unresolved targets remain in the manifest.
- Runtime traces, if added, are a separate evidence layer with their own exact run identity.
- Keep the atlas manifest as an immutable build artifact. StoryBuilder owns authored interpretation and visitor continuity, not the binary extraction process.

## Destination register declaration

The StoryBuilder destination register should declare:

- `id`: `fsm-api-behavior-laboratory`
- `owner`: `TrentBest/FSM_API`
- `readiness`: `partial`
- `canonicalRoute`: `null` until an authorized deployment and independent route observation
- `narrativeRole`: a high-fantasy first-person cartographic journey through the real structure of the FSM_API assembly
- `handoff`: FSM_API owns the compiled-artifact atlas and runtime truth; StoryBuilder owns the shared world, scene grammar, place identities, and continuity; Renderer/Visualize/Physics/host retain their respective implementation domains.

## Current implementation and honest limitations

Implemented on FSM_API `development`:
- An isolated .NET 10 cartographer under `tools/FsmApi.Atlas`, outside the runtime package (extractor version `0.3.0`).
- Type, method, field, base-type, interface, and assembly-reference metadata extraction.
- Static IL method-reference extraction for `InlineMethod` and method-valued `InlineTok` operands. These are static metadata references, not proof of runtime execution.
- PE section-header extraction with section name, RVA, virtual size, raw-data pointer, and raw-data size; RVA and raw-file offsets remain distinct.
- Methods without IL bodies are represented by a null `relativeVirtualAddress`; malformed/truncated IL fails closed rather than being silently truncated.
- Exact assembly SHA-256 and MVID capture.
- Deterministic semantic IDs derived from the exact artifact hash and metadata token.
- Optional source repository, source commit, and workflow-run provenance.
- A versioned, evidence-bearing first realm classification file; 25 of the current 66 TypeDefs have source-file/member-backed realm assignments, 41 remain explicitly unclassified, and stale type-name mappings fail closed.
- A static [Four Realms Atlas viewer](four-realms-atlas.html) consumes the exact manifest, exposes the four regions plus the unclassified Borderlands, and lets visitors inspect every TypeDef and its members.
- A repository-specific five-beat cinematic in `index.md` and `fsm-api-experience.js` introduces the package purpose, ownership boundaries, host-controlled lifecycle, and exploration stations. It is silent, user-paced, skippable, replayable, and caption-complete; it does not autoplay audio.
- The Behavior Control Room provides interactive browser-side teaching models for lifecycle stepping, direct override, shared definitions, and explicit definition transfer. These are labelled as illustrative browser models, not execution of the compiled .NET runtime.
- An artifact-grounded PE section strata inspector renders each extracted section name, RVA interval, virtual size, raw-file pointer, and raw-data size. RVA space and raw-file offsets are explicitly distinguished; these are PE layout facts, not semantic terrain or execution traces.
- A deterministic 2D radial layout algorithm (version 0.1.0) positions atlas entities for the pinned manifest; the viewer includes a searchable accessible type index, metadata inspector, provenance, and no-script guidance.
- Pages CI independently rebuilds the exact assembly and cartographer, generates the manifest consumed by the viewer, validates the viewer/core and manifest (including PE section evidence), stamps provenance, and uploads a Pages artifact.
- A versioned JSON Schema and a CI step that generates the manifest twice, compares byte-for-byte output, validates structural invariants, and uploads a separate artifact.

Not yet implemented:
- Matching PDB/SourceLink source mapping.
- Focused NUnit fixtures now cover signed short/long branch offsets, switch-table target bases, valid instruction boundaries, negative/out-of-range/mid-instruction destinations, and truncated switch tables. Broader malformed-PE/metadata fixture coverage and structured per-method diagnostics for malformed or unsupported IL remain future work; malformed/truncated streams continue to fail closed.
- Expansion and review of the source-backed classification matrix beyond its conservative first 25 assignments; unresolved/shared cases remain visible rather than guessed.
- A spatial first-person exploration world and its accessible alternate exploration path. The current cinematic and interactive Control Room are browser experiences; the radial 2D atlas is not a 3D spatial world.
- Authorized Pages deployment and independent live-route verification.

The browser world must not be described as live, the atlas must not be described as a runtime trace, and a successful build/artifact upload must not be described as a Pages deployment.

## Ownership boundaries

- FSM_API: assembly identity, extraction, schema, classification evidence, runtime semantics, technical claims.
- StoryBuilder: authored narrative, scene/beat records, realm/place continuity, destination register, visitor journey.
- Renderer: rendering implementation and visual output.
- Visualize: graph/atlas visualization semantics and inspection.
- Physics: collision and movement simulation if required.
- Host/Pages: browser input, focus, asset loading, accessibility, performance, route, and runtime.
- CiAi/Gauntlet: build, validation, provenance, policy, and adversarial evidence.

No StoryBuilder runtime dependency is added to FSM_API. This handoff is a contract for coordination, not a claim that the repositories are already integrated at runtime.


## Error-accounting evidence update

The cross-runtime fault-injection matrix includes paired scheduled transition-guard and automatic-transition source-`Exit` failure regressions. Both runtimes isolate these failures at the candidate/transition boundary, publish the original exception through diagnostics, retain the source state, and avoid instance-error accounting even when thresholds are set to one. The string scheduler required an implementation correction: its outer update catch had been converting these callback exceptions into instance failures, unlike the integer runtime. The correction now catches guard and automatic-transition Exit exceptions locally; the corresponding tests verify the exception, lifecycle bookkeeping, and absence of threshold teardown. The Error design chapter, user guide, and API traceability record the aligned contract. These changes are on `development`; exact-head CI and generated Pages artifact validation remain pending, and no public deployment is claimed.


## Forced-transition Exit evidence update

The paired fault-injection matrix now also covers direct forced-transition source-`Exit` exceptions: `DirectForcedTransitionSourceExitFailure_IsDiagnosticOnlyForStringRuntime` and `DirectForcedTransitionSourceExitFailure_IsDiagnosticOnlyForIntegerRuntime`. Both assert that the original exception is reported diagnostically, target `Enter` still runs while the context remains valid, the target becomes current, and no instance error count is added even when thresholds are one. The Error design chapter, user guide, and API traceability link these regressions. Validation remains pending for the newest test changes; this is evidence expansion, not a parity sign-off or deployment claim.


## Current validation and publication status — 2026-12-17

This section supersedes earlier pending-validation statements above while preserving them as historical handoff notes.

- Current source branch: `development` at `bb787012074117d57aef27b202e45ca8c908be8a`.
- Exact-head [.NET run #49981542313](https://github.com/TrentBest/FSM_API/actions/runs/49981542313) completed successfully: **552 passed, 0 failed, 0 skipped** on .NET 10; build reported **0 warnings and 0 errors**. The isolated cartographer build, deterministic atlas generation/verification, and package/artifact creation also succeeded. NuGet publication was skipped.
- Exact-documentation-revision [Pages run #49981451630](https://github.com/TrentBest/FSM_API/actions/runs/49981451630) completed successfully on `0758d0069a2326b8844a50303f83dcb04021f25f`. DocFX generation, browser experience and atlas checks, source-link validation, .NET 10 assembly/cartographer rebuild, atlas generation, provenance stamping, Jazz Hands tests/stamping, and Pages artifact upload succeeded.
- **No public Pages deployment is claimed.** The Pages workflow's build job succeeded, while both the Sith publication gate and the deploy job were skipped because this was a push-triggered validation run. Actual publication requires an explicit `workflow_dispatch` with `deploy: true`, and the live branch inventory must be exactly `development` and `master`. The live inventory currently contains 28 branches, so publication is fail-closed pending owner-controlled reconciliation.
- The successful artifact corresponds to the current documentation/experience source; the subsequent `bb787012` commit only completed a test import required by the .NET suite. The Pages artifact still must not be described as a deployed site or as independent route verification.
- StoryBuilder owns narrative, scene order, place identity, and continuity. FSM_API owns the assembly-derived atlas, runtime semantics, and exact technical evidence. The spatial first-person world and accessible alternate path remain unimplemented; the current experience is cinematic + interactive browser Control Room + 2D radial atlas.

Next joint work: continue the error-accounting fault matrix and source-backed classification coverage; StoryBuilder should evolve the destination from the current browser/2D experience toward a spatial first-person journey without reclassifying browser teaching models as live runtime execution. No branch deletion, master change, NuGet publication, or Pages publication was performed.


## Exact-head refresh — 2026-12-18

This update supersedes the earlier 2026-12-17 pending-validation statements above.

- Current development includes the branch-reconciliation documentation through commit `8da2b81aa01b220133c062839c217bcf90cf042e`.
- The latest runtime/test change is validated at `fb49eb48b0e45da139755e1f587bd82b1f3d5bc6` by [.NET run #50207385422](https://github.com/TrentBest/FSM_API/actions/runs/50207385422): **557 passed, 0 failed, 0 skipped**, with 0 warnings and 0 errors. The four harvested context-suspension callback boundary tests are included.
- The isolated assembly cartographer, deterministic atlas generation/verification, package packing, and artifact uploads succeeded. The documentation build and local-link validation succeeded. Sith Policy run #50207385447 succeeded.
- NuGet publication and Pages deployment were skipped. The successful build/artifact is not a public deployment and is not independent public-route verification.
- The exact tested code commit precedes only documentation-only branch reconciliation commits; no runtime source changed after the tested head.
- Current Pages experience remains cinematic + interactive browser Behavior Control Room + 2D radial atlas. A spatial first-person exploration world and its accessible alternate path remain unimplemented. Keep this limitation visible; do not portray the atlas as runtime execution or the browser teaching model as a live .NET runtime.
- The current branch ledger identifies a 12-ref non-PR deletion batch for owner action. All 13 open PR heads remain protected; `RefactoringToHashBacking` is retained as historical design reference. The owner controls branch deletion. No merge, master change, NuGet publication, or Pages deployment occurred.

### StoryBuilder coordination — next bounded contribution

The FSM_API side has supplied the technical contract and evidence boundary. StoryBuilder should keep FSM_API's destination distinct from the Performance Laboratory and other Foundry destinations:
- **FSM_API role:** the Workshop's explicit state/lifecycle runtime and the source of truth for string-backed and integer-backed FSM semantics.
- **Visitor premise:** enter a Behavior Control Room to inspect how a finite-state machine is defined, scheduled, transitioned, diagnosed, and torn down; then descend into the assembly-derived atlas as a separate technical inspection layer.
- **Evidence contract:** source-backed runtime semantics and test evidence are authoritative; the browser control room is an interactive teaching projection; the radial atlas is a deterministic 2D view of compiled assembly structure, not a runtime trace.
- **Open experience gap:** spatial first-person exploration and the accessible alternate route are still planned, not implemented.

StoryBuilder owns the canonical destination, narrative beats, cross-destination links, and roster status. FSM_API owns technical wording, runtime facts, atlas evidence, tests, and the repository's own Pages artifact. Do not create a StoryBuilder dependency in the FSM_API runtime.

## Technical evidence refresh — 2026-12-19

The FSM_API implementation/test checkpoint advanced to [676c2d1750ddef2fbfb3a6996873374ad5e9035f](https://github.com/TrentBest/FSM_API/commit/676c2d1750ddef2fbfb3a6996873374ad5e9035f). Exact-head [.NET workflow #50429331622](https://github.com/TrentBest/FSM_API/actions/runs/50429331622) passed **563/563 tests**, 0 failed, 0 skipped. The .NET 10 build/test step, isolated cartographer build, deterministic atlas generation/verification, and NuGet artifact packing succeeded.

New integer-runtime regressions establish that definition teardown continues across sibling handles when one Exit callback throws, and that unregistering a numeric definition clears its error-counter lifetime before the ID is reused. This is runtime/test evidence owned by FSM_API; it does not change the StoryBuilder narrative or spatial-design ownership.

The experience boundary remains unchanged: StoryBuilder owns destination identity and narrative; FSM_API owns runtime semantics, tests, and assembly-derived atlas evidence. The browser Control Room remains a teaching projection, the radial atlas remains a compiled-structure view rather than a runtime trace, and spatial first-person exploration plus its accessible alternate route remain unimplemented. No public Pages deployment is claimed.

## Technical evidence refresh — 2026-12-19 (diagnostic ordering)

The latest FSM_API implementation/test head is [e9c4cb2a1ef109c9b58c931b7234afaf7767ab9c](https://github.com/TrentBest/FSM_API/commit/e9c4cb2a1ef109c9b58c931b7234afaf7767ab9c). Exact-head [.NET workflow #50429600858](https://github.com/TrentBest/FSM_API/actions/runs/50429600858) passed **564/564 tests**, 0 failed, 0 skipped, with 0 .NET 10 build warnings/errors. Cartographer/atlas generation and NuGet artifact packing succeeded.

A new regression verifies the scheduled integer-runtime diagnostic sequence from instance failure through definition threshold scheduling and a throwing teardown Exit, including original exception identity and final cleanup. Together with the preceding sibling-teardown and numeric-ID reuse tests, this strengthens source-backed lifecycle evidence without changing the experience's narrative ownership.

The StoryBuilder boundary remains unchanged: StoryBuilder owns destination identity, scene order, and cross-destination continuity; FSM_API owns runtime semantics, tests, and compiled atlas facts. The browser Control Room remains a teaching projection, the radial atlas remains compiled-structure evidence rather than a runtime trace, and spatial first-person exploration plus the accessible alternate route remain unimplemented. No public Pages deployment is claimed.


## Technical evidence refresh — 2026-12-19 (direct integer threshold call)

The FSM_API implementation/test checkpoint advanced to [b9ba716eeace39b1f6ebcfa5e29b0c605536d418](https://github.com/TrentBest/FSM_API/commit/b9ba716eeace39b1f6ebcfa5e29b0c605536d418). Exact-head [.NET workflow #50431669009](https://github.com/TrentBest/FSM_API/actions/runs/50431669009) passed **565/565 tests**, 0 failed, 0 skipped; the .NET 10 build/test step reported 0 warnings and 0 errors. The isolated cartographer build, deterministic atlas generation/verification, documentation build, and NuGet artifact packing succeeded.

The direct integer-handle threshold regression now records the observed order precisely: three threshold-related diagnostics occur during the direct handle update, but structural removal waits for the owning runtime's next update boundary. A throwing teardown Exit then produces the fourth diagnostic. The test verifies exception identity and final handle, definition, and counter cleanup.

This is runtime evidence owned by FSM_API. It does not alter StoryBuilder's destination or narrative authority. The browser Control Room remains an illustrative teaching projection, the radial atlas remains compiled-structure evidence rather than a runtime trace, and spatial first-person exploration plus its accessible alternate route remain unimplemented. The successful build is not a public Pages deployment; NuGet publication and Pages deployment were skipped.

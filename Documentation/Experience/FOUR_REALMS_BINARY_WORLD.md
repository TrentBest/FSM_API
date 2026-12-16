# The Four Realms — Binary-Derived FSM_API World

**Status:** Phase 0 inventory contract and the first Phase 1 metadata atlas are implemented on `development`. Exact-head validation for `62f9938724a3ebee90bcccc94d5c508142f85261` passed .NET [#49181175934](https://github.com/TrentBest/FSM_API/actions/runs/49181175934), Pages/DocFX [#49181176091](https://github.com/TrentBest/FSM_API/actions/runs/49181176091), and Sith Policy [#49181175811](https://github.com/TrentBest/FSM_API/actions/runs/49181175811). The .NET run passed 534/534 tests, reported 0 build warnings / 0 errors, and generated the deterministic 66-type atlas (484 methods, 174 fields, 25 classified, 41 unclassified). The Pages run validated the viewer/core, generated the exact assembly manifest, stamped provenance/Jazz Hands, and uploaded a 68,762,096-byte artifact. Publication/deployment was not attempted. The static 2D atlas exists; no cinematic-to-FPS runtime or public deployment is claimed.
**Owning domain:** FSM_API supplies assembly facts and runtime semantics. StoryBuilder owns shared-world narrative and visitor journey. Renderer, Visualize, Physics, and host repositories retain their respective presentation, visualization, simulation, and hosting responsibilities.

## Vision

The visitor enters a high-fantasy first-person world whose underlying geography is deterministically derived from a specific compiled FSM_API assembly. This is not a fantasy skin placed over a generic map: the map is a projection of the actual build artifact.

The assembly is the atlas source. A versioned cartography pipeline inspects the PE/CLI image, metadata tables, type/member relationships, method bodies and IL, and (when available) portable PDB / SourceLink provenance. It emits a stable world-map manifest. StoryBuilder then gives that map its authored meaning, history, places, missions, and cinematic arrival.

**Governing distinction:** binary evidence determines structure; StoryBuilder determines narrative meaning; the visitor-facing world is a projection, never a new authority for code facts.

## The mythos grows from the engineering

The world must not merely receive fantasy names after the engineering is finished. Each meaningful implementation change should leave a corresponding, explainable mark in the world's history. The story is the human interpretation of a real technical event—not a substitute for it.

### The Cartographer's Wake — provisional story seed

Before the Cartographer's Wake, the Four Realms were known only through inherited maps and disputed boundaries. The Binary Cartographer's first successful reading of the compiled artifact did not create the world; it revealed that the world had always been larger and more complicated than the old maps admitted.

The first atlas records **66 cities** (actual TypeDefs), with **25 surveyed into the four nations** and **41 still in the Borderlands**. Those 41 are not cursed, broken, or abandoned. They are unclaimed because the evidence does not yet justify a border. The Cartographer refuses to invent a history for a place it has not understood.

This gives the first visitor a meaningful mission: help the Cartographer replace inherited assumptions with verifiable knowledge. Every new classification must earn its banner. Every newly decoded relationship must earn its road. Every unresolved structure remains a real frontier, not a defect to hide.

### Evidence-to-mythos ledger

| Engineering fact or change | In-world consequence | Truth boundary |
|---|---|---|
| A new DLL hash/MVID produces a distinct atlas edition | A new **Chronicle** is struck; the world remembers which build it describes | The Chronicle is a versioned projection, not a claim that source history changed in-world |
| 25 types have evidence-backed realm assignments; 41 remain unclassified | The Four Banners govern surveyed cities; the Borderlands remain open frontier | Nation membership follows the classification file and its evidence |
| Base-type relationships are extracted | **Lineage roads** connect cities through ancestry | These are type inheritance relationships, not calls or travel routes |
| Interface relationships are extracted | **Oath-bridges** connect cities that implement a shared contract | These are interface implementation relationships, not proof of runtime interaction |
| IL call references are decoded in extractor `0.3.0` | **Echo-roads** may appear where method bodies statically reference other methods | A static reference is not proof that the road was travelled at runtime |
| Matching PDB/SourceLink data is verified, if available | **Scribe marks** can identify the source passage behind a structure | Show source locations only when the matching symbols and source mapping verify |
| A type cannot yet be classified defensibly | Its banner remains unraised in the Borderlands | Uncertainty is represented honestly; it is not a lore-based guess |

The four nations should also acquire distinct cultural interpretations of their technical responsibilities, but their histories, rulers, conflicts, canonical locations, scene IDs, and chronology belong to StoryBuilder. The table above is an FSM_API-owned set of *story seeds*, not an assertion that StoryBuilder has accepted canon.

### Change-to-story rule

For every substantial engineering change, record:
1. **What changed:** exact source commit, artifact identity, schema/rule version, and validation evidence.
2. **Why it changed:** the observed defect, newly discovered fact, limitation, or capability gap.
3. **What the visitor sees:** the corresponding change to a city, road, border, archive, or instrument.
4. **What the story says:** a proposed in-world explanation that StoryBuilder may accept, revise, or reject.
5. **What remains true:** the technical limitation that the metaphor must never conceal.

A visual change without a factual cause is decoration. A factual change without a visitor-facing consequence is a missed storytelling opportunity. Neither should be allowed to distort the other.

## The four nations

These are the initial owner-supplied narrative regions. Their technical classification rules must be derived from the current source/assembly, not assumed from their names.

| Nation | Domain meaning | Candidate technical population |
|---|---|---|
| Creatonia | Creation and definition | Public creation facade, definition builders, state/transition construction and registration |
| Erroratia | Failure, diagnostics, and recovery | Error facade, thresholds, diagnostic records, exception/failure handling |
| Internaly | Hidden mechanisms | Internal implementation, runtime structures, storage, queues, helpers and supporting machinery |
| Updatia | Time, execution, and change | Update/scheduler paths, state progression, callbacks, transition evaluation and lifecycle boundaries |

The final mapping must be source-backed. Namespaces are useful evidence, not a sufficient classifier. A type may span responsibilities, belong to a shared borderland, or be deliberately represented as a cross-realm institution. Ambiguous types must be recorded as unclassified / contested until an explicit rule resolves them. Do not force every byte or type into one of four colors.

## Binary-to-world derivation

The cartographer should inspect the compiled assembly rather than treating a raw byte offset as a semantic label.

| Build evidence | Atlas representation |
|---|---|
| PE sections and RVA ranges | Physical strata / broad terrain bands |
| CLI metadata tables and TypeDef records | City identities and ownership |
| Namespace + declaring-type relationships | Realm candidates, districts and nested quarters |
| Methods and fields / properties | City structures, halls and landmarks |
| Method bodies decoded as IL | Interior structure and executable pathways |
| Metadata tokens and call references | Traceable connections between locations |
| Assembly references | External gates / neighboring realms |
| Portable PDB and SourceLink, when present | Source-addressable plaques and provenance |
| Build identity, MVID, file hash and tool version | Immutable atlas edition identity |

Important limits:
- A DLL does not contain a ready-made geographic map. Spatial layout is generated by a documented deterministic algorithm.
- IL must be decoded using the CLI metadata model; byte ranges alone do not explain method meaning.
- Static call references are not proof that a call executes at runtime. Runtime traces, if later added, must be a separately labelled evidence layer.
- Source paths and line numbers are not guaranteed to be present in the DLL; they may require matching PDBs and SourceLink data.
- Resources, compiler-generated types, generic instantiations, nested types, and shared infrastructure need explicit handling.
- Strong names, metadata tokens, RVAs, and offsets are artifact-specific. Never silently reuse them across builds.

## Stable cartography and provenance

Each atlas edition must pin at least:
- assembly simple name, target framework and architecture where available;
- assembly MVID and SHA-256 of the exact DLL;
- matching PDB identity/hash when used;
- source repository and exact source commit when verifiable;
- build/workflow run and artifact identity when available;
- cartographer schema/version and layout algorithm/version;
- classification rule-set version;
- unresolved/ambiguous classifications and extraction diagnostics.

Stable semantic IDs should be derived from artifact identity plus metadata identity, not display names alone. A new build produces a new atlas edition. The visitor may compare editions, but we must not pretend that offsets or metadata tokens are permanent identities across builds.

## City and region rules

- A namespace/type is a semantic location, not necessarily a separate mesh or one-to-one building.
- A type is a city; its methods, fields, properties, nested types, and relationships become inspectable districts and structures.
- A namespace may form a province or cluster of cities.
- Cross-namespace dependencies become roads, bridges, rivers, or diplomatic routes only when supported by extracted references.
- Cycles, fan-in, fan-out, and shared dependencies should be represented honestly; avoid inventing a false tree when the graph is not a tree.
- Layout should be deterministic for a pinned atlas edition. The same artifact and algorithm version must yield the same world graph and layout.
- Visual exaggeration is permitted only as a labelled presentation treatment; it must not alter underlying facts.

## First-person visitor experience

The intended Pages experience is a cinematic transition into a navigable first-person world, with keyboard/mouse controls, clear interaction prompts, skip/replay, and an accessible non-FPS inspection path.

Proposed first journey:
1. **The Assembly Awakens:** a cinematic reveals the exact compiled artifact as a luminous, expanding world-map. It identifies the build edition and explains that the world is derived, not hand-authored geography.
2. **The Four Banners:** the four nations emerge, each with a distinct palette, silhouette, atmosphere and declared technical purpose.
3. **Choose a gate:** the player enters one nation and reaches a city corresponding to a real type.
4. **Inspect a city:** interact with a structure to reveal its type/member identity, namespace, metadata token, source link (if verifiable), and relationships.
5. **Follow a road:** traverse an extracted dependency/call relationship. Label static references as static, not executed runtime paths.
6. **The Observatory:** compare the fantasy projection with the machine-readable atlas and exact assembly provenance.

The cinematic must transition into an actual playable first-person mode, not stop at a movie. The initial vertical slice may use a deliberately small subset of the actual assembly, provided the subset and limitations are explicit.

## Ownership and handoff

- **FSM_API:** authoritative assembly identity, extraction semantics, classification evidence, map manifest contract, and technical explanations of the FSM_API domain.
- **StoryBuilder:** shared canon, nation/realm narrative, chronology, place/scene/beat records, visitor journey, continuity, and authored claims. It does not infer code facts or invent implementation evidence.
- **Renderer:** rendering and visual presentation implementation.
- **Visualize:** visualization semantics and graph/atlas inspection where appropriate.
- **Physics:** physical simulation and collision/movement semantics if the chosen experience uses them.
- **Host / Pages owner:** browser input, asset loading, route, accessibility, performance, and actual first-person runtime delivery.
- **CiAi / Gauntlet:** build, artifact, validation, policy and adversarial evidence; neither a cinematic nor a generated atlas is proof of runtime correctness.

The world should consume shared StoryBuilder-authored narrative records and the FSM_API-owned atlas manifest by stable IDs and pinned revisions. Do not add StoryBuilder as an FSM_API runtime dependency, and do not create a second world database in FSM_API.

## Phased implementation

### Phase 0 — inspect and specify

**Implemented foundation**
- The extractor is isolated at `tools/FsmApi.Atlas`; it is a .NET 10 development utility, not a dependency of the FSM_API runtime or NuGet package. Current extractor version: `0.3.0`.
- It reads the exact compiled DLL with PE/CLI metadata APIs and inventories TypeDefs, fields, methods, base-type tokens, interface tokens, assembly references, MVID, assembly version, and SHA-256.
- Type semantic IDs are deterministic for the exact artifact and metadata token. A new DLL hash creates a new atlas edition; metadata tokens are not treated as permanent cross-build identities.
- Optional source repository, source commit, and workflow-run provenance are supplied by CI.
- Realm classification is supplied by the versioned [evidence-bearing classification file](fsm-api-atlas-classification.v1.json), governed by its [schema](fsm-api-atlas-classification.schema.json). The first rule set explicitly classifies the creation facades/builders, diagnostic facades, runtime lifecycle/scheduling surfaces, and internal registry utilities. Only `Creatonia`, `Erroratia`, `Internaly`, and `Updatia` are accepted; every unclassified type remains visible and unresolved rather than being guessed into a nation.
- The versioned manifest contract is [`fsm-api-atlas.schema.json`](fsm-api-atlas.schema.json).

**Still open**
- Expand and review the source-backed type-to-realm classification matrix, including contested/shared cases; the first 25 explicit type rules are a deliberately conservative starting set, not a claim that every type has one exclusive responsibility.
- The extractor decodes static method-reference operands from IL (including `InlineMethod` and method-valued `InlineTok` operands), validates short/long branch and switch destinations against decoded instruction boundaries, and emits PE section headers as artifact-specific strata. Malformed/truncated operands, invalid switch tables, unknown opcodes, and branch destinations that do not land on instruction boundaries fail closed. Focused NUnit fixtures now exercise signed short/long branch offsets, switch-table base offsets, valid instruction boundaries, negative/out-of-range/mid-instruction targets, and truncated switch tables. Broader malformed-PE/metadata fixtures and structured per-method diagnostics remain future work. The visitor Atlas renders PE section records with distinct RVA and raw-file-offset ranges. Matching PDB/SourceLink provenance remains future work.
- The deterministic 2D radial layout algorithm (version `0.1.0`) is implemented in the atlas viewer and tested for repeatability. A 3D world, playable geometry, and cinematic-to-FPS runtime are not implemented; metadata extraction alone does not provide those presentation capabilities.

### Phase 1 — static atlas proof

**Implemented vertical slice**
- The exact .NET 10 build produces a versioned metadata manifest with 66 TypeDefs, 484 methods, and 174 fields in the current development assembly.
- The first evidence-bearing rule set classifies 25 types: Creatonia 6, Erroratia 3, Internaly 3, and Updatia 13. The remaining 41 stay in the Borderlands as unclassified.
- The verified edition pins assembly version `1.0.13.0`, MVID `e1ee492e-37b7-4a47-a22b-e6660095ab7a`, SHA-256 `c0f67c71d3cb9b33ff93a0429e3b435963b05f8721f0a8c6fc3fdefa854553ff`, source commit `583c8b74c002cd3279c609ff9c1a074c829e95e8`, and workflow run [#48486078013](https://github.com/TrentBest/FSM_API/actions/runs/48486078013).
- The first interactive plate is [The Four Realms Atlas](four-realms-atlas.html). Its layout algorithm (`0.1.0`) is deterministic for the pinned manifest; it shows the four nations, the unclassified Borderlands, an accessible searchable type index, and an inspector for exact metadata identity and members.
- Map lines distinguish resolved base-type relationships, interface implementation, and statically decoded IL method references. Static IL edges are labelled as references, not runtime execution; unresolved/external targets remain in the manifest and are not drawn as local city-to-city roads.
- The Pages workflow independently builds the exact assembly, generates the manifest into the Pages artifact, and validates the viewer and generated manifest through the same tested core. The main homepage now links directly to the atlas.

**Exact-head engineering evidence**
- .NET run [#48486078013](https://github.com/TrentBest/FSM_API/actions/runs/48486078013) passed **534/534 tests**, built the cartographer, generated two byte-identical manifests, uploaded the atlas artifact, and reported **0 build warnings / 0 errors**. Its manifest summary is 66 types, 25 classified, 41 unclassified, 484 methods, and 174 fields.
- The separate manifest artifact is **27,007 bytes**. Pages run [#48486907551](https://github.com/TrentBest/FSM_API/actions/runs/48486907551) built and uploaded the full site with the 66-type atlas manifest; the Pages artifact is **68,722,279 bytes**. The run passed viewer syntax/core tests, existing Behavior Control Room tests, DocFX, exact build provenance, Jazz Hands stamping, and artifact upload. Publication/deployment jobs were skipped.

**Latest exact-head validation (2026-12-12):** FSM_API `development` at [`0256ef9`](https://github.com/TrentBest/FSM_API/commit/0256ef9d16311999da94b03a8ae1f7d77da96e7b) passed .NET, Pages/DocFX, and Sith Policy workflows. The Pages job passed JavaScript/atlas tests, DocFX generation, exact assembly/cartographer rebuild, manifest generation and validation, provenance/Jazz Hands stamping, and artifact upload. The .NET job passed the solution build/test stage, isolated cartographer build, deterministic atlas generation, and documentation build. The StoryBuilder destination register was refreshed in commit [`13a33c8`](https://github.com/TrentBest/StoryBuilder/commit/13a33c8d864008e99164a148d5f3326f13966f17), pinning the FSM_API head and both repositories' validation evidence. StoryBuilder Pages validation for that register update is queued as run [#858](https://github.com/TrentBest/StoryBuilder/actions/runs/48946805712); its preceding exact-head Pages artifact and CiAi contract run [#857](https://github.com/TrentBest/StoryBuilder/actions/runs/48946518572) passed. StoryBuilder Sith Policy remains failed closed because three branches remain. FSM_API has 28 branches; no branches were deleted. These are artifact/CI results, not public deployment.

**Remaining Phase 1 work**
- Review the 25 initial realm assignments against their source files and expand the map only when a type has a defensible primary responsibility. Keep shared and compiler-generated structures unresolved when appropriate.
- Expand IL decoding coverage and diagnostics with focused malformed-input fixtures; the current decoder validates instruction boundaries for branch/switch targets and fails closed on invalid destinations. Keep static method-reference edges separately labelled and distinct from base-type/interface metadata or runtime traces. PE section headers are now emitted as artifact-specific strata; matching PDB/SourceLink remains future work.
- Add optional matching PDB/SourceLink evidence only after the PDB identity and SourceLink mapping are verified against the exact assembly edition.
- Preserve the current acceptance boundary: the implemented viewer is a deterministic 2D metadata inspection plate, not a 3D world or playable experience.

**Acceptance boundary**
- The current viewer is a static 2D inspection plate with an accessible type index, metadata inspector, static relationship layers, and an artifact-grounded PE section strata inspector. The cinematic, playable FPS, and accessible non-FPS exploration experience remain later work.
- A successful Pages artifact build is not deployment, and no public route is claimed.

### Phase 2 — cinematic + playable slice
- StoryBuilder authors the four-nation arrival and the first visitor mission.
- The host presents a cinematic that hands off into a controllable FPS scene.
- One nation, a small number of real type-cities, and real extracted connections are playable.
- Provide keyboard/mouse and accessible non-FPS paths.

### Phase 3 — full atlas and living comparison
- Expand to all classified regions/types and meaningful member-level inspection.
- Add build-to-build comparison as separate atlas editions.
- Add runtime traces only as a distinct evidence layer when captured by actual instrumented execution.

## Acceptance criteria

1. The map is generated from a real built FSM_API DLL; no manually fabricated class inventory is used as the atlas source.
2. Every city and inspectable structure resolves to a real metadata entity in the pinned artifact.
3. Every connection exposes its relationship kind and provenance; static references are not labelled as runtime execution.
4. Four-nation classification is source-backed, deterministic, versioned, and permits unresolved/shared cases.
5. Same artifact + same extractor/layout/classification versions produce byte-for-byte stable manifest output.
6. Manifest records artifact hash, MVID, source/build provenance where available, and tool versions.
7. A new build creates a distinct atlas edition; no stale metadata identity is silently carried forward.
8. The first playable slice has a real cinematic-to-FPS handoff, movement, interaction, skip/replay, and accessible alternative.
9. StoryBuilder canon and engineering evidence are visibly distinguished.
10. Exact-head tests and Pages artifact validation pass; artifact validation is not described as deployment.

## Non-goals and guardrails

- No claim that a DLL itself contains a pre-authored map.
- No one-byte-to-one-building gimmick presented as semantic truth.
- No assumption that namespace alone proves purpose.
- No fake call graph or runtime trace.
- No new FSM_API package dependency on StoryBuilder, Renderer, Visualize, Physics, or a game engine.
- No NuGet publication, merge, deployment, master change, branch deletion, or release authorization implied.
- The metadata extractor, first evidence-bearing classification rules, deterministic 2D map viewer, static IL method-reference extraction, PE section-header extraction and visitor inspector, and Pages artifact integration are implemented as an engineering slice; matching PDB/SourceLink cartography and the playable visitor experience remain unimplemented.
- No NuGet publication, merge, deployment, master change, branch deletion, or release authorization is implied.

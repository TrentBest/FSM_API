# FSM_API 2.0.0 — Release Readiness Audit

**Reviewed:** 2026-11-29  
**Audit branch:** `feature/fsm-api-evidence-experience`  
**Integration branch:** `development`  
**Status:** Not release-ready. The 2.0 API exists in development, but several behavioral, evidence, package, and governance gates remain open.

This is an evidence ledger, not a release authorization. A green build, a complete checklist, or a 100% estimate does not authorize publishing.

## 1. Package and version boundary

| Item | Current state |
|---|---|
| NuGet package ID | `TheSingularityWorkshop.FSM_API` |
| Published package | `1.0.13` |
| Development project version | `2.0.0-alpha.1` (staged, not published) |
| 2.0 API | Present on the integration work; not published |
| Package publication | Must remain disabled until an explicitly reviewed 2.0 release candidate and owner authorization |

The project metadata is now staged as `2.0.0-alpha.1`; no package has been published. The published stable line remains `1.0.13`. The package project targets .NET 10, .NET Standard 2.1, .NET Standard 2.0, and .NET Framework 4.7. Its package rules now preserve documentation subdirectories and include SVG assets as well as Markdown and PNG files.

Before a release candidate is considered, inspect the generated `.nupkg` metadata and contents, verify that every relative README/documentation link resolves inside the package, and ensure the publishing workflow cannot mistake development artifacts for the published 1.x line.

Do not publish a package built from the current development state.

## 2. Public API and implementation boundary

The 2.0 consumer entry point is `FSM_API.FsmApi`, with the established implementation in `TheSingularityWorkshop.FSM_API.FsmApi`.

- The concise namespace facade exposes `Create`, `Interact`, `Transfer`, and `Error`. `Interact` includes definition and instance lookup (`GetFSMDefinition`, `GetInstances`, and `GetInstance`) in addition to the documented update/mutation/teardown operations.
- The established namespace exposes `Create`, `Interaction`, `Error`, `Internal`, and explicit `Transfer`.
- String-backed and integer-backed runtimes have independent registries and identity spaces.
- `FsmApi.Transfer` converts definitions; it does not transfer live instances.
- The concise facade does not expose every operation available in either runtime. In particular, do not imply complete parity for pause/resume, reset, general explicit-transition requests, integer-backed movement, or string-only definition mutation/group management.
- The host owns the application loop and decides when to call `Update`. FSM_API does not own the host clock.
- Context objects remain caller-owned. Invalid context is an execution-eligibility gate and suspends execution; invalidity alone is not an implicit destruction request.
- Runtime callbacks are synchronous. Hosts must serialize runtime interaction; the library does not promise thread-safe concurrent mutation or scheduling.

The [public API contract](FSM_API_2.0.0_PUBLIC_API_CONTRACT.md) and [source-backed API traceability map](API_TRACEABILITY_2.0.0.md) are the current references for exact surface and known gaps. They are not parity sign-off.

## 3. Verification evidence

### Development evidence

The latest recorded full development validation is [.NET workflow run #1134](https://github.com/TrentBest/FSM_API/actions/runs/46087840183), exact commit [`f296d4f93115bdf528699e2c0ca64b753be9850b`](https://github.com/TrentBest/FSM_API/commit/f296d4f93115bdf528699e2c0ca64b753be9850b):

- .NET 10 test suite: **492 passed, 0 failed, 0 skipped**.
- Six configured library target frameworks compiled.
- Runtime tests ran on .NET 10 only; older targets are compile-validated, not runtime-tested by this lane.
- Build: 261 warnings, 0 errors.
- Package and documentation artifacts were generated; NuGet publication was skipped.

The current `development` head observed during this audit is [`7fd35ec00ad43762dc780f688f4c64a5f64fff31`](https://github.com/TrentBest/FSM_API/commit/7fd35ec00ad43762dc780f688f4c64a5f64fff31). The available commit-status query showed Codecov patch success only; it did not establish a complete .NET build/test and DocFX run on this exact SHA. Run the full validation workflow on the final integrated candidate before declaring readiness.

### Existing Pages PR evidence

PR [#49](https://github.com/TrentBest/FSM_API/pull/49) previously validated exact head [`aad39ebddd554e59809b53150d44afd65f5f183e`](https://github.com/TrentBest/FSM_API/commit/aad39ebddd554e59809b53150d44afd65f5f183e):

- [.NET run #1173](https://github.com/TrentBest/FSM_API/actions/runs/46318528767): **493 passed, 0 failed, 0 skipped**, 262 warnings, 0 errors. Six target frameworks were compiled; package artifact uploaded, not published.
- [Pages run #112](https://github.com/TrentBest/FSM_API/actions/runs/46318529085): JavaScript syntax checks, both interactive behavior suites, 334 local documentation-link checks, DocFX generation, and 76 generated HTML files passed.
- The Pages deployment job was skipped. No public Pages deployment was performed by that PR validation.

Those results apply to the cited PR head, not to later commits added during this audit. The newly added GUI.SVG generator workflow and its regenerated assets still require a fresh validation run on the final PR head.

## 4. Required behavioral and contract gates

### String/integer parity

Parity must be established by equivalent input and observable trace assertions—not by confirming that both implementations avoid throwing. Cover:

- Definition validation, registration, duplicate registration, and replacement.
- Initial state, first eligible entry, update, guard evaluation, transition precedence, exit, and deferred destination entry.
- Any-State transitions and replacement/removal behavior.
- Process rates, processing-group scheduling, update-all, and group isolation.
- Context validity, suspension, resumption, and explicit destruction.
- Runtime modification, handle movement, deferred operations, and callback re-entrancy.
- Exceptions, diagnostics, thresholds, cleanup, and the interaction between invalidation and thrown exceptions.
- Definition and instance identity, lookup, and state-name reconstruction.

### Error and diagnostic semantics

Known differences are not to be hidden by generic claims of parity:

- String-backed counters are static/shared; their getters now return snapshot copies.
- Integer-backed counters are runtime-local and their getters also return snapshot copies.
- The concise reset surface clears string-backed counters but leaves threshold configuration unchanged; integer resets are per instance/per definition and do not expose a global reset.
- String definition counters are now keyed by definition name and processing group. The compatibility getter aggregates by name; an identity-keyed getter and group-specific reset overload provide exact scope. `FSMDefinitionIdentity` is runtime-local diagnostic identity, not a persistence key.
- Threshold settings are shared, but cleanup scheduling differs between the two runtimes.
- Multi-handle threshold ordering, diagnostic subscribers that throw, duplicate-pending suppression, fail-safe queued cleanup, teardown after exit-callback failure, deferred-queue draining, group-aware definition identity, exact reset, snapshot isolation, invalid-argument reporting, and soft/hard ResetAPI semantics now have focused regression tests on the current PR branch. These tests are not yet validated on its latest head. Cross-runtime effects of shared static counters remain a separate characterization gate.

Choose the intended contract before changing these behaviors. Tests must lock the selected semantics down.

### Identity and persistence

- Keep runtime-local integer IDs distinct from persistent, serialized, or wire identities.
- Do not use `GetHashCode()` as a durable or cross-process identity.
- Document deterministic compiler-generated mappings and reverse mappings.
- The direct-array runtime bounds supported FSM/state indices to **0 through 1,048,575 inclusive**.
- Define mapping immutability, schema/version evolution, and storage compatibility before claiming persistence support.

### Performance

The visible BenchmarkDotNet measurements are historical measurements of the published 1.0.13 package, not measurements of the 2.0 candidate. A 2.0 performance claim requires reproducible paired workloads for equivalent string/integer operations, with runtime and machine provenance, allocations, throughput/latency, dense and sparse IDs, multi-handle scaling, and scheduler traversal. Do not infer a speedup from representation alone.


### Scheduling contract

The 2.0 implementation uses a definition-level process rate shared by all instances of that definition in its processing group: `0` (default) disables automatic group ticks, `-1` and `1` participate on every host update call, and positive `N > 1` participates every Nth group update call. Values below `-1` are reported and coerced to `0`. `FSMBuilder.WithName` and `WithProcessingGroup` are implemented and covered by builder tests; rebuilding an existing definition retains the requested rate and group.

## 5. Framework and package compatibility

The library currently targets:

`net10.0;netstandard2.1;netstandard2.0;net47`

.NET 10 is the current SDK and test runtime. The .NET 6 and .NET Core 3.1 targets have been removed because they are end-of-life. .NET Standard 2.0/2.1 and .NET Framework 4.7 remain compatibility targets; the current CI lane compiles them but does not execute the NUnit suite on each historical runtime. Documentation must describe that distinction and must not imply that end-of-life runtimes remain vendor-supported.

Before release:

- Verify all target-framework builds from the final candidate.
- Run consumer compatibility tests against the exact package artifact.
- Inspect package contents, XML documentation, package README, icon, license, repository metadata, dependencies, and release notes.
- Verify that the package README and every linked example target the same API/version as the package.
- Confirm that the release workflow can publish only the reviewed release artifact from `master`, after its manual gate and branch-policy gate succeed.

## 6. Documentation and visual learning system

Documentation must explain the actual implementation—not an aspirational API:

- Every public type/member needs accurate XML documentation, including parameters, defaults, exceptions, return values, and side effects where applicable.
- Code examples must compile against the stated version and package surface.
- Conceptual claims must link to implementation and regression tests.
- Distinguish implemented, partially implemented, experimental, and planned capabilities.
- Explain ownership, lifecycle, host scheduling, process rates, deferred mutation, diagnostics, identity, and performance without overstating guarantees.

The [GUI.SVG living visual set](Visuals/README.md) now provides source-generated diagrams for ownership, lifecycle, and independent runtime representations, plus animated storyboards for adding a state, executing a transition, and observing definition-level process-rate scheduling. The generator uses the pinned GUI source revision and keeps static SVG fallbacks with accessible titles/descriptions.

**Generated API artifacts need reconciliation:** the committed `api/` YAML and `_site/` HTML snapshots still contain older metadata (including the former `FSM_API.Error` surface and the incorrect “consecutive errors” threshold wording). The DocFX workflow regenerates API metadata and the site from source, but those tracked snapshots must either be regenerated from the final 2.0 candidate or removed from version control so they cannot be mistaken for current documentation. The Pages artifact—not the stale committed snapshot—is the rendered reference to validate.

These visuals are conceptual teaching aids, not runtime telemetry or benchmarks. Tick-atomic definition replacement is intentionally not illustrated until its implementation and regression tests are integrated and validated on the same branch.

The [visual coverage map](Design/FSM_API/Visual_Coverage.md) records the existing assets and remaining opportunities. The [integer-backed status page](Design/FSM_API/Integer_Backing_Progress.md) describes the integrated runtime without a stale percentage.

## 7. Branch reconciliation and publication gate

The live branch inventory checked on 2026-11-29 contains **25 branches**: the required `development` and `master`, plus 23 noncanonical branches. The exact-two-branch Sith policy is **NON-COMPLIANT**.

Noncanonical branches observed:

- `AddingUnitTests`
- `HireMeFSMDemo`
- `RefactoringToHashBacking`
- `WindowsFormsEditor`
- `benchmark-contract-docs`
- `chore/quiet-test-xml-doc-warnings`
- `docs/benchmarking`
- `docs/fsm-api-theory-and-living-svg`
- `docs/readme-standard`
- `feature/fsm-api-2.0-next`
- `feature/fsm-api-2.0-registry`
- `feature/fsm-api-2.0-work`
- `feature/fsm-api-2.0`
- `feature/fsm-api-evidence-experience`
- `feature/fsm-api-pages-experience`
- `feature/integer-backed-runtime`
- `feature/net10-validation-lane`
- `fix/context-validity-execution-gate`
- `fix/integer-array-capacity-boundary`
- `fix/integer-definition-reregistration`
- `fix/manual-any-state-evaluation`
- `fix/sith-policy-fail-closed`
- `test/integer-scheduler-parity`

Preserve unique work and reconcile it deliberately. Several 2.0 and documentation branches are divergent and overlap runtime files; do not merge them wholesale. No surplus branch is cleared for automatic deletion. Branch deletion remains owner-controlled.

## 8. Release decision

The package is **not release-ready** until all of the following are evidenced on one exact candidate SHA:

1. Full .NET build/test and documentation workflows pass.
2. Behavioral parity and diagnostic semantics are either resolved or explicitly documented and tested as intentional differences.
3. Identity, persistence, and compatibility contracts are complete.
4. Paired 2.0 benchmarks are reproducible and honestly reported.
5. Public API XML docs and examples are complete and version-correct.
6. GUI.SVG generation, DocFX inclusion, local links, and rendered Pages experience are validated.
7. Package metadata and package contents identify the 2.0 prerelease correctly.
8. Branch governance is reconciled to exactly `development` and `master`.
9. The owner explicitly authorizes the release and NuGet publication.

No merge to `master`, branch deletion, public Pages deployment, package publication, or release is authorized by this readiness audit.

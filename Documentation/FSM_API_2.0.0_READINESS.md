# FSM_API 2.0.0 — Development Readiness

**Last reviewed:** 2026-12-18 (exact-head evidence refreshed; see current checkpoint below)  
**Branch:** `development`

## Current verified checkpoint

**Current development head:** [`d9d60435d72345e1d5d2423763c78a3ab8835671`](https://github.com/TrentBest/FSM_API/commit/d9d60435d72345e1d5d2423763c78a3ab8835671).

- [.NET workflow #50229950749](https://github.com/TrentBest/FSM_API/actions/runs/50229950749) passed at this exact head. The .NET 10 suite reports **557 passed, 0 failed, 0 skipped**; the configured six-target library build, deterministic atlas verification, package artifact generation, and documentation build succeeded with zero build warnings/errors.
- [Documentation Pages workflow #50229951121](https://github.com/TrentBest/FSM_API/actions/runs/50229951121) passed artifact validation. This is not a public deployment.
- [Sith Policy workflow #50229950710](https://github.com/TrentBest/FSM_API/actions/runs/50229950710) completed its evaluator successfully, but the repository remains non-compliant with the exact-two-branch rule because surplus refs remain.
- The latest source/test checkpoint includes four string-runtime context-invalidation regressions covering invalidation during Enter and invalidation followed by exceptions during Update, transition guard, and Exit. These verify suppression of later work and the need for context re-entry; they do not claim integer parity for the same cases.
- Issue #61 remains open. The paired error-accounting suites include multi-instance definition-failure accumulation and several lifecycle/error paths, but the full cross-runtime fault-injection matrix and direct/scheduled trace parity are not signed off.

This exact-head checkpoint supersedes older test counts and workflow states elsewhere in this historical document. NuGet publication and public Pages deployment remain unperformed; no merge to `master` or branch deletion occurred.

## Public API and runtime status

**Implemented on development:**
- `TheSingularityWorkshop.FSM_API.FsmApi` is the authoritative string-backed API type; the concise `FSM_API.FsmApi` facade forwards to the same implementation.
- The established namespace exposes `Create`, `Interaction`, `Error`, `Internal`, and explicit `Transfer`; the concise facade exposes `Create`, `Interact`, `Transfer`, and `Error`.
- String-backed and integer-backed runtimes retain independent registries and identity models. Definition conversion is explicit; it is not live-instance migration.
- The integer runtime uses bounded direct-indexed arrays, per-definition cadence, FIFO callback-originated structural mutations at the end-of-tick boundary, and explicit definition-cohort instance transfer with a state-ID mapping.
- Integer definition replacement is deliberately destructive: old handles are detached and destroyed; handle-preserving rebinding is not promised.
- The Behavior Control Room and five-beat cinematic are implemented as browser-side teaching models. They do not execute the .NET assembly in the browser and are not benchmark evidence.

## Remaining 2.0 release gates

1. Complete the capability inventory and equivalent observable trace matrix across both representations.
2. Resolve or explicitly retain the diagnostic/error-accounting differences and complete issue [#61](https://github.com/TrentBest/FSM_API/issues/61)'s fault-injection matrix.
3. Complete identity, allocation/reuse, persistence, serialization, versioning, and compiler round-trip contracts.
4. Produce reproducible, equivalent-workload performance evidence; do not infer speedups from browser teaching models.
5. Complete consumer compatibility and public API/member documentation audits, including executable examples.
6. Keep target-framework evidence precise: all six configured library targets compile; the automated NUnit suite executes on .NET 10 only.
7. Reconcile surplus branches and protect canonical refs before publication.

The umbrella correctness and compatibility work remains open in [issue #37](https://github.com/TrentBest/FSM_API/issues/37). Error-accounting parity remains open in [issue #61](https://github.com/TrentBest/FSM_API/issues/61).

## Branch and publication gate

The current inventory is **28 refs**: the two canonical branches plus 26 noncanonical refs. There are **13 open PRs**; their 13 distinct head branches must be preserved. The other 13 noncanonical refs have no open PR head and require individual source/history review before any owner-controlled deletion. An unpaired branch is not automatically obsolete.

No branch was deleted, merged, or rewritten in this review. No merge to `master`, NuGet publication, release, Pages deployment, credential change, or PR closure is authorized or performed. The package project metadata remains `1.0.13`; no package was published.

## Release boundary

All work remains on `development`. The exact-two-branch publication gate remains closed. Pages deployment remains separately gated behind an explicit owner-authorized manual dispatch and a live exact-two-branch check.

## Review update — 2026-11-26

### Framework compatibility policy

The multi-target strategy is intentional: preserve the widest practical compatibility reach rather than dropping older target frameworks solely because they are out of mainstream support. The current library project targets:

`net10.0;net6.0;netcoreapp3.1;netstandard2.1;netstandard2.0;net47`

The current CI workflow runs a solution build with the .NET 10 SDK, which builds the library's configured target frameworks, and separately runs the NUnit suite only for `net10.0`. Therefore the evidence model must remain explicit:

- **Compile compatibility:** the CI build must succeed for every target framework listed by the library project.
- **Behavioral verification:** the current automated test suite runs on .NET 10 only; it does not establish runtime behavior on every historical target.
- **Consumer support statement:** retain the older targets as compatibility targets, but describe their validation level accurately. Do not imply Microsoft servicing or security support for end-of-life runtimes.
- **Release gate:** preserve the six-target matrix unless a specific compatibility blocker is found and the owner approves changing the reach.

### API contract and diagnostics review

The public API contract now distinguishes the error-policy implementation more precisely:

- String and integer runtimes maintain representation-specific instance and definition counters.
- Both runtimes use the same configured instance and definition threshold values.
- Integer callback failures report through the shared internal diagnostic event.
- The concise facade exposes integer counter copies and per-instance/per-definition reset operations, but no global integer-counter reset, separate integer threshold configuration, or public integer-specific error-injection method. The string counter getters return live mutable backing dictionaries, whereas integer getters return copies; `Reset()` clears only string-backed counters.
- Full threshold and exception-path behavioral parity remains a release gate.

The concise facade's threshold properties and diagnostic event now have XML summaries, and the legacy string-backed `InvokeInstanceError` method now has complete parameter documentation.

### Remaining evidence gaps found in this review

1. **Framework test coverage:** all six target frameworks are included in the library build matrix, but runtime tests currently execute only on `net10.0`. Decide whether compile-only validation is the intended compatibility promise or whether selected historical runtime test lanes are practical.
2. **Package version boundary:** the development project still declares package version `1.0.13` while the development documentation describes the 2.0.0 API. This is acceptable as long as development artifacts are not published, but the 2.0 release candidate must explicitly set and verify its intended package version and release notes before any publish workflow is authorized.
3. **Error parity:** equivalent input/trace tests must cover shared thresholds, callback exceptions, pending removal, definition unregister, resets, and interactions between invalidation and thrown exceptions. Cleanup scheduling differs between runtimes, as do counter getter ownership and global reset scope; these are explicit contract differences to resolve or preserve deliberately.
4. **Public API traceability:** continue mapping every public member to its XML documentation, tests, conceptual explanation, and examples. This review has improved the Error surface but is not a completed whole-library inventory.
5. **Visual evidence:** living SVGs and theory chapters must be reconciled to the exact runtime implementation and tests before being treated as release evidence.\n6. **API traceability:** an initial source-backed inventory is now recorded in [API_TRACEABILITY_2.0.0.md](API_TRACEABILITY_2.0.0.md). It maps the concise facade to implementation, known test areas, theory, examples, and visuals, while explicitly recording incomplete parity and verification gaps. It is not a parity sign-off.

Documentation-only changes made during this review are on `development`; they do not change runtime behavior, package version, branch inventory, or publication authorization.
\n\n## Review update — 2026-11-27\n\nThe live Sith-policy evidence was refreshed and confirms 23 branches / `NON-COMPLIANT`; this is consistent with the direct branch listing. The 2.0 API traceability inventory was added on `development`. The inventory found that the concise facade should not be described as offering complete string/integer feature parity: its actual exposed members and the independent integer surface must be described explicitly. No runtime behavior, package version, target framework, branch, merge, publication, or deployment was changed by this documentation pass.\n

## Review update — 2026-11-28

### Transfer and diagnostic contract findings

- The concise Transfer facade is fully located: `FSM_API/FsmApi.cs` delegates to `IntegerBacked.FSMCompiler.Compile` and `Decompile`. Conversion preserves definition behavior through shared callbacks/conditions and explicit state mappings; it does not transfer live instances.
- Existing compiler tests cover deterministic dense IDs, initial-state preservation, action and regular/Any-State transition preservation, invalid source/target/initial states, read-only mapping objects, reverse conversion, and round-trip behavior. These are existing tests, not newly added tests.
- The string-backed `GetErrorCounts()` and `GetDefinitionErrorCounts()` methods return their live mutable backing dictionaries. Integer-backed getters return copies. The concise `Reset()` clears only string-backed counters; integer reset methods are per-handle/per-definition.
- The runtimes share threshold settings but schedule threshold cleanup differently: string-backed cleanup uses the deferred-modification queue; integer-backed cleanup processes pending lifecycle changes at the end of its update call. These differences remain explicit parity/contract questions, not assumed equivalence.

### Current verification and branch evidence

- Latest completed full .NET workflow: [run #1133](https://github.com/TrentBest/FSM_API/actions/runs/46087635713), exact commit `11f56e2bff8ee473b090b148318629810de3df88`. Solution build/package and documentation jobs succeeded; .NET 10 tests reported **492 passed, 0 failed, 0 skipped**. The build emitted 285 warnings and 0 errors. NuGet publication and the embedded Sith gate were skipped.
- The Any-State regression was first exposed by run #1132 (one failing test). The interaction facade was then corrected to delegate to the replacement-aware FSM operation; run #1133 verifies the corrected implementation and all 492 tests pass.
- The latest direct live branch inventory contains **24 branches**, including `development`, `master`, and 22 additional branches. The exact-two-branch Sith policy remains **NON-COMPLIANT**. No branch was deleted; surplus-branch cleanup remains owner-controlled.
- The Pages workflow is push-triggered and uses the CiAi deployment workflow. [Run #74](https://github.com/TrentBest/FSM_API/actions/runs/46087635960) completed source-link validation, DocFX generation, artifact verification, and deployment for this development commit. The live site is [FSM_API Pages](https://trentbest.github.io/FSM_API/). I did not manually dispatch deployment; the repository automation ran because the development branch was updated.
- Package version remains `1.0.13`; all six library target frameworks remain unchanged. No runtime implementation, package publication, merge to `master`, or branch deletion was performed.

The detailed source/test map is maintained in [API_TRACEABILITY_2.0.0.md](API_TRACEABILITY_2.0.0.md). These findings improve documentation accuracy but do not constitute 2.0 parity sign-off.


### Interaction transition correction — 2026-11-28

The interaction-level transition APIs now route the reserved Any-State source to the dedicated Any-State transition collection. Removal uses the matching Any-State collection rather than searching only normal transitions. The public interaction add operation now delegates directly to the replacement-aware FSM definition method, so adding an existing source/destination pair replaces its condition as documented. Regression tests cover Any-State registration and execution, normal endpoint replacement, and Any-State removal.

The first regression run exposed a remaining facade/modifier no-op; that failure was corrected before the successful 492-test run above. This change is limited to string-backed transition definition mutation; integer runtime behavior and package metadata were not changed.


## Validation update — 2026-12-04

**Exact development commit:** `843a2e6336ad5e553965db1b9d09370149087ed4`

### Latest .NET validation

[.NET workflow run #1245](https://github.com/TrentBest/FSM_API/actions/runs/47494027414) completed successfully for this commit.

- Solution restore: passed.
- Release solution build: passed, **0 errors** and **263 warnings**.
- .NET 10 test suite: **494 passed, 0 failed, 0 skipped**.
- NuGet package artifact: generated and uploaded as a workflow artifact.
- Documentation job: completed successfully.
- NuGet publication: skipped; no package was published.
- Embedded Sith publication gate: skipped in this ordinary development validation.

The separate [FSM_API Documentation Pages run #183](https://github.com/TrentBest/FSM_API/actions/runs/47494027231) also completed successfully: source-link validation, DocFX generation, generated-site verification, Jazz Hands stamping, and artifact upload all passed. The deployment job was skipped because no explicit deployment dispatch was requested.

### Current branch-policy evidence

A fresh live GitHub branch search on 2026-12-04 returned **27 branches**: `development`, `master`, and 25 additional branches. The exact-two-branch policy remains **NON-COMPLIANT**. The development-triggered Sith evaluation job completed, but badge publication is reserved for default-branch evaluations; no master change was made. See [BRANCH_RECONCILIATION.md](BRANCH_RECONCILIATION.md) for the current inventory, pairwise comparisons, and branch-by-branch review recommendations.

### Scope and release boundary

This validation proves the current `development` commit builds, passes its 494-test .NET 10 suite, packages successfully as an artifact, and generates the documentation site. It does not establish complete string/integer parity, reproduce performance claims, validate every target framework at runtime, or authorize a 2.0.0 release.

The 2.0.0 parity, diagnostics, identity, benchmark, and documentation gates remain open until independently evidenced. The 1.0.13 package version and all configured target frameworks remain unchanged. No merge to `master`, package publication, Pages deployment, or branch deletion was performed.


## Validation update — 2026-12-05

**Exact development commit:** `3df3f031404c1ed7418c222fb0aaa897b1d55b04`

[.NET workflow run #1247](https://github.com/TrentBest/FSM_API/actions/runs/47494370961) completed successfully for this commit.

- .NET 10 Release solution build: passed, **0 warnings and 0 errors**.
- .NET 10 test suite: **494 passed, 0 failed, 0 skipped**.
- NuGet package artifact generation and upload: passed; publication was skipped.
- Documentation build and artifact upload: passed.
- Sith policy job: skipped; this run does not establish exact-two-branch compliance.

The zero-warning result follows the test-project configuration cleanup committed in `3df3f031`; it removes XML documentation generation from the test fixture project while retaining library XML documentation. The test-project file matches the corresponding candidate branch file byte-for-byte. This is a validated build hygiene improvement, not a runtime behavior change.

The live branch inventory remains subject to a fresh audit. No branch deletion, merge to `master`, NuGet publication, or Pages deployment was performed. The 2.0.0 parity, diagnostics, identity, benchmark, and documentation release gates remain open.


## Integer-runtime integration review — 2026-12-05

PR [#42](https://github.com/TrentBest/FSM_API/pull/42), head `cb81e27062e30d5f0d2022cfb0aa4b0af3ceebb9`, remains **open and draft**, targeting `development`. A fresh compare reports **138 commits ahead / 33 behind** `development`; this is a larger behind-count than the prior 28-commit snapshot. The PR has no submitted reviews and no inline review threads at this check.

Exact-head validation remains successful: [.NET run #1109](https://github.com/TrentBest/FSM_API/actions/runs/45571547836) built all configured library target frameworks and passed **558 .NET 10 tests, 0 failed, 0 skipped, 0 warnings, 0 errors**; documentation generation passed; package artifact generation passed; NuGet publication was skipped. [Pages PR run #27](https://github.com/TrentBest/FSM_API/actions/runs/45571548166) built and uploaded its Pages artifact; deployment was skipped for the PR event. The optional GUI.SVG generator checkout was skipped because `Documentation/Visuals/FsmApiVisuals.csproj` is not present in this candidate snapshot.

The candidate changes both the string-backed and integer-backed schedulers/handles, as well as facade, diagnostics, documentation, and a substantial set of regression tests. Its integer runtime adds tick-boundary registration/move queues, callback re-entrancy gates, lifecycle finalization, definition rebinding, and direct-array capacity checks. The PR description also claims integer per-handle movement and facade parity. These are material contract changes, not a narrow re-registration patch.

**Disposition: keep draft; do not merge wholesale.** The candidate is now 33 commits behind development, and the successful exact-head run predates the current development baseline. Reconcile the 33 intervening development commits and rerun validation against the reconciled candidate before any integration decision. Continue explicit parity review of string/integer lifecycle, error thresholds, callback exceptions, re-entrancy, movement, and invalid replacement recovery. No runtime code was ported from this candidate in this review; no merge, release, publication, deployment, or branch deletion was performed.


## Superseding evidence update — 2026-12-06

The [current evidence ledger](FSM_API_2.0.0_EVIDENCE.md) supersedes the older branch-count, test-count, and Pages statements above for the current development checkpoint. Those dated review entries are retained as history; do not interpret them as the latest status.

- Historical checkpoint for the prior assessment: [`bb399a81b8bac9149b70deb6b2615e6df384b255`](https://github.com/TrentBest/FSM_API/commit/bb399a81b8bac9149b70deb6b2615e6df384b255). It is superseded by the integrated implementation checkpoint below.
- Draft PR #57 validates the integer array-capacity boundary on a branch based directly on that head: 500/500 .NET 10 tests, 0 warnings, 0 errors; package and Pages artifacts were generated, with publication/deployment skipped.
- Draft PR #58 validates the focused scheduler parity port on a branch based directly on that head: 499/499 .NET 10 tests, 0 warnings, 0 errors.
- Draft PRs #53/#54 validate the Behavior Control Room and five-beat cinematic Pages artifacts; deployment was skipped.
- The live branch inventory is now 34 refs: `development`, `master`, and 32 surplus refs. A separate open-PR inventory found 22 PR head branches and 10 surplus refs without an open PR reference. No branch has been deleted. The current Sith Policy workflow reports non-compliance as an informational warning during development; the publication gate remains separately strict.
- The package version remains 1.0.13 and the six configured target frameworks remain unchanged. Runtime tests execute on .NET 10 only.
- No merge, release, NuGet publication, Pages deployment, credential change, or branch deletion was performed.

The 2.0 parity, diagnostics, identity, performance, documentation-completeness, and branch-governance gates remain open. No current weighted readiness percentage is asserted.


## Integrated implementation update — 2026-12-06

**Implementation checkpoint:** [`04aa16a4410c0d4a9974ca63676fca14c2c063eb`](https://github.com/TrentBest/FSM_API/commit/04aa16a4410c0d4a9974ca63676fca14c2c063eb).

The current `development` source now includes:
- Bounded integer-backed FSM/state array IDs (`0..1,048,575`), overflow-safe capacity growth, and boundary/sparse-ID tests selectively ported from PR #57.
- Process-rate cadence, processing-group isolation, and independent scheduler-counter parity tests selectively ported from PR #58.
- The Behavior Control Room, five-beat cinematic, four browser teaching stations, exact Pages artifact provenance, Jazz Hands stamper/tests, and the manual-only Pages workflow with a live Sith publication gate, selectively ported from PRs #53/#54.

The PRs remain open/draft as review records; no PR was merged. Their exact-head test totals (500/500 for #57 and 499/499 for #58) remain candidate evidence, not the integrated development result.

Integrated validation at this checkpoint:
- [.NET #47696380774](https://github.com/TrentBest/FSM_API/actions/runs/47695918896) — queued.
- [Pages #47696507612](https://github.com/TrentBest/FSM_API/actions/runs/47695919206) — pending.
- [Sith #47696507333](https://github.com/TrentBest/FSM_API/actions/runs/47695918716) — pending.

The Pages deployment job requires a manual dispatch with `deploy: true`, a successful artifact build, and a live exact-two-branch check. The current 33-ref inventory fails that publication gate. No Pages deployment or live-route claim is made.

The current 2.0 readiness remains **not scored**. The 42% figure remains a historical pre-migration snapshot; no replacement percentage is published until each workstream has source-backed scope, test mapping, exact-revision validation, and a documented weighting basis.


The integer runtime still has a documented mutation-parity gap: the current `IntegerBacked.FSMRuntime` has no tick-boundary pending-registration/move queue, no integer `MoveInstance`, and no per-handle runtime operation scope. Definition replacement/unregistration remains synchronous and can invoke lifecycle callbacks on the caller's stack. Draft PR #42 is a broad, stale candidate for these semantics; it is not integrated or merge-ready.

## Integrated development validation — 2026-12-06 (supersedes pending checkpoint above)

**Validated source:** `development` at `a81fa5203c998b69e449ae3dcc8dfd04b2ccc028`.

- [.NET workflow #47696571550](https://github.com/TrentBest/FSM_API/actions/runs/47696571550) completed successfully. The solution compiled for all six configured target frameworks; the automated .NET 10 suite passed **505 tests, 0 failed, 0 skipped**. Build output: **0 warnings, 0 errors**. NuGet and DLL artifacts were generated/uploaded; NuGet publication was skipped.
- [Pages workflow #47696571961](https://github.com/TrentBest/FSM_API/actions/runs/47696571961) completed successfully. Browser behavior checks, workflow-contract validation, source-link validation, DocFX generation, provenance stamping, Jazz Hands tests/stamping, and Pages artifact upload passed. The deployment job was skipped. This is not a live deployment.
- [Sith workflow #47696571413](https://github.com/TrentBest/FSM_API/actions/runs/47696571413) completed its inventory evaluation. The repository currently has 34 refs, not the required two. The exact-two-branch publication gate therefore remains closed; no branches were deleted.
- The Control Room and cinematic source are integrated on `development`; PRs #53/#54 remain open/draft review records. Browser stations are teaching models, not the .NET runtime executing in-browser and not benchmark evidence.
- The StoryBuilder destination remains `readiness: unverified` with `canonicalRoute: null`. Artifact validation does not authorize deployment or prove a live route.

The integrated result is now green for the exact development head, but this does not close string/integer parity, diagnostics, identity, performance, documentation-completeness, or branch-governance gates. No weighted readiness percentage is asserted. No merge, deployment, release, package publication, `master` update, credential change, or branch deletion occurred.


## Branch inventory checkpoint — 2026-12-06

A fresh GitHub branch/PR inventory now reports **34 refs**: `development`, `master`, 22 branches referenced by open PRs, and **10 surplus branches with no open PR head reference**. The ten owner-review/deletion candidates are:

- `AddingUnitTests`
- `HireMeFSMDemo`
- `RefactoringToHashBacking`
- `WindowsFormsEditor`
- `feature/fsm-api-2.0-next`
- `feature/fsm-api-2.0-registry`
- `feature/fsm-api-2.0-work`
- `feature/integer-backed-runtime`
- `fix/context-validity-execution-gate`
- `fix/docfx-static-assets-and-source-links` — PR #60 was closed as superseded; branch retained for owner cleanup

These are recommendations for owner-controlled cleanup, not deleted branches. The exact-two-branch publication gate remains closed until the repository contains only `development` and `master`. Open PR branches are deliberately excluded from this surplus list.


## Latest integrated exact-head validation — 2026-12-06 (supersedes earlier pending and a81fa checkpoint)

**Exact development head:** [`900e0960297cf4faec05812e5c68e2a811d9ca92`](https://github.com/TrentBest/FSM_API/commit/900e0960297cf4faec05812e5c68e2a811d9ca92).

- [.NET #47701931086](https://github.com/TrentBest/FSM_API/actions/runs/47701931086) passed: six configured target frameworks compiled; .NET 10 suite **505/505**, 0 warnings/errors. Package artifacts were generated/uploaded; NuGet publication skipped.
- [Pages #47701931366](https://github.com/TrentBest/FSM_API/actions/runs/47701931366) passed, including browser behavior, contract, source-link, DocFX, provenance, Jazz Hands, and artifact checks. DocFX reports **zero `InvalidFileLink` warnings**. Artifact SHA-256: `05bfc48bd058e8acf77661d2145272bb49d0d00b54cd74924ab283115f169a2a`. Deployment skipped.
- [Sith #47701931141](https://github.com/TrentBest/FSM_API/actions/runs/47701931141) completed its read-only policy evaluation. The live branch count is **34**, not the required two; no branches were deleted.

The Control Room/cinematic are integrated on `development`; PRs #53/#54 remain open/draft records. The experience remains unverified/unpublished. Parity, diagnostics, identity, performance, complete API traceability, and branch governance remain open. No merge, deployment, release, package publication, `master` update, credential change, or branch deletion occurred.


## Live checkpoint refresh — 2026-12-06

The exact development source checkpoint has advanced to `73e6b6c20a98d7357c1abdaf82ca6b312f7dd208`; the subsequent changes through `779ff2975a248ad96431b9a295b86c3d141b8a8d` are documentation/evidence corrections only.

- [.NET run #47702907979](https://github.com/TrentBest/FSM_API/actions/runs/47702907979): passed; **505/505** .NET 10 tests, 0 warnings, 0 errors; all configured library target frameworks compiled.
- [Pages run #47702908174](https://github.com/TrentBest/FSM_API/actions/runs/47702908174): site generation and validation passed; artifact uploaded; deployment skipped.
- [Sith run #47702907891](https://github.com/TrentBest/FSM_API/actions/runs/47702907891): policy evaluation passed, but exact-two-branch compliance is not met. Live inventory: 34 refs (32 surplus).
- Current integer runtime still lacks integer `MoveInstance`, tick-boundary registration/replacement queues, handle-preserving replacement, and per-handle operation scopes. Definition replacement/unregistration is synchronous and may invoke Exit callbacks on the caller's stack.
- Draft PR #42 is 140 commits ahead and 106 commits behind current `development`; its source is not a current-base patch and must not be merged wholesale.

The overall readiness remains **not scored**. The 2.0 parity, diagnostics, identity/persistence, performance, documentation-completeness, and branch-governance gates remain open. Pages readiness remains unverified until an explicitly authorized deployment and live-route observation. No publication or deployment is authorized by this status.


## Review update — 2026-12-07

The evidence ledger's 2026-12-07 section supersedes earlier validation and branch-count snapshots in this document.

- Current `development` HEAD: [`aaf39789bbbe55b9cd1707404baec5139d9cc309`](https://github.com/TrentBest/FSM_API/commit/aaf39789bbbe55b9cd1707404baec5139d9cc309).
- Exact-HEAD .NET workflow [#47720477073](https://github.com/TrentBest/FSM_API/actions/runs/47720477073) passed its .NET 10 build/test, package-artifact, and documentation jobs. NuGet publication was skipped; no test count is asserted here.
- Pages artifact validation [#47720427383](https://github.com/TrentBest/FSM_API/actions/runs/47720427383) passed on the immediate parent commit `64522d312c9faae2851fea8166698f7a2a82483b`, not the current HEAD. The final HEAD change is test-only and is outside the Pages workflow's path filters. No Pages deployment occurred.
- Sith inventory evaluation [#47720477006](https://github.com/TrentBest/FSM_API/actions/runs/47720477006) executed successfully, but the latest live inventory is 34 refs and therefore remains **NON-COMPLIANT** with the exact-two-branch rule. Workflow success must not be represented as Sith compliance.
- PR #42 remains open/draft and diverged from development (140 commits ahead, 118 behind). Review its tick-boundary and movement semantics as isolated candidates; do not merge or port it wholesale.
- No branch deletion, merge to `master`, deployment, release, or NuGet publication was performed.

**Readiness remains not scored and not release-ready.** The next parity work should resolve error-counter ownership/reset/cleanup semantics across both runtimes, then build equivalent behavioral tests before treating the representations as interchangeable.


### Live status correction — 2026-12-07

The latest live branch inventory returned **34 refs** (32 surplus), not 33. Twenty-two surplus refs are open-PR heads and remain preserved. The ten non-PR branches are split into five candidates for owner-controlled deletion review (`HireMeFSMDemo`, `feature/integer-backed-runtime`, `feature/fsm-api-2.0-next`, `feature/fsm-api-2.0-registry`, `feature/fsm-api-2.0-work`) and five to retain for source review (`AddingUnitTests`, `RefactoringToHashBacking`, `WindowsFormsEditor`, `fix/context-validity-execution-gate`, `fix/docfx-static-assets-and-source-links`). No deletion occurred.

The latest exact-HEAD Pages artifact [#47721305429](https://github.com/TrentBest/FSM_API/actions/runs/47721305429) passed on `a45cfb5fbec072289e7a9c78bb4c00dbabd7dcee`; deployment was skipped. The exact-HEAD .NET run [#47721305152](https://github.com/TrentBest/FSM_API/actions/runs/47721305152) was still in progress at this update. Sith evaluation completed, but its inventory outcome remains NON-COMPLIANT. See the evidence ledger for the complete timestamped source and workflow record.

## Exact-head refresh — 2026-12-07

The current development head is [`5a01f2db3a34cbf90fbba236d9206787219eff37`](https://github.com/TrentBest/FSM_API/commit/5a01f2db3a34cbf90fbba236d9206787219eff37). This supersedes the older validation and branch snapshots earlier in this document:

- [.NET run #47721467245](https://github.com/TrentBest/FSM_API/actions/runs/47721467245): exact-head build/test/package job succeeded; configured target-framework build, test step, and artifact generation/upload succeeded. No numeric test total is asserted in this refresh because the run summary available to this review did not expose it. NuGet publication was skipped.
- [Pages run #47721467661](https://github.com/TrentBest/FSM_API/actions/runs/47721467661): exact-head DocFX and Pages artifact validation succeeded. Deployment and the exact-two-branch publication check were skipped.
- [Sith run #47721467390](https://github.com/TrentBest/FSM_API/actions/runs/47721467390): branch inventory evaluation completed; the live repository still has 34 branches and is non-compliant with the exact `development` + `master` policy.
- Current branch breakdown: 34 total = 2 canonical refs + 22 open-PR head refs + 10 unpaired refs. No branches were deleted.

The integer runtime remains independently implemented but is not yet at full operational parity with the string runtime. In particular, definition registration/replacement currently mutates the registry immediately and removes existing handles; tick-atomic replacement and a fuller integer interaction surface remain open. Draft PR #42 is based on an older development revision and must not be merged or ported wholesale. Isolate any desired behavior onto current development and require exact-head regression validation.

The public package version remains `1.0.13`; this development readiness record is not publication authorization. The Pages artifact is not a deployment. StoryBuilder must retain the FSM_API destination as unverified with no canonical route until an owner-authorized deployment and live-route observation occur.

## Current-development readiness correction — 2026-12-07

Current implementation checkpoint: [`2f35a37d8b6732baaab8141dbcf8fcfdc1f40aa0`](https://github.com/TrentBest/FSM_API/commit/2f35a37d8b6732baaab8141dbcf8fcfdc1f40aa0).

- [.NET #47726621137](https://github.com/TrentBest/FSM_API/actions/runs/47726621137) passed the exact-head build/test/package workflow; publication skipped.
- [Pages #47726621651](https://github.com/TrentBest/FSM_API/actions/runs/47726621651) passed exact-head artifact validation and upload; deployment skipped.
- [Sith #47726621179](https://github.com/TrentBest/FSM_API/actions/runs/47726621179) completed inventory evaluation, but the 34-ref inventory is not compliant with the exact `development` + `master` rule.
- A documentation-only refresh at `c53f2cf` subsequently passed exact-head .NET #47745561305 and Pages #47745561702; its publication/deployment steps were skipped.
- The latest branch audit is recorded in [BRANCH_RECONCILIATION.md](BRANCH_RECONCILIATION.md): 34 refs = 2 canonical + 22 open-PR heads + 10 unreferenced. Six unreferenced branches are candidates for owner manual-deletion review; four are retained for source review. No branch was deleted.

PR #42 remains open/draft and now compares 140 commits ahead / 125 behind development. It is not a safe wholesale integration candidate. Its integer handle constructor resets caller-owned context validity and its update path wraps callback exceptions, both contrary to current development contracts. Any future selective port must preserve caller-supplied validity and original exception identity, and separately validate deferred replacement, handle-preserving rebind, integer movement, and re-entrancy behavior.

**Readiness remains not scored and not release-ready.** Integer mutation parity, complete facade/domain traceability, reproducible equivalent-workload performance evidence, identity persistence/versioning, and consumer compatibility remain open. The five-beat Control Room is a validated artifact, not a deployed public route. StoryBuilder must retain `canonicalRoute: null` and `readiness: unverified` until owner-authorized deployment and live-route observation. Package version remains 1.0.13. No merge to master, NuGet publication, release, deployment, secret change, or branch deletion occurred.


## Exact-head refresh — 2026-12-07 (owner cleanup checkpoint)

**Validated development checkpoint:** [`ea20f90e7d4192644aaeb6e9f6752a58d249e871`](https://github.com/TrentBest/FSM_API/commit/ea20f90e7d4192644aaeb6e9f6752a58d249e871).

- [.NET run #47752285243](https://github.com/TrentBest/FSM_API/actions/runs/47752285243): `build_test_and_package` and `build_documentation` completed successfully. The .NET 10 build/test step, package artifact generation/uploads, local documentation-link validation, DocFX generation, and documentation artifact upload passed. No numeric test total is asserted. `publish_nuget` was skipped.
- [Pages run #47752285598](https://github.com/TrentBest/FSM_API/actions/runs/47752285598): Pages contract validation, interactive JavaScript syntax and behavior tests, source-link validation, DocFX generation, exact build-provenance stamping, Jazz Hands stamping tests, site stamping, and artifact upload passed. The exact-two-branch publication check and CiAi deployment jobs were skipped.
- [Sith run #47752285232](https://github.com/TrentBest/FSM_API/actions/runs/47752285232): the live branch inventory evaluation completed. It reports **NON-COMPLIANT**: 28 branches remain, not the required pair `development` and `master`. A green evaluator workflow is not policy compliance.
- The owner manually deleted six previously reviewed refs. The current inventory is 28 total: `development`, `master`, 22 open-PR head branches, and four unpaired historical branches (`AddingUnitTests`, `RefactoringToHashBacking`, `WindowsFormsEditor`, and `fix/context-validity-execution-gate`). No further branch was deleted by this work.
- The integer runtime mutation gap is unchanged: `IntegerBacked.FSMRuntime.Register` still replaces synchronously and removes existing instances. Error-threshold cleanup queues are not a tick-atomic replacement mechanism. PR #42 remains a divergent historical candidate (140 commits ahead / 134 behind current development (refreshed after the documentation follow-ups)); its source is not safe to merge or port wholesale. The minimum next implementation slice is an independently specified callback/tick-boundary mutation contract with tests for replacement, unregister ordering, moves, lifecycle callbacks, and nested runtime operations.
- The Behavior Control Room remains a validated static Pages artifact, not a deployed route. StoryBuilder's destination must remain `canonicalRoute: null` and `readiness: unverified` until owner-authorized deployment and live-route observation.

The package metadata remains 1.0.13. No merge, master update, release, NuGet publication, Pages deployment, credential change, or branch deletion was performed.

## Error-accounting characterization checkpoint — 2026-12-07

The integer runtime now has a focused error-accounting characterization suite at `Tests/IntegerBacked/FSMRuntime_ErrorAccounting_Tests.cs`. The exact code/test checkpoint [`4f5e972ebc0d430885e3c1b574adbfd7c2c0f5d5`](https://github.com/TrentBest/FSM_API/commit/4f5e972ebc0d430885e3c1b574adbfd7c2c0f5d5) passed the .NET 10 build/test job [#47758362223](https://github.com/TrentBest/FSM_API/actions/runs/47758362223): **513 passed, 0 failed, 0 skipped**, 0 build warnings, 0 build errors. NuGet artifact generation succeeded; publication was skipped.

The tests characterize runtime-local integer counters and snapshot getters, cumulative instance/definition thresholds, deferred cleanup after direct handle operations, diagnostic-only manual guard failures, reset/initialization entry failures, and teardown Exit failures. These tests do not declare full error-policy parity. The string runtime's static counters/live getter dictionaries/global reset remain different from integer per-runtime counters/snapshot getters/per-item reset methods.

Current source-level differences are now described in the public API contract and traceability inventory. [Issue #61](https://github.com/TrentBest/FSM_API/issues/61) remains open for the deliberate contract decision and the full equivalent fault-injection matrix. In particular, direct integer `Initialize` entry failures currently propagate without instance accounting; reset target-entry failures are reported and propagated without entering the instance counter; manual guards and teardown Exit failures are diagnostic-only. Do not describe these as unified behavior until the selected contract is implemented and tested.

The traceability and public-contract documentation follow-up commits [`99a9a22`](https://github.com/TrentBest/FSM_API/commit/99a9a221dd00a3aa3c3d98d32c86cce5530e34d1) and [`2097475`](https://github.com/TrentBest/FSM_API/commit/2097475d03dcfd830b01f475e616184f5f886099) are documentation-only follow-ups to the validated code/test checkpoint; their exact-head documentation validation is pending.

No package version, package identity, NuGet publication, deployment, merge to `master`, or branch deletion is authorized by this checkpoint.

## Exact-head readiness refresh — 2026-12-07

Current development HEAD is [`b842d00c1e3ea29487693eff5d864b55f0cd7476`](https://github.com/TrentBest/FSM_API/commit/b842d00c1e3ea29487693eff5d864b55f0cd7476).

- Exact-head .NET [#47758800796](https://github.com/TrentBest/FSM_API/actions/runs/47758800796) passed build/test/package and DocFX jobs; package artifacts were generated, publication skipped. The latest run summary does not expose a numeric test count. The preceding code/test checkpoint [#47758362223](https://github.com/TrentBest/FSM_API/actions/runs/47758362223) passed 513/513 tests, with zero failures/skips/warnings/errors.
- Exact-head Pages [#47758801060](https://github.com/TrentBest/FSM_API/actions/runs/47758801060) passed contract, browser behavior, documentation, provenance, Jazz Hands, and artifact-upload checks. Deployment and the exact-two-branch publication gate were skipped.
- Sith evaluator [#47758800772](https://github.com/TrentBest/FSM_API/actions/runs/47758800772) completed, but direct branch inventory remains 28 refs: two canonical refs, 22 open-PR heads, and four unpaired historical refs. The exact `development` + `master` policy remains non-compliant. No branch was deleted.
- StoryBuilder exact-head Pages artifact and CiAi repository/progress contract checks passed [#47762461739](https://github.com/TrentBest/StoryBuilder/actions/runs/47762461739), and its .NET/browser suite passed [#47762461797](https://github.com/TrentBest/StoryBuilder/actions/runs/47762461797). Its Sith check failed [#47762461668](https://github.com/TrentBest/StoryBuilder/actions/runs/47762461668) because `feature/surps-storybuilder-pages` remains. Deployment was skipped.
- Integer error accounting now has focused characterization tests, but full diagnostic parity remains open. More importantly, integer definition replacement/unregistration remain synchronous; tick-boundary replacement, handle-preserving rebind, integer movement, and re-entrancy guards are not integrated. PR #42 remains a stale divergent donor, not safe to merge wholesale.

**Readiness remains not scored and not release-ready.** Package version remains 1.0.13. StoryBuilder must retain the FSM_API destination as `canonicalRoute: null` and `readiness: unverified` until an owner-authorized deployment and independent live-route observation. No merge, release, NuGet publication, deployment, secret change, PR closure, or branch deletion occurred.


## Callback mutation-boundary work — 2026-12-07

The integer runtime now contains an initial callback-safe mutation contract: callback-requested registration/replacement, unregistration, and instance removal are queued FIFO until the end-of-tick boundary; the active callback handle is marked pending immediately; sibling handles in the tick-start snapshot can finish; nested updates are rejected; and Exit callbacks are tracked to prevent duplicate teardown.

Implementation and test commits culminate at [963d72a7b39e8433e1ca9938563932e8a3a20099](https://github.com/TrentBest/FSM_API/commit/963d72a7b39e8433e1ca9938563932e8a3a20099). Validation is still pending: exact-head .NET run [#47939331641](https://github.com/TrentBest/FSM_API/actions/runs/47939331641) is queued. Earlier attempts failed on two specific lifecycle cases and then one duplicate-Exit case; the subsequent fixes are included in the current source, but must not be called green until the queued run completes.

Pages contract, browser behavior, source-link, DocFX, provenance, Jazz Hands, and artifact-upload checks passed at the immediately preceding code commit [42a5f1660cb0a6a4c8ddc6b7ba21c54f377448a6](https://github.com/TrentBest/FSM_API/commit/42a5f1660cb0a6a4c8ddc6b7ba21c54f377448a6) in [#47939237351](https://github.com/TrentBest/FSM_API/actions/runs/47939237351). No deployment occurred.

Integer instance movement, full string/integer API and diagnostic parity, and reproducible equivalent-workload performance evidence remain open. Definition replacement is intentionally destructive in the current contract; preserving live handles across a definition swap is not an implicit runtime guarantee or a current parity requirement. A future migration operation would require an explicit state mapping and separate API contract. The integer move operation requires a defined destination-identity and compatibility contract; the string-backed MoveInstance semantics are not assumed to transfer directly.

The current live branch inventory remains 28 refs, not the required exact development/master pair. Sith evaluation for the latest source is pending. Readiness remains not scored and not release-ready. Package version remains 1.0.13.

No merge to master, release, NuGet publication, Pages deployment, credential change, PR closure, or branch deletion occurred.


## Superseding callback-boundary validation — 2026-12-07

Current validated source: [85e88fcacbe830150175df9aa7be322c58248f90](https://github.com/TrentBest/FSM_API/commit/85e88fcacbe830150175df9aa7be322c58248f90).

- Exact-head .NET [#47946762339](https://github.com/TrentBest/FSM_API/actions/runs/47946762339): 516/516 tests passed; 0 failures, 0 skipped; all target frameworks built with 0 warnings and 0 errors; DocFX generation passed.
- Exact-head Pages artifact validation [#47946763076](https://github.com/TrentBest/FSM_API/actions/runs/47946763076) passed. No Pages deployment was performed.
- Exact-head Sith evaluator [#47946762402](https://github.com/TrentBest/FSM_API/actions/runs/47946762402) passed, but direct branch inventory remains 28 refs, not exactly development and master. Do not infer branch compliance from the evaluator's success badge; the live inventory is the governing evidence.
- Package artifact generation succeeded; NuGet publication was skipped. Version remains 1.0.13.

This resolves the callback mutation-boundary validation gate for the current slice. It does not close integer instance movement, complete string/integer diagnostic parity, or performance evidence. Definition replacement is destructive by design; no handle-preserving rebind is promised. Readiness remains not scored and not release-ready; no merge to master, release, publication, deployment, credential change, PR closure, or branch deletion occurred.


## Exact-head implementation and Pages refresh — 2026-12-08

Current development HEAD: [3dca98774c8bbf18fa3f41f8a1a395b4777b0758](https://github.com/TrentBest/FSM_API/commit/3dca98774c8bbf18fa3f41f8a1a395b4777b0758). The immediately preceding implementation/test checkpoint [083c86f2fef089298d3ea6b77e6441e3eb5b0d17](https://github.com/TrentBest/FSM_API/commit/083c86f2fef089298d3ea6b77e6441e3eb5b0d17) passed exact-head [.NET run #47965195570](https://github.com/TrentBest/FSM_API/actions/runs/47965195570): all configured library target frameworks built and the .NET 10 suite passed **517/517 tests**, 0 failed, 0 skipped, 0 warnings, and 0 errors. Package artifacts were generated; NuGet publication was skipped. The two subsequent commits (`1936675508` and `3dca9877`) update evidence documentation only.

- Current exact-HEAD .NET workflow [#47965879804](https://github.com/TrentBest/FSM_API/actions/runs/47965879804) was in progress when this entry was written; do not claim it passed until its completed conclusion is inspected.
- Exact-HEAD Pages artifact validation [#47965880160](https://github.com/TrentBest/FSM_API/actions/runs/47965880160) completed successfully. This is an artifact, not a Pages deployment.
- Exact-HEAD Sith evaluator [#47965879929](https://github.com/TrentBest/FSM_API/actions/runs/47965879929) completed successfully. The live branch listing still contains 28 refs, including 26 beyond the required `development` + `master` pair. Evaluator success is not branch-policy compliance; no branch was deleted.
- The latest implementation regression verifies that integer definition registration requested inside an update callback remains invisible during that tick, commits at the FIFO end-of-tick boundary, and first executes on the next tick. The integer mutation queue is callback/tick ordering, not cross-thread synchronization.
- Still open: an explicitly specified integer `MoveInstance` identity/compatibility contract, full string/integer diagnostic and interaction parity, and reproducible equivalent-workload performance evidence. Definition replacement is destructive by contract; a future state-preserving migration API is optional and separate. Runtime tests execute on .NET 10; successful builds of other configured TFMs are compile evidence only.

The Behavior Control Room remains `canonicalRoute: null` and readiness `unverified` in StoryBuilder until an explicitly authorized deployment and independent live-route observation. Package metadata remains 1.0.13 on this development line. No merge to `master`, release, NuGet publication, Pages deployment, credential change, PR closure, or branch deletion occurred.


## Review update — 2026-12-08: integer definition replacement contract

The live integer runtime's replacement behavior is now explicitly documented as destructive rather than described ambiguously as handle-preserving rebinding. `FSMRuntime.Register` replaces a definition by detaching and destroying every live instance of the previous definition, invoking each teardown path once, resetting the definition's process counter, and installing the new definition under the same integer ID. It does not infer state correspondence or preserve old handles. This is intentional: identical integer state IDs across different definitions do not prove semantic identity.

When replacement is requested inside a callback, the runtime queues it at the structural-mutation boundary. The active handle is marked pending immediately; other handles selected at tick start may complete their updates; teardown and replacement occur after the tick's selected work. A new instance of the replacement definition participates only in a subsequent update. This is reentrancy ordering, not cross-thread synchronization.

Added a regression covering replacement from an update callback, sibling completion, exactly-once teardown of both old instances, handle invalidation, and execution of a newly created replacement instance on the next tick. The new exact-head CI result is pending; do not count this test as passed until its workflow completes.

Exact-head validation on the preceding documentation-only commit `891a9ed154da2bbfc1eca310454dee2a07944b28` completed successfully: .NET run [#47966706384](https://github.com/TrentBest/FSM_API/actions/runs/47966706384), Pages artifact validation [#47966706875](https://github.com/TrentBest/FSM_API/actions/runs/47966706875), and Sith policy [#47966706499](https://github.com/TrentBest/FSM_API/actions/runs/47966706499). The .NET run passed; the Pages artifact generated and passed its JavaScript, DocFX, source-link, and Jazz Hands stamping checks. Publication was skipped. Artifact generation is not a live deployment.

StoryBuilder's latest destination registry still has the FSM_API Behavior Control Room route unverified. Its earlier Pages run on handoff commit `ea38384e494fcc37fc5b6c52505add9ea36ba604` was cancelled; the StoryBuilder development branch has since advanced to `17baed2681d5b4b08ef4bcac587ece4615249079`, where .NET is running and Sith policy has failed due to the branch-policy evaluator. No live Pages deployment is claimed.

No `master` changes, package publication, Pages deployment dispatch, or branch deletion were performed.


## Superseding exact-head validation and next domain gate — 2026-12-08

Current `development` HEAD: [`6cc49740172d407f3fd345d15561655952e98980`](https://github.com/TrentBest/FSM_API/commit/6cc49740172d407f3fd345d15561655952e98980). This section supersedes earlier pending test/artifact statements above; historical checkpoints remain historical.

- Exact-head [.NET #47982683991](https://github.com/TrentBest/FSM_API/actions/runs/47982683991): all six configured library target frameworks built; .NET 10 suite **518/518 passed**, 0 failed, 0 skipped, 0 warnings, 0 errors. NuGet package artifacts were generated; publication was skipped.
- Exact-head [Pages #47982684467](https://github.com/TrentBest/FSM_API/actions/runs/47982684467): contract, browser syntax/behavior, source-link, DocFX, provenance, Jazz Hands, and artifact-upload checks passed. The deploy path was skipped; this is not a live publication.
- Exact-head [Sith #47982684136](https://github.com/TrentBest/FSM_API/actions/runs/47982684136) completed its evaluator, but the direct branch inventory is still 28 refs. The required exact `development` + `master` pair is not satisfied; do not infer compliance from the evaluator's successful workflow conclusion.

### Current integer mutation contract

Callback-originated Register/replacement, Unregister, and RemoveInstance requests are queued FIFO to the end-of-tick boundary. The active callback handle is marked pending immediately, tick-start siblings may finish, and teardown-callback requests are drained before the runtime exits finalization. Nested updates on the same runtime are rejected. This is callback re-entrancy ordering, not thread safety.

Definition replacement is destructive by design: old handles are detached and destroyed, teardown runs once, and a new definition is installed. Callers create new instances. Numeric state-ID equality is not semantic identity; no implicit handle-preserving rebind or migration is promised.

### Current integer instance movement contract

Integer `MoveInstance(handle, targetFsmID, stateMapping)` is implemented. It transfers a live handle to an explicitly identified destination definition, requires an explicit mapping for the current state, preserves handle/context identity and lifecycle-entry bookkeeping, and commits callback-originated requests at the FIFO mutation boundary. The destination definition's processing group, process rate, and existing cadence phase govern subsequent updates. The runtime revalidates the captured target definition and state mapping at commit; pending removal or threshold unregistration takes precedence.

The accepted cohort model is definition-owned: instances move between compatible definitions rather than carrying per-handle cadence overrides. The earlier per-handle scheduler proposal is superseded by [issue #21](https://github.com/TrentBest/FSM_API). See the [integer transfer contract](Design/FSM_API/INTEGER_INSTANCE_TRANSFER_CONTRACT.md) and its exact-head test evidence.

Still open: full string/integer diagnostic and interaction parity (including [issue #61](https://github.com/TrentBest/FSM_API/issues/61)) and reproducible equivalent-workload performance evidence. Runtime tests execute on .NET 10; other configured target frameworks are compile-validated only. Package version remains 1.0.13. StoryBuilder must retain `canonicalRoute: null` and `readiness: unverified` until authorized deployment and independent live-route observation.

No merge to `master`, release, NuGet publication, Pages deployment, credential change, PR closure, or branch deletion occurred.


## Integer instance-transfer contract audit — 2026-12-08

Historical pre-implementation audit at development commit `94c881907570cece672f427ed4ae1ab01c546f69`. Integer definition transfer has since been implemented. The later cohort decision in issue #21 supersedes the exploratory per-handle scheduling Stage 2 proposal: `ProcessingGroupID`, `ProcessRate`, and cadence remain definition-owned, and instances move between compatible definition cohorts.

The source audit and original design proposal are retained as historical context in [INTEGER_INSTANCE_TRANSFER_CONTRACT.md](Design/FSM_API/INTEGER_INSTANCE_TRANSFER_CONTRACT.md), commit [a2c5647](https://github.com/TrentBest/FSM_API/commit/a2c564787a5445df96a8a6a0bf71004775017a2c), and issue [#37 comment](https://github.com/TrentBest/FSM_API/issues/37#issuecomment-7534731941). They are superseded by the implemented transfer contract and the cohort scheduling decision in issue #21.

## Integer transfer design decision — 2026-12-09

This historical design note originally separated definition transfer from a proposed per-handle scheduler. That second operation is no longer part of the design. The accepted cohort model is recorded in [issue #21](https://github.com/TrentBest/FSM_API/issues/21): move an instance to a compatible destination definition, whose group, process rate, and cadence phase govern subsequent updates.

The earlier source audit is retained as history only; it is superseded by the implemented transfer contract and the cohort scheduling decision. See [INTEGER_INSTANCE_TRANSFER_CONTRACT.md](Design/FSM_API/INTEGER_INSTANCE_TRANSFER_CONTRACT.md).

## Integer definition transfer — initial implementation — 2026-12-09

Stage 1 is now implemented on `development`: integer `MoveInstance` requires an explicit destination definition and state mapping, preserves handle/context identity and existing lifecycle-entry bookkeeping, and commits callback-originated requests at the FIFO mutation boundary. The destination definition's group/rate and existing cadence phase govern later updates. The target definition object is revalidated at commit; stale handles or invalid mappings do not mutate the source. Regression tests cover mapping, failure atomicity, callback-boundary behavior, and unregister ordering.

No separate per-handle scheduler or cadence override is intended. Full diagnostic parity and equivalent-workload performance evidence remain open; validate those gates independently.

## Exact-head integer transfer test result — 2026-12-09

The initial implementation and transfer regression suite at development commit [e8ccff1](https://github.com/TrentBest/FSM_API/commit/e8ccff1f7e495076c8f0fb2f942f62478b145b2b) passed the .NET build/test job in [workflow #48225483771](https://github.com/TrentBest/FSM_API/actions/runs/48225483771): **523 passed, 0 failed, 0 skipped** on .NET 10, with the configured library target-framework build succeeding and zero build warnings/errors. The workflow's documentation-generation stage was still running when this note was added; do not treat the full workflow as complete until that stage concludes.

The earlier test failure was an incorrect expectation: Unregister marks the active handle pending immediately, so a subsequent move request from that same callback is rejected before it can enter the queue. The regression now asserts this existing runtime contract. This is not a runtime defect or a change to unregister ordering.

## Cadence-phase regression and superseding exact-head result — 2026-12-09

Added a regression proving that a transferred handle uses the destination definition's existing cadence-counter phase rather than resetting it. The updated exact implementation/test checkpoint [8024cf6](https://github.com/TrentBest/FSM_API/commit/8024cf64426a783bd6214454c7eaf36adc592faa) passed [.NET workflow #48225984271](https://github.com/TrentBest/FSM_API/actions/runs/48225984271): **524 passed, 0 failed, 0 skipped** on .NET 10; the configured library target-framework build succeeded with zero warnings/errors. This supersedes the earlier 523-test checkpoint. The later documentation-only follow-ups are being validated at their own exact heads.

## Threshold-teardown ordering refinement — 2026-12-09

A further ordering guard now prevents a queued transfer from escaping a source definition after that definition has reached its configured error threshold and has pending unregistration. Transfers into a target definition already pending threshold unregistration are also rejected. This closes the distinction between the ordinary FIFO mutation queue and the runtime's separately drained threshold-teardown list.

The regression `MoveInstance_DoesNotEscapeDefinitionPendingThresholdUnregistration` verifies that a sibling handle cannot move out after the first instance schedules definition-threshold teardown. The callback request may have been accepted into the queue, but the commit guard rejects it and the source definition is then unregistered. Exact-head CI for this refinement is pending.

## Threshold-ordering exact-head validation — 2026-12-09

The threshold-teardown precedence guard and its regression are validated at implementation checkpoint [de0f910](https://github.com/TrentBest/FSM_API/commit/de0f91047ef44870791f066a008dcca35da6cefe). Exact-head [.NET workflow #48227165725](https://github.com/TrentBest/FSM_API/actions/runs/48227165725) passed **525/525 tests**, 0 failed, 0 skipped; the configured library target-framework build succeeded with 0 warnings/errors. This supersedes the prior 524-test result.

The Control Room Pages artifact at [workflow #48227125334](https://github.com/TrentBest/FSM_API/actions/runs/48227125334), source revision `8610ec4b478a5e1dd02b9e502c1ee4bc507b1795`, passed the deployment contract, browser behavior, source-link, DocFX, provenance, and Jazz Hands checks. Its deploy/publication jobs were skipped. The browser transfer station is a teaching model; no live Pages deployment or NuGet publication is claimed.
## Integer handle definition-member compatibility note — 2026-12-09

Stage 1 requires runtime-controlled rebinding of an integer handle's definition. Accordingly, the integer handle's public `Definition` member changed from a `public readonly` field to a public property with an internal setter. Ordinary source reads (`handle.Definition`) remain the same, but the member-kind change is a binary compatibility break for assemblies compiled against the earlier field. This is intentional for the unreleased development line and must be called out in the eventual 2.0 migration notes; do not publish the current 1.0.13 package metadata as if it were a compatible binary replacement. No package version was changed and no package was published.


## Error-accounting contract baseline — 2026-12-09

Added [ERROR_ACCOUNTING_CONTRACT.md](Design/FSM_API/ERROR_ACCOUNTING_CONTRACT.md) to record the source-backed behavior before attempting to normalize the two runtimes. It explicitly documents cumulative (not consecutive) failure counts, shared static thresholds, representation-specific counter ownership and keys, live mutable string getters versus integer snapshots, reset scope, and the distinct deferred-cleanup boundaries. Existing integer tests cover runtime isolation, snapshot semantics, and direct-handle threshold timing; the full requested fault-injection and multi-instance parity matrix remains open. This is a contract/documentation checkpoint, not completion of issue #61 and not a parity claim. Exact-head CI has not yet run for this documentation commit.


## Sibling-instance diagnostic regression — 2026-12-09

Added `DefinitionFailureCount_AccumulatesAcrossDistinctThresholdCrossingInstances`: two different handles from one integer definition each cross an instance threshold of one, the definition failure count reaches two while the definition remains registered at a threshold of three, instance counters clear on removal, and resetting the definition counter does not unregister the definition. Exact-head .NET validation at [#48247003293](https://github.com/TrentBest/FSM_API/actions/runs/48247003293) passed **526/526 tests**, 0 failed, 0 skipped, with 0 build warnings and 0 errors; DocFX generation passed and NuGet publication was skipped. This is focused integer-side coverage, not completion of issue #61 or string/integer parity. The exact-head Pages artifact at the preceding documentation revision [#48246703874](https://github.com/TrentBest/FSM_API/actions/runs/48246703874) passed; the test-only commit did not rebuild Pages. Sith Policy's success conclusion is informational on `development`; direct branch inventory remains 28 refs, so exact branch compliance is not met.


## String diagnostic getter contract regression — 2026-12-09

The string-backed diagnostic getter contract is now explicitly tested by `ErrorCountGetters_ExposeLiveMutableDictionaries_AndResetClearsThemInPlace`: both getters return their live dictionary instances, external mutations alter the stored counts, and global reset clears those same instances in place. Exact-head [.NET workflow #48250612353](https://github.com/TrentBest/FSM_API/actions/runs/48250612353) for [commit 191a158](https://github.com/TrentBest/FSM_API/commit/191a1580ee00a70c5d49050d8b46239fe0cab494) passed **527/527 tests**, 0 failed, 0 skipped, with 0 warnings and 0 errors. This adds explicit contract evidence but does not close issue #61: the cross-representation fault-injection matrix, broader teardown/reset ordering, and full multi-instance parity remain open. NuGet publication and Pages deployment were skipped.


## Cohort scheduling contract correction — 2026-12-09

A review against the Renderer LOD design in [issue #21](https://github.com/TrentBest/FSM_API/issues/21) identified stale design wording that treated per-handle scheduling reassignment as a future Stage 2 feature. That proposal is superseded: the intended model is definition-owned cadence and processing-group cohorts. A live instance changes cohort by transferring to a compatible destination definition; the destination definition's group, process rate, and existing cadence phase govern subsequent updates. No separate per-handle scheduler or cadence override is intended.

The transfer contract, public API contract, and README now state this explicitly. Integer `MoveInstance` validates the active state mapping and destination state; callers remain responsible for broader semantic compatibility of the destination definition. This is a documentation correction to align the stated architecture with the existing implementation and Renderer requirements, not a new runtime feature or a claim of complete 2.0 parity.


## Global diagnostic reset contract regression — 2026-12-09

Corrected the string-backed reset test to match implementation: `FsmApi.Error.Reset()` clears instance and definition counters but does **not** reset the shared threshold configuration. Renamed the test to `Reset_ClearsAllErrorCountsWithoutChangingThresholdConfiguration`, added explicit assertions that thresholds remain at the configured values, and restored prior thresholds in a `finally` block to prevent cross-test contamination. Exact-head .NET test job [#48255810784](https://github.com/TrentBest/FSM_API/actions/runs/48255810784) at [commit 81c5ed8](https://github.com/TrentBest/FSM_API/commit/81c5ed81ba2dffc045bbb7fce0afb4b55f3f6422) passed **527/527 tests**, 0 failed, 0 skipped, 0 build warnings, and 0 errors. Documentation generation and Pages artifact validation for this exact revision are still pending; NuGet publication was skipped. This adds reset-scope evidence but does not close issue #61's cross-representation fault-injection matrix.


## Review update — 2026-12-10: error teardown hardening

Source review identified a string-runtime lifecycle defect: threshold cleanup could mark a registered handle destroyed without removing it from its definition bucket, and a throwing user `Exit` callback could interrupt counter cleanup. Definition teardown could also stop after the first sibling's throwing `Exit` callback.

The implementation now:
- Routes registered threshold-crossing handles through the registry-aware destruction path.
- Preserves standalone-handle error reporting without emitting a misleading unregistered-handle warning.
- Reports teardown callback exceptions while guaranteeing instance-counter cleanup.
- Continues definition teardown across siblings when one `Exit` callback throws.

Exact-head implementation validation at [47be5f98c9d4d2b8f943cb5e2d072e1b30ffe502](https://github.com/TrentBest/FSM_API/commit/47be5f98c9d4d2b8f943cb5e2d072e1b30ffe502):
- [.NET run #48447011160](https://github.com/TrentBest/FSM_API/actions/runs/48447011160): **530 passed, 0 failed, 0 skipped**; all six configured library target frameworks compiled; 0 build warnings and 0 errors; DocFX generation succeeded; NuGet package artifact generation succeeded; publication skipped.
- [Pages artifact run #48447011470](https://github.com/TrentBest/FSM_API/actions/runs/48447011470): workflow contract, interactive JavaScript, behavior tests, source links, DocFX, provenance, Jazz Hands checks/stamping, and artifact upload succeeded. Deployment skipped.

The focused regression tests are `InstanceThresholdTeardown_RemovesRegisteredHandleWhenExitThrows`, `DefinitionTeardown_ContinuesDestroyingSiblingsWhenExitThrows`, and `DefinitionFailureCount_AccumulatesAcrossDistinctStringHandleThresholdCrossings`. The API traceability and [error-accounting contract](Design/FSM_API/ERROR_ACCOUNTING_CONTRACT.md) now identify these behaviors and tests.

**Remaining release gates:** issue #61 remains open for the full cross-representation fault-injection matrix, direct-versus-scheduled lifecycle traces, and diagnostic parity decisions. Issue #37 remains open for the broader 2.0 capability inventory, identity/serialization/compiler contracts, consumer compatibility, and equivalent-workload performance evidence. The live branch inventory remains 28 refs, not the required two; cleanup remains owner-controlled. Package version remains 1.0.13. No merge, publication, deployment, branch deletion, or credential change occurred.


## Review update — 2026-12-10: state-update error accounting parity

A further cross-runtime audit found that string-backed `FSM.Step` caught `OnUpdate` exceptions as generic diagnostics, bypassing instance counters and thresholds even when a live handle owned the step. The integer-backed runtime already routes live-handle update callback failures through its runtime-owned instance error reporter.

The string-backed path now routes live-handle `OnUpdate` exceptions through `FsmApi.Error.InvokeInstanceError`. A threshold crossing marks the handle pending immediately, blocks subsequent update/manual-transition work, and queues structural removal. Direct handle updates wait for the deferred queue; scheduled `Interaction.Update` drains it at the tick boundary. Definition-only `FSM.Step` calls without an owning handle remain diagnostic-only.

Regression tests:
- `DirectHandleUpdate_UpdateFailure_QueuesThresholdCleanupAndStopsLaterCallbacks`
- `InteractionUpdate_UpdateFailure_DrainsThresholdCleanupAtTickBoundary`
- The prior teardown tests continue to prove registry/counter cleanup after throwing `Exit` callbacks and sibling continuation.

Exact-head [.NET run #48448059030](https://github.com/TrentBest/FSM_API/actions/runs/48448059030) at [commit 8b606a910696a18d9bd6fe704d6220ad2cb7f592](https://github.com/TrentBest/FSM_API/commit/8b606a910696a18d9bd6fe704d6220ad2cb7f592) passed **532/532 tests**, 0 failed, 0 skipped; all six configured target frameworks compiled with 0 warnings and 0 errors. NuGet artifact generation succeeded; publication was skipped. The implementation/test revision [8b606a910696a18d9bd6fe704d6220ad2cb7f592](https://github.com/TrentBest/FSM_API/commit/8b606a910696a18d9bd6fe704d6220ad2cb7f592) passed 532/532 tests in [.NET run #48448059030](https://github.com/TrentBest/FSM_API/actions/runs/48448059030). The final evidence/readiness revision [703f5792232e3557a764abef07b6ab7d8af7a3a2](https://github.com/TrentBest/FSM_API/commit/703f5792232e3557a764abef07b6ab7d8af7a3a2) also passed 532/532 tests in [.NET run #48448588958](https://github.com/TrentBest/FSM_API/actions/runs/48448588958) and the complete [Pages artifact run #48448589302](https://github.com/TrentBest/FSM_API/actions/runs/48448589302), including contract, browser behavior, source-link, DocFX, provenance, Jazz Hands, and upload checks. NuGet publication and Pages deployment were skipped.

The string and integer runtimes now have focused coverage for update callback failure, threshold cleanup timing, multi-instance definition accounting, and teardown exceptions. This is still not complete parity: transition-condition and transition-Exit failures are diagnostic-only in both runtimes, and issue #61's full fault-injection matrix, reset/teardown ordering, and equivalent direct/scheduled traces remain open. Issue #37 remains open for the broader capability, identity/serialization/compiler, consumer compatibility, and performance evidence gates.

The live branch inventory remains 28 refs rather than exactly `development` + `master`; surplus-branch cleanup remains owner-controlled. Package version remains 1.0.13. No merge to `master`, NuGet publication, Pages deployment, credential change, PR closure, or branch deletion occurred.


## Review update — 2026-12-10: reset/teardown ordering

Paired string and integer regressions now characterize the ordering when a caller resets diagnostics after a threshold crossing but before deferred/runtime-owned removal:
- String global reset clears both counter dictionaries but does not cancel queued teardown; the handle is still removed when the deferred queue drains, and the deferred definition failure is recorded after the reset.
- Integer per-instance reset clears that counter but does not cancel the runtime's pending removal; the owning runtime still destroys the handle at its next update boundary while definition-level accounting remains independent.

The public XML docs for `FsmApi.Error.Reset()`, the source-backed error-accounting contract, and API traceability now state this explicitly.

Exact-head [.NET run #48449117573](https://github.com/TrentBest/FSM_API/actions/runs/48449117573) at [commit 9aab36814ac6cb782a89abffbfeb2a9d6bfc72fb](https://github.com/TrentBest/FSM_API/commit/9aab36814ac6cb782a89abffbfeb2a9d6bfc72fb) passed **534/534 tests**, 0 failed, 0 skipped, with all six configured target frameworks compiled and 0 warnings/errors. NuGet publication was skipped. Pages artifact validation for this new documentation revision is pending.

Issue #61 remains open for the full callback fault-injection matrix, direct-versus-scheduled trace parity beyond the covered update/teardown paths, and complete sibling/reset/teardown combinations. Issue #37 remains open for the broader 2.0 capability, identity/serialization/compiler, consumer compatibility, and equivalent-workload performance gates. The branch inventory and publication restrictions remain unchanged.


## Current validated checkpoint — 2026-12-19

Implementation/test head: [`c2ff237c84701b0780ef51e6315d0c058f971de4`](https://github.com/TrentBest/FSM_API/commit/c2ff237c84701b0780ef51e6315d0c058f971de4).

- [.NET workflow #50416558782](https://github.com/TrentBest/FSM_API/actions/runs/50416558782) passed **561/561 tests**, 0 failed, 0 skipped. The .NET 10 test/build job, configured library target-framework builds, deterministic atlas generation/verification, package artifact generation, and documentation generation succeeded.
- The four integer-backed context-invalidated-then-thrown regressions now cover initial Enter, Update, transition guard, and Exit, paired with the existing string-runtime cases. This closes that specifically identified coverage gap; it does not complete the cross-runtime diagnostic/lifecycle parity matrix.
- [Sith Policy #50416558785](https://github.com/TrentBest/FSM_API/actions/runs/50416558785) completed its evaluator but reports non-compliance while surplus branch refs remain. The two-branch target remains exactly `development` and `master`; owner-controlled branch cleanup is still outstanding.
- NuGet package artifact generation is not a release: publication was skipped. Pages deployment was not performed. No public Pages deployment, merge to `master`, or branch deletion occurred.

Issue #61 remains open for direct-versus-scheduled lifecycle traces, expanded teardown and sibling failure ordering, diagnostic event ordering, and intentional representation-specific contract decisions. Broader 2.0 readiness gates in issue #37 also remain separate from this test checkpoint.

## Current validated implementation checkpoint — 2026-12-19 (integer teardown)

Implementation/test head: [676c2d1750ddef2fbfb3a6996873374ad5e9035f](https://github.com/TrentBest/FSM_API/commit/676c2d1750ddef2fbfb3a6996873374ad5e9035f).

- [.NET workflow #50429331622](https://github.com/TrentBest/FSM_API/actions/runs/50429331622) passed **563/563 tests**, 0 failed, 0 skipped. The .NET 10 build/test step reported 0 warnings/errors; cartographer build, deterministic atlas generation/verification, and NuGet artifact packing succeeded.
- Added integer-backed sibling teardown and numeric definition-ID reuse regressions. Throwing Exit remains diagnostic-only while sibling destruction continues; unregister clears definition counters before a replacement definition reuses the same ID.
- This is a focused test/evidence increment, not a runtime source change or completion of issue #61.

Branch reconciliation remains owner-controlled; the exact-two-branch policy is not yet satisfied. NuGet publication and public Pages deployment were not performed. The master branch remains untouched.

## Current validated implementation checkpoint — 2026-12-19 (diagnostic ordering)

Implementation/test head: [e9c4cb2a1ef109c9b58c931b7234afaf7767ab9c](https://github.com/TrentBest/FSM_API/commit/e9c4cb2a1ef109c9b58c931b7234afaf7767ab9c).

- [.NET workflow #50429600858](https://github.com/TrentBest/FSM_API/actions/runs/50429600858) passed **564/564 tests**, 0 failed, 0 skipped. The .NET 10 build/test step reported 0 warnings/errors; cartographer/atlas generation and NuGet artifact packing succeeded.
- Scheduled integer threshold failure now has an explicit diagnostic-order regression spanning instance accounting, definition accounting, threshold scheduling, and a throwing teardown Exit. It verifies original exception identity and final cleanup.
- Integer sibling teardown resilience and numeric definition-ID reuse are also covered at this checkpoint.

This is a validated test increment, not a runtime source change or full issue #61 sign-off. Exact-two-branch compliance remains blocked by surplus refs. NuGet publication and public Pages deployment were not performed; master remains untouched.

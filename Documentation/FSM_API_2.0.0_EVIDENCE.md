# FSM_API 2.0.0 — Current Evidence Ledger

**Assessment date:** 2026-12-09 (local; latest workflow records are UTC 2026-12-10)  
**Historical source checkpoint:** `development` at [`900e0960297cf4faec05812e5c68e2a811d9ca92`](https://github.com/TrentBest/FSM_API/commit/900e0960297cf4faec05812e5c68e2a811d9ca92); superseded by the 2026-12-07 review below (documentation and source-link correction after implementation checkpoint `04aa16a4410c0d4a9974ca63676fca14c2c063eb`)  
**Assessment type:** source and workflow evidence snapshot; not a release-readiness approval.

## Executive status

There is **no current weighted readiness percentage**. The former 42% figure was a pre-migration estimate dated 2026-11-13. Its workstream percentages were not recalculated against the current API, integer runtime, test suite, documentation, or branch inventory. The README now labels that number historical rather than presenting it as current progress.

FSM_API 2.0 has a defined public facade and two runtime representations, but the release contract is not complete. The key remaining engineering proof is observable string/integer parity, including lifecycle, scheduling, mutation, error behavior, and identity. Performance and release-governance evidence are also incomplete.

## Current implementation contract

The current public contract is documented in [FSM_API_2.0.0_PUBLIC_API_CONTRACT.md](FSM_API_2.0.0_PUBLIC_API_CONTRACT.md), with member-level mapping in [API_TRACEABILITY_2.0.0.md](API_TRACEABILITY_2.0.0.md).

- `FsmApi` is the 2.0 development entry-point type. The established `TheSingularityWorkshop.FSM_API` namespace and concise `FSM_API.FsmApi` facade are retained; the repository and NuGet package ID are unchanged.
- The facade exposes Create, Interact, Transfer, and Error modules. The established namespace uses `Interaction`; the concise namespace uses `Interact`.
- String-backed and integer-backed execution are separate runtime representations with independent registries/identity. Definition conversion is explicit through Transfer; it is not live-instance migration.
- The concise facade does **not** expose complete parity: the contract records missing integer equivalents for several string-only mutation/group operations, no general explicit-transition request, and no pause/resume surface. Error-counter ownership, reset scope, and threshold-cleanup scheduling also differ.
- The integer runtime uses direct-indexed arrays. The maximum supported array index (`FSM.MaximumSupportedArrayIndex = 1,048,575`) and bounded growth correction are now selectively integrated into `development`; PR #57 remains open/draft as a review record.
- Three scheduler parity tests from PR #58 are now selectively integrated into `development`. They cover rates -1, 0, and 2; processing-group isolation; and independent counters for rates 2 and 3.

These statements describe the current contract and identified candidate work; they do not imply full parity or release readiness.

## Exact revision and CI evidence

### Current development base

- Implementation checkpoint: `development` at `04aa16a4410c0d4a9974ca63676fca14c2c063eb`; this includes the integer capacity/scheduler ports and the Behavior Control Room/cinematic Pages source.
- Exact-head [.NET run #47696571550](https://github.com/TrentBest/FSM_API/actions/runs/47696571550) completed successfully on `a81fa5203c998b69e449ae3dcc8dfd04b2ccc028`: all six configured target frameworks compiled; the .NET 10 suite passed **505/505**, with **0 warnings and 0 errors**. Package/DLL artifacts were uploaded; NuGet publication was skipped.
- Exact-head [Pages run #47696571961](https://github.com/TrentBest/FSM_API/actions/runs/47696571961) completed successfully on the same SHA. Workflow-contract validation, browser-experience JavaScript checks, behavior tests, source-link validation, DocFX generation, exact provenance stamping, Jazz Hands tests/stamping, and artifact upload passed. The `github-pages` artifact is 68,598,129 bytes with SHA-256 `7cc1a16548e68bde3e1060d7adf40784c3757f07c68bf3fd5d7dea0914b57d0b`. Sith inventory evaluation [#47696571413](https://github.com/TrentBest/FSM_API/actions/runs/47696571413) completed; the live repository inventory remains **34 refs** (32 surplus beyond `development` + `master`). The deployment and NuGet publication jobs were skipped. This is an artifact/build validation, not a deployment or release.
- The latest live branch listing contains 34 branches. The standalone Sith Policy workflow is informational during development. Pages publication is separately gated to a manual dispatch on `development` with `deploy: true`, a successful artifact build, and a live branch query that requires exactly `development` and `master`. The live inventory currently has 34 refs, so that gate fails closed.

### Integer capacity safety — draft PR #57

[PR #57](https://github.com/TrentBest/FSM_API/pull/57) remains open/draft. Its focused source/test changes were selectively ported to `development` in commits `adedcf0e`, `61722aa9`, and `2c5ea30c`. It:
- defines the supported direct-indexed FSM/state ID range as `0..1,048,575`;
- rejects over-limit IDs before calculating `ID + 1`;
- clamps capacity doubling to the supported maximum;
- adds boundary, sparse-ID, and `int.MaxValue` regression tests.

Exact-head evidence: [.NET run #47689450165](https://github.com/TrentBest/FSM_API/actions/runs/47689450165) and [Pages artifact run #47689450341](https://github.com/TrentBest/FSM_API/actions/runs/47689450341). The .NET workflow completed successfully: all configured library target frameworks built, the .NET 10 test suite reported **500 passed, 0 failed, 0 skipped**, and the build reported **0 warnings and 0 errors**. Package and DLL artifacts were uploaded; NuGet publication was skipped. Codecov reports **71.43% patch coverage**, with four changed lines not fully covered across the integer FSM/runtime files; this remains a review item even though the tests and build pass. The Pages artifact validated successfully; its deployment job was skipped. The focused changes are now selectively integrated into `development`; PR #57 remains draft/open as a review record. The combined development test result is pending.

### Scheduler parity — draft PR #58

[PR #58](https://github.com/TrentBest/FSM_API/pull/58) remains open/draft; its scheduler parity tests were selectively ported to `development` in commit `9342c31d`. Exact candidate-head [.NET run #47689379296](https://github.com/TrentBest/FSM_API/actions/runs/47689379296) passed **499/499**, 0 warnings, and 0 errors. This is candidate-branch evidence, not proof that all scheduler semantics are at parity; the combined development run remains queued.

### Behavior Control Room and cinematic arrival — draft PRs #53/#54

- [PR #53 — Behavior Control Room](https://github.com/TrentBest/FSM_API/pull/53) adds browser teaching models for lifecycle, forced transition, shared definitions/instances, and evidence inspection.
- [PR #54 — cinematic arrival](https://github.com/TrentBest/FSM_API/pull/54) adds a five-beat, user-paced, silent, caption-complete, skippable/replayable arrival with reduced-motion support.

The exact-head .NET and Pages runs for PR #53 passed ([.NET #47625150813](https://github.com/TrentBest/FSM_API/actions/runs/47625150813), [Pages #47625151075](https://github.com/TrentBest/FSM_API/actions/runs/47625151075)); the stacked PR #54 Pages run also passed ([#47625189812](https://github.com/TrentBest/FSM_API/actions/runs/47625189812)). Their source is now selectively integrated into `development`; the current integrated Pages run remains pending. Artifact generation is verified on the original PR heads; deployment was skipped. The browser demonstrations are explicitly teaching models, **not** the C# runtime executing in the browser, not benchmark evidence, and not proof of a live deployed route. Both PRs remain draft/open as review records.

## Target frameworks and package boundary

The library project currently targets:

`net10.0;net6.0;netcoreapp3.1;netstandard2.1;netstandard2.0;net47`

The CI solution build compiles the configured target frameworks, while the automated NUnit suite runs only on `net10.0`. Therefore:
- compile compatibility is exercised across the configured target matrix by the solution build;
- runtime behavior is currently tested on .NET 10 only;
- older target frameworks must not be described as independently runtime-tested or as receiving current vendor servicing;
- the project package version remains `1.0.13`; this is the development project metadata, not authorization to publish the 2.0 API as 1.0.13 or to publish any package.

## Workstream assessment

| Workstream | Evidence-backed status | Remaining proof |
|---|---|---|
| Create / public facade | Core entry point and module facades are implemented and documented | Full public member-to-source/test/example traceability; compatibility and identity edge cases |
| Interact / lifecycle | String and integer runtimes expose meaningful lifecycle and scheduling behavior | Equivalent observable traces for every supported operation; missing facade equivalents or explicit documented differences |
| Transfer | Explicit definition compile/decompile bridge and deterministic mapping tests exist | Persisted/reconstructed identity contract, versioning, and broader invalid-definition behavior |
| Error / diagnostics | Shared threshold configuration and representation-specific counters exist | Resolve/document counter ownership, reset scope, cleanup timing, exception + invalidation interactions, and parity |
| Integer storage safety | Bounded direct-array capacity correction is validated on draft PR #57 | Integrate only after review; test memory/resource behavior at sparse and maximum IDs |
| Scheduler | Focused parity tests validated on draft PR #58 | Broader cadence, ordering, group mutation, re-entrancy, and cross-runtime trace matrix |
| Framework compatibility | All configured target frameworks are included in the solution build | Runtime test lanes beyond .NET 10 if the support claim requires them |
| Performance | No current equivalent, reproducible benchmark suite is accepted as 2.0 release evidence | Matched workloads, environment, warm-up, allocation/throughput/latency reporting, reproducible baseline |
| Documentation / learning | Public contract, traceability inventory, theory, user guides, diagrams, DocFX and Pages artifact pipelines exist | Full API-member audit; examples compile; docs reflect current source; learning path and visuals are checked against tests |
| Branch / release governance | Manual publication gates exist; branch inventory is observable | Reconcile candidate/history branches to exactly `development` + `master`; review branch protections; owner approval for any publication |

## Live branch inventory — 2026-12-06

GitHub returned **34 branches**: the two canonical refs plus **32 surplus refs**. The branch endpoint reported `protected: false` for every returned ref, including `development` and `master`. A prior rulesets read returned no visible repository rulesets. Treat this as a branch-safety concern: do not assume the canonical refs are protected merely because workflows contain policy checks.

Canonical refs:
- `development` — `3bc99debcb84ccd2fef89bce456db7676d3d83ca`
- `master` — `b7f7f978e51309f7d5f4f1b7c87f971aab064752`

Surplus refs, retained for owner-controlled reconciliation:
- `AddingUnitTests`
- `HireMeFSMDemo`
- `RefactoringToHashBacking`
- `WindowsFormsEditor`
- `benchmark-contract-docs`
- `chore/quiet-test-xml-doc-warnings`
- `docs/benchmarking`
- `docs/fsm-api-theory-and-living-svg`
- `docs/readme-standard`
- `experience/control-room-pages` — draft PR #53
- `experience/fsm-api-cinematic-arrival` — draft PR #54, stacked on #53
- `feature/fsm-api-2.0-next`
- `feature/fsm-api-2.0-registry`
- `feature/fsm-api-2.0-work`
- `feature/fsm-api-2.0`
- `feature/fsm-api-evidence-experience`
- `feature/fsm-api-pages-experience`
- `feature/fsm-api-pages-lab`
- `feature/integer-backed-runtime`
- `feature/net10-validation-lane`
- `fix/context-validity-execution-gate`
- `fix/docfx-static-assets-and-source-links` — superseded by the identical source-link blob on development; PR #60 closed, branch retained for owner cleanup
- `fix/integer-array-capacity-boundary`
- `fix/integer-array-capacity-current` — draft PR #57
- `fix/integer-backed-array-capacity-boundary`
- `fix/integer-definition-reregistration`
- `fix/manual-any-state-evaluation`
- `fix/pages-jazz-hands-docfx-fragment`
- `fix/sith-policy-fail-closed`
- `test/integer-scheduler-parity`
- `test/integer-scheduler-parity-current` — draft PR #58
- `test/integer-scheduler-parity-development`
- `master` and `development` are the two canonical refs and are excluded from this surplus list.

No branch was deleted, merged, or rewritten during this assessment. A fresh open-PR inventory found **22 open pull requests** whose head branches must be preserved while those PRs remain open: #18, #20, #22, #23, #25, #39, #40, #41, #42, #43, #44, #46, #48, #49, #51, #52, #53, #54, #55, #56, #57, and #58. PR #54 is stacked on #53; PR #43 is stacked on #42.

The **10 surplus refs without an open PR head** are: `AddingUnitTests`, `HireMeFSMDemo`, `RefactoringToHashBacking`, `WindowsFormsEditor`, `feature/fsm-api-2.0-next`, `feature/fsm-api-2.0-registry`, `feature/fsm-api-2.0-work`, `feature/integer-backed-runtime`, and `fix/context-validity-execution-gate`, and `fix/docfx-static-assets-and-source-links`. Six are now ready for your manual deletion review (`HireMeFSMDemo`, `feature/integer-backed-runtime`, `feature/fsm-api-2.0-next`, `feature/fsm-api-2.0-registry`, and `feature/fsm-api-2.0-work`, and `fix/docfx-static-assets-and-source-links`); four remain preserved for source review (`AddingUnitTests`, `RefactoringToHashBacking`, `WindowsFormsEditor`, and `fix/context-validity-execution-gate`). See the exact comparison table below.

## Release gates still open

1. Complete source-backed string/integer feature inventory and equivalent observable trace matrix.
2. Resolve or explicitly preserve the known Error/diagnostic semantic differences.
3. Complete deterministic identity, reverse mapping, persistence, and versioning decisions.
4. Produce reproducible equivalent performance evidence; do not claim speedups from historical measurements without a matched current workload.
5. Complete the public API/member documentation audit and compile examples against the intended 2.0 surface.
6. Reconcile branches and establish appropriate protection for canonical refs.
7. Obtain explicit owner approval before merge to `master`, release, NuGet publication, or Pages deployment.

## Authority and safety

This ledger is an evidence snapshot, not a release candidate declaration. PRs #53, #54, #57, and #58 remain draft. No merge, `master` update, NuGet publication, Pages deployment, secret/credential change, or branch deletion is authorized or performed by this document.


### Branch disposition from exact compare review — 2026-12-06

The current live inventory has 22 distinct open-PR head branches and 10 surplus refs with no open PR head. All 22 PR refs remain preserved. PR #54 is stacked on #53; PR #43 is stacked on #42.

**Ready for your manual deletion review (5 refs):**

| Branch | Exact comparison / unique content | Why it is safe to retire |
|---|---|---|
| `HireMeFSMDemo` | 1 ahead / 994 behind; only `.github/workflows/dotnet.yml` differs | Its sole unique change disables the old automatic NuGet and downstream DLL-push jobs with `&& false`. The current development workflow has a more explicit manual publication gate and no such DLL-push jobs. No open PR references it. |
| `feature/integer-backed-runtime` | 1 ahead / 783 behind; only `FSM_API/FSM_API.csproj` and `Tests/IncrementalVersionTests.cs` differ | The unique commit changes package metadata to 1.0.15 and adds a self-equality version-marker test. It adds no unique runtime implementation and conflicts with the current 1.0.13 development package metadata. No open PR references it. |
| `feature/fsm-api-2.0-next` | Compared with `feature/fsm-api-2.0`: 1 ahead / 70 behind; only `.github/workflows/dotnet.yml` differs | The 24 implementation/test commits are already represented in the still-open PR #18 source branch; the only unique commit is the old workflow-only publication-disable edit. No open PR references this branch. |
| `feature/fsm-api-2.0-registry` | Compared with `feature/fsm-api-2.0`: 1 ahead / 70 behind; only `.github/workflows/dotnet.yml` differs | Same redundant implementation snapshot and workflow-only delta as the `next` branch. No open PR references this branch. |
| `feature/fsm-api-2.0-work` | Compared with `feature/fsm-api-2.0`: 1 ahead / 70 behind; only `.github/workflows/dotnet.yml` differs | Same redundant implementation snapshot and workflow-only delta as the `next` and `registry` branches. No open PR references this branch. |

These are **recommendations for your manual branch cleanup**, not a deletion action. I have not deleted, rewritten, or merged any branch.

**Keep for further reconciliation (4 refs without open PR heads):**
- `AddingUnitTests` — 2 unique commits; changes include FSM interaction/internal code, test-project configuration, and state tests.
- `RefactoringToHashBacking` — 2 unique commits; changes FSM, handle, state, transition, interaction, and context code.
- `WindowsFormsEditor` — 2 unique commits; a distinct Windows Forms editor project and resources. Decide whether it remains a separate historical/tooling artifact.
- `fix/context-validity-execution-gate` — 17 unique commits; changes runtime/context validity behavior and regression tests. Review and selectively port or explicitly supersede before retiring.

The exact live branch inventory remains 34 refs: 2 canonical refs and 32 surplus refs. This review identifies five manual deletion candidates, not a blanket cleanup of all surplus refs.


## Integrated development follow-up — 2026-12-06

The source checkpoint above pins the integrated implementation; subsequent commits in this checkpoint are documentation and Pages-presentation updates only. The current evidence status is deliberately conservative:

- The combined .NET run [#47695918896](https://github.com/TrentBest/FSM_API/actions/runs/47695918896) is queued.
- The Pages artifact run [#47695919206](https://github.com/TrentBest/FSM_API/actions/runs/47695919206) is pending.
- The Sith evaluator run [#47695918716](https://github.com/TrentBest/FSM_API/actions/runs/47695918716) is pending.
- Earlier 500/500 and 499/499 test totals belong to the separate PR #57 and #58 candidate heads; they are not combined development results.
- The Pages deployment job is not dispatched. If dispatched with `deploy: true`, its live Sith gate would reject the current 34-ref inventory.

The StoryBuilder destination register contains `fsm-api-behavior-laboratory` / **FSM_API — Behavior Control Room**. StoryBuilder has been notified that the source is now on development, while `canonicalRoute: null` and `readiness: unverified` remain correct until a separately authorized deployment and live-route observation.

No merge to `master`, NuGet publication, release, Pages deployment, credential change, or branch deletion occurred.


### Still-unintegrated runtime mutation slice

The current `IntegerBacked.FSMRuntime` source has no tick-boundary pending-registration or pending-move queues, no integer `MoveInstance`, and no per-handle runtime operation scope. `Register` / `Unregister` still perform synchronous definition/instance teardown; callback-originated replacement can therefore invoke `OnExit` within the caller's update stack rather than at a documented tick boundary. Do not claim integer/string mutation parity or preserved handle identity on replacement.

Draft [PR #42](https://github.com/TrentBest/FSM_API/pull/42) contains a broader candidate for tick-boundary replacement, handle-preserving rebinding, integer movement, and re-entrancy guards. It is substantially behind current development and also carries stale documentation/Pages workflow changes. It is a design/test source only; no wholesale merge is planned. The next implementation slice is to isolate and validate the integer runtime mutation contract on the current development base.


## Latest exact-head validation — 2026-12-06

The documentation-only source checkpoint `a81fa5203c998b69e449ae3dcc8dfd04b2ccc028` is now validated as follows:

- [.NET workflow #47696571550](https://github.com/TrentBest/FSM_API/actions/runs/47696571550): six configured target frameworks compiled; .NET 10 tests **505 passed, 0 failed, 0 skipped**; build **0 warnings, 0 errors**. Package and DLL artifacts were uploaded, but NuGet publication was skipped. The project/package metadata remains `1.0.13`; this is not a release.
- [Pages workflow #47696571961](https://github.com/TrentBest/FSM_API/actions/runs/47696571961): browser behavior and workflow-contract checks, source-link validation, DocFX generation, exact build provenance, Jazz Hands stamping tests, and `github-pages` artifact upload all passed. Artifact SHA-256: `7cc1a16548e68bde3e1060d7adf40784c3757f07c68bf3fd5d7dea0914b57d0b`. The deployment job was skipped.
- [Sith workflow #47696571413](https://github.com/TrentBest/FSM_API/actions/runs/47696571413) completed its inventory evaluation. The live repository still has 34 refs; the exact-two-branch publication condition is not met. No branch was deleted.

The Control Room and cinematic are integrated on `development`; PRs #53/#54 remain open/draft review records, not merged PRs. The browser stations remain illustrative teaching models, not execution of the .NET runtime or benchmark evidence. The StoryBuilder destination remains unverified with no canonical route until a separately authorized deployment and live-route observation. No merge, deployment, release, NuGet publication, `master` update, credential change, or branch deletion occurred.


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
- `fix/docfx-static-assets-and-source-links` — PR #60 was closed as superseded after confirming its changed file blob is identical to development; branch retained for owner cleanup

These are recommendations for owner-controlled cleanup, not deleted branches. The exact-two-branch publication gate remains closed until the repository contains only `development` and `master`. Open PR branches are deliberately excluded from this surplus list.

## Latest exact-head validation — source-link correction integrated (2026-12-06)

**Exact development head:** [`900e0960297cf4faec05812e5c68e2a811d9ca92`](https://github.com/TrentBest/FSM_API/commit/900e0960297cf4faec05812e5c68e2a811d9ca92).

- [.NET workflow #47701931086](https://github.com/TrentBest/FSM_API/actions/runs/47701931086) passed: six configured target frameworks compiled; .NET 10 tests **505 passed, 0 failed, 0 skipped**; build **0 warnings, 0 errors**. NuGet/DLL artifacts were generated and uploaded; NuGet publication was skipped.
- [Pages workflow #47701931366](https://github.com/TrentBest/FSM_API/actions/runs/47701931366) passed: browser behavior tests, workflow contract, source-link validation, DocFX, provenance, Jazz Hands, and artifact upload. The DocFX output contains **zero `InvalidFileLink` warnings**. Artifact size: 68,602,924 bytes; SHA-256 `05bfc48bd058e8acf77661d2145272bb49d0d00b54cd74924ab283115f169a2a`. Deployment was skipped.
- [Sith inventory workflow #47701931141](https://github.com/TrentBest/FSM_API/actions/runs/47701931141) completed its read-only evaluation. The repository has **34 refs**, so it remains non-compliant with the exact-two-branch rule. Nine surplus branches without an open PR head reference are listed in the branch inventory section; no branches were deleted.

This exact-head validation supersedes the earlier `a81fa520...` checkpoint for the integrated development tree. It still does not establish complete string/integer parity, benchmark parity, package publication, Pages deployment, or a live public route.


## Live development checkpoint — 2026-12-06 (supersedes prior exact-head status)

**Exact development head:** [`73e6b6c20a98d7357c1abdaf82ca6b312f7dd208`](https://github.com/TrentBest/FSM_API/commit/73e6b6c20a98d7357c1abdaf82ca6b312f7dd208).

- [.NET workflow #47702907979](https://github.com/TrentBest/FSM_API/actions/runs/47702907979): completed successfully. The configured library target frameworks built; the .NET 10 test suite passed. Package artifacts were generated; NuGet publication was skipped.
- [Pages workflow #47702908174](https://github.com/TrentBest/FSM_API/actions/runs/47702908174): DocFX/site generation and validation completed successfully. The exact-two-branch publication gate and deployment job were skipped for this push event. This is artifact validation, not deployment or live-route verification.
- [Sith workflow #47702907891](https://github.com/TrentBest/FSM_API/actions/runs/47702907891): completed successfully as a policy evaluation. The live branch inventory is **34 refs** (2 canonical + 32 surplus); exact-two-branch compliance is not met.
- The current runtime still has synchronous definition replacement/unregistration. It has no integer `MoveInstance`, no queued tick-boundary registration/move path, and no handle-preserving replacement. The documented mutation-parity gap remains open.
- PR #42 remains draft and diverged: current `development` is 140 commits behind its head and the PR head is 106 commits behind current development. Its 27-file candidate is not a safe wholesale integration; isolate changes on the current base and retain the current development-only workflow/docs.
- The Control Room and cinematic Pages source are present on development. Browser stations are explanatory models, not execution of the .NET runtime or benchmark evidence. StoryBuilder canonical route remains unverified pending separately authorized deployment and live observation.

No merge to `master`, NuGet publication, release, Pages deployment, credential change, or branch deletion occurred.


## Review update — 2026-12-07 (supersedes the earlier live-status snapshot)

**Current development HEAD:** [`aaf39789bbbe55b9cd1707404baec5139d9cc309`](https://github.com/TrentBest/FSM_API/commit/aaf39789bbbe55b9cd1707404baec5139d9cc309).

### Exact-revision validation

- [.NET run #47720477073](https://github.com/TrentBest/FSM_API/actions/runs/47720477073) completed successfully on the exact current HEAD. The .NET 10 build/test step, package artifact generation, DLL/NuGet artifact uploads, and DocFX documentation build all succeeded. The workflow's `publish_nuget` job was skipped. This record does not claim a test count because the available job summary does not expose one.
- [Pages run #47720427383](https://github.com/TrentBest/FSM_API/actions/runs/47720427383) completed successfully on the immediate parent revision `64522d312c9faae2851fea8166698f7a2a82483b`. It passed Pages workflow-contract validation, browser JavaScript syntax and behavior tests, source-link validation, DocFX generation, exact build-provenance stamping, Jazz Hands tests/stamping, and artifact upload. It is **not** an exact-HEAD Pages run: the current HEAD's final change is in `Tests/IntegerBacked/IntegerParityTests.cs`, which is outside the Pages workflow's path filters.
- [Sith Policy run #47720477006](https://github.com/TrentBest/FSM_API/actions/runs/47720477006) completed its inventory evaluation successfully on the exact current HEAD. A successful workflow execution is not the same as compliance: the live branch inventory returned **34 refs** at the latest refresh, so the policy result is **NON-COMPLIANT** (exactly `development` and `master` are required). The workflow is informational during development; publication remains blocked by the separate Pages dispatch gate.
- No deployment or NuGet publication was performed. The Pages deployment and NuGet publication jobs were skipped.

### Current branch inventory

The live GitHub branch endpoint returned **34 refs**: `development`, `master`, and 32 surplus branches. No branches were deleted. Five branches remain candidates for owner-controlled deletion review: `HireMeFSMDemo`, `feature/integer-backed-runtime`, `feature/fsm-api-2.0-next`, `feature/fsm-api-2.0-registry`, and `feature/fsm-api-2.0-work`. Retain `AddingUnitTests`, `RefactoringToHashBacking`, `WindowsFormsEditor`, `fix/context-validity-execution-gate`, and `fix/docfx-static-assets-and-source-links` for further review; open-PR head branches remain preserved.

### Definition replacement candidate review

PR [#42](https://github.com/TrentBest/FSM_API/pull/42) remains open/draft and is **not** safe to merge or port wholesale. Its current head is 140 commits ahead and 118 behind `development`; it overlaps current runtime, tests, Pages workflow, README, and readiness/evidence documentation. Its tick-boundary, deferred registration, lifecycle, and integer `MoveInstance` work remain valuable review targets, but each behavior must be isolated and revalidated against the current bounded-array contract, scheduler parity tests, and manual Pages publication gate before integration.

The current evidence status remains **not release-ready**. Weighted readiness remains **not scored**. The Pages experience has a validated artifact on the immediate parent revision, not a live-route verification or deployment.


### Live inventory correction — 2026-12-07

A subsequent live refresh found **34 branches** (32 surplus), not 33. Of the 32 surplus refs, 22 are heads of open PRs and remain preserved for review. Ten have no open PR head:
- **Manual deletion review candidates (five):** `HireMeFSMDemo`, `feature/integer-backed-runtime`, `feature/fsm-api-2.0-next`, `feature/fsm-api-2.0-registry`, `feature/fsm-api-2.0-work`.
- **Retain for source review (five):** `AddingUnitTests`, `RefactoringToHashBacking`, `WindowsFormsEditor`, `fix/context-validity-execution-gate`, `fix/docfx-static-assets-and-source-links`.

This is a point-in-time inventory. No branch was deleted. The standalone Sith workflow completed its evaluation successfully, but its evaluated policy state is still NON-COMPLIANT because 34 is not exactly two.

The latest exact-current-HEAD Pages artifact run is [#47721305429](https://github.com/TrentBest/FSM_API/actions/runs/47721305429) on `a45cfb5fbec072289e7a9c78bb4c00dbabd7dcee`; all Pages build, behavior, documentation, provenance, and artifact steps passed. It was not deployed. The exact-HEAD .NET run [#47721305152](https://github.com/TrentBest/FSM_API/actions/runs/47721305152) was still in progress at this inventory refresh.

## Exact-head review — 2026-12-07

**Current development SHA:** [`5a01f2db3a34cbf90fbba236d9206787219eff37`](https://github.com/TrentBest/FSM_API/commit/5a01f2db3a34cbf90fbba236d9206787219eff37). This is the current source of truth; older checkpoints above remain historical evidence only.

Exact-SHA workflow evidence:

- [.NET #47721467245](https://github.com/TrentBest/FSM_API/actions/runs/47721467245): `build_test_and_package` succeeded; the configured library target-framework build/test step, package artifact generation, and DLL/NuGet artifact uploads completed. The workflow's test step is green, but the run summary available to this review does not expose a trustworthy numeric test total, so no test count is asserted here. `publish_nuget` and the embedded Sith job were skipped.
- [Pages #47721467661](https://github.com/TrentBest/FSM_API/actions/runs/47721467661): DocFX generation and exact-source artifact validation succeeded. The exact-two-branch verification and CiAi deployment jobs were skipped. This is an artifact result, not a deployment or live-route observation.
- [Sith Policy #47721467390](https://github.com/TrentBest/FSM_API/actions/runs/47721467390): inventory evaluation completed successfully as a workflow. The live inventory remains **34 branches**; the exact-two-branch publication gate is still closed.

The live inventory is 34 refs: `development`, `master`, 22 open-PR head branches, and 10 unpaired branches. No branch was deleted. The current open PR set includes several competing/historical candidates; their bases must be refreshed and compared against the current development head before any source is considered for integration.

### Current integer-runtime boundary found by source inspection

The integer runtime is a real independent implementation with direct-indexed definition/state storage, bounded IDs, independent handles, host-driven scheduling, processing groups, Any-State transitions, lifecycle callbacks, diagnostics, and compiler-based definition transfer. It is not yet a complete operational mirror of the string runtime.

In particular, `IntegerBacked.FSMRuntime.Register` replaces a registered definition immediately and destroys its existing instances; the runtime does not yet provide the tick-atomic queued replacement contract proposed by draft PR #42. The current integer interaction facade also exposes a smaller set of operations than the canonical string interaction surface. These are implementation gaps, not merely documentation gaps.

Draft PR #42 (`fix/integer-definition-reregistration`) is still based on an older development SHA and is not a safe wholesale integration candidate. Its useful replacement/mutation behavior must be isolated against the current implementation, with explicit regression tests for callback-originated registration, unregistration, handle movement, nested operations, and lifecycle callback ordering. No code from that stale branch is claimed as integrated by this review.

### Release and experience boundary

The Pages source is validated as an artifact only. StoryBuilder's FSM_API destination remains `canonicalRoute: null` and `readiness: unverified`. No deployment, NuGet publication, release, `master` update, secret/credential change, or branch deletion was performed or authorized by this evidence update.


## Exact-head refresh — 2026-12-07 (owner cleanup checkpoint)

**Validated development checkpoint:** [`ea20f90e7d4192644aaeb6e9f6752a58d249e871`](https://github.com/TrentBest/FSM_API/commit/ea20f90e7d4192644aaeb6e9f6752a58d249e871).

- [.NET run #47752285243](https://github.com/TrentBest/FSM_API/actions/runs/47752285243): `build_test_and_package` and `build_documentation` completed successfully. The .NET 10 build/test step, package artifact generation/uploads, local documentation-link validation, DocFX generation, and documentation artifact upload passed. No numeric test total is asserted. `publish_nuget` was skipped.
- [Pages run #47752285598](https://github.com/TrentBest/FSM_API/actions/runs/47752285598): Pages contract validation, interactive JavaScript syntax and behavior tests, source-link validation, DocFX generation, exact build-provenance stamping, Jazz Hands stamping tests, site stamping, and artifact upload passed. The exact-two-branch publication check and CiAi deployment jobs were skipped.
- [Sith run #47752285232](https://github.com/TrentBest/FSM_API/actions/runs/47752285232): the live branch inventory evaluation completed. It reports **NON-COMPLIANT**: 28 branches remain, not the required pair `development` and `master`. A green evaluator workflow is not policy compliance.
- The owner manually deleted six previously reviewed refs. The current inventory is 28 total: `development`, `master`, 22 open-PR head branches, and four unpaired historical branches (`AddingUnitTests`, `RefactoringToHashBacking`, `WindowsFormsEditor`, and `fix/context-validity-execution-gate`). No further branch was deleted by this work.
- The integer runtime mutation gap is unchanged: `IntegerBacked.FSMRuntime.Register` still replaces synchronously and removes existing instances. Error-threshold cleanup queues are not a tick-atomic replacement mechanism. PR #42 remains a divergent historical candidate (140 commits ahead / 134 behind current development (refreshed after the documentation follow-ups)); its source is not safe to merge or port wholesale. The minimum next implementation slice is an independently specified callback/tick-boundary mutation contract with tests for replacement, unregister ordering, moves, lifecycle callbacks, and nested runtime operations.
- The Behavior Control Room remains a validated static Pages artifact, not a deployed route. StoryBuilder's destination must remain `canonicalRoute: null` and `readiness: unverified` until owner-authorized deployment and live-route observation.

The package metadata remains 1.0.13. No merge, master update, release, NuGet publication, Pages deployment, credential change, or branch deletion was performed.

## Exact-head refresh — 2026-12-07 (integer diagnostics and StoryBuilder handoff)

**Current development HEAD:** [`b842d00c1e3ea29487693eff5d864b55f0cd7476`](https://github.com/TrentBest/FSM_API/commit/b842d00c1e3ea29487693eff5d864b55f0cd7476).

- [.NET #47758800796](https://github.com/TrentBest/FSM_API/actions/runs/47758800796) passed the exact-head .NET 10 build/test/package and DocFX documentation jobs. DLL and NuGet package artifacts were generated/uploaded; `publish_nuget` was skipped. The preceding implementation/test checkpoint [`4f5e972ebc0d430885e3c1b574adbfd7c2c0f5d5`](https://github.com/TrentBest/FSM_API/commit/4f5e972ebc0d430885e3c1b574adbfd7c2c0f5d5) has independently recorded **513/513 tests passed**, 0 skipped, 0 warnings, and 0 errors in [.NET #47758362223](https://github.com/TrentBest/FSM_API/actions/runs/47758362223). The latest run's summary does not expose a new numeric total, so 513 is attributed to the exact code/test checkpoint, not newly inferred from the documentation-only head.
- [Pages #47758801060](https://github.com/TrentBest/FSM_API/actions/runs/47758801060) passed the exact-head Pages contract, browser behavior, source-link, DocFX, provenance, Jazz Hands, and artifact-upload steps. The exact-two-branch publication check and CiAi deployment were skipped. This is not a deployment or live-route observation.
- [Sith #47758800772](https://github.com/TrentBest/FSM_API/actions/runs/47758800772) completed the inventory evaluator successfully as a workflow. The direct live branch search still returns **28 refs**: `development`, `master`, 22 open-PR head refs, and four unpaired historical refs (`AddingUnitTests`, `RefactoringToHashBacking`, `WindowsFormsEditor`, and `fix/context-validity-execution-gate`). The exact-two-branch policy is **NON-COMPLIANT**; evaluator success is not policy compliance. No branch was deleted.
- The error-accounting characterization suite at `Tests/IntegerBacked/FSMRuntime_ErrorAccounting_Tests.cs` covers runtime-local counters and snapshot getters, cumulative instance/definition thresholds, deferred direct-call cleanup, diagnostic-only manual guard failures, reset/initialization entry failures, and teardown Exit failures. It does not establish complete string/integer error-policy parity; [issue #61](https://github.com/TrentBest/FSM_API/issues/61) remains open.
- The integer mutation gap remains: `Register` replacement and `Unregister` are synchronous; the runtime has no tick-boundary replacement queue, handle-preserving replacement, integer `MoveInstance`, or per-handle operation scope. Error-threshold cleanup queues do not satisfy those contracts. Draft [PR #42](https://github.com/TrentBest/FSM_API/pull/42) remains a divergent design donor, not an integration candidate. No PR was merged or closed.
- StoryBuilder's latest development head is [`7b6dc80672fb9eef61484dfe47d02b8eebb599d6`](https://github.com/TrentBest/StoryBuilder/commit/7b6dc80672fb9eef61484dfe47d02b8eebb599d6). Its exact-head Pages artifact and CiAi repository/progress-contract checks passed in [#47762461739](https://github.com/TrentBest/StoryBuilder/actions/runs/47762461739); its .NET/domain/browser test workflow passed in [#47762461797](https://github.com/TrentBest/StoryBuilder/actions/runs/47762461797). StoryBuilder Sith [#47762461668](https://github.com/TrentBest/StoryBuilder/actions/runs/47762461668) failed because `feature/surps-storybuilder-pages` remains beside `development` and `master`. StoryBuilder deployment and canonical-branch publication were skipped.
- The FSM_API destination remains **Behavior Control Room**, `canonicalRoute: null`, `readiness: unverified`. The browser stations are teaching models, not .NET runtime execution or benchmark evidence.

Package metadata remains 1.0.13. No merge to `master`, release, NuGet publication, Pages deployment, credential change, PR closure, or branch deletion occurred.


## Callback mutation-boundary implementation — 2026-12-07

The integer runtime now has an initial callback-safe structural mutation boundary on development:

- [b32178f1d3d695c07b76be332a6232b504bd6a1c](https://github.com/TrentBest/FSM_API/commit/b32178f1d3d695c07b76be332a6232b504bd6a1c) introduced FIFO end-of-tick mutation processing for registration/replacement, unregistration, and instance removal, plus focused replacement/unregister regression tests.
- [f14309a334a70f1653a15ac708e91c5a140d589c](https://github.com/TrentBest/FSM_API/commit/f14309a334a70f1653a15ac708e91c5a140d589c) added active-handle cancellation so a callback-requested structural change stops the current handle's remaining step while sibling handles selected at tick start can finish.
- [eaf0b353fd17027ce9cd51eea77a5684007fc20f](https://github.com/TrentBest/FSM_API/commit/eaf0b353fd17027ce9cd51eea77a5684007fc20f) and [afd713b9c23960cb97c65cfe398998c587c3ad77](https://github.com/TrentBest/FSM_API/commit/afd713b9c23960cb97c65cfe398998c587c3ad77) addressed duplicate Exit callbacks when unregistration is requested from transition Exit callbacks.
- [9d1082b0e5112a3c342337d43b7bf9263db730f7](https://github.com/TrentBest/FSM_API/commit/9d1082b0e5112a3c342337d43b7bf9263db730f7), [b12bf75bb490f96f25776f4442a17cd014c4480f](https://github.com/TrentBest/FSM_API/commit/b12bf75bb490f96f25776f4442a17cd014c4480f), and [42a5f1660cb0a6a4c8ddc6b7ba21c54f377448a6](https://github.com/TrentBest/FSM_API/commit/42a5f1660cb0a6a4c8ddc6b7ba21c54f377448a6) track the lifecycle exit marker and reset it when a target state is entered.
- [963d72a7b39e8433e1ca9938563932e8a3a20099](https://github.com/TrentBest/FSM_API/commit/963d72a7b39e8433e1ca9938563932e8a3a20099) adds a regression test proving nested UpdateAll on the same runtime is rejected instead of recursively stepping.

Validation history is deliberately explicit:
- .NET run [#47938433077](https://github.com/TrentBest/FSM_API/actions/runs/47938433077) on b32178f built cleanly but exposed two lifecycle regressions (513 passed, 2 failed, 0 skipped).
- .NET run [#47938689011](https://github.com/TrentBest/FSM_API/actions/runs/47938689011) on f14309a built cleanly but exposed one duplicate-Exit regression (514 passed, 1 failed, 0 skipped).
- The exit-marker correction is included in the later commits. Exact-head .NET run [#47939331641](https://github.com/TrentBest/FSM_API/actions/runs/47939331641) for 963d72a is queued; the correction is not yet validated by that run.
- Pages validation [#47939237351](https://github.com/TrentBest/FSM_API/actions/runs/47939237351) passed at source commit 42a5f166 for contract checks, interactive JavaScript syntax/behavior, source links, DocFX, provenance, Jazz Hands stamping, and artifact upload. The later 963d72a commit adds only a test file change. CiAi deployment was skipped.
- Sith evaluation [#47939331713](https://github.com/TrentBest/FSM_API/actions/runs/47939331713) is pending. The last direct branch inventory remains 28 refs; exact development + master compliance is not met.

The active-handle cancellation and deferred registry teardown are distinct: the currently executing handle is marked pending immediately, but structural registry changes are drained FIFO after the tick snapshot has completed. The exit marker prevents a transition Exit callback that requested teardown from being invoked again during deferred destruction.

Still open: handle-preserving replacement/rebind, integer instance movement (which needs a defined identity/compatibility contract), complete string/integer interaction and diagnostic parity, and reproducible equivalent-workload performance evidence. PR #42 remains a divergent design donor, not a wholesale integration candidate.

The latest StoryBuilder handoff is recorded at [95d037cbaee21a6d6d62516d47ae5f9f204ceee5](https://github.com/TrentBest/StoryBuilder/commit/95d037cbaee21a6d6d62516d47ae5f9f204ceee5) and roster update [94905bac5f711fa1289d8374cd2b8f2210addfd2](https://github.com/TrentBest/StoryBuilder/commit/94905bac5f711fa1289d8374cd2b8f2210addfd2). The Behavior Control Room remains canonicalRoute null, readiness unverified. StoryBuilder's latest exact-head workflows are pending; its last completed checkpoint had Pages and .NET passing, with Sith failing because feature/surps-storybuilder-pages remains alongside development and master.

No merge, release, NuGet publication, Pages deployment, master update, credential change, PR closure, or branch deletion occurred.


## Superseding exact-head validation — 2026-12-07

The callback mutation-boundary correction is now validated at [85e88fcacbe830150175df9aa7be322c58248f90](https://github.com/TrentBest/FSM_API/commit/85e88fcacbe830150175df9aa7be322c58248f90).

- Exact-head .NET run [#47946762339](https://github.com/TrentBest/FSM_API/actions/runs/47946762339) passed all 516 tests (0 failed, 516 passed, 0 skipped). All configured target frameworks built successfully with 0 warnings and 0 errors; DocFX documentation generation also passed.
- The immediately preceding run [#47946425174](https://github.com/TrentBest/FSM_API/actions/runs/47946425174) exposed the remaining forced-transition lifecycle case: target Enter could destroy its definition after source Exit, but the target-entry path had not reset the completed-exit marker. The regression expected the target Exit exactly once and observed zero.
- [aa42a011b0f619367ee79db33fe4f0c2d82fa877](https://github.com/TrentBest/FSM_API/commit/aa42a011b0f619367ee79db33fe4f0c2d82fa877) added exit-marker tracking to the integer-backed handle, including deferred teardown protection. [85e88fc](https://github.com/TrentBest/FSM_API/commit/85e88fcacbe830150175df9aa7be322c58248f90) resets the string-backed handle's marker when a forced transition commits the target before calling target Enter.
- Exact-head Pages artifact validation [#47946763076](https://github.com/TrentBest/FSM_API/actions/runs/47946763076) passed contract checks, browser behavior, source links, DocFX, provenance, Jazz Hands stamping, and artifact upload. This is not a deployment.
- Exact-head Sith Policy [#47946762402](https://github.com/TrentBest/FSM_API/actions/runs/47946762402) passed its configured evaluator. The separate live branch inventory still contains 28 refs, so the required exact development/master pair remains unmet; no branch was deleted.
- NuGet package artifact generation succeeded in the .NET workflow; publication was skipped. Package version remains 1.0.13.

The Control Room remains canonicalRoute null and readiness unverified. Open domain gaps remain handle-preserving replacement/rebind, integer instance movement with an explicit identity/compatibility contract, full string/integer diagnostic parity, and reproducible equivalent-workload performance evidence. No merge to master, release, NuGet publication, Pages deployment, credential change, PR closure, or branch deletion occurred.


## Exact-head callback-registration boundary validation — 2026-12-08

The integer runtime's callback-time structural-mutation contract received an additional focused regression at [083c86f2fef089298d3ea6b77e6441e3eb5b0d17](https://github.com/TrentBest/FSM_API/commit/083c86f2fef089298d3ea6b77e6441e3eb5b0d17): Register_FromUpdateCallback_CommitsAtEndOfTickAndRunsOnNextTick verifies that a definition registered from an update callback remains invisible during the active tick, becomes visible after the FIFO mutation boundary drains, and first executes on the following tick.

Exact-head [.NET workflow #47965195570](https://github.com/TrentBest/FSM_API/actions/runs/47965195570) completed successfully: all configured library target frameworks built; the .NET 10 suite passed 517/517 tests, with 0 failed, 0 skipped, 0 warnings, and 0 errors. Package artifact generation completed; NuGet publication was skipped. Sith Policy run [#47965195546](https://github.com/TrentBest/FSM_API/actions/runs/47965195546) completed successfully as an informational development check. This test-only commit did not trigger a new Pages artifact build; no Pages deployment or NuGet publication occurred.

The callback-time registration test supplements, rather than replaces, the broader mutation-boundary and lifecycle suite. Handle-preserving replacement/rebinding, integer MoveInstance semantics, full diagnostic parity, and equivalent-workload performance evidence remain open. The integer queue is not a cross-thread synchronization primitive.

## Error-accounting contract baseline — 2026-12-09

Added [ERROR_ACCOUNTING_CONTRACT.md](Design/FSM_API/ERROR_ACCOUNTING_CONTRACT.md) to record the source-backed behavior before attempting to normalize the two runtimes. It explicitly documents cumulative (not consecutive) failure counts, shared static thresholds, representation-specific counter ownership and keys, live mutable string getters versus integer snapshots, reset scope, and the distinct deferred-cleanup boundaries. Existing integer tests cover runtime isolation, snapshot semantics, and direct-handle threshold timing; the full requested fault-injection and multi-instance parity matrix remains open. This is a contract/documentation checkpoint, not completion of issue #61 and not a parity claim. Exact-head CI has not yet run for this documentation commit.


## Live string diagnostic getter regression — 2026-12-09

Added `ErrorCountGetters_ExposeLiveMutableDictionaries_AndResetClearsThemInPlace` to the string-backed error API tests. It proves that both public getter calls return the same live dictionary instances, caller mutations affect the underlying diagnostic state, and `FsmApi.Error.Reset()` clears those dictionaries in place rather than replacing them. Exact-head .NET workflow [#48250612353](https://github.com/TrentBest/FSM_API/actions/runs/48250612353) at implementation commit [191a158](https://github.com/TrentBest/FSM_API/commit/191a1580ee00a70c5d49050d8b46239fe0cab494) passed **527/527 tests**, 0 failed, 0 skipped; build completed with 0 warnings and 0 errors. NuGet package generation is validation only and publication was skipped. The integer-side snapshot/runtime-isolation tests remain separate by design. This closes one explicit read/reset contract test gap, not the full cross-representation fault-injection matrix or issue #61.


## Cohort scheduling contract correction — 2026-12-09

A review against the Renderer LOD design in [issue #21](https://github.com/TrentBest/FSM_API/issues/21) identified stale design wording that treated per-handle scheduling reassignment as a future Stage 2 feature. That proposal is superseded: the intended model is definition-owned cadence and processing-group cohorts. A live instance changes cohort by transferring to a compatible destination definition; the destination definition's group, process rate, and existing cadence phase govern subsequent updates. No separate per-handle scheduler or cadence override is intended.

The transfer contract, public API contract, and README now state this explicitly. Integer `MoveInstance` validates the active state mapping and destination state; callers remain responsible for broader semantic compatibility of the destination definition. This is a documentation correction to align the stated architecture with the existing implementation and Renderer requirements, not a new runtime feature or a claim of complete 2.0 parity.


## Global diagnostic reset contract regression — 2026-12-09

Corrected the string-backed reset test to match implementation: `FsmApi.Error.Reset()` clears instance and definition counters but does **not** reset the shared threshold configuration. Renamed the test to `Reset_ClearsAllErrorCountsWithoutChangingThresholdConfiguration`, added explicit assertions that thresholds remain at the configured values, and restored prior thresholds in a `finally` block to prevent cross-test contamination. Exact-head .NET test job [#48255810784](https://github.com/TrentBest/FSM_API/actions/runs/48255810784) at [commit 81c5ed8](https://github.com/TrentBest/FSM_API/commit/81c5ed81ba2dffc045bbb7fce0afb4b55f3f6422) passed **527/527 tests**, 0 failed, 0 skipped, 0 build warnings, and 0 errors. Documentation generation and Pages artifact validation for this exact revision are still pending; NuGet publication was skipped. This adds reset-scope evidence but does not close issue #61's cross-representation fault-injection matrix.


## Error teardown hardening — 2026-12-10

Source review found that string-backed threshold cleanup called `FSMHandle.DestroyHandle()` directly, which did not remove a registered handle from its definition bucket. An `Exit` callback exception could also interrupt cleanup and leave the instance diagnostic counter behind. Definition teardown iterated siblings directly, so one throwing `Exit` callback could prevent later siblings from being destroyed and the definition from being unregistered.

The implementation now routes registered instance cleanup through `Interaction.DestroyInstance`, detaches the handle before invoking user teardown, reports teardown exceptions through `OnInternalApiError`, and clears the instance counter in a `finally` block. Standalone handles passed to `InvokeInstanceError` remain supported without a spurious unregistered-handle warning. Definition destruction uses the same safe per-instance path so one failing sibling cannot strand the rest.

Regression coverage added:
- `InstanceThresholdTeardown_RemovesRegisteredHandleWhenExitThrows`
- `DefinitionTeardown_ContinuesDestroyingSiblingsWhenExitThrows`
- `DefinitionFailureCount_AccumulatesAcrossDistinctStringHandleThresholdCrossings`

Exact-head [.NET run #48447011160](https://github.com/TrentBest/FSM_API/actions/runs/48447011160) validated implementation commit [47be5f98c9d4d2b8f943cb5e2d072e1b30ffe502](https://github.com/TrentBest/FSM_API/commit/47be5f98c9d4d2b8f943cb5e2d072e1b30ffe502): **530 passed, 0 failed, 0 skipped**, all six configured library target frameworks built, and 0 warnings/0 errors. DocFX generation and artifact upload completed successfully; NuGet publication was skipped. Exact-head [FSM_API Pages artifact run #48447011470](https://github.com/TrentBest/FSM_API/actions/runs/48447011470) passed its workflow contract, browser JavaScript and behavior checks, source-link validation, DocFX generation, provenance, Jazz Hands tests/stamping, and artifact upload. The `github-pages` artifact was 68,662,755 bytes with SHA-256 `59b55ebbd149f1e6cd8baa00e61295d55a1aabc7afe003d5df8b0a8ec054e630`. This is an artifact build, not a deployment.

The live branch inventory remains 28 refs rather than the required `development` + `master` pair. No branch was deleted. Package version remains 1.0.13. Issue #61 remains open because the complete cross-representation fault-injection matrix and direct/scheduled trace parity are not yet established. No merge to `master`, NuGet publication, Pages deployment, credential change, PR closure, or branch deletion occurred.


## String update-callback error accounting — 2026-12-10

The cross-runtime audit found that string-backed `FSM.Step` caught `OnUpdate` exceptions and emitted only a generic internal diagnostic. The integer-backed runtime routes live-handle update callback failures through its per-instance error reporter. This was a real behavior mismatch: string handles could continue through transition evaluation without incrementing their configured instance-error count.

The string path now routes a live handle's `OnUpdate` exception through `FsmApi.Error.InvokeInstanceError`. When the instance threshold is reached, the handle is marked pending immediately, further update/manual-transition operations are suspended, and structural removal is deferred. Direct `FSMHandle.Update()` calls require the deferred queue to drain; `FsmApi.Interaction.Update()` drains it at the end of its scheduled tick. Definition-only `FSM.Step` calls without an owning handle retain generic internal diagnostics. This preserves the string runtime's deferred mutation boundary while matching the integer runtime's instance-accounting intent.

Regression coverage:
- `DirectHandleUpdate_UpdateFailure_QueuesThresholdCleanupAndStopsLaterCallbacks`
- `InteractionUpdate_UpdateFailure_DrainsThresholdCleanupAtTickBoundary`

Exact-head [.NET run #48448059030](https://github.com/TrentBest/FSM_API/actions/runs/48448059030) at [commit 8b606a910696a18d9bd6fe704d6220ad2cb7f592](https://github.com/TrentBest/FSM_API/commit/8b606a910696a18d9bd6fe704d6220ad2cb7f592) passed **532/532 tests**, 0 failed, 0 skipped; all six configured library target frameworks compiled with 0 warnings and 0 errors. NuGet artifact generation succeeded and publication was skipped. The exact Pages artifact for this final documentation revision is still to be validated; no deployment has occurred.

The diagnostic matrix remains incomplete. Transition-condition and transition-Exit failures currently remain diagnostic-only in both representations; additional parity decisions and direct/scheduled trace coverage remain open under issue #61. Package version remains 1.0.13, the live branch inventory remains 28 refs, and no merge, publication, deployment, credential change, PR closure, or branch deletion occurred.


## Exact-head Pages artifact validation — 2026-12-10

The Pages artifact workflow for documentation revision [bda7840118c66ac5b24082967ca75e12ac63dc09](https://github.com/TrentBest/FSM_API/commit/bda7840118c66ac5b24082967ca75e12ac63dc09) completed successfully in [run #48448365308](https://github.com/TrentBest/FSM_API/actions/runs/48448365308). Contract validation, interactive JavaScript checks, browser behavior tests, source-link validation, DocFX generation, exact build provenance, Jazz Hands artifact tests/stamping, and upload all passed. The `github-pages` artifact is 68,657,968 bytes with SHA-256 `2ab23ab63460777b7ff9b163a9adfd0ef73ca19bba1b7706fc3fba7cda4a705e`. The manual publication gate was skipped; no Pages deployment occurred.


## Final evidence/readiness revision validation — 2026-12-10

The final evidence/readiness documentation revision [703f5792232e3557a764abef07b6ab7d8af7a3a2](https://github.com/TrentBest/FSM_API/commit/703f5792232e3557a764abef07b6ab7d8af7a3a2) was independently revalidated:
- [.NET run #48448588958](https://github.com/TrentBest/FSM_API/actions/runs/48448588958): **532 passed, 0 failed, 0 skipped**, all six library target frameworks compiled, 0 warnings and 0 errors; DocFX documentation generation and artifact upload succeeded. NuGet publication was skipped.
- [Pages artifact run #48448589302](https://github.com/TrentBest/FSM_API/actions/runs/48448589302): contract, interactive JavaScript, browser behavior, source links, DocFX, provenance, Jazz Hands, and artifact upload all passed. The artifact is 68,666,767 bytes with SHA-256 `26e023dfeadbe5d00343dc3c5c659ab87f5fd94085d006b5e3ebcc0bafd29570`. The publication/deployment job was skipped.


## Counter-reset versus pending-teardown ordering — 2026-12-10

Added paired string/integer regressions proving that resetting counters does not cancel lifecycle removal already queued by a threshold crossing:
- `GlobalReset_DoesNotCancelQueuedThresholdTeardown` resets both string counter dictionaries after a direct handle update crosses threshold, then drains the deferred queue and verifies the handle is still destroyed. The deferred definition-level failure is counted after the reset boundary.
- `ResetInstanceErrorCount_DoesNotCancelPendingThresholdRemoval` resets the integer runtime's instance counter after direct-handle threshold crossing, then advances the owning runtime and verifies pending removal still completes while the definition-level count remains independently recorded.

The public XML documentation for `FsmApi.Error.Reset()` now explicitly states that reset clears counters but does not reset thresholds or cancel already-queued teardown. The source-backed [error-accounting contract](Design/FSM_API/ERROR_ACCOUNTING_CONTRACT.md) and [API traceability inventory](API_TRACEABILITY_2.0.0.md) record this boundary.

Exact-head [.NET run #48449117573](https://github.com/TrentBest/FSM_API/actions/runs/48449117573) at [commit 9aab36814ac6cb782a89abffbfeb2a9d6bfc72fb](https://github.com/TrentBest/FSM_API/commit/9aab36814ac6cb782a89abffbfeb2a9d6bfc72fb) passed **534/534 tests**, 0 failed, 0 skipped; all six configured library target frameworks compiled with 0 warnings and 0 errors. NuGet artifact generation succeeded; publication was skipped. The Pages artifact for the subsequent documentation revision remains pending; no deployment occurred.


## Superseding exact-head refresh — 2026-12-09 (local; UTC workflow records 2026-12-10)

This section supersedes earlier status snapshots. Historical entries remain as dated evidence.

**Latest exact-head validated development checkpoint:** [`f4bc518b8382c9942104e5b68ed64455b7e52a5d`](https://github.com/TrentBest/FSM_API/commit/f4bc518b8382c9942104e5b68ed64455b7e52a5d).

### Exact-head validation

- [.NET #48456174723](https://github.com/TrentBest/FSM_API/actions/runs/48456174723) completed successfully. All six configured library target frameworks compiled; the .NET 10 suite passed **534/534**, with **0 failed, 0 skipped, 0 warnings, and 0 errors**. Documentation generation, package generation, and artifact uploads passed. NuGet publication was skipped.
- [Pages #48456175160](https://github.com/TrentBest/FSM_API/actions/runs/48456175160) completed successfully. Workflow contract, browser behavior, source links, DocFX, exact-source provenance, Jazz Hands tests/stamping, and artifact upload passed. The `github-pages` artifact is **68,666,559 bytes**. Deployment and CiAi publication were skipped.
- [Sith #48456174728](https://github.com/TrentBest/FSM_API/actions/runs/48456174728) completed its inventory evaluation. The live inventory is **28 refs**, so the permanent exact-two-branch rule remains **NON-COMPLIANT**.
- Codecov patch status is successful for this checkpoint.

### Current implementation and release gates

The current source-backed behavior is described in [API_TRACEABILITY_2.0.0.md](API_TRACEABILITY_2.0.0.md) and [FSM_API_2.0.0_PUBLIC_API_CONTRACT.md](FSM_API_2.0.0_PUBLIC_API_CONTRACT.md). Integer callback-originated structural mutations are FIFO-queued at the end-of-tick boundary; definition replacement remains destructive; explicit integer definition-cohort transfer preserves the live handle/context and requires a state mapping. This is not thread safety.

- [Issue #37](https://github.com/TrentBest/FSM_API/issues/37) remains open for the complete capability/parity matrix, identity/serialization/versioning, consumer compatibility, executable examples, and reproducible performance evidence.
- [Issue #61](https://github.com/TrentBest/FSM_API/issues/61) remains open for the complete cross-runtime callback fault-injection matrix and direct-versus-scheduled diagnostic/cleanup semantics.
- Six library TFMs compile; NUnit execution is on .NET 10 only.
- Package metadata remains `1.0.13`; no package was published.

### Branch and Pages status

The live branch inventory contains **28 refs**: `development`, `master`, 13 distinct open-PR head branches, and 13 unpaired noncanonical refs. All open-PR heads remain preserved. The unpaired refs and current compare evidence are recorded in [BRANCH_RECONCILIATION.md](BRANCH_RECONCILIATION.md); none is automatically safe to delete.

The Behavior Control Room and cinematic are validated browser-side teaching content, not execution of the C# assembly and not benchmark evidence. The Pages artifact is verified, but no public deployment or live-route observation exists. StoryBuilder retains `canonicalRoute: null` and `readiness: unverified`.

No merge to `master`, release, NuGet publication, Pages deployment, credential change, PR closure, or branch deletion occurred.


## Four Realms binary atlas and Pages integration — 2026-12-10

The development line now has a separate, build-derived cartography slice. It is deliberately outside the FSM_API runtime and NuGet package.

- Added the isolated .NET 10 cartographer at [`tools/FsmApi.Atlas`](../tools/FsmApi.Atlas/Program.cs). It extracts exact assembly identity (name/version, MVID, SHA-256), TypeDefs, methods, fields, base-type/interface metadata tokens, assembly references, and optional source/workflow provenance.
- Added the versioned manifest schema and a separate classification schema. The first evidence-bearing rule set is [`fsm-api-atlas-classification.v1.json`](Experience/fsm-api-atlas-classification.v1.json); each of its 25 type assignments cites the source file and primary API members. Stale or unmatched type names fail closed.
- The exact artifact at [commit `583c8b74c002cd3279c609ff9c1a074c829e95e8`](https://github.com/TrentBest/FSM_API/commit/583c8b74c002cd3279c609ff9c1a074c829e95e8) has assembly version `1.0.13.0`, MVID `e1ee492e-37b7-4a47-a22b-e6660095ab7a`, and SHA-256 `c0f67c71d3cb9b33ff93a0429e3b435963b05f8721f0a8c6fc3fdefa854553ff`. Its inventory is **66 types, 484 methods, and 174 fields**; 25 types are classified (**Creatonia 6, Erroratia 3, Internaly 3, Updatia 13**) and 41 remain unclassified.
- The .NET run [#48487079807](https://github.com/TrentBest/FSM_API/actions/runs/48487079807) at [documentation checkpoint `4da2acd0a60f69d6273542eb01611fa92171bcac`](https://github.com/TrentBest/FSM_API/commit/4da2acd0a60f69d6273542eb01611fa92171bcac) completed successfully: **534/534 tests**, zero failures/skips, zero build warnings/errors; atlas generation/upload, NuGet artifact generation, and the separate DocFX documentation artifact job all passed. NuGet publication was skipped.
- Added [the interactive Four Realms Atlas](Experience/four-realms-atlas.html), a deterministic 2D inspection plate with a searchable accessible type index, metadata inspector, exact source/build provenance, and base-type/interface edges only. It does not claim an IL call graph, runtime trace, or browser-hosted C# execution.
- Pages run [#48487080153](https://github.com/TrentBest/FSM_API/actions/runs/48487080153) at the exact documentation checkpoint `4da2acd0a60f69d6273542eb01611fa92171bcac` passed the viewer/core tests, existing Behavior Control Room tests, DocFX, exact assembly build/extraction, manifest validation, provenance stamping, Jazz Hands tests/stamping, and Pages artifact upload. The artifact is **68,722,521 bytes**. The follow-up no-script accessibility markup and styling are included in this validated artifact.
- StoryBuilder's existing FSM_API destination now describes the Four Realms / Behavior Control Room experience, carries the manifest and viewer evidence, and retains `readiness: partial` with `canonicalRoute: null`. StoryBuilder Pages run [#48487179988](https://github.com/TrentBest/StoryBuilder/actions/runs/48487179988) passed the destination artifact and CiAi repository/progress/AgentOnboarding contract checks; deployment was skipped. StoryBuilder owns authored scenes and continuity; FSM_API owns binary metadata and runtime truth.
- The live branch inventory remains **28 refs**, not the required exact `development` + `master` pair. Sith evaluation is informationally successful but remains non-compliant. No branch was deleted.

The atlas is a validated Pages artifact, **not a deployment**. No Pages publication, NuGet publication, release, merge to `master`, credential change, PR closure, or branch deletion occurred. The cinematic-to-FPS experience, IL decoding, PE section strata, and PDB/SourceLink mapping remain future work.


## Current evidence update — 2026-12-17 (supersedes older dated snapshots)

- Current `development` head: `bb787012074117d57aef27b202e45ca8c908be8a`.
- Exact-head [.NET run #49981542313](https://github.com/TrentBest/FSM_API/actions/runs/49981542313): **552 passed, 0 failed, 0 skipped** on .NET 10; build reported **0 warnings and 0 errors**. Cartographer build, deterministic atlas generation/verification, package build, and artifact uploads succeeded. NuGet publication was skipped.
- Exact documentation/experience Pages artifact run [#49981451630](https://github.com/TrentBest/FSM_API/actions/runs/49981451630) passed on `0758d0069a2326b8844a50303f83dcb04021f25f`. DocFX, browser/atlas validation, source-link validation, .NET 10 assembly/cartographer build, manifest generation, provenance stamping, Jazz Hands tests/stamping, and artifact upload succeeded.
- **Pages is not deployed.** The build/artifact job passed; the publication gate and deploy job were skipped on the push event. Manual publication requires `workflow_dispatch` with `deploy: true` and a live branch inventory of exactly `development` and `master`. Current inventory: 28 branches. This policy remains fail-closed; no branches were deleted or modified.
- Error-accounting work remains a focused parity investigation, not a blanket parity sign-off. The current scheduled guard/automatic Exit and direct forced-transition Exit cases have paired string/integer regressions and aligned documentation. Counter ownership, reset semantics, cleanup boundaries, invalid-context callbacks, multi-instance definition thresholds, and teardown combinations remain open in issue [#61](https://github.com/TrentBest/FSM_API/issues/61).
- Historical readiness percentages and older branch inventories elsewhere in this ledger are snapshots, not current measurements. No weighted readiness percentage is asserted by this update.


## Exact-head validation refresh — 2026-12-18

This section supersedes the 2026-12-17 current-evidence snapshot above.

- Current `development` head: `0410e1525711e451ee79537a8fb80ecdcb1a5b74`.
- Runtime/test source is unchanged from the exact tested ancestor `fb49eb48b0e45da139755e1f587bd82b1f3d5bc6`; the five commits between that test head and current development modify only `Documentation/BRANCH_RECONCILIATION.md` and `Documentation/Experience/STORYBUILDER_FOUR_REALMS_HANDOFF.md`.
- Exact .NET 10 run [#50207385422](https://github.com/TrentBest/FSM_API/actions/runs/50207385422): **557 passed, 0 failed, 0 skipped**; 0 build warnings and 0 errors. The four harvested invalid-context callback-boundary regressions are included.
- The same run successfully built the isolated assembly cartographer, generated and verified the deterministic atlas, packed the package, and uploaded artifacts. Documentation generation and local-link validation succeeded.
- Sith Policy run [#50207385447](https://github.com/TrentBest/FSM_API/actions/runs/50207385447) succeeded.
- Exact-current-head workflows are also running for documentation commit `0410e152...`: .NET #1759, Documentation Pages #629, and Sith Policy #1484. Their results are intentionally not inferred from the ancestor run.
- NuGet publication was skipped. No public Pages deployment or independent live-route verification is claimed.
- Current branch inventory remains 28 refs. The owner has an evidence-backed first deletion batch of 12 non-PR refs in `Documentation/BRANCH_RECONCILIATION.md`; all 13 open PR heads remain protected. `RefactoringToHashBacking` is retained as historical reference.
- The Pages experience remains cinematic + browser Behavior Control Room + 2D radial atlas. A spatial first-person world and accessible alternate path remain unimplemented.


## String/integer invalid-context fault-injection parity — 2026-12-29

The string-backed error-accounting suite now has four additional regressions in `Tests/Error/FSM_API_ErrorAPI_Tests.cs`, committed at [`3534297def193b06e2dd1a4547152d58ddaa27bd`](https://github.com/TrentBest/FSM_API/commit/3534297def193b06e2dd1a4547152d58ddaa27bd):

- `ContextInvalidatedThenThrownByInitialEnter_SuspendsStringHandleUntilReentry`
- `ContextInvalidatedThenThrownByUpdate_SuspendsStringHandleAndSkipsTransitions`
- `ContextInvalidatedThenThrownByTransitionGuard_StopsStringTransitionEvaluation`
- `ContextInvalidatedThenThrownByExit_RequiresStringHandleReentryBeforeResuming`

These cases complement the four integer-backed tests with matching callback phases in `Tests/IntegerBacked/FSMRuntime_ErrorAccounting_Tests.cs`. The assertions cover invalid-context suspension, suppression of later work, recovery after the context becomes valid again, and the existing distinction between instance-accounted Enter/Update failures and diagnostic-only transition-guard/Exit failures. They do not normalize the representations' counter ownership, getter mutability, reset scope, or cleanup boundaries.

Exact-head validation for commit `3534297`:
- [.NET workflow #52697123308](https://github.com/TrentBest/FSM_API/actions/runs/52697123308) passed.
- [Documentation Pages workflow #52697123680](https://github.com/TrentBest/FSM_API/actions/runs/52697123680) passed its source validation, DocFX, provenance, and artifact-upload jobs. Its final CiAi publication job was skipped; no live Pages deployment is claimed.
- [Sith Policy workflow #52697123311](https://github.com/TrentBest/FSM_API/actions/runs/52697123311) passed its configured evaluator. The live branch inventory remains 16 refs, so this workflow result is not a claim of exact-two-branch compliance.

This closes the specific invalid-context-plus-throw test gap for the four corresponding callback phases. It does **not** close issue #61 or the broader error-accounting release gate: exact direct-versus-scheduled lifecycle traces, teardown ordering combinations, and representation-specific counter/getter/reset/cleanup semantics remain explicit differences or outstanding proof. No runtime implementation changed. NuGet publication, Pages deployment, merge to `master`, and branch deletion did not occur.

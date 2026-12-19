# FSM_API Repository Experience Brief

**Visitor identity:** FSM_API — Behavior Control Room  
**Owning repository:** [TrentBest/FSM_API](https://github.com/TrentBest/FSM_API)  
**Coordinator:** [StoryBuilder](https://github.com/TrentBest/StoryBuilder)  
**Status:** Source and exact-head build/Pages artifact are verified at `4ca4eb7de9ad97d5c5f4aaf4ff1345a0622798ff`; the current publication pipeline attempts a development deployment automatically only after exact-source .NET and Sith branch validation. The current 16-ref inventory blocks publication, so the public destination remains undeployed and unverified.

## Domain and purpose

FSM_API is the Workshop's deterministic behavior engine. It defines finite-state behavior separately from the objects whose behavior it controls, creates independent machine instances bound to caller-owned contexts, and advances them only when the host invokes the scheduler.

The visitor experience should teach four related concepts without pretending that the browser is executing the C# library:

1. **Lifecycle** — context validity, host-driven ticks, process rates, and ordered lifecycle phases.
2. **Transition authority** — guarded condition evaluation versus direct/forced transition behavior.
3. **Independent instances** — one shared definition can govern multiple independent machine instances and contexts.
4. **Evidence and boundaries** — source, regression tests, exact workflow provenance, package/release boundaries, and known parity gaps.

The five-beat arrival introduces purpose, ownership, composition, proof, and handoff. It is silent by default, caption-complete, user-paced, skippable/replayable, keyboard accessible, and reduced-motion aware.

## Ownership

- **FSM_API** owns finite-state semantics, runtime implementation, public API, regression tests, technical documentation, local instrument content, and exact-source evidence.
- **StoryBuilder** owns shared visitor grammar, Workshop narrative continuity, destination registry, and route-readiness projection.
- **GUI** owns reusable semantic human-facing interaction and presentation; a visual link is navigation, not proof of a runtime/package dependency.
- **Performance Laboratory** owns measured benchmark claims. FSM_API's browser teaching stations are not performance evidence.

## Evidence classification

| Surface | Classification | Boundary |
|---|---|---|
| C# FSM_API library and public facade | Implemented | Source and API contract are authoritative |
| .NET 10 regression suite | Verified at exact source revision | 568/568 passed at exact development head `4ca4eb7de9ad97d5c5f4aaf4ff1345a0622798ff`; all six configured library targets compile, while runtime tests run on .NET 10 only |
| Behavior Control Room browser stations | Implemented teaching models | They do not load or execute the .NET assembly in the browser |
| Cinematic arrival | Implemented | Five captioned beats, skip/replay, focus handoff, reduced motion; no autoplay audio |
| Pages artifact | Verified at exact source revision | Build/artifact upload is not a deployment or live-route observation |
| NuGet package | Publication not authorized | Project metadata remains 1.0.13; artifact generation does not authorize publication |
| String/integer runtime parity | Partial / open | Observable differences in capability, diagnostics, error cleanup, and API surfaces remain documented gates |
| Performance claims | Not established by this Pages experience | Use separately controlled benchmarks and preserve historical measurements' context |

## Current exact evidence

Latest exact-head validated development checkpoint: [`4ca4eb7de9ad97d5c5f4aaf4ff1345a0622798ff`](https://github.com/TrentBest/FSM_API/commit/4ca4eb7de9ad97d5c5f4aaf4ff1345a0622798).

- [.NET workflow #50547931738](https://github.com/TrentBest/FSM_API/actions/runs/50547931738): all six configured library target frameworks compiled; .NET 10 tests **568 passed, 0 failed, 0 skipped**; **0 warnings and 0 errors**. Documentation generation passed. Package/DLL artifacts were generated; NuGet publication was skipped.
- [Pages workflow #50547931959](https://github.com/TrentBest/FSM_API/actions/runs/50547931959): browser behavior, workflow contract, source links, DocFX, exact provenance, Jazz Hands stamping, and artifact upload passed. This is a validated artifact, not a public deployment.
- [Sith Policy #50547931741](https://github.com/TrentBest/FSM_API/actions/runs/50547931741): workflow evaluator passed, but the live branch inventory remains **16 refs**, not the required two.
- The current inventory contains 16 refs: `development`, `master`, 13 open-PR head refs, and the historical `RefactoringToHashBacking` branch. Preserve all open PRs until their unique work is reconciled. The owner has already removed the earlier non-PR cleanup batch; no branch deletion, PR merge/closure, or master change occurred in this session.

The Pages experience remains a validated artifact, not a live deployment. StoryBuilder retains `canonicalRoute: null` and `readiness: partial` until an authorized deployment completes and the live route is independently observed.

## Publication and visitor trust

StoryBuilder's destination record must retain `canonicalRoute: null` and `readiness: partial` until an authorized deployment completes and a live route is independently observed. A green build or uploaded artifact is not publication. The browser stations are explanatory models, not runtime execution, benchmark evidence, or proof of a live route.

The Pages workflow builds on every `development` push and on pull requests. A development push attempts deployment through the SHA-pinned CiAi reusable workflow only after the exact-source `.NET` push workflow succeeds, the Pages artifact passes browser/DocFX/provenance/Jazz Hands validation, and a fresh Sith check confirms exactly `development` and `master`. A manual `workflow_dispatch` with `deploy: true` remains available for an explicit redeployment; pull requests never deploy. With 16 refs, the current Sith gate blocks publication. No NuGet publication, release, `master` update, credential change, PR closure, or branch deletion is authorized by this brief.

## Coordination links

- [StoryBuilder shared Pages experience contract](https://github.com/TrentBest/StoryBuilder/blob/development/docs/CINEMATIC_PAGES_EXPERIENCE_CONTRACT.md)
- [StoryBuilder destination register](https://github.com/TrentBest/StoryBuilder/blob/development/site/destinations.json)
- [StoryBuilder repository experience roster](https://github.com/TrentBest/StoryBuilder/blob/development/docs/REPOSITORY_EXPERIENCE_ROSTER.md)
- [StoryBuilder coordination issue #26](https://github.com/TrentBest/StoryBuilder/issues/26)
- [FSM_API 2.0 public API contract](../FSM_API_2.0.0_PUBLIC_API_CONTRACT.md)
- [FSM_API API traceability inventory](../API_TRACEABILITY_2.0.0.md)
- [FSM_API current evidence ledger](../FSM_API_2.0.0_EVIDENCE.md)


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


## Latest exact-head validation — 2026-12-06

At [`900e0960297cf4faec05812e5c68e2a811d9ca92`](https://github.com/TrentBest/FSM_API/commit/900e0960297cf4faec05812e5c68e2a811d9ca92), [.NET #47701931086](https://github.com/TrentBest/FSM_API/actions/runs/47701931086) passed with 505/505 .NET 10 tests, zero build warnings/errors, and all six configured target frameworks compiled. [Pages #47701931366](https://github.com/TrentBest/FSM_API/actions/runs/47701931366) passed with zero DocFX `InvalidFileLink` warnings and uploaded the exact artifact (SHA-256 `05bfc48bd058e8acf77661d2145272bb49d0d00b54cd74924ab283115f169a2a`); deployment was skipped. Sith inventory evaluation [#47701931141](https://github.com/TrentBest/FSM_API/actions/runs/47701931141) completed, but the 34-ref inventory does not satisfy the exact-two-branch publication rule. No branch deletion, deployment, release, or package publication occurred.

## Exact-head refresh — 2026-12-07

The current development head is [`5a01f2db3a34cbf90fbba236d9206787219eff37`](https://github.com/TrentBest/FSM_API/commit/5a01f2db3a34cbf90fbba236d9206787219eff37).

- [.NET #47721467245](https://github.com/TrentBest/FSM_API/actions/runs/47721467245) passed its exact-head build/test/package job and generated/uploaded build artifacts. This review does not assert a numeric test total because the accessible run summary did not expose one.
- [Pages #47721467661](https://github.com/TrentBest/FSM_API/actions/runs/47721467661) passed exact-head DocFX and artifact validation; deployment was skipped.
- [Sith #47721467390](https://github.com/TrentBest/FSM_API/actions/runs/47721467390) completed inventory evaluation. The live branch inventory remains 34 refs: 22 open-PR heads and 10 unpaired refs in addition to `development` and `master`.
- The Behavior Control Room remains an implemented browser teaching model, not execution of the C# assembly and not benchmark evidence. The arrival remains silent by default and user-paced.
- The integer runtime is independently implemented, but definition replacement is still immediate rather than tick-atomic; the fuller mutation contract in draft PR #42 has not been integrated or validated against current development.

The public destination remains unverified with `canonicalRoute: null`. A successful artifact build does not authorize or prove deployment. No Pages deployment, NuGet publication, release, `master` update, credential change, or branch deletion occurred.

## Current-development evidence refresh — 2026-12-07

Current source checkpoint: [`2f35a37d8b6732baaab8141dbcf8fcfdc1f40aa0`](https://github.com/TrentBest/FSM_API/commit/2f35a37d8b6732baaab8141dbcf8fcfdc1f40aa0).

- [.NET #47726621137](https://github.com/TrentBest/FSM_API/actions/runs/47726621137): exact-head build/test/package workflow completed successfully. The .NET 10 build/test job, documentation generation, and artifact uploads passed. NuGet publication was skipped. This entry does not state a numeric test total because the run summary inspected for this refresh did not expose one.
- [Pages #47726621651](https://github.com/TrentBest/FSM_API/actions/runs/47726621651): exact-head interactive behavior checks, documentation-link validation, DocFX generation, exact-source provenance stamping, Jazz Hands tests/stamping, and artifact upload passed. The Sith publication check and deployment jobs were skipped.
- [Sith #47726621179](https://github.com/TrentBest/FSM_API/actions/runs/47726621179): the branch-inventory evaluation job completed successfully as an evaluation. Its success is not policy compliance: the live branch API still reports **34 refs**, not the required pair `development` + `master`.
- The integer runtime's existing `_pendingRemovalHandles` and `_pendingUnregisterIDs` are error-threshold cleanup queues processed after an update. They do **not** make definition registration/replacement tick-deferred, do not preserve handles through replacement, and do not provide integer `MoveInstance`. `Register` still replaces synchronously and tears down existing instances. The broader contract proposed in draft [PR #42](https://github.com/TrentBest/FSM_API/pull/42) remains unintegrated; current comparison is 140 commits ahead / 125 behind and diverged. Do not transfer PR candidate test claims to current development.
- The five-beat FSM_API arrival and Behavior Control Room remain validated Pages **artifact** content, not a live deployment. StoryBuilder retains `canonicalRoute: null` and `readiness: unverified` until owner-authorized deployment and live-route observation.

No deployment, NuGet publication, release, merge, `master` update, credential change, or branch deletion occurred.


## Exact-head refresh — 2026-12-07 (owner cleanup checkpoint)

**Validated development checkpoint:** [`ea20f90e7d4192644aaeb6e9f6752a58d249e871`](https://github.com/TrentBest/FSM_API/commit/ea20f90e7d4192644aaeb6e9f6752a58d249e871).

- [.NET run #47752285243](https://github.com/TrentBest/FSM_API/actions/runs/47752285243): `build_test_and_package` and `build_documentation` completed successfully. The .NET 10 build/test step, package artifact generation/uploads, local documentation-link validation, DocFX generation, and documentation artifact upload passed. No numeric test total is asserted. `publish_nuget` was skipped.
- [Pages run #47752285598](https://github.com/TrentBest/FSM_API/actions/runs/47752285598): Pages contract validation, interactive JavaScript syntax and behavior tests, source-link validation, DocFX generation, exact build-provenance stamping, Jazz Hands stamping tests, site stamping, and artifact upload passed. The exact-two-branch publication check and CiAi deployment jobs were skipped.
- [Sith run #47752285232](https://github.com/TrentBest/FSM_API/actions/runs/47752285232): the live branch inventory evaluation completed. It reports **NON-COMPLIANT**: 28 branches remain, not the required pair `development` and `master`. A green evaluator workflow is not policy compliance.
- The owner manually deleted six previously reviewed refs. The current inventory is 28 total: `development`, `master`, 22 open-PR head branches, and four unpaired historical branches (`AddingUnitTests`, `RefactoringToHashBacking`, `WindowsFormsEditor`, and `fix/context-validity-execution-gate`). No further branch was deleted by this work.
- The integer runtime mutation gap is unchanged: `IntegerBacked.FSMRuntime.Register` still replaces synchronously and removes existing instances. Error-threshold cleanup queues are not a tick-atomic replacement mechanism. PR #42 remains a divergent historical candidate (140 commits ahead / 134 behind current development (refreshed after the documentation follow-ups)); its source is not safe to merge or port wholesale. The minimum next implementation slice is an independently specified callback/tick-boundary mutation contract with tests for replacement, unregister ordering, moves, lifecycle callbacks, and nested runtime operations.
- The Behavior Control Room remains a validated static Pages artifact, not a deployed route. StoryBuilder's destination must remain `canonicalRoute: null` and `readiness: unverified` until owner-authorized deployment and live-route observation.

The package metadata remains 1.0.13. No merge, master update, release, NuGet publication, Pages deployment, credential change, or branch deletion was performed.

## Superseding evidence refresh — 2026-12-07

This section supersedes the earlier 34-ref inventory and older exact-head checkpoints above. Historical entries are retained as dated evidence, not current status.

**Current development source:** [`83ce7ac1109bfd9f4c655820aac1aec7c414f218`](https://github.com/TrentBest/FSM_API/commit/83ce7ac1109bfd9f4c655820aac1aec7c414f218). This is a documentation-only follow-up to the implementation checkpoint `ea20f90e7d4192644aaeb6e9f6752a58d249e871`.

### Exact-head workflow evidence

All three workflows completed successfully for the current `83ce7ac` source:

- [.NET #47754528144](https://github.com/TrentBest/FSM_API/actions/runs/47754528144) — completed successfully. This documentation-only revision follows the validated .NET implementation checkpoint; the prior exact-head .NET run is [#47752285243](https://github.com/TrentBest/FSM_API/actions/runs/47752285243). NuGet publication was skipped.
- [Pages #47754528543](https://github.com/TrentBest/FSM_API/actions/runs/47754528543) — completed successfully on the current documentation revision; artifact validation/upload is not deployment.
- [Sith #47754528082](https://github.com/TrentBest/FSM_API/actions/runs/47754528082) — evaluator workflow completed successfully, but the evaluated inventory remains non-compliant.

### Current branch and PR state

A fresh live GitHub branch read returns **28 refs**: `development`, `master`, 22 open-PR head branches, and four unpaired historical branches:

- `AddingUnitTests`
- `RefactoringToHashBacking`
- `WindowsFormsEditor`
- `fix/context-validity-execution-gate`

The six refs previously recommended for manual deletion were manually removed by the repository owner. No script was run for that cleanup. The exact-two-branch Sith condition remains false, and the Pages manual publication gate must remain closed. Do not infer compliance from a successful evaluator workflow.

The 22 open PRs remain open and their head branches remain preserved. PRs #39 and #48 are superseded candidates from the earlier review, but neither PR has been closed. PR #42 remains a large, divergent draft candidate and is not safe to merge or port wholesale. Its exact-head validation is evidence about that PR branch, not the current development implementation. The current integrated source does not yet claim tick-atomic integer definition replacement or integer handle movement.

### Shared experience coordination

StoryBuilder's current destination register already references this `83ce7ac` experience brief and the owner-cleanup evidence. The FSM_API destination remains **FSM_API — Behavior Control Room**, with `canonicalRoute: null` and `readiness: unverified`.

The Control Room and five-beat cinematic are integrated source. Browser stations remain pedagogical models, not execution of the .NET runtime and not benchmark evidence. Artifact validation is not publication. The current Pages workflow still requires an explicit manual dispatch on `development`, `deploy: true`, a successful artifact, and an exact inventory containing only `development` and `master`.

No PR was closed, no branch was deleted by this work, no merge to `master`, NuGet publication, release, deployment, or credential change occurred.

## Superseding implementation and coordination checkpoint — 2026-12-07

This section supersedes the earlier experience brief checkpoint above. Historical entries remain as dated evidence; use the latest source/test and workflow checkpoints below for current status.

**Latest development documentation checkpoint:** [`71f4a6e6cbddb1968dbc90df9674200e48a18f45`](https://github.com/TrentBest/FSM_API/commit/71f4a6e6cbddb1968dbc90df9674200e48a18f45). Its exact-head .NET and Sith workflows are queued/pending at the time of this update. The most recent validated code/test checkpoint is [`4f5e972ebc0d430885e3c1b574adbfd7c2c0f5d5`](https://github.com/TrentBest/FSM_API/commit/4f5e972ebc0d430885e3c1b574adbfd7c2c0f5d5).

### Runtime, test, and policy changes

- The .NET 10 build/test job [#47758362223](https://github.com/TrentBest/FSM_API/actions/runs/47758362223) passed **513/513 tests**, with 0 failed, 0 skipped, 0 build warnings, and 0 build errors. NuGet artifact generation succeeded; publication was skipped.
- Added `Tests/IntegerBacked/FSMRuntime_ErrorAccounting_Tests.cs` and updated [API traceability](../API_TRACEABILITY_2.0.0.md), [public API contract](../FSM_API_2.0.0_PUBLIC_API_CONTRACT.md), and [readiness](../FSM_API_2.0.0_READINESS.md). The new tests characterize runtime-local counters, snapshot getters, cumulative thresholds, deferred direct-call cleanup, guard diagnostics, reset/initialization entry failures, and teardown Exit failures. This is not a declaration of complete string/integer error parity; [issue #61](https://github.com/TrentBest/FSM_API/issues/61) remains open.
- Selectively integrated PR #44's fail-closed Sith inventory handling in [`cbf1f557`](https://github.com/TrentBest/FSM_API/commit/cbf1f55705a546e7348c1792a6ec44209e9b63d8). Current development now fails the Sith check when branch inventory retrieval is `UNVERIFIED`; known `NON-COMPLIANT` inventory remains a development warning, and publication remains gated. The current workflow file is byte-identical to PR #44's file.
- Updated [branch reconciliation](../BRANCH_RECONCILIATION.md) with nine evidence-backed PR closure candidates: #23, #39, #40, #41, #44, #48, #52, #55, and #56. Closing those PRs would reduce open PRs from 22 to 13; if the owner then manually deletes their nine head refs, branch count would fall from 28 to 19. These are projections only. No PR was closed and no branch was deleted.

### StoryBuilder coordination

StoryBuilder's shared FSM_API destination register and repository experience roster now reference the current FSM_API evidence and branch gate. The latest StoryBuilder source head containing those updates is [`263184c0`](https://github.com/TrentBest/StoryBuilder/commit/263184c0f10223767bbb3b9ca6e005895813cd6e).

- StoryBuilder Pages [#47757872270](https://github.com/TrentBest/StoryBuilder/actions/runs/47757872270) passed static experience assembly, destination/roster validation, and artifact upload. Deployment and the canonical-branch publication gate were skipped.
- StoryBuilder .NET [#47757872395](https://github.com/TrentBest/StoryBuilder/actions/runs/47757872395) passed domain core, FSM_API/MicroBundle/FSM_COS/persistence adapters, Story Forge, console quickstart, interactive WebDemo, and associated unit/browser tests.
- StoryBuilder's live branch inventory remains three refs: `development`, `master`, and `feature/surps-storybuilder-pages`. Its destination remains unverified for live publication.
- FSM_API's destination remains **FSM_API — Behavior Control Room**, with `canonicalRoute: null` and `readiness: unverified`. Browser stations are teaching models, not .NET runtime execution or benchmark evidence.

The current FSM_API branch inventory remains **28 refs / 22 open PRs**. The exact `development` + `master` Sith condition is not met. No release, NuGet publication, Pages deployment, merge to `master`, PR closure, or branch deletion occurred.

## Current exact-head handoff — 2026-12-07

The current FSM_API development head is [`b842d00c1e3ea29487693eff5d864b55f0cd7476`](https://github.com/TrentBest/FSM_API/commit/b842d00c1e3ea29487693eff5d864b55f0cd7476). Exact-head .NET build/test/package and DocFX validation passed [#47758800796](https://github.com/TrentBest/FSM_API/actions/runs/47758800796); exact-head Pages contract, browser behavior, DocFX, provenance, Jazz Hands, and artifact upload passed [#47758801060](https://github.com/TrentBest/FSM_API/actions/runs/47758801060). Sith evaluator [#47758800772](https://github.com/TrentBest/FSM_API/actions/runs/47758800772) completed, but the live 28-ref inventory remains non-compliant with the exact `development` + `master` rule. The immediately preceding implementation/test checkpoint [`4f5e972ebc0d430885e3c1b574adbfd7c2c0f5d5`](https://github.com/TrentBest/FSM_API/commit/4f5e972ebc0d430885e3c1b574adbfd7c2c0f5d5) passed 513/513 tests [#47758362223](https://github.com/TrentBest/FSM_API/actions/runs/47758362223).

The integer error-accounting characterization is implemented and tested, but it does not close the larger integer mutation contract: replacement/unregistration are still synchronous, integer handle movement and handle-preserving replacement are not implemented, and callback-originated scheduler operations are not protected by a full per-handle operation scope. PR #42 remains a stale donor for design review, not an integrated implementation.

StoryBuilder development head [`7b6dc80672fb9eef61484dfe47d02b8eebb599d6`](https://github.com/TrentBest/StoryBuilder/commit/7b6dc80672fb9eef61484dfe47d02b8eebb599d6) passed its Pages artifact/CiAi contract checks [#47762461739](https://github.com/TrentBest/StoryBuilder/actions/runs/47762461739) and .NET/browser tests [#47762461797](https://github.com/TrentBest/StoryBuilder/actions/runs/47762461797). Its Sith policy failed [#47762461668](https://github.com/TrentBest/StoryBuilder/actions/runs/47762461668) because `feature/surps-storybuilder-pages` remains. No deployment occurred. Keep this destination unverified with no canonical route until authorized deployment and live-route observation.

No package publication, release, merge to `master`, deployment, credential change, PR closure, or branch deletion occurred.


## Superseding cleanup and exact-head checkpoint — 2026-12-07

Owner-authorized reconciliation closed nine unmerged, superseded/selectively integrated PRs: #23, #39, #40, #41, #44, #48, #52, #55, and #56. Each PR has a closure rationale in its conversation. The live inventory after closure is **28 branches / 13 open PRs**; the nine closed-PR head refs remain on the server, and the owner controls their deletion. Four historical unpaired refs remain preserved: `AddingUnitTests`, `RefactoringToHashBacking`, `WindowsFormsEditor`, and `fix/context-validity-execution-gate`. See [branch reconciliation](../BRANCH_RECONCILIATION.md) for the exact live branch list.

The current exact development checkpoint `b842d00c1e3ea29487693eff5d864b55f0cd7476` has now passed all three exact-head workflows: [.NET #47758800796](https://github.com/TrentBest/FSM_API/actions/runs/47758800796), [Documentation Pages artifact validation #47758801060](https://github.com/TrentBest/FSM_API/actions/runs/47758801060), and [Sith Policy #47758800772](https://github.com/TrentBest/FSM_API/actions/runs/47758800772). Sith correctly reports verified non-compliance because the live repository still has 28 refs rather than exactly `development` and `master`. The Pages artifact passed; deployment was not performed.

The Behavior Control Room remains source-integrated but unpublished. StoryBuilder's destination must continue to use `canonicalRoute: null` and `readiness: unverified` until owner-authorized deployment and independent live-route observation.

The next runtime domain review remains integer mutation semantics: definition replacement/unregistration are synchronous; tick-boundary replacement, handle-preserving rebind, integer handle movement, and complete callback re-entrancy protection are not integrated. PR #42 is still a divergent design donor; inspect and harvest only behavior backed by a clear contract and focused tests. Error-accounting parity issue [#61](https://github.com/TrentBest/FSM_API/issues/61) remains open.


## Control Room technical update — callback mutation boundary (2026-12-07)

The Behavior Control Room's technical model now includes a safe structural-mutation beat: while a host tick is processing its start-of-tick snapshot, callbacks may request definition replacement, unregistration, or instance removal. Those structural changes are applied FIFO at the end-of-tick boundary. The active callback handle is marked pending immediately so it cannot continue through later transition work, while sibling instances already selected for the tick can finish. Nested updates on the same runtime are rejected, and completed Exit callbacks are tracked so deferred teardown does not invoke them twice.

This is real integer-runtime implementation work, not a browser simulation claim. The corresponding browser station should teach the boundary visually, while clearly labeling itself as a pedagogical model rather than executing the .NET runtime. Regression coverage lives in the IntegerBacked mutation-boundary and lifecycle-edge-case test suites.

Latest implementation/test source: [963d72a7b39e8433e1ca9938563932e8a3a20099](https://github.com/TrentBest/FSM_API/commit/963d72a7b39e8433e1ca9938563932e8a3a20099). Exact-head .NET validation is pending in [run #47939331641](https://github.com/TrentBest/FSM_API/actions/runs/47939331641); the preceding Pages artifact validation passed in [run #47939237351](https://github.com/TrentBest/FSM_API/actions/runs/47939237351). Keep the destination unverified and unpublished until the owner authorizes deployment and the live route is independently observed.

Still outside this slice: handle-preserving replacement, integer instance movement, full API/diagnostic parity, and benchmark evidence.


## Control Room validation update — 2026-12-07

The callback mutation-boundary implementation is now validated at [85e88fcacbe830150175df9aa7be322c58248f90](https://github.com/TrentBest/FSM_API/commit/85e88fcacbe830150175df9aa7be322c58248f90). Exact-head .NET run [#47946762339](https://github.com/TrentBest/FSM_API/actions/runs/47946762339) passed 516/516 tests with zero failures/skips and a zero-warning, zero-error multi-target build; DocFX generation passed. Exact-head Pages artifact validation [#47946763076](https://github.com/TrentBest/FSM_API/actions/runs/47946763076) passed. These are validation results, not a deployment.

The lifecycle lesson must show the complete sequence: source Exit completes; the target identity is committed; the target's exit marker is reset; target Enter executes; if target Enter requests definition destruction, teardown exits the target exactly once. The browser station remains pedagogical and does not execute the .NET runtime.

The Behavior Control Room remains canonicalRoute null and readiness unverified pending owner-authorized deployment and independent live-route observation. Handle-preserving replacement, integer movement, diagnostic parity, and performance evidence remain open.


## Exact-head implementation, documentation, and StoryBuilder handoff — 2026-12-08

**Current development revision:** [`6cc49740172d407f3fd345d15561655952e98980`](https://github.com/TrentBest/FSM_API/commit/6cc49740172d407f3fd345d15561655952e98980).

The current integer runtime contract is now explicit and source-aligned:

- Callback-originated registration/replacement, unregistration, and instance removal are queued FIFO and committed at the end-of-tick structural mutation boundary. The active callback handle is marked pending immediately; other handles selected at tick start may finish. Nested updates on the same runtime are rejected. The queue also drains structural requests raised by teardown callbacks.
- Definition replacement is deliberately destructive. The previous definition's live handles are detached and destroyed, each eligible Exit path runs once, and the replacement is installed under the same integer definition ID. Callers create new instances after replacement. Equal numeric state IDs do not establish semantic identity; no implicit state-preserving rebind or migration is promised.
- This is synchronous callback re-entrancy ordering, not thread safety or cross-thread synchronization.

**Exact-head validation:**

- [.NET workflow #47982683991](https://github.com/TrentBest/FSM_API/actions/runs/47982683991) passed: all six configured library target frameworks built; .NET 10 tests **518 passed, 0 failed, 0 skipped**; 0 warnings and 0 errors. Package artifacts were generated; NuGet publication was skipped.
- [Pages workflow #47982684467](https://github.com/TrentBest/FSM_API/actions/runs/47982684467) passed the deployment-contract check, browser JavaScript syntax and behavior tests, source-link validation, DocFX generation, exact build provenance, Jazz Hands stamping, and artifact upload. The publication/deployment jobs were skipped.
- [Sith Policy #47982684136](https://github.com/TrentBest/FSM_API/actions/runs/47982684136) completed successfully as an evaluator. The direct live branch inventory still contains 28 refs, not exactly `development` and `master`; evaluator success is not branch-policy compliance.

**Next engineering gates:**

1. Define integer `MoveInstance` as an explicit transfer contract. A target definition and destination state must be identified; numeric equality alone must not imply semantic compatibility. Specify source Exit / target Enter timing, context and handle identity, scheduling counters, ownership, invalid destinations, and callback-time move ordering before exposing the API.
2. Complete equivalent string/integer diagnostic fault-injection coverage and resolve the documented differences in counter ownership, reset scope, exception reporting, and threshold cleanup (issue [#61](https://github.com/TrentBest/FSM_API/issues/61)).
3. Produce reproducible equivalent-workload string-versus-integer benchmarks with exact source, runtime, workload, and environment provenance.

The Behavior Control Room and five-beat arrival remain validated source/artifact content, not a published destination. StoryBuilder must keep `canonicalRoute: null` and `readiness: unverified` until an owner-authorized deployment and independent live-route observation. The browser stations are pedagogical models, not the .NET runtime executing in-browser or benchmark evidence.

Package version remains 1.0.13 on this development line. No merge to `master`, release, NuGet publication, Pages deployment, credential change, PR closure, or branch deletion is included.

## Control Room technical update — integer definition transfer (2026-12-09)

The earlier transfer-gap notes above are historical checkpoints and are superseded by this implementation update.

The integer runtime now exposes definition transfer through `FSMRuntime.MoveInstance`, the integer-native facade, and the concise `FSM_API.FsmApi.Interact` facade. The caller identifies the destination FSM and supplies an explicit source-state → destination-state mapping. The operation preserves handle ID, handle object, context identity, and current lifecycle-entry bookkeeping. It does not replay source Exit or destination Enter. The destination definition's processing group, process rate, and existing definition cadence phase govern subsequent scheduled updates.

Requests from callbacks join the FIFO end-of-tick structural-mutation boundary. The target definition object is revalidated at commit so a removed/replaced target is not silently accepted by reused integer ID. The existing immediate pending-destruction behavior still takes precedence: once Unregister marks the active handle pending, a later move request from that handle is rejected. A queued move is accepted for processing, but may be rejected at commit if its target or state mapping is no longer valid.

Regression tests live in `Tests/IntegerBacked/FSMRuntime_InstanceTransfer_Tests.cs`. Exact implementation/test checkpoint [e8ccff1](https://github.com/TrentBest/FSM_API/commit/e8ccff1f7e495076c8f0fb2f942f62478b145b2b) passed [workflow #48225483771](https://github.com/TrentBest/FSM_API/actions/runs/48225483771): **523 passed, 0 failed, 0 skipped** on .NET 10; configured library target builds succeeded with zero warnings/errors. The later documentation refresh is being validated independently. Package artifact generation is not publication.

This is definition-cohort transfer. The earlier per-handle scheduling Stage 2 proposal is superseded by the Renderer LOD cohort design in [issue #21](https://github.com/TrentBest/FSM_API/issues/21); no separate per-handle scheduler or cadence override is intended. Full string/integer diagnostic parity (issue #61) and reproducible equivalent-workload benchmarks remain open. The Behavior Control Room remains a teaching model, not in-browser .NET execution. StoryBuilder retains `canonicalRoute: null` and readiness `unverified`; no Pages deployment is claimed.

## Superseding transfer validation — cadence phase (2026-12-09)

The Stage 1 transfer suite now also verifies that a moved handle uses the destination definition's existing cadence phase. Exact implementation/test checkpoint [8024cf6](https://github.com/TrentBest/FSM_API/commit/8024cf64426a783bd6214454c7eaf36adc592faa) passed [.NET #48225984271](https://github.com/TrentBest/FSM_API/actions/runs/48225984271): **524 passed, 0 failed, 0 skipped**, with the configured library target-framework build succeeding at zero warnings/errors. This supersedes the earlier 523-test checkpoint. The latest documentation and Pages artifact checks remain separate exact-head gates; no Pages deployment or NuGet publication is claimed.

## Control Room experience update — definition-transfer station (2026-12-09)

The browser Control Room now has five navigable stations: Lifecycle, Override, Shared Definition, Definition Transfer, and Evidence Hatch. The new transfer station teaches the actual Stage 1 contract as a labelled browser model: confirm an explicit source-state → destination-state mapping, queue a transfer, and commit at the structural-mutation boundary. It visibly preserves handle/context identity and entry bookkeeping while moving the instance to the destination definition's processing group and cadence phase. The copy explicitly teaches definition-cohort transfer and states that process rate/cadence belong to the destination definition; no separate per-handle scheduler is part of the design.

The transfer station is not a browser execution of the C# runtime. Its controller and station interactions are covered by `scripts/test_fsm_api_experience.cjs`; the Pages workflow must pass the browser behavior, source-link, DocFX, provenance, and Jazz Hands checks before this artifact is called validated. A prior run at the CSS-only intermediate commit failed because the browser test harness had not yet been updated for the new station; the subsequent test-harness update is included in the current candidate and must pass before claiming validation. No Pages deployment is authorized or claimed.

## Threshold-ordering exact-head validation — 2026-12-09

The threshold-teardown precedence guard and its regression are validated at implementation checkpoint [de0f910](https://github.com/TrentBest/FSM_API/commit/de0f91047ef44870791f066a008dcca35da6cefe). Exact-head [.NET workflow #48227165725](https://github.com/TrentBest/FSM_API/actions/runs/48227165725) passed **525/525 tests**, 0 failed, 0 skipped; the configured library target-framework build succeeded with 0 warnings/errors. This supersedes the prior 524-test result.

The Control Room Pages artifact at [workflow #48227125334](https://github.com/TrentBest/FSM_API/actions/runs/48227125334), source revision `8610ec4b478a5e1dd02b9e502c1ee4bc507b1795`, passed the deployment contract, browser behavior, source-link, DocFX, provenance, and Jazz Hands checks. Its deploy/publication jobs were skipped. The browser transfer station is a teaching model; no live Pages deployment or NuGet publication is claimed.


## Superseding evidence refresh — 2026-12-09 (local; UTC workflow records 2026-12-10)

This section supersedes earlier branch-count and exact-head statements above; older checkpoints remain historical evidence.

- Latest exact-head validated checkpoint: [`f4bc518b8382c9942104e5b68ed64455b7e52a5d`](https://github.com/TrentBest/FSM_API/commit/f4bc518b8382c9942104e5b68ed64455b7e52a5d).
- .NET: [run #48456174723](https://github.com/TrentBest/FSM_API/actions/runs/48456174723), 534/534 tests, all six library target frameworks compiled, zero warnings/errors; DocFX documentation generation passed.
- Pages: [run #48456175160](https://github.com/TrentBest/FSM_API/actions/runs/48456175160), browser behavior, contract, source links, DocFX, provenance, Jazz Hands, and artifact upload passed; artifact size 68,666,559 bytes. Deployment skipped.
- Sith: [run #48456174728](https://github.com/TrentBest/FSM_API/actions/runs/48456174728), inventory evaluation completed; the live inventory is 28 refs and does not satisfy the exact-two-branch policy.
- 13 open PRs remain. Their head branches are preserved. The 13 unpaired refs are not presumed safe to delete; compare results and source/history review belong in the branch reconciliation ledger.
- The Behavior Control Room remains a validated artifact, not a live route. StoryBuilder retains `canonicalRoute: null` and `readiness: unverified`.
- No release, NuGet publication, Pages deployment, merge to `master`, credential change, PR closure, or branch deletion is included.

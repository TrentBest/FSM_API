![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg)

# FSM_API Branch Reconciliation Ledger

**Purpose:** Reconcile pre-Sith-policy branches deliberately before reducing the repository to the two enduring branches, `master` and `development`.

**Policy:** Preserve unique value before retirement. This ledger is an audit record, not permission to merge or delete branches. Trent retains responsibility for manual deletion once the ledger explicitly marks the repository ready.

**Audit baseline:** comparisons below use `development` as the base branch. Counts are GitHub compare results observed during the 2026-10-25 audit. A branch can be far behind and still contain valuable unique commits. Do not merge an entire divergent branch merely to preserve a subset.

## Branch inventory

| Branch | Compare with development | Unique content observed | Reconciliation disposition |
|---|---:|---|---|
| `master` | Protected end-state branch | Current published/release baseline | Keep as enduring branch; no changes made by this audit. |
| `development` | Baseline | Current integration target | Keep as enduring branch; audit and reconcile here. |
| `feature/fsm-api-2.0` | 93 ahead / 368 behind; 90 changed files | Broad 2.0 implementation; string-runtime changes, IntegerBacked implementation and tests | **Primary implementation source to review**, not a wholesale merge candidate. Reconcile selectively against development and sibling feature branches. |
| `feature/fsm-api-2.0-work` | 24 ahead / 368 behind; 64 changed files | Integer-backed types/runtime and tests; shared merge base with next/registry variants | Pairwise compare metadata reported one commit of divergence in each direction, but direct file fetch now confirms the workflow file has the exact same blob SHA (`730cd4dd444dae2a6de89f2f53af37b9499cdcc5`) on all three branches. No workflow-content difference exists among these refs. The shared implementation/test footprint is therefore effectively duplicated; confirm exact head ancestry/commit metadata before choosing a canonical ref. |
| `feature/fsm-api-2.0-next` | 24 ahead / 368 behind; 64 changed files | Same reported implementation/test change set as work/registry variants | Direct fetch confirms the workflow content is identical to the other two variants (blob `730cd4dd444dae2a6de89f2f53af37b9499cdcc5`). Exact head/ancestry verification remains before selecting a canonical feature branch. |
| `feature/fsm-api-2.0-registry` | 24 ahead / 368 behind; 64 changed files | Same reported implementation/test change set as work/next variants | Direct fetch confirms the workflow content is identical to the other two variants (blob `730cd4dd444dae2a6de89f2f53af37b9499cdcc5`). The branch name alone does not prove a distinct registry implementation; exact head/ancestry verification remains. |
| `feature/integer-backed-runtime` | 1 ahead / 366 behind; 2 changed files relative to development; 3 commits relative to feature/fsm-api-2.0 | Adds `FSM_API/IntegerBacked/FSMRegistry.cs` and `Tests/IncrementalVersionTests.cs`; also changes project version | **Must be reviewed explicitly.** The registry is an older dictionary-backed design, distinct from the direct-indexed runtime. Search history shows a later commit, `a30c8ff8`, titled “fix: remove incomplete integer-backed registry scaffold”; therefore preserve the design/history as evidence, but do not merge the registry blindly. The incremental test is a version-provenance marker, not behavioral coverage. |
| `RefactoringToHashBacking` | 2 ahead / 368 behind; 7 changed files | Hash-oriented changes in FSM, handle, state, transition, interaction, and context | Review as historical design evidence. Compare its behavior and tests with the 2.0 canonical-ID design; preserve any useful collision-safe lookup insight, but do not merge wholesale. |
| `fix/manual-any-state-evaluation` | 15 ahead / 70 behind; 3 changed files | Changes FSM/handle and any-state transition tests | **Behavioral fix candidate.** Inspect commit diffs and tests against current 2.0 behavior; port only if still applicable and covered by tests. |
| `docs/readme-standard` | 4 ahead / 322 behind; 3 changed files | README, `Documentation/FSM_API_2.0.0_READINESS.md`, workflow | **Documentation preservation candidate.** Readiness tracker is especially relevant; compare its claims with current source before adopting. |
| `docs/benchmarking` | 3 ahead / 361 behind; 3 changed files | Benchmark documentation and README/workflow edits | Preserve benchmark methodology and measured results only if reproducible and still representative. |
| `AddingUnitTests` | 2 ahead / 472 behind; 5 changed files | Additional/changed tests and project configuration | Inspect exact test additions and coverage before retirement; port any non-duplicate tests. |
| `WindowsFormsEditor` | 2 ahead / 565 behind; 16 changed files | Separate Windows Forms editor project and UI source/resources | Historical editor appears distinct from core runtime. Decide whether to archive/document its status or preserve a reference; do not pull UI dependencies into the core package. |
| `HireMeFSMDemo` | 1 ahead / 577 behind; workflow-only diff | Workflow change | Review whether the workflow change has any current value; otherwise likely retirement candidate after evidence check. |
| `Splitting-FSM_API-class-into-multiple-partial-classes` | 0 ahead / 632 behind; no unique commits | No commits unique relative to development | Candidate for retirement after final head/ancestry confirmation. |
| `TargetingStarcraft2DotNet` | 0 ahead / 599 behind; no unique commits | No commits unique relative to development | Candidate for retirement after final head/ancestry confirmation. |
| `TickCountingSystem` | 0 ahead / 468 behind; no unique commits | No commits unique relative to development | Candidate for retirement after final head/ancestry confirmation. |

## Integer integration findings

The integer integration branch must not be conflated with the current IntegerBacked runtime:

- `feature/fsm-api-2.0` contains a direct-indexed `FSMRuntime` and a separate `IntegerBacked.FsmApi` facade.
- `feature/integer-backed-runtime` contains an older `FSMRegistry` keyed by dictionaries and a different handle type. It rejects duplicate definitions rather than replacing them, returns read-only views of instances, and has a static registry lifetime. These are different lifecycle and concurrency semantics, not just alternative storage syntax.
- The registry code has no visible synchronization around its static dictionaries/lists or handle counter. Its `Clear()` resets the handle ID counter, which merits stale-handle/ID-reuse review if this design is ever revived.
- The incremental-version test asserts a constant string against itself. It records a claimed version marker but does not verify the package's actual assembly/package version or runtime behavior.
- Search history includes commit `8a4cda4d` (“Add integer-backed FSM registry”) and later `a30c8ff8` (“fix: remove incomplete integer-backed registry scaffold”). Treat the old registry as a historical design candidate, not an automatically approved implementation.

## Required gates before manual branch deletion

- [ ] Confirm exact head SHAs and ancestry for `feature/fsm-api-2.0-work`, `feature/fsm-api-2.0-next`, and `feature/fsm-api-2.0-registry`. Their workflow file content is identical by blob SHA, so the remaining decision is commit ancestry/canonical-reference choice, not workflow content.
- [ ] Inspect and reconcile all 93 unique commits / 90-file change set from `feature/fsm-api-2.0` against current `development`; document what is ported, superseded, or intentionally excluded.
- [ ] Inspect any-state fix branch and port relevant behavioral fixes/tests if still valid.
- [ ] Inspect test-only, benchmark, README/readiness, and Windows Forms branches for unique useful artifacts.
- [ ] Resolve the integer registry versus direct-indexed runtime design explicitly; test sparse IDs, memory growth, thread safety, lifecycle, handle-ID wrap/reuse, and string/integer API parity.
- [ ] Confirm core remains dependency-free and engine-agnostic.
- [ ] Run the relevant build/test/CI checks after any port; do not infer success from branch comparison alone.
- [ ] Update this ledger with commit SHAs, exact file/test dispositions, CI evidence, and a clear **READY FOR MANUAL BRANCH DELETION** status only after all gates are satisfied.

## Follow-up audit notes (2026-10-25)

- Direct fetch of `.github/workflows/dotnet.yml` from `feature/fsm-api-2.0-work`, `feature/fsm-api-2.0-next`, and `feature/fsm-api-2.0-registry` returned the same blob SHA, `730cd4dd444dae2a6de89f2f53af37b9499cdcc5`. The earlier statement that the branches had workflow differences is corrected: their file contents are identical; commit-level ancestry still needs exact verification.
- Re-ran compares against current `development`: `fix/manual-any-state-evaluation` is 15 ahead / 72 behind and changes `FSM_API/FSM.cs`, `FSM_API/FSMHandle.cs`, and `Tests/FSM_API_AnyStateTransition_Tests.cs` (230 added test lines). Current `development` already has the first six test methods in that file; the branch's genuinely additional tests are `EvaluateConditions_IncludesAnyStateTransitions_AndUpdatesHandle`, `EvaluateConditions_AnyStateMatchPreemptsTrueRegularTransition`, `EvaluateConditions_InvalidAnyStateTargetIsSkippedBeforeGuard`, `EvaluateConditions_NoMatchingTransitionLeavesStateUnchanged`, `EvaluateConditions_SkipsTargetRemovedByGuard`, `EvaluateConditions_DoesNotRecordTargetRemovedByExitCallback`, `Step_DoesNotRecordTargetRemovedByExitCallback`, and `EvaluateConditions_ContinuesAfterThrowingAnyStateGuard`. These are valuable candidate regressions. Inspect each against current `FSMHandle`/`FSM` behavior and port tests first where they represent intended contracts; the old source implementation is divergent and must not be copied wholesale.
- `AddingUnitTests` is 2 ahead / 474 behind and changes interaction/internal API, project configuration, and `FSM_API_FSMState_Tests.cs` (104 added lines). Its state tests include invalid-name validation, callback setter invocation/null handling, and `ToString` formatting; current `development` already tests constructor validation and direct Enter/Update/Exit actions, so port only distinct assertions after checking current API names and intended public surface.
- `docs/benchmarking` is 3 ahead / 363 behind and adds `Documentation/Benchmarking.md` (181 lines) plus README/workflow edits. The document links the executable `FSM_API_Benchmark` companion repository and dates the 1/10/50-group results (305.1 ns / 360 B; 3,115.7 ns / 3,600 B; 15,736.6 ns / 18,000 B) to September 2026 against FSM_API 1.0.13. Preserve its evidence-chain/methodology, but rerun before presenting these as representative of 2.0.
- `RefactoringToHashBacking` is 2 ahead / 370 behind and edits six runtime source files plus workflow. It includes both string dictionaries and integer-ID collections; this is evidence of an incomplete hybrid approach, not proof of collision-safe identity. Do not merge wholesale.
- `WindowsFormsEditor` adds a standalone `net8.0-windows` WinForms project referencing released FSM_API 1.0.5. Keep it outside the dependency-free core; decide whether its source is worth preserving as a separate sample/archive artifact before branch retirement.

## Current status

**Not ready for manual branch deletion.** This is the first inventory pass; several branches contain unreviewed unique changes, and the three 24-commit 2.0 variants still need exact-head verification. No branches have been merged or deleted by this audit. No package has been published.


## Follow-up audit notes (2026-10-25, readiness document and integer-branch history)

- Read `Documentation/FSM_API_2.0.0_READINESS.md` from `docs/readme-standard` (blob `906e21c7d937d1639c2774aec7658b7a2c3d7318`). The checklist is appropriately cautious: it does not promise a public selector/API shape or performance before implementation and tests verify them; it calls for parity across lifecycle, transitions, processing groups, deferred mutation, handles, identity boundaries, benchmarks, downstream FSM_COS review, clean consumer restore, metadata/migration notes, and an explicit owner approval gate for NuGet publication. Preserve this checklist as the release-gate source, then reconcile it into `development` once the actual 2.0 public API is decided. No gate is marked complete by the existence of this document.
- Recompared `feature/fsm-api-2.0-work`, `feature/fsm-api-2.0-next`, and `feature/fsm-api-2.0-registry` against the current `development` head `e1230bb3cc893da2bf0f2b4a467c7b39a159b7dc`: each reports 24 ahead / 372 behind, merge base `1c91094f1541ec3c3d15bc92aefc9223def224b1`, and the same 64-file footprint. All three have the same workflow blob, but compare results alone do not prove identical heads or ancestry. Keep the exact-head check open; do not nominate a canonical branch based only on the names or matching file lists.
- Integer branch version discrepancy: `feature/integer-backed-runtime/FSM_API/FSM_API.csproj` declares package version `1.0.15`, whereas the historical release baseline in the ledger is FSM_API 1.0.13. Treat this as branch-local metadata, not proof that 1.0.15 was published. The branch's only commit unique to current development adds the version/project-file change and a 46-line `IncrementalVersionTests.cs`; its test does not establish package provenance or runtime correctness.
- Historical registry commits are now source-verified: `8a4cda4d2f534b7b664f2a0aa90a198b0fbcca4a` added a static dictionary registry with unsynchronized collections and a resetting handle counter; `a30c8ff8ddf061c694f470dfa9b86077032b5d1a` later removed that exact scaffold. This confirms that the older registry was explicitly withdrawn, so preserve its design rationale/history but do not resurrect it without a new design decision.
- Readiness document's central direction is compatible with the current reconciliation: do not freeze downstream FSM_COS integration while integer backing is finished, but keep FSM_API 2.0 release readiness gated on a verified backing contract and behavioral parity.

## Current status

**Not ready for manual branch deletion.** The readiness checklist has been reviewed but not yet reconciled into the active development docs; exact head ancestry for the three sibling 2.0 branches remains unverified; the 2.0 implementation and its tests remain unreviewed as a whole. No branches have been merged or deleted by this audit. No package has been published.


- Exact sibling head commits retrieved: `feature/fsm-api-2.0-work` = `ba2dd5d26a91c928ce8b2fdcadc72dfc9829935f`; `feature/fsm-api-2.0-next` = `1dd4449c265595a45c6b4190907a2bc8c38721d7`; `feature/fsm-api-2.0-registry` = `7d731c747435c41e596e16ef9dfb80609e4564d0`. Pairwise comparisons give the same merge base `d45c7aae8c595cb470683701df12205824bceb4f`, one commit ahead/behind each way, and report only `.github/workflows/dotnet.yml` as changed. The three heads each use the same commit message, “ci: keep FSM_API NuGet publication disabled,” and the workflow blob is identical across branches. This strongly suggests equivalent CI edits committed independently, not three separate implementation deltas. Final tree/ancestry verification and canonical-reference selection remain open; do not delete a branch yet.


## Follow-up audit notes (2026-10-25, integer-backed 2.0 source review)

- Recompared the three sibling CI branches against one another. feature/fsm-api-2.0-work vs feature/fsm-api-2.0-next and feature/fsm-api-2.0-work vs feature/fsm-api-2.0-registry each report a shared merge base d45c7aae8c595cb470683701df12205824bceb4f, one commit unique on each side, and only .github/workflows/dotnet.yml changed. This corroborates that their branch-specific difference is the separately committed workflow edit; keep the branches until the repo owner chooses the canonical reference and the exact tree/ancestry check is complete.
- Compared current development with feature/fsm-api-2.0: current compare reports 93 commits ahead / 374 behind and a large, coherent implementation/test footprint. This is not a merge recommendation: the feature branch contains broad legacy-runtime edits plus a separate integer-backed subsystem, so reconcile contracts and tests selectively.
- Read the branch's FSM_API/IntegerBacked/FsmApi.cs, FSMRuntime.cs, and FSMBuilderInt.cs directly. The integer facade currently lives in TheSingularityWorkshop.FSM_API.IntegerBacked.FsmApi and exposes a separate static runtime; it does not itself preserve the legacy API entry point as the facade over one shared runtime. The builder rejects negative FSM/state/group identities, rejects duplicate state IDs, and refuses to build an empty definition, which differs from the legacy safe empty-builder behavior documented for compatibility. These are public-contract decisions, not just implementation details, and need explicit parity tests/API review before adoption.
- The runtime stores definitions and process counters in arrays indexed by FSM_ID, expands capacity to FSM_ID + 1, and scans the full definition-array length during Update/UpdateAll. Thus a sparse or very large ID can cause disproportionate allocation and iteration; this does not meet the stated preference for an internal sparse-ID mapping. Avoid hash-only identity, but use a collision-safe mapping/index strategy internally if sparse IDs are required.
- The reviewed runtime's Register, CreateInstance, RemoveInstance, GetInstances, Unregister, and update loops access mutable arrays/lists without visible synchronization. CreateInstance uses _nextHandleID++; the shown source does not establish wraparound safety or stale-handle protection. This is a source-review risk list, not a verified runtime-test failure; verify the complete runtime and concurrency semantics before treating the branch's tests as sufficient.
- The integer builder starts _initialStateID at FSM.AnyStateIdentifier; the reviewed BuildDefinition() only validates the initial ID when it differs from that sentinel. Confirm that sentinel semantics and default-initial-state behavior are intentional and match the legacy builder before porting.
- Next critical-path work: establish the public API and compatibility contract first; write parity/edge/concurrency tests against that contract; then adapt the runtime representation for sparse IDs, thread safety, and handle lifecycle; only then benchmark and update readiness evidence. Do not merge the integer subsystem wholesale and do not publish NuGet without explicit owner approval.

## Current status

**Not ready for manual branch deletion.** Source inspection has identified concrete API parity, sparse-ID, synchronization, and handle-lifecycle questions that must be resolved before the main 2.0 implementation can be considered reconciled. Current readiness remains **approximately 50% (provisional)**: branch inventory and major design risks are documented, but the public API contract, selective implementation reconciliation, behavioral/concurrency tests, 2.0 benchmarks, downstream compatibility, consumer restore, and final release gates remain incomplete. No branches have been merged or deleted by this audit. No package has been published.


## Follow-up audit notes (2026-10-25, any-state regression-test harvest)

- Re-fetched `Tests/FSM_API_AnyStateTransition_Tests.cs` from current `development` and `fix/manual-any-state-evaluation`. Current development already contains six related tests, but the branch has eight additional cases that are not present by test name:
  1. `EvaluateConditions_IncludesAnyStateTransitions_AndUpdatesHandle`
  2. `EvaluateConditions_AnyStateMatchPreemptsTrueRegularTransition`
  3. `EvaluateConditions_InvalidAnyStateTargetIsSkippedBeforeGuard`
  4. `EvaluateConditions_NoMatchingTransitionLeavesStateUnchanged`
  5. `EvaluateConditions_SkipsTargetRemovedByGuard`
  6. `EvaluateConditions_DoesNotRecordTargetRemovedByExitCallback`
  7. `Step_DoesNotRecordTargetRemovedByExitCallback`
  8. `EvaluateConditions_ContinuesAfterThrowingAnyStateGuard`
- The most valuable gaps are mutation during evaluation (a guard removes a proposed target; an exit callback removes a target after the guard succeeds) and exception resilience when an any-state guard throws. The branch uses direct `FSM`/`FSMHandle` construction for some cases, so adapt test setup to current public/internal API rather than copying the old file verbatim.
- The candidate tests have not yet been ported or run against current development. They are not evidence that current development fails; they are an evidence-backed regression-test harvest list. Next action should be to add/adapt the cases on development, run the relevant test suite/CI, then inspect any failing expectations before deciding whether a minimal source fix is warranted.
- Latest compare at this audit: `development` head `5b9a0864623e7a49e1c933e350e20c5ac193d4d4`; `fix/manual-any-state-evaluation` is 15 commits ahead / 77 behind, with three changed files (`FSM.cs`, `FSMHandle.cs`, and the test file). No branch was merged or deleted.

## Current status

**Not ready for manual branch deletion.** The any-state branch contains a concrete list of candidate regression tests, but none of the eight additional cases has been ported and verified on current development yet. Overall 2.0 readiness remains **approximately 50% (provisional)**. No branches have been merged or deleted by this audit. No package has been published.

## Follow-up audit notes (2026-10-25, regression tests committed)

- Added three focused tests to current development in commit [46fe6ec](https://github.com/TrentBest/FSM_API/commit/46fe6ec7f330a71528214f8e9582491ce5ec4de8):
  - `EvaluateConditions_SkipsAnyStateTargetRemovedByGuard`
  - `EvaluateConditions_DoesNotCommitTargetRemovedByExitCallback`
  - `EvaluateConditions_ContinuesAfterThrowingAnyStateGuard`
- These exercise target removal during a guard, target removal during the outgoing state's exit callback, and continuation after a throwing Any-State guard. They are tests under verification, not yet confirmed passing.
- GitHub Actions .NET workflow run [40164015816](https://github.com/TrentBest/FSM_API/actions/runs/40164015816) was queued for commit `46fe6ec7f330a71528214f8e9582491ce5ec4de8` when checked. Wait for its result and inspect any failures before changing production code. No local test run was performed.
- Readiness remains **approximately 50% (provisional)**; this narrow test addition does not resolve the 2.0 API contract, integer runtime architecture, concurrency, benchmarks, consumer compatibility, or release gates. Still **not ready for manual branch deletion**. No branches merged/deleted; no NuGet package published.

## Follow-up audit notes (2026-10-25, CI failure and callback-mutation fix)

- CI run [40164015816](https://github.com/TrentBest/FSM_API/actions/runs/40164015816) for test commit `46fe6ec` completed with **3 failed / 424 passed**. The three failures were the newly added Any-State tests. Inspection showed two problems: those tests called `EvaluateConditions()`, which filters transitions by the current state's `From` value and therefore does not evaluate the Any-State sentinel; and the runtime's `FSM.Step` could commit a target that a guard or Exit callback had removed.
- Fixed `FSM_API/FSM.cs` in [9d442da](https://github.com/TrentBest/FSM_API/commit/9d442da217783e0a1100f953c4dcbe87013aebdb): re-check the target after user guard code and after the current state's Exit callback, and do not commit a target removed by either callback. When Exit removes the target, preserve the current state identity and clear the handle's entered-state flag.
- Adapted the three tests to exercise Any-State behavior through `FSMHandle.Update()` and match deferred-entry lifecycle semantics in [8dfaf76](https://github.com/TrentBest/FSM_API/commit/8dfaf76d37695e8174bc61f6f61ccf9e76a82e1b). The follow-up CI run is expected to validate these changes; no passing result claimed yet.
- The initial failed run did not pack a package or publish NuGet; the publish job was skipped. No branches merged/deleted. Readiness remains **approximately 50% (provisional)** and the repo is **not ready for manual branch deletion** until follow-up CI and broader 2.0 reconciliation are complete.


## Follow-up audit notes (2026-10-25, verified Any-State regression fix)

- [x] Verified the latest development commit `b3227f5fe7e793d31c49a859ab4877a8e7f913d4` in [workflow #636](https://github.com/TrentBest/FSM_API/actions/runs/40166555251): build/test/package and documentation succeeded; the test suite passed **427/427**; NuGet publishing was skipped.
- [x] The validated change set includes transition-list snapshots during evaluation, passes the owning `FSMHandle` into transition evaluation so direct handles receive state-entry updates, and corrects the throwing-guard test fixture.
- [x] Updated `Documentation/FSM_API_2.0.0_READINESS.md` to replace its stale 2026-10-19 status with the current CI evidence and retain the provisional **50%** readiness estimate.
- [ ] Continue the full 2.0 source/API reconciliation, sparse-ID and concurrency/lifecycle design, behavior parity, repeatable benchmark comparison, downstream compatibility, and release-gate review.

**Current status:** CI for the latest targeted regression fix is green, but the repository is **not ready for manual branch deletion**. The broader branch-preservation gates remain open. No branches have been merged or deleted, and no NuGet package has been published.


## Current audit refresh (2026-10-29)

This section supersedes the old branch-count snapshot above for the **current inventory**. Historical ahead/behind counts and dated findings remain useful audit history but must not be treated as current values.

GitHub's live branch search returned exactly these 18 refs on 2026-10-29:

```text
AddingUnitTests
HireMeFSMDemo
RefactoringToHashBacking
Splitting-FSM_API-class-into-multiple-partial-classes
TargetingStarcraft2DotNet
TickCountingSystem
WindowsFormsEditor
benchmark-contract-docs
development
docs/benchmarking
docs/readme-standard
feature/fsm-api-2.0
feature/fsm-api-2.0-next
feature/fsm-api-2.0-registry
feature/fsm-api-2.0-work
feature/integer-backed-runtime
fix/manual-any-state-evaluation
master
```

The canonical set is `master` + `development`; the other 16 refs remain under audit. No branch was deleted, no stale PR was merged, and `master` was not changed.

### Refreshed comparisons and new evidence

| Branch | Current compare against `development` | Required disposition work |
|---|---|---|
| `RefactoringToHashBacking` | 2 ahead / 469 behind; six runtime source files plus workflow changed | Reconcile runtime semantics and tests; not safe to retire yet. |
| `AddingUnitTests` | 2 ahead / 573 behind; interaction/internal API, project files, and FSM state tests changed | Extract and port distinct useful test coverage; not safe to retire yet. |
| `fix/manual-any-state-evaluation` | 15 ahead / 171 behind; FSM, handle, and Any-State tests changed | Correctness review and selective integration are still required; PR #23 is draft. |
| `benchmark-contract-docs` | 1 ahead / 84 behind; unique `Documentation/Performance/BenchmarkingContract.md` | Reconcile and preserve useful benchmark contract content; ensure links resolve. |
| `docs/benchmarking` | 3 ahead / 463 behind; benchmark guide, README, workflow | Reconcile user-facing guidance; do not copy the branch's workflow wholesale. |
| `docs/readme-standard` | 4 ahead / 424 behind; README, readiness, workflow | Compare onboarding and release claims to current code and the Workshop documentation standard. |

Comparison counts may change as `development` advances; each must be refreshed again before final disposition. The two owner-approved candidates (`HireMeFSMDemo`, `WindowsFormsEditor`) remain candidates only until the same commit/reference/PR audit is complete. Branches previously observed with zero commits ahead also need current-tip and reference checks.

### Latest CI finding

- [Run 40956077990](https://github.com/TrentBest/FSM_API/actions/runs/40956077990) failed during test compilation: `Tests/IntegerBacked/FSMCompiler_Tests.cs` indexed an `IReadOnlyCollection<FSMTransition>` at lines 180–181.
- The test was corrected to select the single transition through `System.Linq.Enumerable.Single(...)` in commit [`da04cc8`](https://github.com/TrentBest/FSM_API/commit/da04cc89dbaaa30fa734f81a39b164c90b1997db).
- Follow-up run [40961786751](https://github.com/TrentBest/FSM_API/actions/runs/40961786751) was in progress at the time of this refresh. Do not mark the compile failure resolved until that run (or a newer run on the current `development` head) completes successfully and the relevant test job is green.

### Sith / CiAi coordination

The FSM_API workflow contains a live `sith_branch_policy` job for an explicitly requested publish. It queries the live GitHub branch inventory and requires exactly `development master`, and requires `refs/heads/master`; the publish job requires that gate to succeed. The current extra branches therefore block publication. Build/test/package checks may run without satisfying the publish gate, and passing the gate does not authorize a release.

CiAi already tracks the reusable fail-closed policy and branch audit in [issue #22](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/22) and [issue #23](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/23). Keep this repository's live gate and CiAi's reusable evidence/authorization work coordinated; do not create a parallel policy engine or weaken either check.

### Current disposition

**Audit remains IN PROGRESS. No branch is being declared ready for deletion in this refresh.** Final owner-facing deletion recommendations must be delivered once, after all unique code/tests/docs/workflow behavior is reconciled, CI evidence is current, and all PR/reference checks are complete.


## Branch-by-branch reconciliation refresh — 2026-10-29 22:10 UTC

The following live compare counts were refreshed against `development` after the README/benchmark-documentation integration. Ahead/behind counts are a point-in-time snapshot; refresh them again before the final owner report.

| Noncanonical branch | Ahead / behind | Unique work and current disposition |
|---|---:|---|
| `feature/fsm-api-2.0` | 93 / 483 | Main historical 2.0 branch. The direct-indexed IntegerBacked implementation and most of its core tests have been selectively integrated. Exact blob comparison shows 30 IntegerBacked source/test files identical between this branch and current `development`; `FSMRuntime.cs` differs only by the lifecycle correction in `development` that clears `IsRegistered` when a handle is removed. Current `development` additionally contains compiler/decompiler, facade, replacement-lifecycle tests, and newer regression coverage. Remaining differences include older string API/identifier refactors, old context abstractions, version/project metadata, and a legacy incremental-version test; review those individually. Not safe to retire until the remaining diff/commit/PR audit is complete. |
| `feature/fsm-api-2.0-work` | 24 / 483 | Compared with `feature/fsm-api-2.0`, this branch has one branch-only commit and its only changed file is `.github/workflows/dotnet.yml`; it is 70 commits behind the main feature branch. The current development workflow already has a stricter Sith publish gate. No unique runtime implementation identified; final reference/PR check remains. |
| `feature/fsm-api-2.0-next` | 24 / 483 | Same result as `-work`: one branch-only workflow commit relative to the main feature branch, 70 commits behind it. Workflow content is superseded by current development's release gate; final reference/PR check remains. |
| `feature/fsm-api-2.0-registry` | 24 / 483 | Same result as `-work` and `-next`: one branch-only workflow commit relative to the main feature branch, 70 commits behind it. No unique registry behavior established by the current diff; final reference/PR check remains. |
| `feature/integer-backed-runtime` | 1 / 481 | Its 3 commits relative to the main 2.0 feature branch are limited to workflow, old project metadata, an obsolete `FSMRegistry.cs` scaffold, and `Tests/IncrementalVersionTests.cs`. The registry scaffold was later removed from the main feature branch; the version test is not behavioral evidence. No unique implementation should be merged. Final reference/PR check remains. |
| `RefactoringToHashBacking` | 2 / 483 | Compared with the main 2.0 feature branch, its only branch-only commit changes the workflow. Its runtime code is older shared history; integer IDs/hash fields in that history are superseded by the separately modeled direct-indexed IntegerBacked runtime. Current development contains the relevant newer runtime implementation and lifecycle behavior. Final reference/PR check remains. |
| `fix/manual-any-state-evaluation` | 15 / 185 | The useful behavior and regression intent have been selectively integrated into development: manual evaluation now includes Any-State-first ordering, canonical and legacy markers, invalid/mutated-target handling, state/lifecycle updates, and guard-failure isolation. Development tests now cover the distinct cases from the branch, including scheduled target removal. The branch source is divergent and must not be merged wholesale. PR #23 remains a draft; review its remaining source diff and preserve the PR record before final branch disposition. |
| `AddingUnitTests` | 2 / 587 | Four distinct FSMState regression cases from this branch were added to development: setting each callback to null replaces a throwing callback with a no-op, and `ToString` includes the state name. The branch's old project targets/version and historical `GetCurrentTick` surface are obsolete relative to current development; no blanket project/API merge is warranted. Final reference/PR check remains. |
| `Splitting-FSM_API-class-into-multiple-partial-classes` | 0 / 747 | No branch-only commits in the current comparison. Verify no external references or open PRs, then include in final disposition. |
| `TickCountingSystem` | 0 / 583 | No branch-only commits in the current comparison. Verify no external references or open PRs, then include in final disposition. |
| `TargetingStarcraft2DotNet` | 0 / 714 | No branch-only commits in the current comparison. Verify no external references or open PRs, then include in final disposition. |
| `HireMeFSMDemo` | 1 / 692 | Owner says the old console résumé/pagination demo is no longer needed. The only branch-only diff is a workflow change; current development's workflow is stricter. No demo relocation is planned. Final reference/PR check remains. |
| `WindowsFormsEditor` | 2 / 680 | Contains the separate WinForms editor project/resources; owner says it is no longer needed. No editor code is being moved into the core library. Current compare shows no dependency from core code; final reference/PR check remains. |
| `benchmark-contract-docs` | 1 / 97 | Its unique `Documentation/Performance/BenchmarkingContract.md` has been preserved on development in commit [`8e77026`](https://github.com/TrentBest/FSM_API/commit/8e7702601b0fc54496ce5510a6d63073a1a0f8ca), with the current ledger link and status date. PR #25/reference state still needs final review. |
| `docs/benchmarking` | 3 / 476 | Its reader-facing `Documentation/Benchmarking.md` is preserved in commit [`998097c`](https://github.com/TrentBest/FSM_API/commit/998097cb5af344dcc5bd72dea2691b039551f4b1); README links to both benchmark documents. The old README-only material and workflow diff are not copied wholesale; current README content is based on the more complete readme-standard branch and the current workflow already triggers development. PR #20/reference state still needs final review. |
| `docs/readme-standard` | 4 / 437 | Its onboarding content has been adapted into the current README in commit [`372f65e`](https://github.com/TrentBest/FSM_API/commit/372f65e324bd3be69b84b917064b8bd50fac88af), with the Workshop five-section structure, current 2.0 status, and benchmark links. The readiness checklist was refreshed in [`5c8fda4`](https://github.com/TrentBest/FSM_API/commit/5c8fda4411aca22168d1132e3547b516b713aaf2); the old workflow diff is superseded by the current workflow. PR #22/reference state still needs final review. |

### Current validation

- [Run 40963005517](https://github.com/TrentBest/FSM_API/actions/runs/40963005517) passed the README update: build/test/package preparation and documentation validation succeeded; NuGet publication was skipped.
- [Run 40962586952](https://github.com/TrentBest/FSM_API/actions/runs/40962586952) passed with 424 tests, 0 failures, 0 skipped; documentation validation and DocFX succeeded.
- [Run 40963470313](https://github.com/TrentBest/FSM_API/actions/runs/40963470313) is validating the subsequent legacy Any-State marker regression. Its test job passed with 425 tests, 0 failures, 0 skipped; its documentation job was still in progress at this snapshot. Treat the run as fully green only after the entire workflow completes.

### Disposition remains blocked

The remaining required work is a final review of the full 93-commit main 2.0 feature history, PR states and branch references, the remaining docs PRs, and current CI on the latest development head. This ledger deliberately does not provide a deletion list yet. No branch has been deleted and no NuGet package has been published.


## Explicit disposition of remaining main 2.0 branch differences

The current development implementation was compared directly with `feature/fsm-api-2.0` by tree/blob SHA, not inferred from merge-base diff counts:

- Thirty shared IntegerBacked source/test files have identical blob IDs. `FSMRuntime.cs` differs only by the development-side lifecycle correction that sets `IsRegistered = false` when a handle is removed. Development also contains the compiler/decompiler, additive facade, replacement-lifecycle regression test, and later edge-case tests.
- The feature branch's extra `FSM_ID`, `InitialState_ID`, `ProcessingGroup_ID`, and `CurrentStateID` fields on the string-backed classes are **not ported**. The release contract intentionally keeps string-backed identities readable and gives integer identity its own representation rather than mixing integer IDs into string definitions.
- At the time of this reconciliation report, the feature-branch rename had not yet been ported. That assessment is superseded: the `development` branch now renames the primary public type to `FsmApi` and routes runtime helpers through it; the repository, package ID, and namespace identities remain unchanged.
- The feature branch's `ChangeProcessingGroup` method is a convenience wrapper over the public `FSMModifier.WithProcessGroup(...).ModifyDefinition()` path. It is not required to prove the 2.0 integer-backing contract and is excluded from this release scope unless a later API review explicitly promotes it.
- The feature branch's `IContext` / `DefaultStateContext` additions and `Context_ID` property are not required by the current `IStateContext` contract and are not ported.
- The old project metadata/version edits and `Tests/IncrementalVersionTests.cs` are not ported: the 2.0 candidate is not a new 1.0.14 release, and the version-marker test is not runtime or package-version evidence.
- Legacy source changes shared with `RefactoringToHashBacking` are superseded by the current string runtime, the separate direct-indexed IntegerBacked runtime, and later correctness fixes. The three side 2.0 branches (`-work`, `-next`, `-registry`) each have only a workflow-only branch commit relative to the main 2.0 feature branch; current development's stricter live Sith gate supersedes those workflow variants.

This is the recorded rationale for not merging the main feature branch wholesale. The code/test work that is in scope is already on `development`; excluded historical experiments are documented rather than silently lost.


## Historical branch CI evidence snapshot — 2026-10-29 22:13 UTC

GitHub Actions was queried by branch name. “No run found” means the Actions runs endpoint returned no run for that branch in the current query; it is not a claim that the branch code is correct.

| Branch | Latest returned run | Result and interpretation |
|---|---|---|
| `feature/fsm-api-2.0` | [39102742225](https://github.com/TrentBest/FSM_API/actions/runs/39102742225), head `dd96646a`, 2026-10-18 | Success on the historical branch head. Its IntegerBacked files are represented on development, with later fixes and additional compiler/transfer tests; the run does not replace validation of current development. |
| `feature/fsm-api-2.0-work` | None returned | No branch-specific Actions evidence found in the query. |
| `feature/fsm-api-2.0-next` | None returned | No branch-specific Actions evidence found in the query. |
| `feature/fsm-api-2.0-registry` | None returned | No branch-specific Actions evidence found in the query. |
| `feature/integer-backed-runtime` | [34244086368](https://github.com/TrentBest/FSM_API/actions/runs/34244086368), head `3b5d5f60`, 2026-09-08 | Failure on the old integer-runtime foundation. Its registry scaffold was later removed from the main 2.0 branch; its incremental-version test is not behavioral evidence. |
| `RefactoringToHashBacking` | None returned | No branch-specific Actions evidence found in the query. |
| `fix/manual-any-state-evaluation` | [39193319566](https://github.com/TrentBest/FSM_API/actions/runs/39193319566), head `3c6e4ca5`, 2026-10-19 | Success on the historical PR head. Its useful behavioral intent is now represented by the current development implementation and tests; the old branch is not a wholesale merge target. |
| `AddingUnitTests` | None returned | No branch-specific Actions evidence found in the query. Its distinct state-setter and formatting tests have been added to development and validated there. |
| `Splitting-FSM_API-class-into-multiple-partial-classes` | None returned | No branch-specific Actions evidence found; compare has zero branch-only commits. |
| `TickCountingSystem` | None returned | No branch-specific Actions evidence found; compare has zero branch-only commits. |
| `TargetingStarcraft2DotNet` | None returned | No branch-specific Actions evidence found; compare has zero branch-only commits. |
| `HireMeFSMDemo` | None returned | No branch-specific Actions evidence found. Owner has said the demo is no longer needed. |
| `WindowsFormsEditor` | None returned | No branch-specific Actions evidence found. Owner has said the editor is no longer needed. |
| `benchmark-contract-docs` | [40231261197](https://github.com/TrentBest/FSM_API/actions/runs/40231261197), head `52461ccb`, 2026-10-25 | Success on its documentation PR head. The contract has been preserved and the current development workflow is green on the adopted version. |
| `docs/benchmarking` | [37082503547](https://github.com/TrentBest/FSM_API/actions/runs/37082503547), head `29debbf9`, 2026-10-03 | Success on the historical documentation branch head. The guide has been preserved and current development CI validated the adopted content. |
| `docs/readme-standard` | [37850996490](https://github.com/TrentBest/FSM_API/actions/runs/37850996490), head `b6b0b39e`, 2026-10-08 | Success on the historical README branch head. The onboarding content has been adapted and current development CI validated the README. |

The current development test job passed with 425 tests and the corresponding full workflow [40963470313](https://github.com/TrentBest/FSM_API/actions/runs/40963470313) succeeded. Newer documentation-only commits are running through CI independently; verify the latest development head's full workflow before issuing the final cleanup recommendation.


## Main 2.0 branch test-case audit

A direct method-name comparison was completed for the shared test files changed on `feature/fsm-api-2.0` (create, error, builder, engine, handle, modifier, state, transition, lifecycle, sequence, interaction, and internal registry tests):

- The public create/error/handle/transition/lifecycle/sequence/interaction/internal suites have matching test method names on development; the edits are largely old `FsmApi` renames or old versions of assertions, not missing test cases.
- Three historical expectations are intentionally superseded rather than copied:
  - `Engine_AutoShutdown_On_Invalid_Context` expected an invalid context to destroy the handle. Development instead suspends execution while `IsValid == false`, retains the caller-owned context/registered handle, and resumes the same handle if it becomes valid again. This is documented in [the context implementation guide](User%20Guide/05_Context_Implementation.md) and tested by `Engine_Invalid_Context_Suspends_And_Can_Resume_Same_Handle`.
  - `FSMBuilder_BuildDefinition_FailsWhenNoStatesAdded` is superseded by development tests that explicitly require an empty definition to be built safely, including `FSMBuilder_BuildDefinition_WithNoStates_ReturnsValidEmptyDefinition`.
  - `HardResetAPI_RemovesFSMInstanceTest` is superseded by `HardResetAPI_RemovesFSMInstanceAndMarksHandleDestroyedWithoutInvalidatingContext`, which asserts both handle destruction and preservation of caller-owned context validity.
- Development has 425 passing tests in the latest fully green code workflow [40963470313](https://github.com/TrentBest/FSM_API/actions/runs/40963470313), compared with 400 on historical feature-branch run [39102742225](https://github.com/TrentBest/FSM_API/actions/runs/39102742225). The additional tests include the string/integer compiler and transfer surface, replacement lifecycle, manual Any-State evaluation, and null callback/formatting cases.

These differences are deliberate contract decisions, not test coverage to transplant blindly.


## Final owner cleanup recommendation — 2026-10-29

**Disposition: all 16 noncanonical branches are READY FOR OWNER DELETION in one batch.** The latest live inventory was exactly 18 branches, and the latest fully green workflow [40965093718](https://github.com/TrentBest/FSM_API/actions/runs/40965093718) matched the current `development` head `5acc04855343937d31d18646d7ae1c7bd7fe033b`: build/test/package preparation succeeded, documentation validation and DocFX succeeded, and NuGet publication was skipped.

No branch has been deleted. The owner performs the one cleanup batch. Keep `master` and `development`.

### Exact deletion list

- [ ] `TrentBest/FSM_API:feature/fsm-api-2.0` — useful IntegerBacked code/tests are preserved; remaining legacy ID fields, API rename, 1.0.14 metadata/version ledger, and obsolete Unity note have documented exclusion rationales. **Open draft PR #18** remains as historical review; do not merge it.
- [ ] `TrentBest/FSM_API:feature/fsm-api-2.0-work` — older duplicate 2.0 snapshot; its workflow-only difference is superseded by current development.
- [ ] `TrentBest/FSM_API:feature/fsm-api-2.0-next` — older duplicate 2.0 snapshot; its workflow-only difference is superseded by current development.
- [ ] `TrentBest/FSM_API:feature/fsm-api-2.0-registry` — older duplicate 2.0 snapshot; its workflow-only difference is superseded by current development.
- [ ] `TrentBest/FSM_API:feature/integer-backed-runtime` — obsolete registry scaffold and nonbehavioral incremental-version test are superseded/not needed.
- [ ] `TrentBest/FSM_API:RefactoringToHashBacking` — old string/hash-ID experiment; its only branch-only commit relative to the main 2.0 branch changes workflow.
- [ ] `TrentBest/FSM_API:fix/manual-any-state-evaluation` — behavior/tests are selectively integrated and validated. **Open draft PR #23** remains as historical review; do not merge it wholesale.
- [ ] `TrentBest/FSM_API:AddingUnitTests` — distinct useful state tests are preserved; obsolete project metadata and historical API variants are not needed.
- [ ] `TrentBest/FSM_API:Splitting-FSM_API-class-into-multiple-partial-classes` — zero branch-only commits.
- [ ] `TrentBest/FSM_API:TickCountingSystem` — zero branch-only commits.
- [ ] `TrentBest/FSM_API:TargetingStarcraft2DotNet` — zero branch-only commits.
- [ ] `TrentBest/FSM_API:HireMeFSMDemo` — owner confirmed this old demo is no longer needed.
- [ ] `TrentBest/FSM_API:WindowsFormsEditor` — owner confirmed the standalone editor is no longer needed.
- [ ] `TrentBest/FSM_API:benchmark-contract-docs` — contract is preserved on development. **Open draft PR #25** remains as historical review; no merge needed.
- [ ] `TrentBest/FSM_API:docs/benchmarking` — guide is preserved on development. **Open draft PR #20** remains as historical review; no merge needed.
- [ ] `TrentBest/FSM_API:docs/readme-standard` — README/readiness content is adapted on development. **Open PR #22** remains as historical review; no merge needed.

### Open PR handling

PRs #18, #20, #22, #23, and #25 remain open and have been annotated with the preservation/disposition rationale. No PR was closed or merged. Deleting their source branches leaves those PRs without an active source branch; the owner may retain the historical records or close them manually after reviewing the comments. Their presence does not indicate unpreserved implementation work.

### Separate release-readiness note

Branch cleanup readiness is not the same as 2.0 publication authorization. The live Sith gate blocks publication while extra branches exist, and the owner must explicitly authorize any release after the two-branch inventory is restored. One documentation-standard detail remains unresolved: the accessible FSM_API/FSM_COS trees contain the static `Documentation/Branding/TheSingularityWorkshop.png` footer asset, but no canonical `Avatar.jpg` was found. No speculative/broken Avatar URL was added. Resolve that asset reference before claiming the README/footer standard is fully compliant.

### Owner action

Perform one batch deletion of the 16 exact refs above, then refresh the live branch API and verify that only `TrentBest/FSM_API:master` and `TrentBest/FSM_API:development` remain. Do not publish NuGet as part of branch cleanup.


## Live repository audit — 2026-12-04

**Live inventory:** GitHub branch search returned 27 branches: the two enduring branches plus 25 additional branches. This supersedes the 2026-10-25 baseline above. The Sith evidence file last evaluated at 2026-12-04T05:14:23Z recorded 26 branches and `NON-COMPLIANT`; the live search now returns 27, so the inventory has changed since that evaluation and the policy workflow should refresh its evidence.

**Comparison method:** each additional branch was compared with `development` using GitHub's compare endpoint. Ahead/behind values are commit-ancestry counts, not counts of independently valuable changes. Changed-file counts describe the comparison response and do not establish that a branch should be merged or deleted. Every disposition below is a review recommendation only; no branch was deleted or merged.

| Branch | Ahead / behind development | Changed files | Review disposition |
|---|---:|---:|---|
| `AddingUnitTests` | 2 / 858 | 5 | Inspect test and project-file changes before retirement. |
| `HireMeFSMDemo` | 1 / 963 | 1 | Workflow-only; likely retirement candidate after checking its unique workflow change. |
| `RefactoringToHashBacking` | 2 / 754 | 7 | Historical storage design; preserve as reference until its unique runtime changes are assessed. |
| `WindowsFormsEditor` | 2 / 951 | 16 | Separate editor application; decide whether to archive its source separately before retiring the branch. |
| `benchmark-contract-docs` | 1 / 368 | 1 | Inspect the single benchmark-contract change and port it if still authoritative. |
| `chore/quiet-test-xml-doc-warnings` | 2 / 22 | 1 | Small test-project configuration change; compare with current warnings policy. |
| `docs/benchmarking` | 3 / 747 | 3 | Review benchmark methodology and README claims; do not import stale measurements. |
| `docs/fsm-api-theory-and-living-svg` | 225 / 28 | 48 | Preserve for theory, living-navigation, and visual-documentation reconciliation. |
| `docs/readme-standard` | 4 / 708 | 3 | Review README/readiness changes against current source and evidence. |
| `feature/fsm-api-2.0-next` | 24 / 754 | 64 | Duplicate 2.0 lineage; pairwise comparison shows only a workflow-file difference from the work/registry variants. |
| `feature/fsm-api-2.0-registry` | 24 / 754 | 64 | Duplicate 2.0 lineage; pairwise comparison shows only a workflow-file difference from the next/work variants. |
| `feature/fsm-api-2.0-work` | 24 / 754 | 64 | Duplicate 2.0 lineage; pairwise comparison shows only a workflow-file difference from the next/registry variants. |
| `feature/fsm-api-2.0` | 93 / 754 | 90 | Historical primary 2.0 implementation source; inspect unique behavior and tests, not a wholesale merge candidate. |
| `feature/fsm-api-evidence-experience` | 264 / 9 | 57 | Preserve for evidence, Pages experience, and documentation reconciliation; near development ancestry but not integrated. |
| `feature/fsm-api-pages-experience` | 8 / 28 | 4 | Review the standalone experience CSS/JS and DocFX entry-point changes. |
| `feature/fsm-api-pages-lab` | 70 / 5 | 16 | Preserve for visual-lab and Pages implementation review. |
| `feature/integer-backed-runtime` | 1 / 752 | 2 | Older registry scaffold/version-marker work; prior audit found it distinct from the current direct-indexed runtime. Candidate for retirement after final content check. |
| `feature/net10-validation-lane` | 2 / 38 | 2 | Review CI/test-framework changes against the current .NET 10 validation lane. |
| `fix/context-validity-execution-gate` | 17 / 259 | 4 | Review runtime validity-gate behavior and regression tests before retirement. |
| `fix/integer-array-capacity-boundary` | 8 / 38 | 3 | Review direct-index capacity boundary fixes and tests; likely useful integration candidate. |
| `fix/integer-definition-reregistration` | 138 / 28 | 27 | **Retain for selective integration review.** Contains expanded integer runtime lifecycle/scheduler logic and substantial tick-boundary, replacement, and parity tests absent from development. |
| `fix/manual-any-state-evaluation` | 15 / 456 | 3 | Review Any-State runtime behavior and tests against the current implementation. |
| `fix/pages-jazz-hands-docfx-fragment` | 4 / 1 | 3 | Review the DocFX fragment handling fix and its tests; small, recent Pages candidate. |
| `fix/sith-policy-fail-closed` | 2 / 28 | 1 | Review the policy workflow change carefully; policy enforcement must fail closed. |
| `test/integer-scheduler-parity` | 2 / 34 | 1 | Review the integer scheduler parity test before retirement. |

### Priority findings

1. **Integer runtime lifecycle:** `fix/integer-definition-reregistration` has a 717-line `FSMRuntime.cs` compared with 396 lines on development. Its additional tests cover callback-time registration, tick-boundary deferral, re-entrant updates, queued replacement ordering, and invalid replacement recovery. This is a review/integration candidate, not proof that every added behavior is correct.
2. **Experience and documentation:** `feature/fsm-api-evidence-experience`, `docs/fsm-api-theory-and-living-svg`, and `feature/fsm-api-pages-lab` contain substantial work close to development ancestry. Reconcile overlapping files and workflows selectively.
3. **Duplicate 2.0 branches:** `feature/fsm-api-2.0-next`, `feature/fsm-api-2.0-work`, and `feature/fsm-api-2.0-registry` each compare as 24 commits ahead / 754 behind development and differ pairwise only in `.github/workflows/dotnet.yml`. Their common implementation footprint does not justify retaining all three indefinitely; choose a canonical evidence source after inspecting the workflow variants.
4. **Do not infer deletion readiness from age or divergence:** the small branches still contain unique changes. The one- and two-commit branches need a final patch review before they can be recommended for deletion.

### Owner-controlled cleanup gate

The permanent policy remains exactly `development` and `master`. This audit changes documentation only. It does not merge, rebase, force-push, delete branches, publish packages, or deploy Pages. Once the remaining unique patches have been reviewed and any required work is integrated into `development`, the owner can manually delete surplus branches using the final recommendation list.


## Validation follow-up — 2026-12-05

The one-file change on `chore/quiet-test-xml-doc-warnings` has now been ported to `development` in commit [`3df3f031`](https://github.com/TrentBest/FSM_API/commit/3df3f031404c1ed7418c222fb0aaa897b1d55b04). The `Tests/FSM_API.Tests.csproj` blob on development is identical to the candidate branch's file. Exact-commit [.NET run #1247](https://github.com/TrentBest/FSM_API/actions/runs/47494370961) confirms the outcome: 494 passed, 0 failed, 0 skipped, **0 build warnings**, 0 errors; documentation build also passed. The NuGet artifact was generated but not published.

This resolves the candidate branch's only file-content delta as an integration task. It does **not** by itself authorize deleting the branch: its remaining commits/PR references and current live ref must still be checked, and branch deletion remains owner-controlled. The Sith job was skipped in this run, so branch-policy compliance is not implied.


## PR #42 follow-up — exact-head and divergence refresh — 2026-12-05

The active integer-runtime candidate remains [PR #42](https://github.com/TrentBest/FSM_API/pull/42), open and draft at head `cb81e27062e30d5f0d2022cfb0aa4b0af3ceebb9`. Fresh compare against `development` reports **138 ahead / 33 behind** (the prior snapshot said 138 / 28). The PR has no submitted reviews and no inline review threads at this check.

Exact-head [.NET run #1109](https://github.com/TrentBest/FSM_API/actions/runs/45571547836) passed all configured library target-framework builds and **558 .NET 10 tests**, with 0 failures, 0 skipped, 0 warnings, and 0 errors. Documentation generation passed; NuGet artifact generation passed; publication was skipped. Exact-head [Pages PR run #27](https://github.com/TrentBest/FSM_API/actions/runs/45571548166) built and uploaded the Pages artifact, while deployment was skipped as expected for a PR. The optional GUI.SVG checkout was skipped because the generator project is not present on this candidate snapshot.

The candidate modifies both string and integer runtime scheduling/lifecycle code, facades, diagnostics, and extensive tests. **Keep PR #42 draft and do not merge wholesale.** The candidate is now 33 commits behind development, so its old green run is not validation of a reconciled candidate. Reconcile the intervening development commits and rerun full validation before deciding what to integrate. No candidate runtime code was ported in this review. No merge, publication, deployment, or branch deletion was performed.

## Live repository audit — 2026-12-06

**Live inventory:** GitHub returns 28 branches: development and master plus 26 surplus branches. There are 17 open PRs and nine branches without an associated open PR: AddingUnitTests, HireMeFSMDemo, RefactoringToHashBacking, WindowsFormsEditor, feature/fsm-api-2.0-next, feature/fsm-api-2.0-registry, feature/fsm-api-2.0-work, feature/integer-backed-runtime, and fix/context-validity-execution-gate. All 28 branch records currently report protected=false, including development and master; verify repository rulesets/branch protection before treating the enduring refs as protected.

**Comparison baseline:** development = 9da616b7f896cbae74ea419a61359254e082c423. Ahead/behind counts are ancestry counts, not measures of retained value.

### Branches without an open PR

| Branch | Ahead / behind | Changed files | Current disposition |
|---|---:|---:|---|
| AddingUnitTests | 2 / 865 | 5 | Do not delete yet. Current diff includes interaction/internal/runtime and state-test files; older ledger notes that some distinct state assertions were ported, but this live diff has not been fully reconciled against current tests. |
| HireMeFSMDemo | 1 / 970 | 1 | Likely retire candidate, not deletion-ready. Workflow-only delta; prior owner direction says demo is no longer needed. Confirm the exact workflow edit is superseded. |
| RefactoringToHashBacking | 2 / 761 | 7 | Historical design; review before retirement. Still changes six runtime files plus workflow. Do not restore the old hash-backing implementation wholesale. |
| WindowsFormsEditor | 2 / 958 | 16 | Likely retire candidate after archive decision. Separate WinForms application/source/resources; prior owner direction says editor is no longer needed. |
| feature/fsm-api-2.0-next | 24 / 761 | 64 | Duplicate lineage; no canonical choice yet. |
| feature/fsm-api-2.0-registry | 24 / 761 | 64 | Duplicate lineage; no canonical choice yet. |
| feature/fsm-api-2.0-work | 24 / 761 | 64 | Duplicate lineage; no canonical choice yet. |
| feature/integer-backed-runtime | 1 / 759 | 2 | Historical registry/version experiment. Prior source audit found the older dictionary-backed registry scaffold was later withdrawn; preserve rationale, not scaffold. |
| fix/context-validity-execution-gate | 17 / 266 | 4 | Do not delete yet. Four changed files include runtime execution/validity paths and regression tests. Direct blob comparison confirms all four differ from development; semantic review is required. |

### Sibling 2.0 branch verification

The three feature/fsm-api-2.0-{next,registry,work} branches each compare as 24 ahead / 761 behind development with the same 64-file footprint. Pairwise compares show each pair diverges by one commit in each direction and report only .github/workflows/dotnet.yml as changed. Their branch-specific difference is the independently committed workflow file; the shared implementation footprint is duplicated. Compare the workflow variants against current development before choosing any historical reference. No branch is nominated for deletion in this audit.

### Open PR disposition refresh

| PR | Branch | Ahead / behind development | Disposition |
|---:|---|---:|---|
| #53 | experience/control-room-pages | 28 / 0 | Keep as active Pages integration candidate. Exact-head validation is recorded in the PR; draft remains intentional. No merge or deployment. |
| #52 | fix/pages-jazz-hands-docfx-fragment | 4 / 8 | Superseded candidate. Its stamper correction and tests have been ported into #53. Keep historical PR open until owner review; do not merge separately. |
| #51 | feature/fsm-api-pages-lab | 74 / 12 | Selective-port source, not wholesale merge. Visitor experience selectively ported into #53; runtime/GUI.SVG and unrelated docs were not. |
| #49 | feature/fsm-api-evidence-experience | 264 / 16 | Do not merge wholesale. Large divergent 2.0/runtime/docs/visual change set; reconcile only source-verified material. |
| #48 | chore/quiet-test-xml-doc-warnings | 2 / 29 | Its only file, Tests/FSM_API.Tests.csproj, was ported to development and validated by exact-head workflow #1247 (494 passed, 0 failed, 0 skipped; 0 build warnings/errors). Deletion candidate after checking PR references. |
| #46 | feature/fsm-api-pages-experience | 8 / 35 | Supersession review needed. Four experience/DocFX files overlap newer #53; compare distinct behavior before retirement. |
| #44 | fix/sith-policy-fail-closed | 2 / 35 | Policy review required. One workflow file changes; inspect whether fail-closed behavior is already represented on development. Do not weaken policy or merge blindly. |
| #43 | docs/fsm-api-theory-and-living-svg | 225 / 35 | Do not merge wholesale. Base is integer-reregistration rather than development; combines runtime, theory, visual generator, workflow, and tests. |
| #42 | fix/integer-definition-reregistration | 138 / 35 | Retain for selective runtime review. Substantial integer lifecycle/scheduler changes and tests; old green CI is not validation against current development. Keep draft. |
| #41 | test/integer-scheduler-parity | 2 / 41 | Test candidate. One parity-test file remains unique; inspect assertions against current runtime before porting or retirement. |
| #40 | fix/integer-array-capacity-boundary | 8 / 45 | Runtime correctness candidate. Three files include integer runtime/capacity behavior and tests; review against current implementation. |
| #39 | feature/net10-validation-lane | 2 / 45 | CI/test configuration review. Two workflow/project files; verify whether current .NET 10 lane supersedes branch. |
| #25 | benchmark-contract-docs | 1 / 375 | Likely superseded. One benchmark-contract document; confirm current development contains authoritative contract before retirement. |
| #23 | fix/manual-any-state-evaluation | 15 / 463 | Historical behavioral candidate. Review unique Any-State tests/behavior against current code; do not merge wholesale. |
| #22 | docs/readme-standard | 4 / 715 | Likely superseded after content check. README/readiness/workflow edits are old; confirm current docs retain useful contract. |
| #20 | docs/benchmarking | 3 / 754 | Likely superseded after evidence check. Preserve methodology, but do not reassert historical performance numbers as current 2.0 evidence. |
| #18 | feature/fsm-api-2.0 | 93 / 761 | Do not merge wholesale. Historical broad 2.0 implementation; current development contains later adaptations/fixes, but this remains a distinct large runtime/test lineage. |

### Current decision

**Not ready for batch branch deletion.** Priority reviews are integer runtime candidates (#42, #40, #41), context-validity gate, Sith fail-closed policy (#44), and overlapping 2.0/docs branches (#49, #43, #18). Small historical branches (#48, #25, #22, #20, #52) appear likely superseded, but exact content and PR/branch references must be reconciled before a final owner deletion list.

This audit changes documentation only. It does not merge or close PRs, rebase/force-push branches, delete refs, publish NuGet, release packages, deploy Pages, or modify master.

### PR #44 policy-scope clarification — 2026-12-06

Compared .github/workflows/sith-policy.yml on development (blob 6341f7e4de319ecaf640023885e29dae1d65c644) with fix/sith-policy-fail-closed (blob ad0d2434fa5379bbdf8854290f39e2596d49c270). PR #44 adds API stderr capture/diagnostics and makes an UNVERIFIED branch inventory fail the workflow. It does **not** make NON-COMPLIANT branch count fail the workflow: extra branches still produce an informational warning, preserving the ability to clean up branches incrementally. This is a narrow fail-closed-on-unknown correction, not strict enforcement of the two-branch count. The current development workflow still has the older behavior and PR #44 is 2 ahead / 35 behind; decide whether to port this narrow correction after reviewing it against current workflow behavior. No workflow change was made in this audit.


### Integer runtime follow-up — 2026-12-06

This section supersedes the earlier provisional dispositions for PRs #40 and #41 above. It records selective ports validated against the current `development` head; it does not authorize merging or deleting the historical source branches.

- **PR #40 — integer array capacity:** the focused boundary correction was ported to [PR #55](https://github.com/TrentBest/FSM_API/pull/55), branch `fix/integer-backed-array-capacity-boundary`, based on development commit `36fa06411791453304503226931727ec834f7e0c`. It defines `FSM.MaximumSupportedArrayIndex = 1,048,575`, rejects out-of-range state/definition IDs before calculating `ID + 1`, bounds capacity doubling, and adds boundary/sparse-ID tests. Exact head `5590fd962563156dfa3f8ab414c3b98239c24e36`: .NET 10 build succeeded with 0 compiler warnings/errors; **500 tests passed, 0 failed, 0 skipped**. DocFX generated 76 HTML files with 0 errors and 20 invalid-file-link warnings. Jazz Hands was verified on 75 standalone HTML pages. Pages and NuGet artifacts were uploaded, but Pages deployment and NuGet publication were skipped. Codecov reported 71.43% patch coverage (4 changed lines not fully covered); this remains a coverage follow-up, not a failing CI result. PR #55 remains draft.
- **PR #41 — integer scheduler parity:** its three scheduler tests were selectively ported to [PR #56](https://github.com/TrentBest/FSM_API/pull/56), branch `test/integer-scheduler-parity-development`, on current development. It covers cadence for process rates -1/0/2, processing-group isolation, and independent per-definition counters at rates 2/3. Exact head `d936325343be10e094f5d112aa54a19559bb8087`: .NET 10 build succeeded with 0 compiler warnings/errors; **499 tests passed, 0 failed, 0 skipped**; DocFX completed with 0 errors and 20 invalid-file-link warnings; Codecov reports all changed/coverable lines covered. NuGet packing/artifact steps completed; publication was skipped. PR #56 remains draft.
- The historical PRs #40 and #41 remain open as traceable source records. Their old branches are not deletion-ready until PRs #55/#56 are reviewed and accepted, and exact current refs/PR references are refreshed.
- **PR #42 — integer definition re-registration:** fresh comparison against current development is now **138 ahead / 37 behind**, with a 27-file divergent footprint across string and integer runtimes, public facades, tick/mutation behavior, tests, docs, and a Pages workflow containing a deployment job. Do not merge wholesale. The array-capacity and scheduler-parity slices have been separated into #55 and #56. The remaining definition-replacement/tick-boundary work (queued registrations, re-entrancy, handle moves, and lifecycle finalization) needs a deliberate contract review and a fresh decomposition. PR #42 remains open/draft.
- No runtime changes were made directly to development by this follow-up; the only development change is this reconciliation record. No PR was merged/closed, no branch was deleted, no NuGet package was published, no Pages deployment occurred, and master was not changed.


### Live ref inventory refresh — 2026-12-06 (after PR #55/#56)

A fresh GitHub branches API read after the new selective-port branches were created returned **31 refs**: 2 canonical policy refs (`development`, `master`) and **29 surplus refs**. The surplus names are recorded exactly as returned:

- `AddingUnitTests`
- `HireMeFSMDemo`
- `RefactoringToHashBacking`
- `WindowsFormsEditor`
- `benchmark-contract-docs`
- `chore/quiet-test-xml-doc-warnings`
- `docs/benchmarking`
- `docs/fsm-api-theory-and-living-svg`
- `docs/readme-standard`
- `experience/control-room-pages`
- `experience/fsm-api-cinematic-arrival`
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
- `fix/docfx-static-assets-and-source-links`
- `fix/integer-array-capacity-boundary`
- `fix/integer-backed-array-capacity-boundary`
- `fix/integer-definition-reregistration`
- `fix/manual-any-state-evaluation`
- `fix/pages-jazz-hands-docfx-fragment`
- `fix/sith-policy-fail-closed`
- `test/integer-scheduler-parity`
- `test/integer-scheduler-parity-development`

The two new active selective-port branches are `fix/integer-backed-array-capacity-boundary` (PR #55) and `test/integer-scheduler-parity-development` (PR #56). The `experience/fsm-api-cinematic-arrival` branch is an active, validated consumer of the StoryBuilder cinematic contract (PR #54). It is stacked on `experience/control-room-pages` (PR #53), not directly on `development`. Exact head `dcd37291bbeb5ce23f2301e6aec514ecd20d6d7c` passed Pages workflow #216, including five-beat, caption, skip/replay, focus-handoff, and reduced-motion behavior tests; the Pages artifact was uploaded and deployment was skipped. The branch remains draft/open and mergeable. Its base branch has advanced since the original stack point; current compare reports 8 commits ahead / 4 behind (after the foundation branch advanced). Keep it until PR #53 is reviewed/merged and the cinematic branch is reconciled or retargeted. It is not deletion-ready.

The branches endpoint reports `protected:false` for 31/31 refs, including `development` and `master`. A repository rulesets read returned an empty list. This is a concrete warning: no GitHub rulesets are currently visible through that endpoint, and the API branch-protection flags do not indicate protection. Do not infer effective branch safety from workflow policy alone. Review repository settings/permissions and establish appropriate protections before relying on GitHub to prevent direct writes to the canonical refs.

**Disposition:** 29 noncanonical refs remain; no deletion batch is ready from this count alone. Reconcile PR references, exact heads, and retained work before presenting the owner with a deletion list. No branch was deleted or modified by this inventory read.


## Live ref inventory refresh — 2026-12-06 (after PRs #57/#58)

A fresh GitHub branches API read returned **33 refs**: `development`, `master`, and **31 surplus refs**. The exact live list is recorded below. This supersedes the earlier 31-ref snapshot in this ledger.

| Ref | Current disposition |
|---|---|
| `development` | Canonical integration branch; keep |
| `master` | Canonical published baseline; do not modify |
| `experience/control-room-pages` | Active draft PR #53; keep pending review |
| `experience/fsm-api-cinematic-arrival` | Active draft PR #54, stacked on #53; keep pending review |
| `fix/integer-array-capacity-current` | Active draft PR #57; keep pending review |
| `test/integer-scheduler-parity-current` | Active draft PR #58; keep pending review |
| All other refs listed below | Reconcile exact ancestry and unique content before owner deletion decision |

Exact live inventory:
- `AddingUnitTests`
- `HireMeFSMDemo`
- `RefactoringToHashBacking`
- `WindowsFormsEditor`
- `benchmark-contract-docs`
- `chore/quiet-test-xml-doc-warnings`
- `development`
- `docs/benchmarking`
- `docs/fsm-api-theory-and-living-svg`
- `docs/readme-standard`
- `experience/control-room-pages`
- `experience/fsm-api-cinematic-arrival`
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
- `fix/integer-array-capacity-boundary`
- `fix/integer-array-capacity-current`
- `fix/integer-backed-array-capacity-boundary`
- `fix/integer-definition-reregistration`
- `fix/manual-any-state-evaluation`
- `fix/pages-jazz-hands-docfx-fragment`
- `fix/sith-policy-fail-closed`
- `master`
- `test/integer-scheduler-parity`
- `test/integer-scheduler-parity-current`
- `test/integer-scheduler-parity-development`

GitHub's branch endpoint reports `protected: false` for all 33 refs. The most recent rulesets read found no visible rulesets. This should be corrected through repository governance before treating branch names/workflows as sufficient protection. Branch cleanup remains owner-controlled; no branch was deleted or rewritten in this refresh.


## Owner cleanup recommendation — 2026-12-06

The live inventory has 22 distinct open-PR head branches and 9 surplus refs without an open PR head. Preserve all open-PR heads; PR #54 is stacked on #53 and PR #43 is stacked on #42.

**Five refs are ready for your manual deletion review:**

| Branch | Exact comparison / unique delta | Disposition |
|---|---|---|
| `HireMeFSMDemo` | 1 ahead / 994 behind; only old workflow changes that set automatic NuGet/DLL publication conditions to `false` | Superseded by the current manually gated publication workflow; no open PR reference |
| `feature/integer-backed-runtime` | 1 ahead / 783 behind; package version 1.0.15 plus a self-equality version marker test only | No unique runtime code; stale version marker conflicts with current 1.0.13 project metadata; no open PR reference |
| `feature/fsm-api-2.0-next` | 1 commit ahead of `feature/fsm-api-2.0`, 70 behind; only `.github/workflows/dotnet.yml` differs | Runtime/test history is already represented by PR #18's `feature/fsm-api-2.0` source branch |
| `feature/fsm-api-2.0-registry` | 1 commit ahead of `feature/fsm-api-2.0`, 70 behind; only `.github/workflows/dotnet.yml` differs | Same redundant snapshot as `next`; no open PR reference |
| `feature/fsm-api-2.0-work` | 1 commit ahead of `feature/fsm-api-2.0`, 70 behind; only `.github/workflows/dotnet.yml` differs | Same redundant snapshot as `next` and `registry`; no open PR reference |

**Keep these four unreferenced refs for further review:**
- `AddingUnitTests` — unique runtime/test changes.
- `RefactoringToHashBacking` — unique FSM/hash-backing source changes.
- `WindowsFormsEditor` — unique standalone Windows Forms editor project.
- `fix/context-validity-execution-gate` — unique context-validity runtime/test changes.

These are owner-facing dispositions only. No branch has been deleted, rewritten, or merged. The five recommendations above do not authorize automatic cleanup.


## Live inventory refresh — 2026-12-06 (34 refs; supersedes 33-ref snapshot)

A new GitHub branches API read returned **34 refs**: `development`, `master`, and 32 surplus refs. The exact live names are:

- `AddingUnitTests`
- `HireMeFSMDemo`
- `RefactoringToHashBacking`
- `WindowsFormsEditor`
- `benchmark-contract-docs`
- `chore/quiet-test-xml-doc-warnings`
- `development`
- `docs/benchmarking`
- `docs/fsm-api-theory-and-living-svg`
- `docs/readme-standard`
- `experience/control-room-pages`
- `experience/fsm-api-cinematic-arrival`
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
- `fix/integer-array-capacity-boundary`
- `fix/integer-array-capacity-current`
- `fix/integer-backed-array-capacity-boundary`
- `fix/integer-definition-reregistration`
- `fix/manual-any-state-evaluation`
- `fix/pages-jazz-hands-docfx-fragment`
- `fix/sith-policy-fail-closed`
- `master`
- `test/integer-scheduler-parity`
- `test/integer-scheduler-parity-current`
- `test/integer-scheduler-parity-development`
- `fix/integer-array-capacity-boundary` is included once in the live set; the list above contains 34 distinct refs.

The five prior manual deletion-review candidates remain unchanged in their rationale, but the remaining surplus refs must not be treated as deletion candidates without checking their current PR references and unique content. Preserve all open-PR head branches. No branch was deleted, rewritten, or merged by this refresh.


## Live branch cleanup audit — 2026-12-06 (34 refs)

A fresh live GitHub branch search returned **34 refs**: the two canonical branches (development, master) plus **32 noncanonical refs**. A fresh open-PR search returned **22 open PRs**, matching the 22 PR-head branches recorded in the preceding owner audit. The remaining **10 noncanonical refs have no open PR head** and are split below.

### Six refs ready for owner manual-deletion review

These six have no open PR head and their current unique delta has been checked against the live development branch or the canonical 2.0 source branch. This is a recommendation for Trent's manual review, not an instruction to delete automatically.

| Branch | Fresh evidence | Recommendation |
|---|---|---|
| HireMeFSMDemo | 1 unique commit; compare against development reports only .github/workflows/dotnet.yml (2 additions / 2 deletions). The historical workflow predates the current .NET 10, artifact-only, owner-gated publication flow. | **Manual deletion candidate** — the workflow delta is superseded; no application/runtime source is unique. |
| feature/integer-backed-runtime | 1 unique commit; only FSM_API/FSM_API.csproj and Tests/IncrementalVersionTests.cs differ. The project changes the target framework back to .NET 8, changes package version 1.0.13 to 1.0.15, claims thread-safe deferred execution, and claims automatic destruction for invalid contexts. Current development has .NET 10 and preserves caller-owned context validity. | **Manual deletion candidate** — stale metadata and a self-referential version-marker test; no unique runtime implementation remains. |
| feature/fsm-api-2.0-next | Pairwise compare against feature/fsm-api-2.0: 1 commit unique, 70 behind, only .github/workflows/dotnet.yml differs. | **Manual deletion candidate** — duplicate workflow-only sibling; PR #18 uses feature/fsm-api-2.0. |
| feature/fsm-api-2.0-registry | Same pairwise result: 1 commit unique, 70 behind, only .github/workflows/dotnet.yml differs. | **Manual deletion candidate** — duplicate workflow-only sibling; no distinct registry implementation is represented by this branch. |
| feature/fsm-api-2.0-work | Same pairwise result: 1 commit unique, 70 behind, only .github/workflows/dotnet.yml differs. | **Manual deletion candidate** — duplicate workflow-only sibling; no distinct workstream is represented by this branch. |
| fix/docfx-static-assets-and-source-links | 1 commit unique; only Documentation/API_TRACEABILITY_2.0.0.md differs (7 additions / 7 deletions). Direct file comparison shows its two CreateInstance evidence rows are older and omit the current caller-owned validity preservation tests; current development also contains later traceability/evidence sections absent from this branch. | **Manual deletion candidate** — superseded documentation-only snapshot; no open PR head. |

### Four unreferenced refs retained for further reconciliation

| Branch | Current compare with development | Why it stays |
|---|---:|---|
| AddingUnitTests | 2 ahead / 955 behind | Distinct runtime/interaction/internal and state-test changes; inspect exact assertions before retirement. |
| RefactoringToHashBacking | 2 ahead / 851 behind | Distinct historical runtime-source changes; preserve design evidence until reviewed. |
| WindowsFormsEditor | 2 ahead / 1,048 behind | Separate Windows Forms application and resources; decide whether to archive/preserve its source before retirement. |
| fix/context-validity-execution-gate | 17 ahead / 356 behind | Distinct context-validity runtime and regression-test changes; reconcile against the caller-owned validity fix now on development. |

### Protected work and current count

Preserve all **22 open-PR head branches** for now. In particular, PR #54 is stacked on #53; PR #43 is stacked on #42; and the historical/current port pairs (#40/#55, #41/#56, #55/#57, #56/#58) must remain traceable until their review disposition is explicit. Do not infer that an open PR's source branch is disposable because selected commits were ported elsewhere.

**Recommended owner action:** manually review the six candidates above. If all six are deleted, the branch count falls from **34 to 28** (still 26 above the two-branch target). The four retained unreferenced refs and 22 PR-head refs then form the next reconciliation queue.

No branches were deleted, rewritten, merged, or retargeted by this audit. No PR was closed, no package was published, no Pages deployment occurred, and master was not changed. The Sith gate remains unsatisfied until GitHub reports exactly development and master.

## Superseding live branch audit — 2026-12-07

This section supersedes earlier branch-count and surplus-count statements above. A fresh branch search returned **34 distinct refs**. A fresh open-PR search returned **22 open PRs**, and fetching each PR confirmed **22 distinct head branches**. Therefore the current inventory is exactly **2 canonical refs + 22 protected open-PR heads + 10 unreferenced surplus refs**.

### Exact live branch inventory

```text
AddingUnitTests
HireMeFSMDemo
RefactoringToHashBacking
WindowsFormsEditor
benchmark-contract-docs
chore/quiet-test-xml-doc-warnings
development
docs/benchmarking
docs/fsm-api-theory-and-living-svg
docs/readme-standard
experience/control-room-pages
experience/fsm-api-cinematic-arrival
feature/fsm-api-2.0-next
feature/fsm-api-2.0-registry
feature/fsm-api-2.0-work
feature/fsm-api-2.0
feature/fsm-api-evidence-experience
feature/fsm-api-pages-experience
feature/fsm-api-pages-lab
feature/integer-backed-runtime
feature/net10-validation-lane
fix/context-validity-execution-gate
fix/docfx-static-assets-and-source-links
fix/integer-array-capacity-boundary
fix/integer-array-capacity-current
fix/integer-backed-array-capacity-boundary
fix/integer-definition-reregistration
fix/manual-any-state-evaluation
fix/pages-jazz-hands-docfx-fragment
fix/sith-policy-fail-closed
master
test/integer-scheduler-parity
test/integer-scheduler-parity-current
test/integer-scheduler-parity-development
```

### Protected open-PR head branches

The 22 open PR head refs are:

- `benchmark-contract-docs`
- `chore/quiet-test-xml-doc-warnings`
- `docs/benchmarking`
- `docs/fsm-api-theory-and-living-svg` (PR #43 is stacked on PR #42)
- `docs/readme-standard`
- `experience/control-room-pages` (PR #53)
- `experience/fsm-api-cinematic-arrival` (PR #54 is stacked on PR #53)
- `feature/fsm-api-2.0` (PR #18)
- `feature/fsm-api-evidence-experience`
- `feature/fsm-api-pages-experience`
- `feature/fsm-api-pages-lab`
- `feature/net10-validation-lane`
- `fix/integer-array-capacity-boundary`
- `fix/integer-array-capacity-current`
- `fix/integer-backed-array-capacity-boundary`
- `fix/integer-definition-reregistration` (PR #42)
- `fix/manual-any-state-evaluation`
- `fix/pages-jazz-hands-docfx-fragment`
- `fix/sith-policy-fail-closed`
- `test/integer-scheduler-parity`
- `test/integer-scheduler-parity-current`
- `test/integer-scheduler-parity-development`

These branches are protected from cleanup while their PRs remain open. A selectively ported change does not make its source PR branch disposable.

### Ten refs with no open PR head

| Branch | Fresh comparison / review | Recommendation |
|---|---|---|
| `HireMeFSMDemo` | 1 commit ahead / 1,062 behind; only the historical .NET workflow differs from development. | **Manual deletion candidate** — workflow-only delta is superseded by the current .NET 10 and artifact/publication gates. |
| `feature/integer-backed-runtime` | 1 ahead / 851 behind; only project metadata and `Tests/IncrementalVersionTests.cs` differ. Its metadata targets .NET 8 and changes package version, while development is on the .NET 10 migration path. | **Manual deletion candidate** — stale project/test metadata; no distinct runtime implementation. |
| `feature/fsm-api-2.0-next` | Compared with `feature/fsm-api-2.0`: 1 ahead / 70 behind; only `.github/workflows/dotnet.yml` differs. | **Manual deletion candidate** — duplicate workflow-only sibling. |
| `feature/fsm-api-2.0-registry` | Same pairwise result as `feature/fsm-api-2.0-next`: 1 ahead / 70 behind; only `.github/workflows/dotnet.yml` differs. | **Manual deletion candidate** — duplicate workflow-only sibling. |
| `feature/fsm-api-2.0-work` | Same pairwise result as the other two 2.0 siblings: 1 ahead / 70 behind; only `.github/workflows/dotnet.yml` differs. | **Manual deletion candidate** — duplicate workflow-only sibling. |
| `fix/docfx-static-assets-and-source-links` | 1 ahead / 26 behind; only `Documentation/API_TRACEABILITY_2.0.0.md` differs. Its CreateInstance evidence is older and omits current caller-owned validity coverage. | **Manual deletion candidate** — superseded documentation-only snapshot. |
| `AddingUnitTests` | 2 ahead / 957 behind; five changed files include interaction/internal API and state tests. | Retain for source/test review; do not delete based only on age. |
| `RefactoringToHashBacking` | 2 ahead / 853 behind; seven changed files include core runtime and context abstractions. | Retain for design archaeology until its unique changes are explicitly dispositioned. |
| `WindowsFormsEditor` | 2 ahead / 1,050 behind; 16 changed files include a separate Windows Forms editor project and resources. | Retain until the owner decides whether that separate tool's source should be archived or retired. |
| `fix/context-validity-execution-gate` | 17 ahead / 358 behind; four changed files include runtime and regression tests. | Retain for explicit behavior/test reconciliation against current caller-owned validity semantics. |

The three `feature/fsm-api-2.0-*` siblings are independently compared with the protected `feature/fsm-api-2.0` PR head; each contains only the same one-commit workflow-file delta. They are not open PR heads themselves.

### Cleanup impact and guardrails

Manual review of the six deletion candidates above could reduce the count from **34 to 28**. That is a useful first batch, not completion: four additional unreferenced branches remain for source review, and 22 PR-head branches remain protected. No branch has been deleted, rewritten, merged, or retargeted by this audit. The owner remains responsible for manual deletion. The Sith policy must continue to fail closed until the live branch API reports exactly `development` and `master`.


## Owner-confirmed cleanup — 2026-12-07

Trent manually deleted the six refs listed in the preceding audit. The deletion script was not run; the owner performed the cleanup directly. A fresh live branch search now returns **28 branches**: `development`, `master`, and 26 noncanonical refs. The six audited candidates are absent. This is a verified reduction from 34 to 28, with no automation or branch-deletion action performed by the assistant.

The open-PR search still returns **22 open PRs**, so all 22 PR-head refs remain protected pending individual review. The four no-open-PR historical refs remain `AddingUnitTests`, `RefactoringToHashBacking`, `WindowsFormsEditor`, and `fix/context-validity-execution-gate`.

### Next PR-head cleanup review

| PR | Branch | Current evidence | Disposition |
|---|---|---|---|
| #39 | `feature/net10-validation-lane` | Draft PR last updated 2026-11-15; its only changes are the test project target and workflow. Current development already targets .NET 10. | Superseded candidate; confirm closure before deleting head ref. |
| #48 | `chore/quiet-test-xml-doc-warnings` | Draft PR last updated 2026-11-27; its one changed test-project file was verified byte-for-byte identical to development. | Superseded candidate; confirm closure before deleting head ref. |
| #52 | `fix/pages-jazz-hands-docfx-fragment` | Non-draft PR; 3 files, 126 additions / 22 deletions; current mergeability is false. Do not close based only on age or conflict status. | Needs focused diff review against #53 and current Pages tooling. |
| #53 | `experience/control-room-pages` | Draft, 15 files, 1,239 additions / 62 deletions; recently updated 2026-12-07. | Active experience work; retain. |
| #54 | `experience/fsm-api-cinematic-arrival` | Draft, 4 files, 207 additions / 2 deletions; stacked on #53 per prior audit. | Retain until #53 base/stack relationship is reconciled. |
| #18 | `feature/fsm-api-2.0` | Draft, 90 files, 4,798 additions / 813 deletions; last updated 2026-10-29; mergeability false. | Major historical 2.0 work; must audit unique source before any closure or branch retirement. |

The next objective is to reduce the 22 open-PR branches by resolving genuinely superseded PRs, not by deleting their heads while PRs remain open. The first two clear review candidates are #39 and #48. No PRs were closed or retargeted in this audit. No branch was deleted by the assistant, no merge or release occurred, and no Pages deployment was initiated.

## PR supersession review — 2026-12-07

A fresh GitHub read still returns **28 branches** and **22 open PRs**. The 22 open-PR head branches remain protected until their PRs are explicitly resolved. A focused review now identifies three PRs whose changes are superseded by the current development source or a newer active PR.

| PR | Head branch | Verified overlap / current state | Proposed disposition |
|---|---|---|---|
| [#39](https://github.com/TrentBest/FSM_API/pull/39) | `feature/net10-validation-lane` | Its two-file delta migrates the test/workflow lane from .NET 8 to .NET 10. Current development already targets `net10.0`, runs the .NET 10 SDK, and uses the later normalized test-project configuration. The PR's old project-file formatting and XML-doc setting are not the current implementation. | **Close as superseded** after owner approval; the .NET 10 migration is already represented on development. |
| [#48](https://github.com/TrentBest/FSM_API/pull/48) | `chore/quiet-test-xml-doc-warnings` | Its only changed file removes test-project XML documentation generation and normalizes the project reference/formatting. Current `Tests/FSM_API.Tests.csproj` already has that exact resulting configuration. | **Close as superseded** after owner approval; no unique source delta remains. |
| [#52](https://github.com/TrentBest/FSM_API/pull/52) | `fix/pages-jazz-hands-docfx-fragment` | Its three changed files are all covered by the newer Control Room PR #53. The Jazz Hands unit-test patch is byte-for-byte identical; the stamper has only an equivalent quote-style difference; #53's Pages workflow is a larger superset with pinned Actions, workflow-contract checks, experience tests, non-cancelling concurrency, exact provenance, and the manual Sith/CiAi publication gate. | **Close as superseded by #53** after owner approval. Keep #53 as the active integrated experience review record. |

These are PR-closure recommendations, not executed actions. No PR was closed, merged, or retargeted, and no branch was deleted. If the owner approves closure, the three head refs become eligible for a separate manual deletion review; branch deletion remains owner-controlled.

The current four unpaired historical refs remain `AddingUnitTests`, `RefactoringToHashBacking`, `WindowsFormsEditor`, and `fix/context-validity-execution-gate`. All other open-PR branches remain preserved. The exact-two-branch Sith gate remains closed at 28 refs.

## Runtime and CI PR-family reconciliation — 2026-12-07

The following source/patch comparisons were performed against the live open PRs and current `development`. These findings extend the supersession review above; they do not authorize automatic PR closure or branch deletion.

### Integer capacity and scheduler parity families

| PR | Branch | Exact patch comparison | Disposition |
|---|---|---|---|
| #40 | `fix/integer-array-capacity-boundary` | Its capacity-boundary tests are identical to #55. Its runtime safety changes are the same bounded-array correction; the only textual difference from #55 is a blank line in the FSM source patch. | Superseded by #57; closure candidate after owner approval. |
| #55 | `fix/integer-backed-array-capacity-boundary` | The three source/test patches are identical to #57: `FSM.cs`, `FSMRuntime.cs`, and `FSMRuntime_Contract_Tests.cs`. | Superseded by the current-development port #57; closure candidate after owner approval. |
| #57 | `fix/integer-array-capacity-current` | Current-development port of the bounded identity range, pre-allocation validation, clamped capacity growth, and regression tests; its source/test patches match #55. The implementation and contract are already present on development. | Keep as the current review/reference record for the integrated safety correction. |
| #41 | `test/integer-scheduler-parity` | Its three scheduler tests are the same as #56/#58; the patch difference from #56 is a blank-line/context-only difference. | Superseded by #58; closure candidate after owner approval. |
| #56 | `test/integer-scheduler-parity-development` | Its `IntegerParityTests.cs` patch is identical to #58. | Superseded by the current-development port #58; closure candidate after owner approval. |
| #58 | `test/integer-scheduler-parity-current` | Current-development port of process-rate cadence, processing-group isolation, and independent per-definition counter tests. Its patch matches #56 and the tests are already present on development. | Keep as the current review/reference record for the integrated parity tests. |

The current development source includes the integer maximum supported array index and bounded capacity growth, and its parity test file includes the three scheduler tests. Do not merge any of these historical branches wholesale.

### Fail-closed Sith policy distinction

PR [#44](https://github.com/TrentBest/FSM_API/pull/44), branch `fix/sith-policy-fail-closed`, is **not** superseded by current development. Its one-file patch captures GitHub CLI stderr/exit status and makes an `UNVERIFIED` inventory fail the workflow. The current `.github/workflows/sith-policy.yml` still leaves a failed inventory at `UNVERIFIED` and ends with a warning rather than a failing exit. Preserve #44 for source review; do not include it in the deletion-candidate batch.

### Owner decision batch

The reviewed superseded candidates now comprise **seven PRs**: #39, #40, #41, #48, #52, #55, and #56. Closing these PRs would remove their open-PR protection from the corresponding head refs, after which Trent can manually delete those refs if desired. Keep #42/#43, #44, #53/#54, #57/#58, and all other unreviewed PRs open until their distinct work is dispositioned.

No PR was closed, merged, or retargeted. No branch was deleted or rewritten. The live inventory remains 28 refs / 22 open PRs at the time of this review.

## Subsequent integration and manual-transition PR review — 2026-12-07

This section supersedes the earlier #44 preservation note above and extends the owner-decision batch. The live inventory remains **28 refs / 22 open PRs**.

### PR #44 — fail-closed Sith inventory retrieval is now integrated

The one-file correction from [PR #44](https://github.com/TrentBest/FSM_API/pull/44), branch `fix/sith-policy-fail-closed`, was selectively ported to development in [`cbf1f55`](https://github.com/TrentBest/FSM_API/commit/cbf1f55705a546e7348c1792a6ec44209e9b63d8). The current `.github/workflows/sith-policy.yml` and the PR branch file now have the same blob SHA. The integrated workflow captures GitHub CLI stderr/exit status and fails the check when the branch inventory is `UNVERIFIED`; a known `NON-COMPLIANT` inventory remains a warning during development, while the separate publication gate still requires the exact two-branch pair.

The exact integration commit's .NET job [#47758171595](https://github.com/TrentBest/FSM_API/actions/runs/47758171595) passed. Its Sith run was superseded/cancelled by the following test commit; the new current-head Sith evaluation is tracked separately. The fix is present in development, so PR #44 is now a **closure candidate as integrated**, subject to owner approval.

### PR #23 — manual Any-State evaluation is represented in current source/tests

[PR #23](https://github.com/TrentBest/FSM_API/pull/23), branch `fix/manual-any-state-evaluation`, changes only `FSM_API/FSM.cs`, `FSM_API/FSMHandle.cs`, and `Tests/FSM_API_AnyStateTransition_Tests.cs`. Current development has the corresponding safety behavior: Any-State guards are evaluated before regular transitions; invalid targets are skipped; targets are revalidated after guard and Exit callbacks; failed guards are isolated so later candidates can be considered. The current Any-State test file includes all eight behavior tests introduced by #23 plus subsequent edge-case coverage.

The files have since evolved, so this is a semantic/test-coverage reconciliation rather than a byte-identical patch comparison. No unique PR #23 behavior was identified as absent from development. PR #23 is a **closure candidate as superseded by current development**, subject to owner approval.

### Updated owner-decision batch

The evidence-backed PR closure candidates now total **nine**:

- #23 — manual Any-State evaluation represented in current source/tests.
- #39 — .NET 10 validation migration already represented in development.
- #40 and #55 — integer capacity boundary fixes superseded by current-development port #57.
- #41 and #56 — scheduler parity tests superseded by current-development port #58.
- #44 — fail-closed Sith inventory retrieval selectively integrated into development.
- #48 — test-project XML documentation cleanup already represented in development.
- #52 — DocFX Jazz Hands fragment handling superseded by the newer Control Room PR #53.

Keep #42/#43, #53/#54, #57/#58, and all unreviewed PRs open pending their separate source/review decisions. Closing the nine candidates would reduce open PRs from 22 to 13; after the owner manually deletes their nine head refs, the branch count would fall from 28 to 19. These are projections, not completed actions.

No PR was closed, merged, or retargeted. No branch was deleted or rewritten.



## Superseding cleanup checkpoint — 2026-12-07

The nine evidence-backed closure candidates were closed unmerged after owner authorization: [#23](https://github.com/TrentBest/FSM_API/pull/23), [#39](https://github.com/TrentBest/FSM_API/pull/39), [#40](https://github.com/TrentBest/FSM_API/pull/40), [#41](https://github.com/TrentBest/FSM_API/pull/41), [#44](https://github.com/TrentBest/FSM_API/pull/44), [#48](https://github.com/TrentBest/FSM_API/pull/48), [#52](https://github.com/TrentBest/FSM_API/pull/52), [#55](https://github.com/TrentBest/FSM_API/pull/55), and [#56](https://github.com/TrentBest/FSM_API/pull/56). Each closure has a rationale recorded in its PR conversation. None was merged.

A fresh live GitHub read after closure reports **28 branches and 13 open pull requests**. The exact live branch refs are:

- `AddingUnitTests`
- `RefactoringToHashBacking`
- `WindowsFormsEditor`
- `benchmark-contract-docs`
- `chore/quiet-test-xml-doc-warnings`
- `development`
- `docs/benchmarking`
- `docs/fsm-api-theory-and-living-svg`
- `docs/readme-standard`
- `experience/control-room-pages`
- `experience/fsm-api-cinematic-arrival`
- `feature/fsm-api-2.0`
- `feature/fsm-api-evidence-experience`
- `feature/fsm-api-pages-experience`
- `feature/fsm-api-pages-lab`
- `feature/net10-validation-lane`
- `fix/context-validity-execution-gate`
- `fix/integer-array-capacity-boundary`
- `fix/integer-array-capacity-current`
- `fix/integer-backed-array-capacity-boundary`
- `fix/integer-definition-reregistration`
- `fix/manual-any-state-evaluation`
- `fix/pages-jazz-hands-docfx-fragment`
- `fix/sith-policy-fail-closed`
- `master`
- `test/integer-scheduler-parity`
- `test/integer-scheduler-parity-current`
- `test/integer-scheduler-parity-development`

The four historical unpaired refs remain `AddingUnitTests`, `RefactoringToHashBacking`, `WindowsFormsEditor`, and `fix/context-validity-execution-gate`. The nine closed-PR head refs remain on the server; closing a PR did not delete them. Other open and historical refs remain preserved pending individual reconciliation.

**Owner cleanup handoff:** the nine closed-PR head refs are now eligible for owner review/deletion where the branch names match those PR heads. Do not delete the four unpaired historical refs until their unique content has been salvaged or deliberately dispositioned. After any owner deletion batch, refresh the live API; do not assume the projected count. The exact `development` + `master` Sith rule remains unsatisfied.

The exact FSM_API development checkpoint `b842d00c1e3ea29487693eff5d864b55f0cd7476` passed:
- [Sith Policy #47758800772](https://github.com/TrentBest/FSM_API/actions/runs/47758800772) — completed successfully; reports the verified non-compliant inventory.
- [.NET #47758800796](https://github.com/TrentBest/FSM_API/actions/runs/47758800796) — passed.
- [Documentation Pages #47758801060](https://github.com/TrentBest/FSM_API/actions/runs/47758801060) — passed artifact validation and upload; deployment was not performed.

No branch was deleted, no PR was merged, no release or NuGet publication occurred, and no Pages deployment was initiated.


## Live inventory refresh — 2026-12-09

This snapshot supersedes the older branch-count tables above. The GitHub branch search returned **28 refs**:

- Canonical: `development`, `master`.
- **13 open PRs** with 13 distinct head branches; preserve all of them. Open PRs: #18, #20, #22, #25, #42, #43, #46, #49, #51, #53, #54, #57, and #58. PR #54 is stacked on #53; PR #43 is stacked on #42.
- **13 unpaired noncanonical refs** with no open PR head:
  - `AddingUnitTests` — 2 commits ahead / 1,133 behind; interaction/internal/test-project/state-test changes.
  - `RefactoringToHashBacking` — 2 ahead / 1,029 behind; hash-backed core FSM/handle/state/transition/interaction/context changes.
  - `WindowsFormsEditor` — 2 ahead / 1,226 behind; separate Windows Forms editor project and resources.
  - `chore/quiet-test-xml-doc-warnings` — 2 ahead / 297 behind; test-project configuration only.
  - `feature/net10-validation-lane` — 2 ahead / 313 behind; .NET workflow and test-project configuration.
  - `fix/context-validity-execution-gate` — 17 ahead / 534 behind; FSM/handle/internal validity behavior and update tests.
  - `fix/integer-array-capacity-boundary` — 8 ahead / 313 behind; integer FSM/runtime capacity and contract tests.
  - `fix/integer-backed-array-capacity-boundary` — 3 ahead / 266 behind; integer FSM/runtime capacity and contract tests.
  - `fix/manual-any-state-evaluation` — 15 ahead / 731 behind; FSM/handle transition evaluation and tests.
  - `fix/pages-jazz-hands-docfx-fragment` — 4 ahead / 276 behind; Pages workflow and Jazz Hands stamping/tests.
  - `fix/sith-policy-fail-closed` — 2 ahead / 303 behind; Sith workflow only.
  - `test/integer-scheduler-parity` — 2 ahead / 309 behind; integer scheduler parity tests.
  - `test/integer-scheduler-parity-development` — 1 ahead / 266 behind; integer scheduler parity tests.

These GitHub compare results use `development` at `1e799536932e964f77ab9486f6fb7f18f72c2bdf` as their base, before the later documentation-only commits in this review. They are not a deletion authorization or a finding that every ahead commit remains useful. Some changes may already be represented by newer development source; each branch still needs exact-content/history reconciliation before it can be called redundant. Do not merge an entire stale branch to preserve a useful subset. No branch was deleted, merged, or rewritten in this refresh.

**Publication consequence:** 28 refs do not satisfy the permanent two-branch rule. The Sith evaluator can complete successfully while reporting NON-COMPLIANT. NuGet and Pages publication gates must remain closed until a fresh live inventory contains exactly `development` and `master`, followed by explicit owner authorization.


## Open-PR head comparison refresh — 2026-12-09

The following open-PR head comparisons use the live `development` ref at the time of this check (documentation-only follow-ups through `f990f956badd01a8156c6e638c93811c8d05f9b5`). These comparisons are triage evidence, not merge recommendations.

| PR | Head branch | Compare with development | Changed files | Review note |
|---|---|---:|---:|---|
| [#42](https://github.com/TrentBest/FSM_API/pull/42) | `fix/integer-definition-reregistration` | 140 ahead / 314 behind | 27 | Draft and heavily diverged. Current development already has its own FIFO integer mutation boundary and explicit cohort transfer, but replacement remains destructive. Use PR #42 as a design/test reference only; do not merge wholesale. |
| [#43](https://github.com/TrentBest/FSM_API/pull/43) | `docs/fsm-api-theory-and-living-svg` | 225 ahead / 314 behind | 48 | Draft and stacked on #42. Preserve its unique documentation/visual ideas for selective review; do not merge the stack wholesale. |
| [#53](https://github.com/TrentBest/FSM_API/pull/53) | `experience/control-room-pages` | 34 ahead / 279 behind | 15 | Draft. The Behavior Control Room is already present on development; compare remaining unique changes before any integration decision. |
| [#54](https://github.com/TrentBest/FSM_API/pull/54) | `experience/fsm-api-cinematic-arrival` | 37 ahead / 279 behind | 15 | Draft and stacked on #53. The cinematic arrival is already present on development; do not merge the stacked branch blindly. |
| [#57](https://github.com/TrentBest/FSM_API/pull/57) | `fix/integer-array-capacity-current` | 4 ahead / 273 behind | 4 | Draft. Bounded integer array-capacity work is present on development; review the four remaining file deltas before disposition. |
| [#58](https://github.com/TrentBest/FSM_API/pull/58) | `test/integer-scheduler-parity-current` | 1 ahead / 273 behind | 1 | Draft. Scheduler parity tests are present on development; review the remaining test delta before disposition. |

The remaining open PRs (#18, #20, #22, #25, #46, and #49) remain preserved. No PR was merged or closed. A high ahead count on a stale base does not prove the whole branch should be merged; preserve individual useful commits and tests through selective review only.


## Live inventory refresh — 2026-12-16

This snapshot supersedes the older branch-count observations above. It is a live GitHub API inventory taken against the current repository state; it does not change any refs.

- Current canonical refs: `development` and `master`.
- Total branch refs: **28** (26 noncanonical refs).
- Open pull requests: **13**, with **13 distinct head branches**. All 13 head refs are protected from being treated as orphan cleanup candidates.
- Noncanonical refs without an open PR head: **13**. These require individual history/content review; absence of an open PR is not evidence that a branch is disposable.

### Open-PR head branches — preserve during reconciliation

| PR | Head branch | Base branch | Current subject |
|---:|---|---|---|
| [#58](https://github.com/TrentBest/FSM_API/pull/58) | `test/integer-scheduler-parity-current` | `development` | Integer scheduler parity on current development |
| [#57](https://github.com/TrentBest/FSM_API/pull/57) | `fix/integer-array-capacity-current` | `development` | Integer-backed array capacity boundary |
| [#54](https://github.com/TrentBest/FSM_API/pull/54) | `experience/fsm-api-cinematic-arrival` | `experience/control-room-pages` | Cinematic arrival; stacked on PR #53 |
| [#53](https://github.com/TrentBest/FSM_API/pull/53) | `experience/control-room-pages` | `development` | Behavior Control Room |
| [#51](https://github.com/TrentBest/FSM_API/pull/51) | `feature/fsm-api-pages-lab` | `development` | Interactive Behavior Laboratory |
| [#49](https://github.com/TrentBest/FSM_API/pull/49) | `feature/fsm-api-evidence-experience` | `development` | 2.0 experience, diagnostics, and visuals |
| [#46](https://github.com/TrentBest/FSM_API/pull/46) | `feature/fsm-api-pages-experience` | `development` | Experience-first Pages landing |
| [#43](https://github.com/TrentBest/FSM_API/pull/43) | `docs/fsm-api-theory-and-living-svg` | `fix/integer-definition-reregistration` | Theory and living SVG; stacked on PR #42 |
| [#42](https://github.com/TrentBest/FSM_API/pull/42) | `fix/integer-definition-reregistration` | `development` | Tick-atomic definition replacement |
| [#25](https://github.com/TrentBest/FSM_API/pull/25) | `benchmark-contract-docs` | `development` | Reproducible performance evidence contract |
| [#22](https://github.com/TrentBest/FSM_API/pull/22) | `docs/readme-standard` | `development` | README alignment |
| [#20](https://github.com/TrentBest/FSM_API/pull/20) | `docs/benchmarking` | `development` | Benchmark documentation |
| [#18](https://github.com/TrentBest/FSM_API/pull/18) | `feature/fsm-api-2.0` | `development` | Integer-backed 2.0 runtime |

### Noncanonical refs without an open PR head — review individually

| Branch | Initial disposition |
|---|---|
| `AddingUnitTests` | Review unique test coverage against current tests before retirement. |
| `RefactoringToHashBacking` | Historical runtime design; inspect for unique collision/identity insights, do not merge wholesale. |
| `WindowsFormsEditor` | Separate editor/sample domain; decide whether to archive or preserve outside the core package. |
| `chore/quiet-test-xml-doc-warnings` | Inspect workflow/config delta; likely low-risk cleanup candidate only after exact diff review. |
| `feature/net10-validation-lane` | Inspect CI/test changes and preserve any unique validation coverage. |
| `fix/context-validity-execution-gate` | Review behavioral fix against current runtime and fault-injection tests. |
| `fix/integer-array-capacity-boundary` | Compare with current-development PR #57; determine whether it is superseded or has unique tests. |
| `fix/integer-backed-array-capacity-boundary` | Compare with PR #57 and the current array-capacity implementation; avoid duplicate fixes. |
| `fix/manual-any-state-evaluation` | Review the eight additional regression tests identified in the earlier audit; port only current-contract tests. |
| `fix/pages-jazz-hands-docfx-fragment` | Inspect Pages/DocFX fix and compare with current successful Pages pipeline. |
| `fix/sith-policy-fail-closed` | Inspect policy workflow history against current fail-closed policy; do not discard policy evidence blindly. |
| `test/integer-scheduler-parity` | Compare with current-development PR #58; retain any unique scheduler cases. |
| `test/integer-scheduler-parity-development` | Compare with PR #58 and sibling parity branch; likely duplicate candidate only after commit-level comparison. |

### Reconciliation decision

**NOT READY FOR MANUAL BRANCH DELETION.** No surplus branch has been declared safe to delete by this refresh. The two stacked PRs (#54 and #43) require dependency-aware review. All 13 open PR heads remain protected; all 13 unpaired refs remain review items. The repository's exact-two-branch policy remains non-compliant until the owner has reconciled useful work and manually removes approved surplus refs.

No branch was merged, deleted, renamed, or force-updated by this inventory refresh.


## Live inventory refresh — 2026-12-17

This section supersedes earlier inventory counts above. A fresh GitHub branch query returned **28 branches**: the canonical `development` and `master`, 13 open-PR head branches that must be preserved, and 13 additional noncanonical branches requiring owner review. No refs were changed.

### Canonical branches
- `development` — active source branch.
- `master` — published immutable NuGet state.

### Preserve: open pull-request heads
| PR | Head branch | Purpose |
|---:|---|---|
| #58 | `test/integer-scheduler-parity-current` | Integer scheduler parity tests |
| #57 | `fix/integer-array-capacity-current` | Integer array-capacity safety |
| #54 | `experience/fsm-api-cinematic-arrival` | Cinematic arrival; stacked on #53 |
| #53 | `experience/control-room-pages` | Behavior Control Room experience |
| #51 | `feature/fsm-api-pages-lab` | Interactive Pages laboratory |
| #49 | `feature/fsm-api-evidence-experience` | Evidence experience/docs integration |
| #46 | `feature/fsm-api-pages-experience` | Experience-first Pages landing |
| #43 | `docs/fsm-api-theory-and-living-svg` | FSM theory and living SVG docs; stacked on #42 |
| #42 | `fix/integer-definition-reregistration` | Definition replacement lifecycle work |
| #25 | `benchmark-contract-docs` | Benchmark evidence contract |
| #22 | `docs/readme-standard` | README/documentation standard alignment |
| #20 | `docs/benchmarking` | Benchmark documentation |
| #18 | `feature/fsm-api-2.0` | Integer-backed runtime / 2.0 work |

### Owner review required: 13 other noncanonical branches
- `AddingUnitTests`
- `RefactoringToHashBacking`
- `WindowsFormsEditor`
- `chore/quiet-test-xml-doc-warnings`
- `feature/net10-validation-lane`
- `fix/context-validity-execution-gate`
- `fix/integer-array-capacity-boundary`
- `fix/integer-backed-array-capacity-boundary`
- `fix/manual-any-state-evaluation`
- `fix/pages-jazz-hands-docfx-fragment`
- `fix/sith-policy-fail-closed`
- `test/integer-scheduler-parity`
- `test/integer-scheduler-parity-development`

These 13 refs are not automatically disposable: compare their commits and useful changes with `development`, the retained PR heads, and each other before deciding whether to adopt or discard. In particular, the similarly named integer-array and scheduler branches may contain overlapping work; review diffs before selecting a single canonical candidate. The 13 open PR head refs are retained regardless of age until their PRs are deliberately reconciled.

**Sith publication implication:** the Pages publication gate requires exactly two live branches. With 28 present, it must fail closed. This ledger identifies the exact current review set; it does not authorize deletion. The owner performs final branch removal after reviewing each branch's unique work.


## Branch archaeology checkpoint — 2026-12-17

This checkpoint records source/test inspection of the 13 non-PR refs against the live `development` tree. It is selective reconciliation, not branch retirement authorization. The 13 open-PR heads remain protected.

### Behavioral branches

| Branch | Fresh compare to development | Evidence inspected | Disposition |
|---|---:|---|---|
| `fix/context-validity-execution-gate` | 17 ahead / 737 behind; 4 files | Its update-test file contains focused invalidation-at-callback-boundary cases. Existing development already covers invalid-context suspension/resumption, invalidation during update/guard/exit, manual evaluation, and forced transitions. Four missing throw/invalidation combinations were ported as tests in commit [`fb49eb4`](https://github.com/TrentBest/FSM_API/commit/fb49eb48b0e45da139755e1f587bd82b1f3d5bc6): invalidation during initial Enter; invalidation followed by an Update exception; invalidation followed by a transition-guard exception; and invalidation followed by an Exit exception with re-entry on resume. | **Useful tests selectively harvested.** The branch's runtime source is far behind and must not be merged wholesale. CI for the port is pending at this checkpoint. |
| `fix/manual-any-state-evaluation` | 15 ahead / 934 behind; 3 files | Current development already has the eight additional Any-State evaluation regressions identified in the earlier review, with current-contract implementations and later safety coverage. | **Superseded by development.** No source/test delta identified for porting. |
| `fix/integer-array-capacity-boundary` | 8 ahead / 516 behind; 3 files | Its ten integer capacity contract test names are all present in current development. The source/test footprint overlaps the other two capacity refs and open PR #57. | **Likely superseded.** Keep open PR #57 as the active review head; do not merge this stale branch. |
| `fix/integer-backed-array-capacity-boundary` | 3 ahead / 469 behind; 3 files | The same ten capacity contract test names are present in current development. Pairwise comparison with the current PR head shows overlapping FSM/runtime/test files plus older documentation drift. | **Likely superseded.** No missing test method identified; preserve #57 as the active head. |
| `test/integer-scheduler-parity` | 2 ahead / 512 behind; 1 file | Its ten parity test method names are all present in development and in the current PR #58 branch. | **Superseded by development/#58.** No unique test method identified. |
| `test/integer-scheduler-parity-development` | 1 ahead / 469 behind; 1 file | Its ten parity test method names are all present in development and in current PR #58. Pairwise comparison shows the current PR head is five commits ahead and one behind this ref, with the parity test file as the only non-ledger difference. | **Superseded candidate.** Keep #58 open; no need to merge this historical ref. |

### CI, Pages, and policy branches

| Branch | Fresh compare to development | Evidence inspected | Disposition |
|---|---:|---|---|
| `fix/sith-policy-fail-closed` | 2 ahead / 506 behind; 1 file | `.github/workflows/sith-policy.yml` has the exact same blob SHA on the branch and development: `ad0d2434fa5379bbdf8854290f39e2596d49c270`. | **Already integrated byte-for-byte.** No port required. |
| `fix/pages-jazz-hands-docfx-fragment` | 4 ahead / 479 behind; 3 files | Development contains the complete Jazz Hands fragment-aware stamping behavior and tests. The branch workflow is an older/smaller Pages pipeline; current development has the richer DocFX, .NET 10 assembly/cartographer, atlas, provenance, and experience validation pipeline. The script/test blobs differ, so this is semantic supersession, not byte identity. | **Superseded by current Pages pipeline.** Do not replace the newer workflow with the branch version. |
| `feature/net10-validation-lane` | 2 ahead / 516 behind; 2 files | Branch workflow already targets .NET 10, but development also targets .NET 10 and contains the expanded current workflow. The branch's project-file delta is not sufficient evidence of a unique validation capability. | **Likely superseded.** Retain no workflow wholesale; inspect only any remaining project-property delta before owner retirement. |
| `chore/quiet-test-xml-doc-warnings` | 2 ahead / 500 behind; 1 file | Both branch and development target `net10.0`; the project-file blobs differ, but the branch does not introduce a distinct target framework. | **Needs final narrow property review.** Do not port a broad project-file replacement; retain only a demonstrably useful warning configuration if current build evidence requires it. |

### Historical and sample branches

| Branch | Fresh compare to development | Evidence inspected | Disposition |
|---|---:|---|---|
| `AddingUnitTests` | 2 ahead / 1,336 behind; 5 files | The older FSMState tests cover constructor validation, callback invocation/null setters, and `ToString`. Current development has corresponding constructor, callback, null-action, and formatting coverage with newer API names and broader cases. | **Test coverage superseded.** No additional state-test method is needed from this branch. |
| `RefactoringToHashBacking` | 2 ahead / 1,232 behind; 7 files | Historical refactor changes the older string-backed FSM/handle/state/transition/interaction/context implementation. It predates the current split string/integer runtime and current lifecycle/error contracts. | **Historical design only.** Do not merge; preserve branch as a reference until owner retirement. |
| `WindowsFormsEditor` | 2 ahead / 1,429 behind; 16 files | Compare identifies a standalone WinForms editor project and designer/resource files, separate from the core library. | **Separate historical sample/tooling.** Do not pull Windows Forms dependencies into the core runtime. Decide whether its source merits a dedicated archive/sample before manual retirement. |

### Reconciliation result

- Four new callback-boundary regression tests were harvested from `fix/context-validity-execution-gate` into development. No stale branch was merged.
- Sith fail-closed policy is already byte-identical to development.
- Any-State, integer-capacity, scheduler-parity, Pages/DocFX, and FSMState test work is represented in current development or the retained current PR heads.
- Two narrow items remain before calling the entire unpaired set dispositioned: inspect the exact warning-property delta in `chore/quiet-test-xml-doc-warnings`, and decide whether to archive the standalone `WindowsFormsEditor` source.
- Keep all 13 open-PR head refs protected. No branch was deleted, renamed, force-updated, or merged. No PR was closed. No NuGet publication or Pages deployment was initiated.
- The new regression-test commit `fb49eb48b0e45da139755e1f587bd82b1f3d5bc6` has .NET and Sith workflows queued; update this ledger with exact results only after they complete.

**Manual branch deletion readiness: NOT READY.** The two remaining narrow owner-review items and the pending exact-head CI run are still open. The active two-branch publication gate remains closed while surplus refs exist.


### Narrow follow-up — test-project configuration and remaining archive decision

The remaining `chore/quiet-test-xml-doc-warnings` project-file delta has now been read in full. Its test target, compiler settings, NUnit packages, and test SDK settings match the current project. It contains no XML-warning suppression property or unique warning configuration; its only material difference is that it lacks the current `FsmApi.Atlas` project reference. It is therefore **superseded**, not a warning-fix candidate.

This leaves one owner-level disposition question among the 13 unpaired refs: whether to preserve/archive the standalone `WindowsFormsEditor` source as a historical sample or permit its manual deletion after review. The other 12 refs now have an evidence-backed disposition as integrated, superseded, or selectively harvested. This does not change the rule to preserve all 13 open-PR heads.

The four newly harvested callback-suspension tests are on development at `fb49eb48b0e45da139755e1f587bd82b1f3d5bc6`. Its .NET run `50207385422` remained queued at the latest check; Sith Policy `50207385447` completed successfully. Do not mark the new tests validated until the .NET run completes. No refs or PR states were changed.


### Owner disposition — Windows Forms editor rejected — 2026-12-17

The repository owner has explicitly decided to discard the standalone Windows Forms editor: it is not part of the FSM_API core domain, is not remembered as important, and belongs elsewhere if ever revived. No archive or migration into this repository is wanted.

Fresh compare evidence confirms the entire unique source footprint is confined to the stale `WindowsFormsEditor` branch:
- 14 files under `FSM_API_WindowsEditor/` (the standalone project, solution, forms, designer code, resources, and entry point).
- One obsolete `.github/workflows/dotnet.yml` change that targets .NET 8 and the old master-only pipeline; current development already has the .NET 10 pipeline and current validation/atlas/docs workflow.
- No Windows Forms project or source folder exists on current `development`, so there is nothing to remove from the active source tree and no core project/solution references need editing.

**Disposition: approved for complete branch retirement; do not archive or port the project.** The branch contains no unique work to harvest. The available GitHub connection exposes branch creation/search/ref-update and file operations, but no branch-delete operation. Accordingly, the branch ref itself remains for the owner to delete in GitHub; no files were destructively rewritten on the historical branch. This owner decision resolves the final archive question, but the live branch inventory and exact-head CI must still be checked before declaring the two-branch gate satisfied.


### Exact-head validation and first owner deletion batch — 2026-12-18

The four callback-suspension tests on `fb49eb48b0e45da139755e1f587bd82b1f3d5bc6` are now validated by .NET workflow run [#50207385422](https://github.com/TrentBest/FSM_API/actions/runs/50207385422):
- .NET 10 build and test job: **success**.
- Test result: **557 passed, 0 failed, 0 skipped**.
- Build output: **0 warnings, 0 errors**.
- Isolated assembly cartographer build, deterministic atlas generation/verification, package packing, and artifact uploads: success.
- Documentation build and local-link validation: success.
- Sith Policy run #50207385447: success.
- NuGet publication job: skipped. No package was published. No Pages deployment was performed.

The exact test head is green. The current `development` head is `b5379acf6d5e0a3aa175f049975d735beeb8485d`, which adds only the branch-disposition documentation after that tested code commit.

The owner has now resolved the Windows Forms question: retire the standalone project entirely; do not archive or migrate it. The quiet-XML-warning project-file review is also complete: no unique warning configuration exists, and current development's project reference set is richer.

**First manual deletion batch — 12 non-PR refs approved as superseded or explicitly rejected:**
1. `AddingUnitTests`
2. `WindowsFormsEditor`
3. `chore/quiet-test-xml-doc-warnings`
4. `feature/net10-validation-lane`
5. `fix/context-validity-execution-gate` — unique callback tests harvested and validated on development
6. `fix/integer-array-capacity-boundary`
7. `fix/integer-backed-array-capacity-boundary`
8. `fix/manual-any-state-evaluation`
9. `fix/pages-jazz-hands-docfx-fragment`
10. `fix/sith-policy-fail-closed`
11. `test/integer-scheduler-parity`
12. `test/integer-scheduler-parity-development`

**Retain for now:** `RefactoringToHashBacking` is historical design material with no current-runtime merge path; preserve it until the owner explicitly decides otherwise.

**Protect all 13 open-PR head refs** (including #57 and #58). Do not delete, merge, or close them as part of this batch. Keep only `development` and `master` as the intended long-term branch set after the owner performs the listed deletions and later resolves any still-open PR heads. This ledger records recommendations; no branch refs were deleted or modified by this work.


### Live inventory refresh — 2026-12-19

Fresh GitHub API inventory after the current development work confirms **28 branch refs**:

- Canonical: `development`, `master`.
- Open PR head refs: 13; preserve all of them. Current PR heads are #58 `test/integer-scheduler-parity-current`, #57 `fix/integer-array-capacity-current`, #54 `experience/fsm-api-cinematic-arrival`, #53 `experience/control-room-pages`, #51 `feature/fsm-api-pages-lab`, #49 `feature/fsm-api-evidence-experience`, #46 `feature/fsm-api-pages-experience`, #43 `docs/fsm-api-theory-and-living-svg`, #42 `fix/integer-definition-reregistration`, #25 `benchmark-contract-docs`, #22 `docs/readme-standard`, #20 `docs/benchmarking`, and #18 `feature/fsm-api-2.0`.
- Non-PR refs: 13. The previously approved 12-ref manual deletion batch remains present and unchanged. `RefactoringToHashBacking` remains the sole non-PR historical reference to retain for now.

The branch inventory therefore remains **28**, not 2. No refs were deleted, renamed, force-updated, or merged. The GitHub connection still does not provide a branch-delete action; the owner-controlled manual batch remains outstanding. Open PR head refs must not be folded into that deletion batch.

The new implementation/test checkpoint [`c2ff237c84701b0780ef51e6315d0c058f971de4`](https://github.com/TrentBest/FSM_API/commit/c2ff237c84701b0780ef51e6315d0c058f971de4) passed [.NET run #50416558782](https://github.com/TrentBest/FSM_API/actions/runs/50416558782): **561 passed, 0 failed, 0 skipped**. The four integer invalid-context-plus-exception regressions now mirror the string-runtime cases. The error-accounting contract, API traceability, and readiness evidence were refreshed on development afterward. Latest documentation/evidence commits are still undergoing their own push-triggered workflow validation; do not infer those runs from the earlier code-head pass.

**Manual branch deletion readiness: the previously approved 12-ref batch remains ready, but not executed.** Preserve all 13 open PR heads and `RefactoringToHashBacking`. Exact-two-branch compliance remains blocked until owner cleanup and later resolution of open PRs.


## Live governance checkpoint — 2026-12-19

This checkpoint supersedes the older branch-count snapshots above for the current repository state. It does not retroactively complete the historical review items.

- Exact active development head: `22e6d949c824b9e31806c486b439c44b235d2015`.
- Live branch inventory: 15 refs. Canonical refs are `development` and `master`; the 13 surplus refs observed are `RefactoringToHashBacking`, `benchmark-contract-docs`, `docs/benchmarking`, `docs/fsm-api-theory-and-living-svg`, `docs/readme-standard`, `experience/control-room-pages`, `experience/fsm-api-cinematic-arrival`, `feature/fsm-api-2.0`, `feature/fsm-api-evidence-experience`, `feature/fsm-api-pages-experience`, `feature/fsm-api-pages-lab`, `fix/integer-array-capacity-current`, `fix/integer-definition-reregistration`, and `test/integer-scheduler-parity-current`.
- Live open PR inventory: 13. PRs #58, #57, #54, #53, #51, #49, #46, #43, #42, #25, #22, #20, and #18 remain open. Their branch/PR relationships and unique content still require a deliberate disposition; an open PR is not permission to merge or close it.
- Exact-head validation on `22e6d949`: .NET run [50536452734](https://github.com/TrentBest/FSM_API/actions/runs/50536452734) passed; Sith Policy run [50536452839](https://github.com/TrentBest/FSM_API/actions/runs/50536452839) passed; Documentation Pages run [50536453113](https://github.com/TrentBest/FSM_API/actions/runs/50536453113) passed.
- The successful Sith workflow is a passing workflow result, not proof that the live repository has only two refs. The live inventory above still shows 15. Do not mark branch reconciliation complete from that workflow alone.
- No branch was deleted, no PR was merged or closed, `master` was not changed, and no NuGet package was published.

**Current disposition: NOT READY FOR MANUAL BRANCH DELETION.** Preserve this snapshot as the current count and retain the detailed historical branch review above as the work-disposition evidence. Before owner deletion, reconcile each surplus branch's unique commits and associated PR, then refresh this ledger again.


## Live governance checkpoint — 2026-12-19 (post-cleanup refresh)

This snapshot supersedes the preceding 15-ref checkpoint for current inventory. The owner-side cleanup has removed the previously listed non-PR batch; the remaining refs are now concentrated in active PR heads plus one historical branch.

- Exact development head before this ledger refresh: `e06a4b366f91f50158ed8ba0e80e6eaee1065bd8`.
- Live branch inventory: **16 refs**. Canonical refs: `development`, `master`. The 13 open-PR head refs are `benchmark-contract-docs`, `docs/benchmarking`, `docs/fsm-api-theory-and-living-svg`, `docs/readme-standard`, `experience/control-room-pages`, `experience/fsm-api-cinematic-arrival`, `feature/fsm-api-2.0`, `feature/fsm-api-evidence-experience`, `feature/fsm-api-pages-experience`, `feature/fsm-api-pages-lab`, `fix/integer-array-capacity-current`, `fix/integer-definition-reregistration`, and `test/integer-scheduler-parity-current`. The sole non-PR surplus ref is `RefactoringToHashBacking`.
- Live open PRs: 13 — #58, #57, #54, #53, #51, #49, #46, #43, #42, #25, #22, #20, and #18. Preserve all open PR heads. #54 remains stacked on #53; do not treat those as independent base-branch merges.
- The previous 12-ref manual deletion batch is no longer present. This is reflected as observed state, not attributed to any action taken in this session.
- Exact code-head validation at `9aa330931501b3eed1190226b8a80e5b1da15c5f`: [.NET #50547753499](https://github.com/TrentBest/FSM_API/actions/runs/50547753499) passed **568/568 tests**, 0 failed, 0 skipped, 0 warnings/errors; [Sith Policy #50547753558](https://github.com/TrentBest/FSM_API/actions/runs/50547753558) passed. The Pages artifact build for the subsequent documentation checkpoint is queued; no public deployment is claimed.
- The Pages workflow's publication gate explicitly requires exactly `development` and `master`. With 16 live refs and 13 open PRs, deployment remains blocked. The owner must resolve the open PRs and decide whether to retire `RefactoringToHashBacking`; no merge, PR closure, or branch deletion was performed here.

**Current disposition: implementation/test checkpoint green; Pages publication remains governance-blocked.** NuGet remains frozen; `master` remains untouched.

## Live reconciliation checkpoint — 2026-12-19

**Observed development head:** `35f100ce0dbb8fd8f9a8b2e2fc3ec4b7a9a974fa` (before this checkpoint's Pages-gate refinement commits).

**Live branch inventory:** 16 refs. The exact names observed were:

- Canonical: `development`, `master`.
- Open-PR heads: `benchmark-contract-docs` (#25), `docs/benchmarking` (#20), `docs/fsm-api-theory-and-living-svg` (#43), `docs/readme-standard` (#22), `experience/control-room-pages` (#53), `experience/fsm-api-cinematic-arrival` (#54), `feature/fsm-api-2.0` (#18), `feature/fsm-api-evidence-experience` (#49), `feature/fsm-api-pages-experience` (#46), `feature/fsm-api-pages-lab` (#51), `fix/integer-array-capacity-current` (#57), `fix/integer-definition-reregistration` (#42), `test/integer-scheduler-parity-current` (#58).
- Historical unpaired branch: `RefactoringToHashBacking`.

**Targeted PR reconciliation performed in this checkpoint:**

| PR | Current comparison | Finding | Safe disposition |
|---|---|---|---|
| #57 | 4 commits ahead / 520 behind; 4-file compare | Maximum array-index bounds and sparse/max-capacity tests already exist on development. PR's immediate Register implementation does not preserve current deferred structural-mutation behavior. | Superseded; do not port wholesale. Review comment added; branch/PR preserved. |
| #58 | 1 commit ahead / 520 behind; 1-file compare | All ten parity test names exist on development. Current invalid-context test preserves an already-invalid caller-owned context at construction; PR version invalidates only after construction and is weaker/stale. | Superseded; no port needed. Review comment added; branch/PR preserved. |
| #42 | 140 commits ahead / 561 behind; 27-file compare | Broad older tick-boundary/lifecycle work; current development has newer scheduler, mutation-boundary, transfer, and error-accounting behavior. PR #43 is stacked on #42. | Design/test reference only. Extract individual missing cases; preserve both PRs and branches. Review comment added. |

Open PRs not yet individually reviewed: #54, #53, #51, #49, #46, #43, #25, #22, #20, and #18. Do not infer they are safe to delete merely because they are old or highly divergent. #43 is stacked on #42 and must be considered together for unique documentation/theory/SVG content.

**Pages publication observation:** development push `35f100ce0dbb8fd8f9a8b2e2fc3ec4b7a9a974fa` passed exact-source .NET validation (run [#50548620598](https://github.com/TrentBest/FSM_API/actions/runs/50548620598)) and completed the Pages artifact build/upload (run [#50548620808](https://github.com/TrentBest/FSM_API/actions/runs/50548620808), artifact 68,789,864 bytes). The only blocked step was the live Sith inventory check, which observed 16 refs. No public deployment occurred. The Pages gate is being refined to report a successful, explicit publication hold and skip deployment unless its output affirmatively authorizes publication; this does not relax the two-branch requirement.

**Governance:** no branch deletion, PR merge/closure, PR retarget, master change, release, or NuGet publication occurred. The ledger remains **NOT READY FOR MANUAL BRANCH DELETION**.


## Live governance checkpoint — 2026-12-20 (current branch audit)

**Observed development head before this ledger update:** `317f118552624b90b7d3974e12c47814abe30132`.

A fresh GitHub inventory reports **16 branches**: canonical `development` and `master`, plus 14 surplus refs. The 13 open-PR head refs remain:
- `benchmark-contract-docs`
- `docs/benchmarking`
- `docs/fsm-api-theory-and-living-svg`
- `docs/readme-standard`
- `experience/control-room-pages`
- `experience/fsm-api-cinematic-arrival`
- `feature/fsm-api-2.0`
- `feature/fsm-api-evidence-experience`
- `feature/fsm-api-pages-experience`
- `feature/fsm-api-pages-lab`
- `fix/integer-array-capacity-current`
- `fix/integer-definition-reregistration`
- `test/integer-scheduler-parity-current`

The additional historical branch is `RefactoringToHashBacking`.

### Fresh compare against development

| Branch | Ahead | Behind | Current disposition |
|---|---:|---:|---|
| `RefactoringToHashBacking` | 2 | 1,292 | Preserve as historical source experiment; inspect unique commits before retirement. |
| `benchmark-contract-docs` | 1 | 906 | Preserve pending content/PR reconciliation. |
| `docs/benchmarking` | 3 | 1,285 | Preserve benchmark methodology until its evidence is reconciled. |
| `docs/fsm-api-theory-and-living-svg` | 225 | 566 | Preserve; large theory/visual documentation candidate. |
| `docs/readme-standard` | 4 | 1,246 | Preserve release-readiness and README content until reconciled. |
| `experience/control-room-pages` | 34 | 531 | Preserve; Pages experience foundation. |
| `experience/fsm-api-cinematic-arrival` | 37 | 531 | Preserve; stacked cinematic experience work. |
| `feature/fsm-api-2.0` | 93 | 1,292 | Historical implementation/test source; do not merge wholesale. |
| `feature/fsm-api-evidence-experience` | 264 | 547 | Preserve substantial evidence/experience work; reconcile selectively. |
| `feature/fsm-api-pages-experience` | 8 | 566 | Preserve Pages experience changes pending review. |
| `feature/fsm-api-pages-lab` | 74 | 543 | Preserve Pages lab work pending review. |
| `fix/integer-array-capacity-current` | 4 | 525 | Preserve regression work until exact test/source disposition is recorded. |
| `fix/integer-definition-reregistration` | 140 | 566 | Preserve runtime candidate; review its PR against current development before any port/retirement. |
| `test/integer-scheduler-parity-current` | 1 | 525 | Preserve test intent until confirmed present and equivalent on development. |

All 14 surplus refs have unique commits relative to `development` in this comparison. **No additional branch is cleared for deletion.** This is a reconciliation inventory, not a deletion authorization.

### API naming and release boundary

The current `development` source already provides:
- `TheSingularityWorkshop.FSM_API.FsmApi` as the authoritative implementation.
- `FSM_API.FsmApi` as a concise forwarding facade over the same runtime.
- The established namespace call shape `using TheSingularityWorkshop.FSM_API;` followed by `FsmApi.Create...`.
- The concise namespace call shape `using FSM_API;` followed by `FsmApi.Create...`.

The README and getting-started guide on `development` already use the established namespace form. The project file still declares package version `1.0.13`; 2.0 release metadata/publication remains an owner-controlled future gate. The readiness and public API contract documents remain authoritative for parity, compatibility, target framework, documentation, and release acceptance criteria. The old `feature/fsm-api-2.0` branch is not a safe source-of-truth merge target merely because of its name.

### Pages and publication

This documentation checkpoint triggers the development Pages validation workflow. The Pages workflow may build and validate its artifact, but its Sith gate must hold public deployment while the live branch inventory is above exactly `development` + `master`. No NuGet publication is authorized.

**Current disposition: NOT READY FOR MANUAL BRANCH DELETION.** Preserve unique work, reconcile selectively on `development`, then refresh this inventory. No branch deletion, PR merge/closure, master change, or package publication was performed by this checkpoint.


## Live inventory refresh (2026-12-29)

This refresh replaces the stale branch-count assumptions in earlier audit notes with the current GitHub branch listing. It is an observation update only; it does not authorize branch deletion, PR closure, history rewriting, or a merge to `master`.

**Observed refs:** `development` = `cee81bdc095edd940334d6e229f01e145a63d905`; `master` = `01a9e64dbb707f057e883beb2b2bf9ac3000b471`. The live branch endpoint returned **16 branches**: the two enduring branches plus **14 surplus branches**. The exact-two-branch gate therefore remains non-compliant.

| Surplus branch | Current head | Open PR / current evidence |
|---|---|---|
| `RefactoringToHashBacking` | `d18ca45d2013762367db140673c41d2fafa44c30` | No open PR was present in the current open-PR listing; historical design evidence still needs disposition. |
| `benchmark-contract-docs` | `52461ccb9c9826785428cadee50c2bea7b4798f9` | PR #25 open/draft; benchmark methodology and evidence require review. |
| `docs/benchmarking` | `b0b8ab4fb806e9fc6cb090d14b7c4512fa53877d` | PR #20 open/draft; preserve reproducible evidence only. |
| `docs/fsm-api-theory-and-living-svg` | `6701ee9ff3ce0f7320041084442c7f3872581bab` | PR #43 open/draft, based on `fix/integer-definition-reregistration`; dependent branch relationship must be resolved. |
| `docs/readme-standard` | `b6b0b39e2156f5123f38fbed584b3281fcba258a` | PR #22 open; compare documentation against current standard before retirement. |
| `experience/control-room-pages` | `3d3960da38de9e8939b707374ea64bb4d0a02b95` | PR #53 open/draft; experience source needs explicit disposition. |
| `experience/fsm-api-cinematic-arrival` | `9836d3436dcde3cab28f9c6b5d9b5ede0a86e760` | PR #54 open/draft, based on the Control Room branch. |
| `feature/fsm-api-2.0` | `dd96646a3718923bb87a48af695a0c5b6819db8e` | PR #18 open/draft; historical implementation is 93 commits ahead / 1,292 behind in the current issue #66 assessment; not a wholesale merge source. |
| `feature/fsm-api-evidence-experience` | `df9a36d301c1694b99fb3819fad3928031064e74` | PR #49 open/draft; source and documentation overlap require selective review. |
| `feature/fsm-api-pages-experience` | `8eb9171fa96fe1bcc300f0a3adf130fbc39b8554` | PR #46 open/draft; Pages experience source requires disposition. |
| `feature/fsm-api-pages-lab` | `61116d7074856522ca511bb6f39547628d9ffb38` | PR #51 open; Pages experience source requires disposition. |
| `fix/integer-array-capacity-current` | `2def5ab6de0f3ca865be0de3aa588be857d3d64d` | PR #57 open/draft; current compare reports 4 unique commits and 4 changed files. |
| `fix/integer-definition-reregistration` | `c806ed96b20d7b1c22c835e2eb4610e3efcf9586` | PR #42 open/draft; current compare reports 140 unique commits and 24 changed files; PR #43 is based on this branch. |
| `test/integer-scheduler-parity-current` | `4ab73e6502081bd6eff0633de0aa152d4cfbd632` | PR #58 open/draft; current compare reports 1 unique commit and 1 changed test file. |

The current open-PR listing contains **13 PRs** associated with these surplus branches. In particular, PRs #42, #43, #54, and #58 have branch dependencies or unique commits that must not be discarded by a blanket cleanup. The latest development CI evidence visible during this refresh is green for commit `cee81bdc095edd940334d6e229f01e145a63d905`: .NET run #1815, Sith Policy run #1554, and FSM_API Documentation Pages run #672 all completed successfully on 2026-12-20.

**Disposition:** not ready for manual branch deletion. Keep the current branch heads intact while the unique work and dependent PRs are reconciled. Continue all integration on `development`; leave `master` unchanged. No branches were created, deleted, renamed, or merged by this refresh. No NuGet/package operation was performed.

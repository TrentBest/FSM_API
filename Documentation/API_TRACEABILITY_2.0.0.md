# FSM_API 2.0.0 — Public API Traceability

**Status:** Current source-backed inventory; not a parity sign-off.  
**Reviewed:** 2026-12-18 (exact-head validation at `d9d60435d72345e1d5d2423763c78a3ab8835671`; current evidence addendum below)
**Branch:** `development`

This document maps the concise `FSM_API.FsmApi` consumer facade to the authoritative string-backed implementation, the independent integer-backed runtime, and the available verification/documentation evidence. It is intentionally explicit about gaps. A public method existing is not proof of behavioral parity.

## 1. Public entry point and implementation ownership

The concise consumer facade is `FSM_API.FsmApi` in `FSM_API/FsmApi.Namespace.cs`. It forwards string-backed operations to `TheSingularityWorkshop.FSM_API.FsmApi` (the authoritative string runtime) and integer-backed operations to `TheSingularityWorkshop.FSM_API.IntegerBacked.FsmApi` / `FSMRuntime`.

The integer runtime is independent: it owns its own registry and integer identities. It does not obtain integer execution by translating every operation through the string registry.

| Public module | Facade source | Implementation owner | Current scope |
|---|---|---|---|
| `Create` | `FSM_API/FsmApi.Namespace.cs` | `FSM_API/FSM_API.Create.cs`; `FSM_API/IntegerBacked/FsmApi.cs`; `FSM_API/IntegerBacked/FSMBuilderInt.cs` | String and integer builders/instances; integer definition registration; named processing-group creation |
| `Transfer` | `FSM_API/FsmApi.Namespace.cs` | `FSM_API/FsmApi.cs` → `IntegerBacked.FSMCompiler.Compile` / `Decompile` | Explicit conversion between definitions; runtime instances are not transferred |
| `Interact` | `FSM_API/FsmApi.Namespace.cs` | `FSM_API/FSM_API.Interaction.cs`; `FSM_API/IntegerBacked/FsmApi.cs`; `FSM_API/IntegerBacked/FSMRuntime.cs` | Broad string lifecycle/registry operations plus a smaller integer runtime surface |
| `Error` | `FSM_API/FsmApi.Namespace.cs` | `FSM_API/FSM_API.Error.cs`; `FSM_API/IntegerBacked/FSMRuntime.cs` | Shared thresholds/diagnostic event; representation-specific counters and integer snapshots/resets |

## 2. Concise facade inventory

### Create

| Facade member | Implementation | Verification/documentation status |
|---|---|---|
| `CreateFiniteStateMachine(string, int, string)` | `FsmApi.Create.CreateFiniteStateMachine` → `FSMBuilder` | XML docs exist on implementation; builder deep-dive and core concepts explain the fluent definition model. Verify invalid input, process-rate normalization, existing-definition behavior, and build/registration semantics with focused tests. |
| `CreateFiniteStateMachine(int, int, int)` | `IntegerBacked.FsmApi.Create.CreateFiniteStateMachine` → `FSMBuilderInt` | Integer builder validates non-negative FSM/group IDs and duplicate state IDs. Verify sparse IDs, initial-state ordering, invalid process rates, and empty-definition behavior. |
| `CreateInstance(string, IStateContext, string)` | `FsmApi.Create.CreateInstance` | XML docs exist; tests cover missing definition, null context, handle identity, caller-supplied validity preservation, and registry insertion. |
| `CreateInstance(int, IStateContext)` | `IntegerBacked.FsmApi.Create.CreateInstance` → `FSMRuntime.CreateInstance` | Runtime tests cover handle registration and caller-supplied validity preservation; the trace-based parity test constructs both representations with an invalid context and verifies suspension/resumption. |
| `RegisterDefinition(IntegerBacked.FSM)` | `IntegerBacked.FsmApi.Create.RegisterDefinition` → `FSMRuntime.Register` | Null rejection and duplicate/re-registration are supported. Registration/replacement requested during an update is queued FIFO for the end-of-tick boundary; the active handle for that definition is marked pending immediately. Replacement still tears down existing instances rather than preserving/rebinding them. `FSMRuntime_LifecycleEdgeCase_Tests.Register_FromUpdateCallback_CommitsAtEndOfTickAndRunsOnNextTick` characterizes the registration boundary. |
| `CreateProcessingGroup(string)` | `FsmApi.Create.CreateProcessingGroup` | Verify idempotence, invalid names, and interaction with removal/recreation. |

### Transfer

| Facade member | Implementation | Verification/documentation status |
|---|---|---|
| `ToInteger(FSM, int, int)` | `FsmApi.Transfer.ToInteger` → `IntegerBacked.FSMCompiler.Compile` | `FSMCompiler_Tests` covers deterministic dense IDs, initial state, actions, regular/Any-State transitions, invalid initial/source/target states, and immutable mappings. |
| `ToString(IntegerBacked.FSM, string, string, IReadOnlyDictionary<int,string>)` | `FsmApi.Transfer.ToString` → `IntegerBacked.FSMCompiler.Decompile` | `FSMCompiler_Tests` covers reverse mapping, actions/transition behavior, Any-State preservation, missing/duplicate names, and missing initial-state mapping. Facade round-trip also exists in `FsmApiFacadeTests`. |

### Interact

| Facade member | Representation | Current verification focus |
|---|---|---|
| `Update(string)` | String | Host-driven tick; process-rate and callback-order tests |
| `Update(int)` | Integer | Integer scheduler tests; compare observable trace with string runtime |
| `UpdateAllIntegerBacked()` | Integer | Multi-group scheduling and eligibility tests |
| `Unregister(int)` | Integer | Synchronous outside updates; callback-originated calls mark the active handle pending and enqueue definition teardown for the FIFO end-of-tick boundary; lifecycle regression tests |
| `Contains(int)` | Integer | Registration/re-registration boundary tests |
| `MoveInstance(FSMHandle, string)` / `MoveInstance(FSMHandleInt, int, IReadOnlyDictionary<int,int>)` | String / Integer | String deferred definition-transfer tests; integer explicit state-mapped definition-transfer tests and FIFO boundary tests. Both are definition-cohort moves; a separate per-handle scheduler is intentionally not part of the architecture. See [integer transfer contract](Design/FSM_API/INTEGER_INSTANCE_TRANSFER_CONTRACT.md) and [cohort design issue #21](https://github.com/TrentBest/FSM_API/issues/21). |
| `AddStateToFSM(...)` | String | Runtime modifier tests; duplicate-state/update semantics |
| `AddTransition(...)` | String | `FSM_API.Interaction.AddTransition` delegates to `FSM.AddTransition`; supports the Any-State sentinel and replaces an existing transition with the same endpoints. Regression tests cover Any-State registration/execution and replacement. |
| `DestroyFiniteStateMachine(string, string)` | String | Definition destruction uses registry-aware per-instance teardown; an `Exit` callback exception is reported without preventing sibling cleanup or definition unregistration. Regression: `DefinitionTeardown_ContinuesDestroyingSiblingsWhenExitThrows`. |
| `Exists(string, string)` | String | Registry lookup tests |
| `GetAllDefinitionNames(string)` | String | Snapshot/ordering/empty-group semantics |
| `GetInstances(string, string)` | String | Instance lookup and collection ownership semantics |
| `RemoveProcessingGroup(string)` | String | Group removal and dependent definition/instance lifecycle |
| `DestroyInstance(FSMHandle)` | String | Explicit destruction, repeated destruction, and registry safety |
| `RemoveStateFromFSM(...)` | String | Fallback-state validity and active-instance behavior |
| `RemoveTransition(...)` | String | `FSMModifier.WithoutTransition` → `FSM.RemoveTransition`; normal and Any-State transitions are removed from their respective collections. Regression coverage now includes Any-State removal. |
| `GetInstance(string, IStateContext, string)` | String | Identity/context matching and missing-instance behavior |
| `GetFSMDefinition(string, string)` | String | Definition lookup and missing-definition behavior |
| `GetFSMDefinition(int)` | Integer | Integer registry lookup |
| `GetInstances(int)` | Integer | Integer instance snapshot semantics |
| `DestroyInstance(FSMHandleInt)` | Integer | Integer explicit removal and repeated-removal behavior |

**Important surface distinction:** the concise facade is not a one-for-one projection of the full string interaction API. The string implementation also contains lower-level interaction members not currently forwarded by the concise facade (for example, the canonical implementation surface is larger than the concise `Interact` list). The integer facade is smaller still. Do not describe these as full capability parity.

### Error

| Facade member group | Implementation | Verification/documentation status |
|---|---|---|
| `InstanceErrorThreshold`, `DefinitionErrorThreshold` | Shared string API policy consumed by both runtimes | Shared configuration, not per-representation settings. Test threshold boundary and teardown behavior with equivalent inputs. |
| `OnInternalApiError`, `InvokeInternalApiError`, `Report` | Shared diagnostic event/channel | Test subscriber invocation, exception payloads, and callback-failure reporting from both runtimes. |
| `InvokeInstanceError(FSMHandle,...)`, `InvokeDefinitionError(...)` | String-backed error injection/accounting | State `OnEnter` and `OnUpdate` failures reached through `FSMHandle.Update` enter cumulative instance accounting. Threshold crossing marks the handle pending immediately and queues registry-aware teardown; direct `Update` waits for deferred processing, while `Interaction.Update` drains at the tick boundary. Scheduled transition-guard failures and automatic-transition source `Exit` failures are isolated at the transition boundary, reported diagnostically, and do not increment instance counters. Direct `TransitionTo` target-`Enter` failures are counted, then rethrown; source-`Exit` failures are diagnostic-only. The deferred queue must be drained separately. Regressions: `ScheduledInitialEnterFailure_UsesStringInstanceErrorAccounting`, `ScheduledAutomaticTransitionExitFailure_IsDiagnosticOnlyForStringRuntime`, `DirectForcedTransitionTargetEnterFailure_UsesStringInstanceErrorAccounting`, `DirectForcedTransitionSourceExitFailure_IsDiagnosticOnlyForStringRuntime`, `DirectHandleUpdate_UpdateFailure_QueuesThresholdCleanupAndStopsLaterCallbacks`, and `InteractionUpdate_UpdateFailure_DrainsThresholdCleanupAtTickBoundary`.; invalid-context-plus-throw recovery is now covered by `ContextInvalidatedThenThrownByInitialEnter_SuspendsStringHandleUntilReentry`, `ContextInvalidatedThenThrownByUpdate_SuspendsStringHandleAndSkipsTransitions`, `ContextInvalidatedThenThrownByTransitionGuard_StopsStringTransitionEvaluation`, and `ContextInvalidatedThenThrownByExit_RequiresStringHandleReentryBeforeResuming` (exact-head commit `3534297`). |
| `ResetDefinitionErrorCount`, `ResetInstanceErrorCount`, `GetErrorCounts`, `GetDefinitionErrorCounts`, `Reset` | String-backed counters | The two getters return live mutable backing dictionaries (not snapshots); `Reset` clears only string-backed counters and leaves thresholds unchanged. It does not cancel already-queued threshold teardown. Threshold teardown unregisters registered handles and clears counters even when `Exit` throws; standalone handles retain direct teardown. Regressions include `InstanceThresholdTeardown_RemovesRegisteredHandleWhenExitThrows`, `DefinitionTeardown_ContinuesDestroyingSiblingsWhenExitThrows`, `DefinitionFailureCount_AccumulatesAcrossDistinctStringHandleThresholdCrossings`, `GlobalReset_DoesNotCancelQueuedThresholdTeardown`, and the direct/scheduled `OnUpdate` threshold cases. This remains distinct from integer runtime snapshots and per-runtime reset ownership.
| `GetIntegerInstanceErrorCounts`, `GetIntegerDefinitionErrorCounts`, `ResetIntegerInstanceErrorCount`, `ResetIntegerDefinitionErrorCount` | Integer runtime counters | The two getters return copies; per-handle/per-definition resets are exposed. The concise facade has no global integer-counter reset and no independent integer threshold configuration or public integer-specific error-injection method. `FSMHandle.Update` failures are accounted; `Initialize` entry failures propagate without accounting; `EvaluateConditions` guard failures are diagnostic-only; `TransitionTo` target-`Enter` failures are accounted and rethrown, while source-`Exit` failures are diagnostic-only; when the integer runtime restores the source identity, its already-completed source Exit is not replayed during deferred teardown. Regressions include `DirectForcedTransitionTargetEnterFailure_RecordsInstanceErrorAndWaitsForRuntimeCleanup` and `DirectForcedTransitionSourceExitFailure_IsDiagnosticOnlyForIntegerRuntime` in `FSMRuntime_ErrorAccounting_Tests`. |

## 3. Existing test evidence located

The following test areas were confirmed by opening their source files during this review. These are evidence anchors, not a claim that every row above is fully covered:

- `Tests/IntegerBacked/IntegerRuntimeSurfaceTests.cs` — integer facade build/register/create/update surface.
- `Tests/IntegerBacked/IntegerParityTests.cs` — lifecycle timing, Any-State priority/callback trace, invalid-context gate, force-transition/reset semantics, sparse IDs, timer parity, scheduler cadence, processing-group isolation, and independent per-definition counters.
- `Tests/IntegerBacked/FSMCompiler_Tests.cs` — conversion/compiler validation, deterministic mapping, callback/transition preservation, read-only maps, and decompile failure cases.
- `Tests/IntegerBacked/FSMRuntime_Tests.cs` and `FSMRuntime_LifecycleEdgeCase_Tests.cs` — integer callback failure reporting, shared threshold use, deferred teardown, and callback-time registration visibility/commit ordering.
- `Tests/IntegerBacked/FSMRuntime_Contract_Tests.cs` — bounded direct-array capacity, over-limit ID rejection, sparse-ID preservation, and maximum supported state/definition IDs.
- `Tests/Interaction/FSM_API_Interaction_AddTransition_Tests.cs` — normal transition addition plus Any-State registration/execution and endpoint replacement regressions.
- `Tests/Interaction/FSM_API_Interaction_RemoveTransition_Tests.cs` — Any-State removal regression.
- `Tests/FsmApiFacadeTests.cs` — concise facade overloads, conversion round-trip, and integer facade execution.
- `Tests/Error/FSM_API_ErrorAPI_Tests.cs` — string-backed error API and threshold behavior.
- `Tests/Interaction/FSM_API_Interaction_MoveInstance_Tests.cs` — deferred move behavior.
- `Tests/Internal/FSM_API_Internal_DestroyInsance_Tests.cs` — internal destruction behavior.
- `Tests/FSM_API_Engine_Tests.cs` — broader engine/runtime integration.

The test project currently targets `net10.0` only. The library build matrix targets `net10.0;net6.0;netcoreapp3.1;netstandard2.1;netstandard2.0;net47`. Thus current CI establishes compilation across configured library TFMs and executes tests on .NET 10; it does not establish runtime test coverage on all historical targets.

## 4. Theory, examples, and visual evidence

| Topic | Current source of explanation | Evidence limitation / next action |
|---|---|---|
| FSM model, state, transition, deterministic execution | `Documentation/User Guide/Theory/01_What_Are_FSMs.md`; theory index | Keep general FSM theory distinct from library-specific guarantees. Link each implementation claim to source and tests. |
| Mealy/Moore and hierarchical/concurrent patterns | `Documentation/User Guide/Theory/02_Types_Of_FSMs.md` | Explicitly label patterns that are conceptual rather than native FSM_API features. |
| Tick boundary, deferred mutation, registry ownership | `Documentation/User Guide/Theory/06_Tick_Boundaries_And_Registry_Ownership.md` | Source-linked to Update, deferred queue, creation, and destruction. Keep warning that deferred work is not a global lock. |
| Builder and fluent definition | `Documentation/User Guide/04_FSM_Builder_Deep_Dive.md`; XML docs on `FSMBuilder` | Modernize examples to the 2.0 `FsmApi.Create...` entry point where the page claims 2.0. Preserve explicitly labelled 1.x examples. |
| API class relationships | `Documentation/Technical/FSM_CoreClassRelationships.md`; `Documentation/Design/FSM_API/Create.md` | Review diagrams against the current facade and separate string/integer runtimes. |
| Living visuals | `Documentation/User Guide/Theory/Visuals/Registry_Tick_Boundary.svg` (linked by theory chapter) | SVG is explanatory, not telemetry. Validate accessibility, static fallback, and source/test correspondence. |

## 5. Release-blocking traceability gaps

1. **Facade contract accuracy:** the prose contract must distinguish the concise facade from the full established-namespace API and list the actual overloads. Do not promise integer equivalents for string-only operations.
2. **Integer parity:** map each supported string capability to an integer equivalent or record an intentional difference. Existing parity tests cover selected behavior, not the full matrix.
3. **Transfer correctness:** baseline round-trip/compiler tests exist. Extend them for malformed mapping edge cases, null/empty arguments, action/guard identity expectations, and explicit documentation that conversion transfers definitions—not live runtime instances.
4. **Error parity:** thresholds are shared, but cleanup timing differs (string runtime uses the deferred-modification queue; integer runtime processes pending lifecycle changes at the end of its update call). String counter getters expose live mutable dictionaries, integer getters return copies, and `Reset()` clears only string counters. Prove intended semantics for shared thresholds, exception paths, pending removal, definition unregister, counter resets, and validity/destruction interactions with equivalent string/integer traces.
5. **API docs:** verify every public facade overload has useful XML documentation, parameter/default/exception details, and a 2.0 example where appropriate.
6. **Examples:** compile representative examples against the development project; do not use published 1.0.13 NuGet as evidence for the unreleased 2.0 facade.
7. **Visuals:** ensure each behavior visual names its source contract and tests, distinguishes conceptual from measured behavior, and has a readable static state.
8. **Target frameworks:** retain the six intended compatibility targets. State clearly that current runtime tests execute only on net10.0.

## 6. Source references

- [Concise facade](https://github.com/TrentBest/FSM_API/blob/development/FSM_API/FsmApi.Namespace.cs)
- [String-backed Create](https://github.com/TrentBest/FSM_API/blob/development/FSM_API/FSM_API.Create.cs)
- [String-backed Interaction](https://github.com/TrentBest/FSM_API/blob/development/FSM_API/FSM_API.Interaction.cs)
- [Integer-backed facade](https://github.com/TrentBest/FSM_API/blob/development/FSM_API/IntegerBacked/FsmApi.cs)
- [Integer-backed builder](https://github.com/TrentBest/FSM_API/blob/development/FSM_API/IntegerBacked/FSMBuilderInt.cs)
- [Integer-backed FSM identity and state storage](https://github.com/TrentBest/FSM_API/blob/development/FSM_API/IntegerBacked/FSM.cs)
- [Integer-backed runtime registry and scheduling](https://github.com/TrentBest/FSM_API/blob/development/FSM_API/IntegerBacked/FSMRuntime.cs)
- [Theory learning path](User%20Guide/Theory/README.md)
- [Tick boundary theory](User%20Guide/Theory/06_Tick_Boundaries_And_Registry_Ownership.md)
- [2.0 public API contract](FSM_API_2.0.0_PUBLIC_API_CONTRACT.md)
- [2.0 readiness](FSM_API_2.0.0_READINESS.md)

This inventory should be expanded whenever a public member, runtime capability, test, example, or visual changes. Completion requires evidence, not merely a filled table.


## 7. Current-head integration and validation evidence — 2026-12-06

**Source checkpoint:** [`04aa16a4410c0d4a9974ca63676fca14c2c063eb`](https://github.com/TrentBest/FSM_API/commit/04aa16a4410c0d4a9974ca63676fca14c2c063eb).

### Integer runtime safety and scheduler evidence now on development

The focused changes from draft PRs #57 and #58 have been selectively ported to `development`; the PRs remain open/draft as review records and were not merged.

- Integer FSM/state IDs are now bounded to `0..1,048,575` through `FSM.MaximumSupportedArrayIndex`. The runtime rejects over-limit IDs before capacity growth and clamps direct-array expansion to the supported maximum. Sparse IDs within the range remain supported.
- `Tests/IntegerBacked/FSMRuntime_Contract_Tests.cs` now covers over-limit state/definition IDs, `int.MaxValue`, sparse IDs, and the maximum supported IDs.
- `Tests/IntegerBacked/IntegerParityTests.cs` now includes cadence tests for process rates `-1`, `0`, and `2`, processing-group isolation, and independent per-definition counters for rates `2` and `3`.
- The public API contract now states the array bound and resource-safety rationale.

Original exact-head candidate evidence remains useful but is not the integrated development result: PR #57's .NET run [#47689450165](https://github.com/TrentBest/FSM_API/actions/runs/47689450165) passed 500/500 tests with 0 warnings/errors; its Codecov patch coverage was 71.43%, with four changed lines not fully covered. PR #58's .NET run [#47689379296](https://github.com/TrentBest/FSM_API/actions/runs/47689379296) passed 499/499 with 0 warnings/errors. These totals are separate candidate-branch results and must not be added together.

The integrated development .NET run [#47695918896](https://github.com/TrentBest/FSM_API/actions/runs/47695918896) is queued at this checkpoint. No combined test total or green integrated-build claim is made until it completes.

### Behavior Control Room and cinematic now on development

The validated Control Room and five-beat cinematic source from PRs #53/#54 has also been selectively ported to `development`:

- Four browser teaching stations: Lifecycle, Override, Shared Definition, and Evidence Hatch.
- Five user-paced cinematic beats with captions, skip/replay, focus handoff, and reduced-motion support.
- Browser demonstrations are explicitly teaching models, not the .NET runtime executing in the browser and not benchmark evidence.
- Pages artifact provenance records exact source/head/base/run identity; the Jazz Hands stamper has unit tests and links to the canonical StoryBuilder Pages route.
- The Pages workflow validates development and stacked `experience/**` PRs, pins external Actions/CiAi, and never cancels an in-progress Pages build.

The current Pages run [#47695919206](https://github.com/TrentBest/FSM_API/actions/runs/47695919206) is pending at this checkpoint. Deployment is not performed. A manual dispatch with `deploy: true` must pass both the Pages build and a live Sith gate requiring exactly `development` and `master`; the live branch inventory currently contains 33 refs, so publication fails closed.

### Remaining domain gaps

The current concise facade still has narrower integer mutation/group capabilities, no common general explicit-transition or pause/resume surface, and representation-specific error-counter ownership/reset/cleanup behavior. These are documented differences and release gates, not implied parity.

The library builds across six configured target frameworks, but automated runtime tests execute on .NET 10 only. Reproducible equivalent-workload performance evidence, identity persistence/versioning, full API member traceability, and package compatibility remain open. The published NuGet package remains 1.0.13; no release or publication is authorized.

The complete source/workflow snapshot and branch inventory are maintained in [FSM_API_2.0.0_EVIDENCE.md](FSM_API_2.0.0_EVIDENCE.md). This traceability update does not authorize merge to `master`, package publication, deployment, or branch deletion.


## 8. Explicitly unintegrated integer runtime mutation contract — 2026-12-06

The current source inventory confirms these capabilities are **not yet present** in `development`:

- integer `MoveInstance(FSMHandleInt, targetFSMID)`;
- deferred/pending definition registration and replacement at a tick boundary;
- deferred integer handle moves and coalescing semantics;
- per-handle runtime operation scope to reject nested scheduler/handle operations;
- explicit documentation and tests for the current destructive replacement contract; a future identity-preserving migration API would be a separate feature requiring explicit state mapping.

The current integer `Register` / `Unregister` operations synchronously remove instances and invoke lifecycle callbacks. The exact ordering and callback re-entrancy contract must be designed and regression-tested before these operations are described as tick-atomic.

[Draft PR #42](https://github.com/TrentBest/FSM_API/pull/42) is the source candidate for these behaviors, but it is materially behind `development` and includes unrelated/stale Pages and documentation changes. Its code is not treated as integrated merely because its branch tests pass. The next port must be source-reviewed against the current branch and validated on the current .NET target matrix.


## PR #42 re-evaluation against the current base — 2026-12-06

A fresh comparison after the candidate branch advanced reports `fix/integer-definition-reregistration` at **140 commits ahead / 106 commits behind** current `development`, with 27 changed files relative to its merge base. The candidate includes both string and integer runtime changes, broad facade/handle changes, a Pages workflow, readiness/branch documentation, and several hundred lines of regression tests. This is not a focused current-base integer-only patch.

Disposition remains: **do not merge wholesale**. Reconcile behavior against current source and port only narrowly reviewed runtime/test changes after adapting them to the current implementation. Keep current Pages workflow, evidence, branch policy, and development-only corrections. Any port must preserve existing development behavior and validate on the current target matrix before documentation is updated to claim the new contract.

## Current-development re-evaluation — 2026-12-07

Exact implementation checkpoint: [`2f35a37d8b6732baaab8141dbcf8fcfdc1f40aa0`](https://github.com/TrentBest/FSM_API/commit/2f35a37d8b6732baaab8141dbcf8fcfdc1f40aa0).

Exact-head evidence:
- [.NET #47726621137](https://github.com/TrentBest/FSM_API/actions/runs/47726621137) — build/test/package workflow passed; NuGet publication skipped.
- [Pages #47726621651](https://github.com/TrentBest/FSM_API/actions/runs/47726621651) — interactive experience tests, DocFX, local/source links, exact-head provenance, Jazz Hands stamping, and artifact upload passed; deployment skipped.
- [Sith #47726621179](https://github.com/TrentBest/FSM_API/actions/runs/47726621179) — inventory evaluation completed; live policy remains non-compliant at 34 refs.

The integer runtime now has a FIFO pending-mutations queue in addition to threshold-cleanup collections. During Update/UpdateAll, callback-originated Register (including replacement), Unregister, and RemoveInstance requests are deferred until the tick-start definition/handle snapshots have completed. The active handle is marked pending immediately when its own removal or matching definition replacement/unregistration is requested, so it does not continue the current step. The queue remains active while teardown callbacks run and drains nested structural requests before returning. Nested updates on the same runtime are rejected. This is a tick-boundary mutation contract, not a global lock or thread-safety guarantee. Replacement still removes and destroys affected handles; handle-preserving replacement/rebind and integer MoveInstance remain unimplemented.

Draft [PR #42](https://github.com/TrentBest/FSM_API/pull/42) now compares **140 commits ahead / 125 behind** current development and is diverged. A focused source audit found two candidate-branch regressions that must be corrected before any selective port:
- Its integer handle constructor sets caller-owned `Context.IsValid = true`, whereas current development preserves the caller's supplied validity and suspends invalid contexts.
- Its integer `UpdateCore` wraps callback exceptions in a new `InvalidOperationException`, whereas current development reports the original exception instance to diagnostic subscribers.

Do not merge or port the candidate wholesale. Preserve current development's caller-validity and original-exception identity contracts; port registration/replacement, move, and operation-scope behaviors only as separately reviewed changes with exact-head regression evidence.

The current source/API/test/visual traceability remains partial; the browser Behavior Control Room is a teaching model rather than .NET runtime execution or benchmark evidence. Runtime tests execute on .NET 10 only; configured library target frameworks are build-validated. Package version remains 1.0.13. No release, publication, deployment, merge, or branch deletion is authorized by this evidence update.

## Error-accounting characterization — 2026-12-07

New focused coverage: `Tests/IntegerBacked/FSMRuntime_ErrorAccounting_Tests.cs`.

Exact code/test checkpoint: [`4f5e972ebc0d430885e3c1b574adbfd7c2c0f5d5`](https://github.com/TrentBest/FSM_API/commit/4f5e972ebc0d430885e3c1b574adbfd7c2c0f5d5). Its .NET 10 build/test job [#47758362223](https://github.com/TrentBest/FSM_API/actions/runs/47758362223) passed **513/513 tests**, with 0 failed, 0 skipped, 0 build warnings, and 0 build errors. NuGet artifact generation succeeded; publication was skipped. This is a code/test checkpoint, not a claim that all error-policy parity criteria are complete.

The new suite verifies:
- Integer counters are owned by each `FSMRuntime`; the same FSM ID in two runtimes does not share counts.
- Integer counter getters return defensive snapshots.
- Instance failures are cumulative; a direct handle threshold crossing marks pending cleanup, which is completed at the next owning runtime update.
- Definition-level threshold accounting accumulates one failing-instance removal per handle and unregisters at the configured threshold.
- A throwing manual transition guard is reported as an internal diagnostic and does not increment the owning handle's instance counter.
- A forced reset target's Enter failure is reported and propagated, but is not counted by the runtime's instance ErrorReporter.
- Direct `Initialize` Enter failure currently propagates without internal diagnostic or runtime instance accounting.
- Teardown Exit failure is reported as an internal diagnostic while runtime handle removal completes.

These are observed current-development semantics, not a declaration of full string/integer parity. String counters remain static/global with live mutable getters and global reset; integer counters remain per-runtime with snapshot getters and per-handle/per-definition resets. Both use shared threshold settings, but their ownership and cleanup scheduling differ. The public contract and issue #61 retain these differences as explicit design decisions and release gates until the equivalent fault-injection matrix is complete.



### Integer structural mutation boundary

The integer runtime now distinguishes immediate logical cancellation from deferred structural mutation:

- Registration/replacement, unregistration, and instance removal requested while the runtime is updating are enqueued FIFO and applied after the tick-start definition/handle snapshots have been processed.
- The currently executing handle is marked pending immediately when its callback requests a matching definition replacement/unregistration or its own removal. This stops the remainder of that handle's current step without suppressing unrelated sibling handles selected at tick start.
- The mutation queue remains active while teardown callbacks run; additional callback-originated structural requests are drained before the runtime returns to its externally mutable state.
- Nested Update/UpdateAll calls on the same runtime are rejected.
- The handle records whether the current state's Exit callback has already run, preventing deferred destruction from invoking the same Exit callback twice.

Regression coverage is in Tests/IntegerBacked/FSMRuntime_MutationBoundary_Tests.cs and Tests/IntegerBacked/FSMRuntime_LifecycleEdgeCase_Tests.cs. The latest focused registration-boundary test is at [083c86f2fef089298d3ea6b77e6441e3eb5b0d17](https://github.com/TrentBest/FSM_API/commit/083c86f2fef089298d3ea6b77e6441e3eb5b0d17). Exact-head [.NET run #47965195570](https://github.com/TrentBest/FSM_API/actions/runs/47965195570) passed 517/517 tests, with 0 failed, 0 skipped, 0 warnings, and 0 errors across the configured build matrix. NuGet artifact generation completed; publication was skipped. This code-only commit did not trigger a new Pages artifact run.

Integer instance movement and handle-preserving replacement remain unspecified/unimplemented. The string API's MoveInstance contract must not be assumed to transfer directly: integer definition IDs are global direct indexes, so a compatible destination identity and definition-compatibility rule must be specified before exposing an integer move operation.


### Exact-head mutation-boundary validation — 2026-12-07

The implementation/test source is [85e88fcacbe830150175df9aa7be322c58248f90](https://github.com/TrentBest/FSM_API/commit/85e88fcacbe830150175df9aa7be322c58248f90). Exact-head .NET [#47946762339](https://github.com/TrentBest/FSM_API/actions/runs/47946762339) passed 516/516 tests with zero failures or skips; all target frameworks built with zero warnings/errors. Pages artifact validation [#47946763076](https://github.com/TrentBest/FSM_API/actions/runs/47946763076) also passed. No deployment occurred.

Lifecycle-marker details:
- Integer-backed FSMHandle tracks whether its current state's Exit callback has completed. Its teardown skips a duplicate callback, and entering a new state resets the marker.
- String-backed forced transitions now reset the marker after committing the target identity and before invoking target Enter. This is required because target Enter may request definition destruction; teardown must then Exit the target state, not skip it based on the source state's completed Exit.
- Regression DestroyingDefinitionDuringForcedTargetEnterExitsTargetNotSourceAgain now passes as part of the exact 516-test suite.

The callback mutation-boundary slice is validated. Integer movement semantics, complete diagnostic parity, and equivalent-workload performance evidence remain separate open requirements. Current definition replacement is intentionally destructive; preserving live handles across a definition swap is not a promised behavior.


### Integer instance-transfer source audit — 2026-12-08

Historical source audit: the string implementation moves a live handle to a same-named definition in another processing group; the integer runtime transfers a live handle to an explicitly identified destination definition using a caller-supplied state mapping. Both moves place the instance into the destination definition's cohort, whose group/rate/cadence govern subsequent updates. The earlier per-handle scheduling Stage 2 proposal is superseded by the cohort design in issue #21. Equal numeric state IDs are not sufficient compatibility evidence. See [INTEGER_INSTANCE_TRANSFER_CONTRACT.md](Design/FSM_API/INTEGER_INSTANCE_TRANSFER_CONTRACT.md).

## Transfer design decision — 2026-12-09

## Transfer design decision — 2026-12-09

The accepted model is definition-owned cohort scheduling, not a pair of separate transfer and per-handle scheduler features. The string and integer surfaces have representation-specific ways to move a live instance to a destination definition. The destination definition owns the processing group, process rate, and cadence phase. The earlier per-handle scheduler proposal is superseded by [issue #21](https://github.com/TrentBest/FSM_API/issues/21); no per-handle cadence counter or override is intended.

The integer operation requires an explicit destination definition and current-state mapping. The runtime validates that mapped destination state exists; the caller owns broader semantic compatibility. Handle/context identity and lifecycle-entry bookkeeping are preserved, no artificial Exit/Enter callbacks are replayed, and callback-originated requests commit through the FIFO boundary. See [INTEGER_INSTANCE_TRANSFER_CONTRACT.md](Design/FSM_API/INTEGER_INSTANCE_TRANSFER_CONTRACT.md) for implementation details and tests.

## Integer definition transfer — initial implementation — 2026-12-09

The integer runtime now exposes a definition-transfer operation through both its native facade and the concise `FSM_API.FsmApi.Interact` facade. It requires an explicit destination FSM ID and source-state-to-destination-state mapping. The handle/context are preserved; lifecycle entry bookkeeping is preserved without replaying Exit/Enter; the destination definition's group/rate and existing definition cadence phase govern subsequent scheduling. Callback-originated requests use the FIFO mutation boundary, with target-object identity revalidated at commit. See [INTEGER_INSTANCE_TRANSFER_CONTRACT.md](Design/FSM_API/INTEGER_INSTANCE_TRANSFER_CONTRACT.md).

No separate per-handle scheduling reassignment is intended. The existing string `MoveInstance(FSMHandle, string)` contract remains unchanged. Integer cohort transfer tests are in `Tests/IntegerBacked/FSMRuntime_InstanceTransfer_Tests.cs`.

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


## Diagnostic getter mutability regression — 2026-12-09

The string-backed diagnostic API now has a direct regression for its observable live-dictionary behavior: `ErrorCountGetters_ExposeLiveMutableDictionaries_AndResetClearsThemInPlace` verifies reference identity across getter calls, caller mutation of stored counts, and in-place global reset. Exact-head .NET workflow [#48250612353](https://github.com/TrentBest/FSM_API/actions/runs/48250612353) at [commit 191a158](https://github.com/TrentBest/FSM_API/commit/191a1580ee00a70c5d49050d8b46239fe0cab494) passed **527/527 tests**, with 0 failures, 0 skips, 0 warnings, and 0 errors. Integer snapshot behavior remains separately tested. Issue #61 remains open for the complete cross-representation fault-injection and lifecycle matrix; this regression does not declare parity.


## Cohort scheduling contract correction — 2026-12-09

A review against the Renderer LOD design in [issue #21](https://github.com/TrentBest/FSM_API/issues/21) identified stale design wording that treated per-handle scheduling reassignment as a future Stage 2 feature. That proposal is superseded: the intended model is definition-owned cadence and processing-group cohorts. A live instance changes cohort by transferring to a compatible destination definition; the destination definition's group, process rate, and existing cadence phase govern subsequent updates. No separate per-handle scheduler or cadence override is intended.

The transfer contract, public API contract, and README now state this explicitly. Integer `MoveInstance` validates the active state mapping and destination state; callers remain responsible for broader semantic compatibility of the destination definition. This is a documentation correction to align the stated architecture with the existing implementation and Renderer requirements, not a new runtime feature or a claim of complete 2.0 parity.


## Global diagnostic reset contract regression — 2026-12-09

Corrected the string-backed reset test to match implementation: `FsmApi.Error.Reset()` clears instance and definition counters but does **not** reset the shared threshold configuration. Renamed the test to `Reset_ClearsAllErrorCountsWithoutChangingThresholdConfiguration`, added explicit assertions that thresholds remain at the configured values, and restored prior thresholds in a `finally` block to prevent cross-test contamination. Exact-head .NET test job [#48255810784](https://github.com/TrentBest/FSM_API/actions/runs/48255810784) at [commit 81c5ed8](https://github.com/TrentBest/FSM_API/commit/81c5ed81ba2dffc045bbb7fce0afb4b55f3f6422) passed **527/527 tests**, 0 failed, 0 skipped, 0 build warnings, and 0 errors. Documentation generation and Pages artifact validation for this exact revision are still pending; NuGet publication was skipped. This adds reset-scope evidence but does not close issue #61's cross-representation fault-injection matrix.


## Exact-head evidence refresh — 2026-12-18

**Current development head:** [`d9d60435d72345e1d5d2423763c78a3ab8835671`](https://github.com/TrentBest/FSM_API/commit/d9d60435d72345e1d5d2423763c78a3ab8835671).

- [.NET workflow #50229950749](https://github.com/TrentBest/FSM_API/actions/runs/50229950749) completed successfully at this exact head. The integrated .NET 10 test checkpoint is **557 passed, 0 failed, 0 skipped**, with zero build warnings/errors; the configured library target-framework build, deterministic atlas generation/verification, package artifact generation, and documentation build all succeeded.
- [Sith Policy #50229950710](https://github.com/TrentBest/FSM_API/actions/runs/50229950710) completed successfully as an evaluator. It does not establish exact-two-branch compliance: the live inventory still contains surplus refs.
- [FSM_API Documentation Pages #50229951121](https://github.com/TrentBest/FSM_API/actions/runs/50229951121) completed successfully. This validates the artifact workflow, not a public Pages deployment. Deployment and NuGet publication remain unperformed.
- Four string-runtime context-invalidation regressions are now part of the tested source: `ContextInvalidatedDuringOnEnter_StopsRemainingWorkForThatTick`, `ContextInvalidatedThenThrownByOnUpdate_StopsTransitionEvaluation`, `ContextInvalidatedThenThrownByTransitionGuard_StopsFurtherTransitions`, and `ContextInvalidatedThenThrownByOnExit_RequiresReentryBeforeResuming`. They establish that invalidation remains an execution gate even when a callback also throws, that later work is suppressed for the invalid context, and that the handle is not spuriously destroyed. These tests do not establish integer-runtime parity for the same combinations.
- The string and integer error-accounting test suites now each include sibling-instance definition-failure accumulation. The integer regression `DefinitionFailureCount_AccumulatesAcrossDistinctThresholdCrossingInstances` verifies two separate handles contribute two definition failures, while the definition remains registered below its configured threshold; the string counterpart is `DefinitionFailureCount_AccumulatesAcrossDistinctStringHandleThresholdCrossings`.

This is a stronger source/test evidence checkpoint, not completion of issue #61. Remaining work includes the full paired invalid-context/exception combinations, all direct-versus-scheduled lifecycle traces, and deliberate decisions for the existing counter ownership/getter/reset differences. The 557-test result is a verified suite checkpoint, not a claim that every public behavior or every parity cell is covered.


## Exact-head validation refresh — 2026-12-19

Current implementation/test checkpoint: [`c2ff237c84701b0780ef51e6315d0c058f971de4`](https://github.com/TrentBest/FSM_API/commit/c2ff237c84701b0780ef51e6315d0c058f971de4).

- [.NET workflow #50416558782](https://github.com/TrentBest/FSM_API/actions/runs/50416558782) passed **561/561 tests**, 0 failed, 0 skipped. The .NET 10 test/build job, configured library target-framework builds, deterministic atlas generation/verification, package artifact generation, and DocFX documentation build succeeded.
- Four integer-backed invalid-context-plus-exception regressions now pair with the four string-runtime regressions: initial Enter, Update, transition guard, and Exit. The tests assert suppression of later work while invalid and resumption after context re-entry, with accounting/diagnostic behavior differentiated by callback stage.
- [Sith Policy #50416558785](https://github.com/TrentBest/FSM_API/actions/runs/50416558785) completed as an evaluator but remains non-compliant because surplus branches remain. The required branch set is exactly `development` and `master`.
- NuGet artifact generation succeeded, but publication was skipped. Pages deployment was not performed. No public deployment is claimed.

This supersedes the 557-test exact-head checkpoint above. It does not close issue #61 or establish complete string/integer diagnostic parity; direct-versus-scheduled lifecycle traces, broader teardown/sibling ordering, and remaining fault-injection combinations are still open.

## Exact-head validation refresh — 2026-12-19 (integer teardown)

Implementation/test checkpoint: [676c2d1750ddef2fbfb3a6996873374ad5e9035f](https://github.com/TrentBest/FSM_API/commit/676c2d1750ddef2fbfb3a6996873374ad5e9035f).

- [.NET workflow #50429331622](https://github.com/TrentBest/FSM_API/actions/runs/50429331622) passed **563/563 tests**, 0 failed, 0 skipped. The .NET 10 build/test step reported 0 warnings/errors; cartographer build, deterministic atlas verification, and package artifact packing succeeded.
- Integer teardown evidence now includes Unregister_ContinuesDestroyingSiblingHandlesWhenExitThrows and Unregister_ClearsDefinitionErrorCountBeforeSameIdIsRegisteredAgain. Together they verify sibling cleanup despite a throwing Exit callback, original-exception diagnostics, counter clearing, and a fresh definition-error lifetime after numeric ID reuse.
- No runtime source changed in this slice; the tests characterize existing teardown behavior.

This is not a full parity sign-off. Issue #61 remains open for remaining direct-versus-scheduled traces, lifecycle/diagnostic ordering, and representation-specific counter ownership/getter/reset semantics. NuGet publication and Pages deployment were not performed.

## Exact-head validation refresh — 2026-12-19 (integer diagnostic ordering)

Implementation/test checkpoint: [e9c4cb2a1ef109c9b58c931b7234afaf7767ab9c](https://github.com/TrentBest/FSM_API/commit/e9c4cb2a1ef109c9b58c931b7234afaf7767ab9c).

- [.NET workflow #50429600858](https://github.com/TrentBest/FSM_API/actions/runs/50429600858) passed **564/564 tests**, 0 failed, 0 skipped; .NET 10 build/test reported 0 warnings/errors, and cartographer/atlas plus NuGet artifact generation succeeded.
- ScheduledThresholdFailure_PreservesDiagnosticEventOrderThroughThrowingExit verifies instance-failure, definition-failure, definition-threshold, and throwing-teardown diagnostics in order, preserving both original exception objects and confirming final structural/counter cleanup.
- The sibling-teardown and numeric-ID reuse tests from the preceding checkpoint are included.

This is a focused diagnostic-order evidence increment, not full error-accounting parity. Issue #61 remains open for remaining direct-versus-scheduled lifecycle traces and representation-specific ownership/getter/reset semantics. No NuGet publication or public Pages deployment occurred.

# Error-accounting contract — string and integer runtimes

Status: source-backed contract baseline; parity is **not** declared complete.

This document records the behavior currently implemented on `development`. It separates shared policy configuration from representation-specific counter ownership and cleanup scheduling. The two runtimes intentionally retain separate registries.

## Shared policy

- `FsmApi.Error.InstanceErrorThreshold` and `DefinitionErrorThreshold` are shared static configuration values read by both representations.
- Instance error counts are cumulative, not consecutive-failure streaks. A successful update does not reset a count.
- Reaching the instance threshold schedules instance teardown. Each threshold-crossing instance contributes one definition-level failure.
- Reaching the definition threshold schedules removal of that definition and its remaining instances.
- A count is not a promise that teardown has already completed. Diagnostics, scheduling, and structural removal are distinct observable moments.

## Representation-specific behavior

| Contract dimension | String-backed runtime | Integer-backed runtime |
|---|---|---|
| Instance counter owner/key | Static `FsmApi.Error` dictionary keyed by `FSMHandle` | Each `FSMRuntime` owns a dictionary keyed by `FSMHandleInt` |
| Definition counter owner/key | Static `FsmApi.Error` dictionary keyed by definition name | Each `FSMRuntime` owns a dictionary keyed by integer definition ID |
| Getter semantics | `GetErrorCounts()` and `GetDefinitionErrorCounts()` return the live mutable dictionaries | Runtime getters return defensive dictionary snapshots |
| Reset scope | Per-handle/per-name reset plus global `FsmApi.Error.Reset()` | Per-handle/per-ID reset on the owning runtime; no global integer-runtime reset |
| Scheduled-update cleanup | Threshold action enters the string runtime's deferred queue | Threshold removal/unregistration is drained at the integer runtime's end-of-update mutation boundary |
| Direct handle update | Error reporting marks the handle pending immediately and schedules cleanup through the string deferred queue; direct calls wait for that queue to be drained by the owning API flow, while `Interaction.Update` drains it at the end of the scheduled tick | Error reporting queues runtime-owned cleanup; direct `handle.Update()` does not itself drain the runtime queue. The next owning `Update`/`UpdateAll` provides that boundary. |

## Counter lifetime and cleanup

### String-backed

The instance counter is cleared after threshold cleanup. For a registered handle, cleanup first detaches it from its definition bucket and then attempts `DestroyHandle`; an exception from user `Exit` code is reported through `OnInternalApiError` and does not prevent counter cleanup. A threshold crossing marks the handle pending immediately, preventing later updates, manual condition evaluation, and forced transitions before the deferred removal boundary. Standalone handles passed directly to `InvokeInstanceError` retain direct teardown without a misleading registry warning, and their counter is also cleared. The definition counter is cleared by explicit `ResetDefinitionErrorCount`, the global `Reset`, or the definition-removal cleanup path. Global `FsmApi.Error.Reset()` clears both counter dictionaries but deliberately leaves the shared `InstanceErrorThreshold` and `DefinitionErrorThreshold` configuration unchanged. It also does not cancel teardown actions already queued by a threshold crossing; a handle can therefore still be destroyed after its counters have been reset. Because the public getters return live dictionaries, callers can mutate or clear internal accounting state; that mutability is observable behavior, not a read-only guarantee.

### Integer-backed

The instance and definition dictionaries belong to a specific `FSMRuntime`; two runtime instances do not share their accumulated counts even though they read the same static thresholds and report through the shared diagnostic event. Instance removal clears that handle's instance count. Definition unregister/replacement clears the corresponding definition count. Getter results are snapshots, so editing a returned dictionary does not edit runtime state. Reset methods affect only the selected key on that runtime. Clearing a pending handle's counter does not cancel the lifecycle removal already queued by its runtime.

A direct integer handle update can cross the threshold and mark the handle pending while it remains registered until the owning runtime reaches its mutation boundary. This is deliberate re-entrancy protection: the handle cannot safely tear itself down from inside its own update stack. Callers that invoke handle operations directly must still advance the owning runtime to drain queued lifecycle work.

## Current parity gaps and validation boundary

The following differences are real public/observable differences and must not be papered over by routing integer accounting through the string registry:

1. Static/global string counter ownership versus per-runtime integer ownership.
2. Live mutable string getter dictionaries versus integer snapshots.
3. String global reset versus integer per-key reset on a selected runtime.
4. Different deferred-cleanup owners and direct-handle cleanup timing.
5. String definition counters use names; integer counters use numeric IDs. Identity reuse and lifecycle reset semantics therefore require separate tests.

The integer error-accounting tests cover runtime isolation, snapshot getters, direct-handle threshold timing, and sibling-instance definition-failure accumulation. The string-backed tests cover live mutable getters, in-place global reset, reset threshold preservation, sibling-instance definition-failure accumulation, teardown failure behavior, and instance-accounted state-update callback failures. In particular:

- `InstanceThresholdTeardown_RemovesRegisteredHandleWhenExitThrows` proves a threshold-crossing registered handle is removed from its bucket and its instance counter is cleared even when its `Exit` callback throws; the original exception remains observable through diagnostics.
- `DefinitionTeardown_ContinuesDestroyingSiblingsWhenExitThrows` proves definition destruction continues through remaining siblings and unregisters the definition after one sibling's `Exit` callback fails.
- `DefinitionFailureCount_AccumulatesAcrossDistinctStringHandleThresholdCrossings` proves separate string handles sharing one definition each contribute one definition failure.
- `ErrorCountGetters_ExposeLiveMutableDictionaries_AndResetClearsThemInPlace` verifies live getter identity, caller mutation, and in-place global reset.
- `DirectHandleUpdate_UpdateFailure_QueuesThresholdCleanupAndStopsLaterCallbacks` proves a direct string-handle update failure increments the instance counter, suspends the handle at threshold, prevents later guards/re-entry, and waits for the deferred queue to drain.
- `InteractionUpdate_UpdateFailure_DrainsThresholdCleanupAtTickBoundary` proves the scheduled string update path drains the same threshold cleanup at the end of the owning tick.
- `GlobalReset_DoesNotCancelQueuedThresholdTeardown` and `ResetInstanceErrorCount_DoesNotCancelPendingThresholdRemoval` prove counter resets do not revoke lifecycle work already queued in either runtime.

Exact-head [.NET run #48456174723](https://github.com/TrentBest/FSM_API/actions/runs/48456174723) at [commit f4bc518b8382c9942104e5b68ed64455b7e52a5d](https://github.com/TrentBest/FSM_API/commit/f4bc518b8382c9942104e5b68ed64455b7e52a5d) passed **534/534 tests**, 0 failed, 0 skipped, with all six configured library target frameworks built and 0 warnings/errors. Exact-head [Pages run #48456175160](https://github.com/TrentBest/FSM_API/actions/runs/48456175160) also passed DocFX, browser behavior, provenance, Jazz Hands, and artifact upload checks. NuGet publication and Pages deployment were skipped.

These focused tests do not yet establish the complete requested cross-representation fault-injection matrix across Enter, Update, Exit, transition condition, forced transition, invalid context, direct versus scheduler-driven calls, teardown exceptions, and multiple failing siblings in both representations. This document remains a source-backed baseline, not an assertion that issue #61 or full diagnostic parity is complete.

## Required next tests

- Inject failures independently at Enter, Update, Exit, transition-condition evaluation, forced transition, invalid-context handling, and teardown where the public operation supports the case.
- Run each applicable case through scheduler-driven and direct-handle paths; assert diagnostic order, counter value, pending state, actual removal, definition unregistration, and behavior of later updates.
- Extend sibling-instance coverage across both representations, including definition-threshold crossing, counter cleanup, and reset/teardown ordering.
- Verify per-handle and per-definition resets, global string reset, integer runtime isolation, and teardown cleanup even when Exit callbacks throw.
- Run the full suite on the exact development head and update traceability, evidence, readiness, and generated docs only from observed results.

No package identity or version change is implied. This contract does not authorize publication, deployment, or changes to `master`.


## Fault-injection coverage map — refreshed 2026-12-18

The map below records the current focused tests on `development`. A test proves only the behavior named by its assertions; matching names or similar cases do not establish complete parity.

| Fault / boundary | String-backed evidence | Integer-backed evidence | Current conclusion |
|---|---|---|---|
| State `Update` callback throws | `DirectHandleUpdate_UpdateFailure_QueuesThresholdCleanupAndStopsLaterCallbacks`; `InteractionUpdate_UpdateFailure_DrainsThresholdCleanupAtTickBoundary` | `HandleUpdate_ReportsDirectAndScheduledFailuresExactlyOnce`; `DirectHandleUpdate_ThresholdCrossingWaitsForOwningRuntimeUpdate`; `Update_ReportsOriginalCallbackExceptionToDiagnosticSubscribers` | Both account live-handle update failures. Direct-handle cleanup waits for the owning runtime/API boundary; exact event and teardown traces remain distinct. |
| Scheduled initial `Enter` throws | `ScheduledInitialEnterFailure_UsesStringInstanceErrorAccounting` | `FirstUpdate_InitialEnterFailure_UsesRuntimeErrorAccounting` | Both scheduled first-update paths use instance accounting. Integer direct `Initialize` is a separate operation and is explicitly diagnostic-free/uncounted in `Initialize_InitialEntryFailure_PropagatesWithoutRuntimeErrorAccounting`. |
| Direct forced-transition target `Enter` throws | `DirectForcedTransitionTargetEnterFailure_UsesStringInstanceErrorAccounting` | `DirectForcedTransitionTargetEnterFailure_RecordsInstanceErrorAndWaitsForRuntimeCleanup` | Both account the direct forced-transition target-entry failure and rethrow; cleanup is deferred to the owning queue/boundary. Integer reset target-entry failure is separately characterized as diagnostic-only by `ResetFSMInstance_TargetEntryFailure_PropagatesAndRemainsDiagnosticOnly`. |
| Source `Exit` throws during forced transition | `DirectForcedTransitionSourceExitFailure_IsDiagnosticOnlyForStringRuntime` | `DirectForcedTransitionSourceExitFailure_IsDiagnosticOnlyForIntegerRuntime` | Both report diagnostically without incrementing instance counters, and proceed to target entry while context remains valid. |
| Transition-condition guard throws | `ScheduledTransitionGuardFailure_IsDiagnosticOnlyForStringRuntime` | `ManualConditionGuardFailure_IsDiagnosticOnlyAndDoesNotIncrementInstanceCount`; `ScheduledTransitionGuardFailure_IsDiagnosticOnlyForIntegerRuntime` | Both have diagnostic-only cases. Manual/scheduled candidate continuation and event-order traces are not yet a complete paired matrix. |
| Automatic-transition source `Exit` throws | `ScheduledAutomaticTransitionExitFailure_IsDiagnosticOnlyForStringRuntime` | `ScheduledAutomaticTransitionExitFailure_IsDiagnosticOnlyForIntegerRuntime` | Both report diagnostically, preserve the source identity, and do not increment instance counters. |
| Explicit removal/teardown `Exit` throws | `InstanceThresholdTeardown_RemovesRegisteredHandleWhenExitThrows`; `DefinitionTeardown_ContinuesDestroyingSiblingsWhenExitThrows` | `RemoveInstance_ExitFailureIsDiagnosticOnlyAndDoesNotPreventTeardown` | Both complete removal despite an Exit exception. Integer coverage of multi-sibling definition unregister and all threshold-teardown combinations remains to be expanded. |
| Context becomes invalid without a callback exception | `InvalidContext_SuspendsRegisteredHandle_AndResumesSameInstance`; `InvalidatingDuringOnUpdate_StopsTransitionEvaluationForThatTick`; `InvalidatingDuringTransitionGuard_PreventsExitAndTransitionCommit` | `InvalidContext_SuspendsInitializationAndUpdate_InBothImplementations`; `UpdateAll_SkipsInvalidContexts`; `UpdateAll_InvalidationDuringOnUpdateStopsTransitionAndResumesSameHandle`; `UpdateAll_InvalidationDuringTransitionGuardPreventsExitAndCommit` | Invalidity is an execution-eligibility gate, not itself a callback failure. Suspension/resumption should not increment error counters. |
| Context invalidated and callback then throws | `ContextInvalidatedDuringOnEnter_StopsRemainingWorkForThatTick`; `ContextInvalidatedThenThrownByOnUpdate_StopsTransitionEvaluation`; `ContextInvalidatedThenThrownByTransitionGuard_StopsFurtherTransitions`; `ContextInvalidatedThenThrownByOnExit_RequiresReentryBeforeResuming` | `ContextInvalidatedThenThrownByInitialEnter_SuspendsIntegerHandleUntilReentry`; `ContextInvalidatedThenThrownByUpdate_SuspendsIntegerHandleAndSkipsTransitions`; `ContextInvalidatedThenThrownByTransitionGuard_StopsIntegerTransitionEvaluation`; `ContextInvalidatedThenThrownByExit_RequiresIntegerHandleReentryBeforeResuming` | Both runtimes now prove that context invalidation suppresses later work when the callback also throws, with the tested entry/update/guard/exit distinctions. These four integer regressions close the previously identified missing cell, not the full parity matrix. |
| Multiple sibling instances cross thresholds | `DefinitionFailureCount_AccumulatesAcrossDistinctStringHandleThresholdCrossings`; `DefinitionFailureCount_AccumulatesAcrossDistinctScheduledStringHandleThresholdCrossings` | `DefinitionFailureCount_AccumulatesAcrossDistinctThresholdCrossingInstances`; `DefinitionThreshold_CumulatesOneFailurePerRemovedInstance`; `DefinitionThresholdTeardown_ContinuesRemovingSiblingHandlesWhenExitThrows` | Both count distinct threshold-crossing instances. Integer threshold teardown now proves that two throwing sibling `Exit` callbacks do not prevent either handle removal, definition unregistration, counter cleanup, or one diagnostic per original callback exception. Exact cross-runtime event ordering remains to be compared. |
| Reset after threshold crossing | `GlobalReset_DoesNotCancelQueuedThresholdTeardown` | `ResetInstanceErrorCount_DoesNotCancelPendingThresholdRemoval` | Reset clears counters but does not revoke lifecycle work already queued by the runtime. |

### Remaining discriminating work

1. Extend invalid-context-plus-exception coverage to any additional direct/scheduled entry points not represented by the four paired regressions; compare callback order, current-state/entry markers, diagnostics, counters, and resumption after context re-entry.
2. Compare manual and scheduled guard failure traces: diagnostic event count/order, whether later candidate guards run, and whether any counter changes.
3. Compare exact event ordering for threshold-triggered multi-sibling teardown across representations, including update-failure and throwing-Exit diagnostics; this test adds integer completion/identity evidence but does not assert event order.
4. Run each applicable fault through direct-handle and scheduler-driven entry points. Assert the exact moment a handle becomes pending, the moment it is detached/destroyed, and whether definition unregistration occurs.
5. Preserve runtime-local integer counter ownership and legacy string getter/reset semantics unless a deliberate public contract change is separately designed.

The current source/test evidence was refreshed against development. Exact-head validation and the four context-invalidation tests are recorded in the 2026-12-18 addendum below. No full parity sign-off is implied.


## Exact-head evidence refresh — 2026-12-18

Current validated source checkpoint: [`d9d60435d72345e1d5d2423763c78a3ab8835671`](https://github.com/TrentBest/FSM_API/commit/d9d60435d72345e1d5d2423763c78a3ab8835671).

- [.NET #50229950749](https://github.com/TrentBest/FSM_API/actions/runs/50229950749) passed **557/557 tests**, 0 failed, 0 skipped, with zero build warnings/errors. All configured library target frameworks built; deterministic atlas verification, package artifact generation, and documentation build succeeded.
- [Documentation Pages #50229951121](https://github.com/TrentBest/FSM_API/actions/runs/50229951121) passed artifact validation; public deployment was not performed.
- [Sith Policy #50229950710](https://github.com/TrentBest/FSM_API/actions/runs/50229950710) completed as an evaluator, but surplus refs remain and exact-two-branch compliance is not met.
- The four string context-invalidation-plus-exception tests listed above were included in the tested code checkpoint. They have not yet been mirrored in the integer runtime.

This refresh supersedes the earlier 534-test count and the 2026-12-09 coverage map for current status. It does not close issue #61. NuGet publication, public Pages deployment, merge to `master`, and branch deletion remain unperformed.


## Exact-head evidence refresh — 2026-12-19

Current validated implementation/test checkpoint: [`c2ff237c84701b0780ef51e6315d0c058f971de4`](https://github.com/TrentBest/FSM_API/commit/c2ff237c84701b0780ef51e6315d0c058f971de4).

- [.NET workflow #50416558782](https://github.com/TrentBest/FSM_API/actions/runs/50416558782) passed **561/561 tests**, 0 failed, 0 skipped. The .NET 10 test/build job, configured library target-framework builds, deterministic atlas generation/verification, NuGet artifact generation, and documentation build succeeded. The log reports successful builds; no build warnings or errors were emitted.
- [Sith Policy #50416558785](https://github.com/TrentBest/FSM_API/actions/runs/50416558785) completed its evaluator successfully but emitted the non-compliant warning: surplus branches remain. The exact-two-branch policy is not satisfied.
- The four integer invalid-context-plus-exception regressions now mirror the four string-runtime cases listed in the coverage map. Entry and update failures are instance-accounted; guard and Exit failures remain diagnostic-only as asserted by their tests. Invalid contexts suspend subsequent work until re-entry.
- NuGet package artifact generation is not publication. NuGet publication and Pages deployment were skipped; no public Pages deployment is claimed.

This supersedes the 557-test checkpoint above for the current implementation head. Issue #61 remains open: direct-versus-scheduled traces, additional teardown/sibling combinations, event ordering, and deliberate treatment of representation-specific contracts still require evidence. No full diagnostic-parity sign-off is implied.

## Exact-head evidence refresh — 2026-12-19 (integer teardown/lifetime)

Current implementation/test checkpoint: [676c2d1750ddef2fbfb3a6996873374ad5e9035f](https://github.com/TrentBest/FSM_API/commit/676c2d1750ddef2fbfb3a6996873374ad5e9035f).

- [.NET workflow #50429331622](https://github.com/TrentBest/FSM_API/actions/runs/50429331622) passed **563/563 tests**, 0 failed, 0 skipped. The .NET 10 build/test step reported 0 warnings and 0 errors; isolated cartographer build, deterministic atlas generation/verification, and NuGet artifact packing succeeded. Documentation validation is tracked separately and is not inferred from this test result.
- Unregister_ContinuesDestroyingSiblingHandlesWhenExitThrows verifies integer definition teardown attempts every sibling even when one Exit callback throws, reports the original exception, destroys all detached handles, and clears instance/definition counters.
- Unregister_ClearsDefinitionErrorCountBeforeSameIdIsRegisteredAgain verifies that unregistering a definition clears its accumulated numeric-ID counter before that ID is reused.
- The integer runtime catches callback exceptions inside DestroyHandle, so a failing sibling Exit remains diagnostic-only and does not abort the sibling teardown loop. These tests verify the existing behavior; this slice contains no runtime implementation change.

This closes the specifically identified integer sibling-teardown and numeric-definition-counter-lifetime test gaps. Issue #61 remains open for the remaining direct-versus-scheduled traces, broader lifecycle/event ordering, and deliberate representation-specific counter contract decisions. NuGet publication and Pages deployment were skipped; no public deployment is claimed.

## Exact-head evidence refresh — 2026-12-19 (diagnostic ordering)

Current implementation/test checkpoint: [e9c4cb2a1ef109c9b58c931b7234afaf7767ab9c](https://github.com/TrentBest/FSM_API/commit/e9c4cb2a1ef109c9b58c931b7234afaf7767ab9c).

- [.NET workflow #50429600858](https://github.com/TrentBest/FSM_API/actions/runs/50429600858) passed **564/564 tests**, 0 failed, 0 skipped. The .NET 10 build/test step reported 0 warnings and 0 errors; cartographer/atlas and NuGet artifact steps succeeded.
- ScheduledThresholdFailure_PreservesDiagnosticEventOrderThroughThrowingExit verifies the integer scheduled path emits diagnostics in this order: instance failure, definition failure, definition-threshold scheduling, then teardown Exit failure. It asserts original exception identity at both callback boundaries and confirms handle removal, definition unregistration, and counter cleanup.
- The preceding sibling teardown and numeric-ID reuse regressions remain included in the same validated source head.

The integer scheduled threshold/teardown ordering cell is now explicitly tested. This does not establish complete cross-runtime event-order parity: string and integer runtimes intentionally have different cleanup owners and direct-handle cleanup boundaries, and those observable differences still require deliberate contract treatment. Issue #61 remains open. NuGet publication and Pages deployment were skipped.


## Exact-head evidence refresh — 2026-12-19 (direct integer handle ordering)

Current validated implementation/test checkpoint: [b9ba716eeace39b1f6ebcfa5e29b0c605536d418](https://github.com/TrentBest/FSM_API/commit/b9ba716eeace39b1f6ebcfa5e29b0c605536d418).

- [.NET workflow #50431669009](https://github.com/TrentBest/FSM_API/actions/runs/50431669009) passed **565/565 tests**, 0 failed, 0 skipped. The .NET 10 build/test step reported 0 warnings and 0 errors; the isolated cartographer build, deterministic atlas generation/verification, documentation build, and NuGet artifact packing succeeded.
- `DirectThresholdFailure_PreservesDiagnosticOrderUntilOwningRuntimeProcessesRemoval` verifies the direct integer handle path: instance failure, failing-instance-removal record, and definition-threshold diagnostic are emitted during the direct `handle.Update()`; structural removal remains pending until the owning runtime processes its next update boundary; a throwing teardown `Exit` then produces the fourth diagnostic.
- The test asserts original exception identity, final handle destruction, definition removal, and empty instance/definition counter snapshots after cleanup.
- This corrects the first assertion attempt, which expected only one immediate diagnostic. The observed implementation contract is three immediate diagnostics with deferred structural teardown; the corrected exact-head test now proves that distinction.

This is one more discriminating lifecycle cell, not full cross-runtime parity. Issue #61 remains open for remaining direct/scheduled entry points, paired event traces, and deliberate handling of representation-specific ownership/getter/reset semantics. Sith Policy evaluator completed successfully; NuGet publication and Pages deployment were skipped. No full parity sign-off or public deployment is implied.


## Exact-head evidence refresh — 2026-12-19 (integer definition-threshold sibling teardown)

Current implementation/test checkpoint: [9aa330931501b3eed1190226b8a80e5b1da15c5f](https://github.com/TrentBest/FSM_API/commit/9aa330931501b3eed1190226b8a80e5b1da15c5f).

- [.NET workflow #50547753499](https://github.com/TrentBest/FSM_API/actions/runs/50547753499) passed **568/568 tests**, 0 failed, 0 skipped. The .NET 10 build/test step reported 0 warnings and 0 errors; the isolated cartographer build, deterministic atlas generation/verification, package artifact generation, and uploads succeeded.
- `DefinitionThresholdTeardown_ContinuesRemovingSiblingHandlesWhenExitThrows` drives two integer-backed sibling handles through instance threshold failure and definition threshold teardown. Each `Update` throws a distinct exception and each corresponding `Exit` throws another distinct exception. The test proves both handles are destroyed, the definition is unregistered, runtime handle count and both counter snapshots are empty, and each of the four original exception instances appears in diagnostics exactly once.
- [Sith Policy #50547753558](https://github.com/TrentBest/FSM_API/actions/runs/50547753558) passed its workflow evaluator. This is not evidence of exact-two-branch compliance; surplus branches remain in the repository inventory.
- The workflow generated a NuGet package artifact but did not publish it. Public Pages deployment was not performed. No `master` change, branch deletion, merge, or package publication occurred.

This closes the integer threshold-triggered multi-sibling/throwing-Exit completion gap identified in the preceding coverage map. Issue #61 remains open for exact cross-runtime event-order comparisons and the remaining direct-versus-scheduled lifecycle matrix. No full diagnostic-parity sign-off is implied.
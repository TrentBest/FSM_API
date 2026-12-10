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


## Fault-injection coverage map — source review 2026-12-09

The following map records the focused tests currently present on `development`. A test proves only the behavior named by its assertions; the presence of a test in both representations is not by itself a parity proof.

| Fault / boundary | String-backed evidence | Integer-backed evidence | Current conclusion |
|---|---|---|---|
| State `Update` callback throws | `DirectHandleUpdate_UpdateFailure_QueuesThresholdCleanupAndStopsLaterCallbacks`; `InteractionUpdate_UpdateFailure_DrainsThresholdCleanupAtTickBoundary` | `HandleUpdate_ReportsDirectAndScheduledFailuresExactlyOnce`; `DirectHandleUpdate_ThresholdCrossingWaitsForOwningRuntimeUpdate`; `Update_ReportsOriginalCallbackExceptionToDiagnosticSubscribers` | Both report callback failures and account for instance failures. Direct-handle cleanup boundaries differ and must remain explicit. |
| Initial `Enter` callback throws | No focused string-backed accounting test is identified in the current focused error suite | `Initialize_InitialEntryFailure_PropagatesWithoutRuntimeErrorAccounting` | Integer initialization propagates the failure without runtime accounting. A paired string/integer trace is still required before claiming equivalent behavior. |
| Forced target-state `Enter` throws | No focused paired string-backed accounting test is identified in the current focused error suite | `ResetFSMInstance_TargetEntryFailure_PropagatesAndRemainsDiagnosticOnly`; `TransitionTo_ReportsFailureToOwningRuntimeAndRethrows` | Integer forced-transition failure is diagnostic/propagating but does not increment the instance counter. Pair the equivalent string operation and assert event order and later lifecycle. |
| Manual transition-condition guard throws | `DestroyingDefinitionDuringThrowingManualGuardStopsRemainingCandidates` covers re-entrant destruction during a throwing manual guard; a paired counter/diagnostic assertion is not established here | `ManualConditionGuardFailure_IsDiagnosticOnlyAndDoesNotIncrementInstanceCount`; `EvaluateConditions_WhenGuardThrows_ContinuesToLaterCandidate` | Integer guard failures are diagnostic-only and do not increment instance accounting. Complete the paired trace and assert whether later candidates run. |
| `Exit` throws during removal/teardown | `InstanceThresholdTeardown_RemovesRegisteredHandleWhenExitThrows`; `DefinitionTeardown_ContinuesDestroyingSiblingsWhenExitThrows` | `RemoveInstance_ExitFailureIsDiagnosticOnlyAndDoesNotPreventTeardown` | Both runtimes have cleanup-after-Exit-failure coverage. Exact diagnostic ordering, sibling ordering, and direct-versus-scheduled parity remain to be compared. |
| Context becomes invalid | `InvalidContext_SuspendsRegisteredHandle_AndResumesSameInstance`; `InvalidatingDuringOnUpdate_StopsTransitionEvaluationForThatTick`; `InvalidatingDuringTransitionGuard_PreventsExitAndTransitionCommit` | `UpdateAll_SkipsInvalidContexts`; `UpdateAll_InvalidationDuringOnUpdateStopsTransitionAndResumesSameHandle`; `UpdateAll_InvalidationDuringTransitionGuardPreventsExitAndCommit` | Invalidity is an execution-eligibility gate, not a callback failure. Suspension/resumption should not increment error counters. |
| Multiple sibling instances cross thresholds | `DefinitionFailureCount_AccumulatesAcrossDistinctStringHandleThresholdCrossings` | `DefinitionFailureCount_AccumulatesAcrossDistinctThresholdCrossingInstances`; `DefinitionThreshold_CumulatesOneFailurePerRemovedInstance` | Each threshold-crossing instance contributes to definition-level accounting. Full equivalent trace ordering remains a release gate. |
| Reset after threshold crossing | `GlobalReset_DoesNotCancelQueuedThresholdTeardown` | `ResetInstanceErrorCount_DoesNotCancelPendingThresholdRemoval` | Reset clears counters but does not revoke lifecycle work already queued by the runtime. |

### Remaining discriminating work

1. Add paired string/integer tests for initial entry failure and forced target-entry failure, including diagnostic payload identity, propagation/swallowing, counter values, and the next scheduled update.
2. Compare manual guard failure traces: diagnostic event count/order, whether later candidate guards run, and whether any counter changes.
3. Compare Exit-failure traces for explicit instance removal, definition unregister/replacement, and threshold-driven cleanup with multiple siblings.
4. Run the same applicable fault through direct-handle and scheduler-driven entry points. Assert the exact moment the handle becomes pending, the moment it is detached/destroyed, and whether definition unregistration occurs.
5. Keep context invalidation separate from error accounting; assert that invalidation alone does not create a diagnostic or threshold count.
6. Preserve runtime-local integer counter ownership and the legacy string getter/reset semantics unless a deliberate public contract change is separately designed.

The exact implementation and test names above were inspected on `development` after the validated code checkpoint `ea604cd137539306302f183d9c421ba44c46b134`. The subsequent current-head changes are documentation-only. No full parity sign-off is implied.

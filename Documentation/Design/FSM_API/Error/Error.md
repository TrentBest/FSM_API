# Error accounting contract

This document describes the implemented diagnostic and degradation behavior of the string-backed and integer-backed FSM runtimes. They share threshold configuration and the internal diagnostic event, but they do **not** share counter storage, reset scope, snapshot semantics, or cleanup scheduling.

## Shared policy

- `FsmApi.Error.InstanceErrorThreshold` defaults to **5**.
- `FsmApi.Error.DefinitionErrorThreshold` defaults to **3**.
- Both thresholds are read when a failure is recorded. A count reaching or exceeding the configured threshold schedules the applicable lifecycle action.
- Instance counts are cumulative since their last explicit reset or teardown cleanup. A successful update does not make the count consecutive-only and does not automatically clear it.
- Definition counts accumulate one contribution for each instance that crosses its instance threshold. They are not simply a count of every callback exception.
- Both implementations report through `FsmApi.Error.OnInternalApiError`. Integer-runtime diagnostics use the shared event; integer counts remain owned by the originating `FSMRuntime` and are not routed into the string registry.

## String-backed runtime

The string-backed implementation stores instance counts in a static dictionary keyed by `FSMHandle` and definition counts in a static dictionary keyed by definition name.

- `GetErrorCounts()` and `GetDefinitionErrorCounts()` return the live backing dictionaries. A caller can mutate the diagnostic state through those returned dictionaries.
- `ResetInstanceErrorCount` and `ResetDefinitionErrorCount` clear one entry.
- `Reset()` clears both dictionaries in place. It does not change threshold configuration or cancel teardown work already enqueued.
- At instance threshold, the handle is marked pending destruction immediately and a deferred action is queued. The deferred action reports the threshold crossing, records a definition failure, and destroys the registered instance (or directly tears down a standalone handle).
- Definition threshold schedules definition destruction through the deferred queue. The definition count is removed in the queued action's `finally` block.
- The deferred queue is drained by the owning string-backed lifecycle/update boundary. Calling a direct handle operation can enqueue cleanup without itself draining that queue.

## Integer-backed runtime

Each `FSMRuntime` owns its own dictionaries, keyed by `FSMHandleInt` and integer FSM ID.

- `GetInstanceErrorCounts()` and `GetDefinitionErrorCounts()` return new dictionary snapshots. Mutating a returned dictionary does not mutate runtime accounting.
- `ResetInstanceErrorCount(handle)` and `ResetDefinitionErrorCount(fsmID)` clear one entry. There is no global integer-counter reset method.
- Instance threshold crossing marks the handle pending destruction and queues its removal. It also increments that runtime's definition count once for that threshold-crossing handle.
- Definition threshold crossing queues unregistration of that integer definition. Instance removal and definition unregistration are processed at the end-of-update lifecycle boundary by `Update` / `UpdateAll`.
- A direct `FSMHandleInt.Update()` can record an error and queue threshold cleanup, but it does not own the runtime's lifecycle-drain boundary. The next owning runtime update processes the pending work. Do not assume direct and scheduler-driven calls have identical cleanup timing.
- Removing an instance clears its instance count; unregistering a definition clears its definition count. Resetting a count does not cancel a removal/unregistration already queued.

## Exception-path boundaries

Error accounting is not a universal exception firewall.

- Scheduled handle updates report callback exceptions through the instance reporter and apply threshold accounting.
- Integer `FSMHandle.Update()` catches failures from first-entry and `Definition.Step`, reports them through its runtime-owned `ErrorReporter`, and applies cumulative instance accounting. The scheduled runtime update then drains threshold cleanup at its end-of-update boundary.
- Integer `FSMHandle.Initialize()` is a separate explicit operation: an initial `Enter` exception propagates and is not added to runtime instance counters. Do not infer its behavior from `Update()`'s first-entry path.
- Integer `FSMHandle.EvaluateConditions()` treats a transition-guard exception as diagnostic-only; the handle remains in its current state and its runtime instance count is unchanged.
- During scheduled stepping, both representations isolate transition-guard exceptions to the failing candidate and report them diagnostically without incrementing the instance counter. The string scheduler catches each guard failure at the candidate boundary rather than routing it through the outer instance-update catch. The paired regressions are `ScheduledTransitionGuardFailure_IsDiagnosticOnlyForStringRuntime` and `ScheduledTransitionGuardFailure_IsDiagnosticOnlyForIntegerRuntime`.
- During a scheduled automatic transition, a source-state `Exit` exception is diagnostic-only in both runtimes. The transition is not committed, the handle remains on the source state, and completed Exit bookkeeping marks that state as no longer entered; a later update may attempt entry again. The string scheduler now isolates this exception at the transition boundary rather than counting it as an instance-update failure. The paired regressions are `ScheduledAutomaticTransitionExitFailure_IsDiagnosticOnlyForStringRuntime` and `ScheduledAutomaticTransitionExitFailure_IsDiagnosticOnlyForIntegerRuntime`.
- Integer `FSMHandle.TransitionTo()` reports a target state's `Enter` exception through the owning runtime reporter, records an instance failure, and rethrows the original exception. A source state's `Exit` exception during a forced transition is caught and reported diagnostically; it does not itself enter instance accounting. Paired regressions `DirectForcedTransitionSourceExitFailure_IsDiagnosticOnlyForStringRuntime` and `DirectForcedTransitionSourceExitFailure_IsDiagnosticOnlyForIntegerRuntime` verify that target `Enter` still runs when the context remains valid and no instance count is added. A direct call can therefore leave threshold removal pending until the owning runtime next drains lifecycle changes.
- If integer forced-transition target `Enter` fails, the source identity is restored but its already-completed `Exit` is retained as completed lifecycle work; deferred teardown must not invoke that source `Exit` a second time. `DirectForcedTransitionTargetEnterFailure_RecordsInstanceErrorAndWaitsForRuntimeCleanup` asserts this.
- Integer `FSMHandle.ResetFSMInstance()` and teardown are separate lifecycle paths; their exception behavior is characterized by their own tests and must not be generalized from `Update()` or `TransitionTo()`.
- Direct lifecycle and transition APIs may report a diagnostic and rethrow the original exception, or may treat a guard/condition failure as diagnostic-only, depending on the operation. Callers must follow the specific API's exception contract.
- Teardown callbacks can fail. The string-backed threshold path has a guarded standalone-handle teardown and the definition-destruction path has a catch/finally cleanup; not every outer deferred action is protected by one encompassing catch/finally. Integer teardown behavior is governed by its runtime lifecycle mutation boundary.
- An invalid context is an execution gate, not itself an error-count increment. A handle that is invalid is skipped by scheduled processing until validity is restored or the handle is explicitly removed.

## Observable differences that are intentional today

| Concern | String-backed | Integer-backed |
|---|---|---|
| Counter owner | Static `FsmApi.Error` registry | Individual `FSMRuntime` |
| Instance key | `FSMHandle` | `FSMHandleInt` |
| Definition key | Definition name | Integer FSM ID |
| Getter semantics | Live mutable dictionaries | Defensive snapshots |
| Global reset | `Reset()` clears both registries | No global reset |
| Instance threshold cleanup | Deferred-modification queue | Runtime pending lifecycle queue |
| Cleanup boundary after direct handle update | Deferred queue must be drained by owner | Next owning runtime update / update-all |
| Definition threshold cleanup | Deferred definition destruction | End-of-update unregister |

These differences are part of the current contract, not evidence of complete behavioral parity. Any future convergence must change implementation and tests together and must preserve the integer runtime's per-runtime ownership unless an explicit design decision replaces it.

## Verification map

- String-backed error API and threshold behavior, including scheduled initial-Enter failures, transition-guard isolation, and direct forced-transition target-Enter accounting: `Tests/Error/FSM_API_ErrorAPI_Tests.cs` (`ScheduledInitialEnterFailure_UsesStringInstanceErrorAccounting`, `ScheduledTransitionGuardFailure_IsDiagnosticOnlyForStringRuntime`, `ScheduledAutomaticTransitionExitFailure_IsDiagnosticOnlyForStringRuntime`, `DirectForcedTransitionTargetEnterFailure_UsesStringInstanceErrorAccounting`, `DirectForcedTransitionSourceExitFailure_IsDiagnosticOnlyForStringRuntime`).
- Integer ownership, snapshots, direct-update cleanup timing, threshold accumulation, reset behavior, condition-guard isolation in manual and scheduled paths, explicit initialization, first-update Enter accounting, forced-transition accounting, and teardown: `Tests/IntegerBacked/FSMRuntime_ErrorAccounting_Tests.cs` (`ScheduledTransitionGuardFailure_IsDiagnosticOnlyForIntegerRuntime`, `ScheduledAutomaticTransitionExitFailure_IsDiagnosticOnlyForIntegerRuntime`, `FirstUpdate_InitialEnterFailure_UsesRuntimeErrorAccounting`, `DirectForcedTransitionTargetEnterFailure_RecordsInstanceErrorAndWaitsForRuntimeCleanup`, `DirectForcedTransitionSourceExitFailure_IsDiagnosticOnlyForIntegerRuntime`).
- Integer lifecycle and teardown edge cases: `Tests/IntegerBacked/FSMRuntime_LifecycleEdgeCase_Tests.cs` and `Tests/IntegerBacked/FSMRuntime_ReplacementLifecycle_Tests.cs`.

The issue [#61](https://github.com/TrentBest/FSM_API/issues/61) tracks the remaining cross-runtime fault-injection matrix and any deliberate parity decisions. Passing tests for the cases above do not imply that every Enter, Update, Exit, condition, forced-transition, invalid-context, and teardown combination has equivalent behavior.

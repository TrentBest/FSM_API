# Error Accounting Contract

**Status:** implementation contract snapshot; parity is not yet declared complete.  
**Source branch:** `development`  
**Assessment:** 2026-12-31

This document records the observable error-accounting behavior currently implemented by the string-backed and integer-backed FSM runtimes. It is deliberately explicit about representation-specific ownership and cleanup boundaries.

## Shared threshold meaning

- `InstanceErrorThreshold` is the cumulative number of reported failures for one live instance that causes its removal to be scheduled.
- `DefinitionErrorThreshold` is the cumulative number of instance removals attributed to one definition that causes definition teardown to be scheduled.
- Successful updates do not automatically clear either counter. These are cumulative counts, not consecutive-failure streaks.
- A threshold crossing is acted on once for a pending instance/definition. Further updates skip an instance marked pending destruction.
- The threshold values are shared configuration on `FsmApi.Error`; the counters are not shared between the two runtime representations.

## Representation comparison

| Concern | String-backed runtime | Integer-backed runtime |
|---|---|---|
| Instance counter owner | Static `FsmApi.Error` registry, keyed by `FSMHandle` | Owning `FSMRuntime`, keyed by `FSMHandleInt` |
| Definition counter key | Definition name (`string`) | Definition ID (`int`) |
| Instance threshold action | Marks handle pending and enqueues deferred teardown | Marks handle pending and adds it to the runtime's pending-removal list |
| Definition threshold action | Enqueues definition destruction through the deferred queue | Adds definition ID to pending unregistration |
| Cleanup boundary | Deferred queue processing by the string runtime's update path | End of the owning runtime's `Update` / `UpdateAll` call |
| Counter getters | Return the live mutable dictionaries | Return defensive dictionary snapshots |
| Instance reset | `FsmApi.Error.ResetInstanceErrorCount(handle)` | `runtime.ResetInstanceErrorCount(handle)` |
| Definition reset | `FsmApi.Error.ResetDefinitionErrorCount(name)` | `runtime.ResetDefinitionErrorCount(id)` |
| Global reset | `FsmApi.Error.Reset()` clears both string registries; it does not cancel already queued teardown | No global reset; counters belong to each runtime |

## Direct versus scheduled operations

For integer-backed handles, the handle's error reporter records the failure and queues threshold cleanup on its owning runtime. A direct `FSMHandleInt.Update()` can therefore cross a threshold without immediately draining pending lifecycle work. The next owning runtime `Update` or `UpdateAll` call reaches the cleanup boundary in its `finally` path. Runtime-scheduled updates reach that boundary at the end of the same call.

For string-backed handles, threshold cleanup is enqueued in the shared deferred-modification queue. The instance is marked pending immediately, preventing later callbacks from continuing while structural removal waits for deferred processing. `FsmApi.Error.Reset()` clears counters but does not cancel teardown actions already queued.

## Diagnostic and counter semantics

- Each reported instance failure increments that instance's counter and emits an internal API diagnostic.
- When the instance threshold is crossed, one definition-level failure is recorded for the resulting instance removal.
- Multiple instances of one definition therefore contribute independently to the definition counter, once each when they reach their instance threshold.
- Integer counters remain isolated to their owning runtime. They are not routed through the string-backed static registries.
- String getter results are mutable live dictionaries despite historical XML comments describing them as read-only. Integer getter results are snapshots. Consumers must not assume the same mutability semantics across representations.
- Integer instance counters are cleared during instance removal; integer definition counters are cleared during unregistration. String counters are cleared by the corresponding teardown/reset paths.

## Fault-injection and parity verification matrix

The following matrix is the required coverage plan. It is not a claim that every cell is already covered by tests.

| Failure source | String-backed | Integer-backed | Required observation |
|---|---|---|---|
| Enter callback | Verify | Verify | Counter increment, diagnostic, threshold action |
| Update callback | Verify | Verify | Counter increment, pending state, cleanup boundary |
| Exit callback | Verify | Verify | Exception isolation and teardown result |
| Transition condition | Verify | Verify | Counter ownership and callback continuation |
| Forced transition | Verify; `DirectForcedTransition_SourceExitDestroysDefinitionAndThrowsDoesNotRepeatExitOrEnterTarget` | Verify; `ForcedTransition_SourceExitUnregistersAndThrowsDoesNotRepeatExitOrEnterTarget`, `ForcedTransition_TargetEnterUnregistersAndThrowsExitsCommittedTargetOnce`, `DirectForcedTransition_SourceExitUnregistersDefinitionAndThrowsDoesNotRepeatExitOrEnterTarget` | Error reporting and lifecycle state, including reset retry after target-entry failure, unregister-during-throwing-Exit teardown, and string-backed definition destruction during a throwing direct-transition source Exit |
| Invalid context | Verify | Verify | Suspension/resumption and counter behavior |
| Teardown callback | Verify | Verify | Exception isolation and counter cleanup, including unregister during a throwing source Exit on scheduled and forced transitions |
| Direct handle update | Verify | Verify | Deferred cleanup timing |
| Runtime-scheduled update | Verify | Verify | Same-tick versus next-tick cleanup |
| Multiple instances, one definition | Verify | Verify | Definition count increments once per failed-instance removal |
| Getter/reset semantics | Verify | Verify | Live dictionary versus snapshot; reset ownership |

## Remaining parity decisions

1. Decide whether the string getter's live-dictionary behavior is intentionally public or should be replaced only through a compatibility-reviewed API change.
2. Decide whether direct integer handle operations should remain pending until the owning runtime next updates, or whether the handle should expose/trigger an explicit safe drain boundary. Do not silently drain lifecycle mutations from inside a callback.
3. Complete the fault-injection matrix above against both representations, including exact diagnostics and teardown exceptions.
4. Add exact-head .NET 10 evidence and link the completed test matrix from the evidence ledger and API traceability record.

Until those items are verified, error-accounting parity remains an open release gate tracked by [issue #61](https://github.com/TrentBest/FSM_API/issues/61) and the broader correctness gate [issue #37](https://github.com/TrentBest/FSM_API/issues/37).

## Existing test evidence (development)

The matrix above is a coverage target, not a claim that every cell is complete. The following test files were inspected on the current branch:

- `Tests/Error/FSM_API_ErrorAPI_Tests.cs` (blob `76143e62faa9fc8759a2a2e914c52969d1f78137`)
- `Tests/IntegerBacked/FSMRuntime_ErrorAccounting_Tests.cs` (blob `240c29db67865d46620ba680f708ca9c01b56db3`)

| Area | String-backed evidence | Integer-backed evidence | Assessment |
|---|---|---|---|
| Instance/definition counters and threshold scheduling | `InvokeInstanceError_ThresholdReached_...`, `InvokeDefinitionError_ThresholdReached_...` | `FirstUpdate_InitialEnterFailure_...`, `DefinitionThreshold_CumulatesOneFailurePerRemovedInstance` | Covered at the accounting/scheduling level |
| Multiple instances contributing to definition threshold | `DefinitionFailureCount_AccumulatesAcrossDistinctStringHandleThresholdCrossings`, `...ScheduledStringHandleThresholdCrossings` | `DefinitionFailureCount_AccumulatesAcrossDistinctThresholdCrossingInstances` | Covered |
| Getter/reset semantics | `ErrorCountGetters_ExposeLiveMutableDictionaries_...`, `Reset_ClearsAllErrorCounts...` | `ErrorCounters_AreOwnedByRuntimeAndGettersReturnSnapshots`, `ResetInstanceErrorCount_DoesNotCancelPendingThresholdRemoval` | Covered; semantics intentionally differ |
| Direct versus scheduled threshold cleanup | `DirectHandleUpdate_UpdateFailure_...`, `InteractionUpdate_UpdateFailure_...`, `DirectHandleUpdate_ThresholdFailurePreservesDiagnosticOrderUntilDeferredTeardown`, `InteractionUpdate_ThresholdFailurePreservesDiagnosticOrderThroughThrowingExit` | `DirectHandleUpdate_ThresholdCrossingWaitsForOwningRuntimeUpdate`, `ScheduledThresholdFailure_PreservesDiagnosticEventOrderThroughThrowingExit`, `DirectThresholdFailure_...` | Direct and scheduled threshold-failure ordering is covered for both representations; string emits a distinct instance-threshold diagnostic, while integer emits the removal/definition-threshold sequence without that extra event. Handle and counter cleanup plus throwing teardown Exit are asserted. |
| Enter callback failures | `ScheduledInitialEnterFailure_...`, `DirectForcedTransitionTargetEnterFailure_...` | `FirstUpdate_InitialEnterFailure_...`, `DirectForcedTransitionTargetEnterFailure_...` | Covered for scheduled initial entry and direct forced target entry; initialization/reset entry have separate diagnostic-only behavior in integer tests |
| Transition-condition failures | `ScheduledTransitionGuardFailure_...` | `ManualConditionGuardFailure_...`, `ScheduledTransitionGuardFailure_...` | Covered as diagnostic-only; not counted as instance failures |
| Transition guard unregister/destroy plus throw | `TransitionGuard_DestroysDefinitionAndThrowsDuringUpdateExitsSourceOnceWithoutTransition` | `TransitionGuard_UnregistersAndThrowsDuringUpdateExitsSourceOnceWithoutTransition` | Covered for both runtimes: the guard destroys/unregisters its definition then throws; source exits once, target is not entered, handle/definition are removed, counters are cleared, and the original exception remains observable |
| Exit callback failures | `ScheduledAutomaticTransitionExitFailure_...`, `DirectForcedTransitionSourceExitFailure_...` | `ScheduledAutomaticTransitionExitFailure_...`, `DirectForcedTransitionSourceExitFailure_...` | Covered for transition exits |
| Teardown exit exceptions | `InstanceThresholdTeardown_RemovesRegisteredHandleWhenExitThrows`, `DefinitionTeardown_ContinuesDestroyingSiblingsWhenExitThrows` | `RemoveInstance_ExitFailureIsDiagnosticOnlyAndDoesNotPreventTeardown`, `Unregister_ContinuesDestroyingSiblingHandlesWhenExitThrows`, `ScheduledThresholdFailure_...`, `ScheduledStateTransition_SourceExitUnregistersAndThrowsDoesNotRepeatExitOrEnterTarget` | Covered for teardown continuation and cleanup; scheduled transition now explicitly verifies unregister plus throwing Exit does not repeat Exit or enter the target |
| Invalid-context recovery after callback failure | `ContextInvalidatedThenThrownByInitialEnter_SuspendsStringHandleUntilReentry`, `ContextInvalidatedThenThrownByUpdate_SuspendsStringHandleAndSkipsTransitions`, `ContextInvalidatedThenThrownByTransitionGuard_StopsStringTransitionEvaluation`, `ContextInvalidatedThenThrownByExit_RequiresStringHandleReentryBeforeResuming` | Four matching `ContextInvalidatedThenThrownBy...` tests | Four callback phases now have matching invalid-context-plus-throw recovery coverage; counter ownership and other diagnostic semantics remain representation-specific |
| Forced transition source/target failures | `DirectForcedTransitionTargetEnterFailure_...`, `DirectForcedTransitionSourceExitFailure_...` | Matching integer tests; `ResetFSMInstance_TargetEntryFailureDoesNotRepeatSourceExitOnRetry`, `ForcedTransition_SourceExitUnregistersAndThrowsDoesNotRepeatExitOrEnterTarget`, `ForcedTransition_TargetEnterUnregistersAndThrowsExitsCommittedTargetOnce` | Covered for the tested target-enter/source-exit paths. Integer reset retry verifies that a source state whose Exit completed is not exited a second time when the first target Enter throws. Forced transition source-Exit unregister-plus-throw verifies cleanup without repeating Exit or entering the target. Target-Enter unregister-plus-throw verifies the committed target exits exactly once, the original exception is preserved, and both callback-level and handle-wrapper diagnostics are emitted in order. |
| Direct reset target-entry failure | `ResetFSMInstance_TargetEntryFailure_PropagatesAndRemainsDiagnosticOnlyForStringRuntime` | `ResetFSMInstance_TargetEntryFailure_PropagatesAndRemainsDiagnosticOnly` | Covered; both preserve the original diagnostic exception and avoid instance-error accounting |

### Evidence boundary

This inventory is based on test names and assertions in the two files above, not on a newly executed test run. The exact-head .NET workflow is the execution evidence for the current commit. On `1b6dfdf9a73975902d5171b664b2b072be0e91b5`, the exact-head `build_test_and_package` job completed successfully: 586 passed, 0 failed, 0 skipped; build reported 0 warnings and 0 errors. On `7e93aa5b9abb917b8714f11d3b2d034811b16cb5`, the exact-head .NET workflow completed successfully: 587 passed, 0 failed, 0 skipped; build reported 0 warnings and 0 errors. On `97a518d6d3556a5dcef7f4b8be8d2acb7685e669`, the exact-head .NET workflow completed successfully: 588 passed, 0 failed, 0 skipped; build/test and documentation-generation jobs succeeded, and the permanent Sith Policy evaluation succeeded. This head includes `TransitionGuard_DestroysDefinitionAndThrowsDuringUpdateExitsSourceOnceWithoutTransition`, the string-backed counterpart to the integer guard unregister-plus-throw test. It verifies the guard destroys its own definition and then throws during `FsmApi.Interaction.Update`: the source exits exactly once, the target is never entered, the handle and definition are removed, counters are cleared, and the original exception is captured. The exact-head Documentation Pages workflow passed DocFX generation/validation and its exact-source .NET gate; final CiAi publication was skipped because the branch inventory remains 16 rather than exactly two. NuGet publication remained skipped. This head includes `TransitionGuard_UnregistersAndThrowsDuringUpdateExitsSourceOnceWithoutTransition` (test ID 61035), which verifies a transition guard that unregisters its definition and throws during `UpdateAll`: one diagnostic preserving the original exception, one source Exit, no target Enter, destroyed handle, removed definition, and cleared runtime error counters. The exact-head Documentation Pages workflow and Sith Policy workflow also completed successfully; Pages generation/validation succeeded, but publication remained gated by the 16-branch inventory, and no live deployment is claimed. This head includes `ForcedTransition_TargetEnterUnregistersAndThrowsExitsCommittedTargetOnce`, which verifies ordered callback-level and handle-wrapper diagnostics carrying the same original exception, one target Exit, and complete teardown. The exact-head Documentation Pages workflow completed DocFX generation, validation, and its .NET source-validation gate successfully. The final CiAi publication job was skipped because the live branch inventory contains 16 branches rather than exactly `development` and `master`; no live Pages deployment is claimed. NuGet publication was also skipped. In particular, the four invalid-context-plus-throw callback phases listed above now have paired string/integer regression coverage. The direct `ResetFSMInstance()` target-entry failure now has paired string/integer tests. Integer `Initialize()` remains a separate explicit entry operation with no string-backed equivalent; its test verifies propagation without an internal diagnostic event or runtime instance-error count. Do not infer that every callback/error combination or exact diagnostic ordering is covered: initialization/reset entry semantics, direct-versus-scheduled lifecycle traces outside the tested update/forced-transition paths, and teardown ordering combinations still require explicit source-backed assertions and exact-head execution evidence. This evidence boundary also includes `DirectForcedTransition_SourceExitDestroysDefinitionAndThrowsDoesNotRepeatExitOrEnterTarget` on exact head `9309365b5a76d9868d5e777ebdf8d2cd3a11d803`: the .NET 10 `build_test_and_package` job passed with 589 passed, 0 failed, 0 skipped, and build reported 0 warnings/0 errors; the Sith Policy workflow passed. The test verifies one source Exit, no target Enter, destroyed handle and definition, cleared handle/error counters, and the original exception in the callback diagnostic. The Pages workflow remains queued at the time of this ledger update; no Pages validation or deployment is claimed. NuGet publication was skipped; the workflow's package artifact is not a package release.


The integer-backed direct forced-transition source-Exit counterpart is now included on `development` at exact head `fc433ef31e5012bee4d6532616cd6f108175de7d`: `DirectForcedTransition_SourceExitUnregistersDefinitionAndThrowsDoesNotRepeatExitOrEnterTarget`. Exact-head .NET 10 workflow run `53243154277` passed: 590 passed, 0 failed, 0 skipped; the test/build job reported 0 warnings and 0 errors. Sith Policy workflow run `53243154263` passed. Documentation Pages workflow run `53243154510` passed DocFX generation/validation and its exact-source .NET gate; final publication was skipped because the branch inventory remains 16 rather than exactly `development` and `master`. NuGet publication was skipped. This test verifies re-entrant integer runtime unregistration during direct forced-transition source Exit: source Exit is not repeated, target Enter does not occur, the original exception is retained in the single callback diagnostic, the handle and definition are removed, and runtime handle/error-counter state is cleared. This adds a paired direct forced-transition source-Exit destroy/unregister-plus-throw case across string and integer representations; it does not close the broader parity matrix.

The string-backed direct-handle threshold counterpart is now included at exact source head `a8906d5c2f07e68f420cfda3e5b871dad6796b71`: `DirectHandleUpdate_ThresholdFailurePreservesDiagnosticOrderUntilDeferredTeardown`. Exact-head .NET 10 workflow run `53265073284` passed the test job with 591 passed, 0 failed, 0 skipped; build reported 0 warnings and 0 errors. The test clears the ordinary registration diagnostic, then verifies that direct `handle.Update()` immediately emits only the original Update-failure diagnostic and leaves the handle alive with its instance error count at threshold. Processing deferred modifications emits, in order, the instance-threshold diagnostic, failing-instance-removal diagnostic, definition-threshold diagnostic, and teardown Exit diagnostic retaining the original Exit exception. Final assertions verify destroyed handle, zero total handles, and empty instance/definition error counters. This is a direct-versus-deferred string-backed ordering case paired with the integer direct threshold test; it does not establish complete lifecycle or cross-runtime parity. Documentation Pages DocFX generation/validation passed for this head; the exact-source .NET gate is pending at the time of this ledger update. NuGet publication is skipped and no Pages publication is claimed.

The scheduled string-backed threshold counterpart is now included at `0f955ecffc72ea32928b6afec637a15dbe9e5835`: `InteractionUpdate_ThresholdFailurePreservesDiagnosticOrderThroughThrowingExit`. Exact-head .NET 10 workflow run `53266993599` passed with 592 passed, 0 failed, 0 skipped; build/test and documentation jobs completed successfully with 0 warnings and 0 errors. Sith Policy run `53266993593` passed. Documentation Pages run `53266993765` passed branch-inventory, DocFX generation/validation, and exact-source .NET gates; publication was skipped because the repository still has 16 branches rather than exactly `development` and `master`. NuGet publication was skipped. The test exercises the string scheduler's normal `Interaction.Update("Update")` boundary with both thresholds set to one and a throwing Update plus throwing teardown Exit. It asserts the five-event sequence (original Update exception, instance threshold, failing-instance removal, definition threshold, original Exit exception), then confirms handle destruction and empty instance/definition counters. Compared with the existing integer scheduled counterpart, this records the additional string-side instance-threshold diagnostic as an explicit representation difference. This is not a declaration that the full cross-runtime parity matrix is complete.

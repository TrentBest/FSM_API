<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# 07\. Robust Error Handling: Cascading Degradation System

FSM_API provides error reporting and configurable degradation thresholds to help applications contain and diagnose failures in scheduled FSM execution. These mechanisms improve resilience, but they are not a blanket guarantee that every exception is caught or that application state remains unaffected.

An exception may indicate a failure in user-provided state logic or transition evaluation. FSM_API reports scheduled instance-update failures and can shut down repeatedly failing instances; callers must still handle exceptions from direct API calls and consider the effects of partially completed application logic.

-----

## 📚 Table of Contents

[00. Introduction to FSM_API](00_Introduction.md)

[01. Core Concepts: Your Guide to FSM_API](01_Core_Concepts.md)

[03. Getting Started with C# ](03_Getting_Started_CSharp.md)

[04. FSMBuilder Deep Dive: Building Your FSMs](04_FSM_Builder_Deep_Dive.md)

[05. Understanding and Implementing Your Context (IStateContext)](05_Context_Implementation.md)

[06. FSMModifier Deep Dive: Modifying Your FSMs at Runtime](06_FSM_Modifier_Deep_Dive.md)

[07. Robust Error Handling: Cascading Degradation System](07_Error_Handling.md)

[08. Performance Tips & Best Practices](08_Performance_Tips.md)

[09. Common Use Cases & Examples](09_Common_Use_Cases.md)

[10. FSM_API for Non-Coders: A Big Picture Overview](10_Non_Coder_Overview.md)

[11. Frequently Asked Questions (FAQ)](11_FAQ.md)


-----

🧠 How It Works: The Four-Level System

The system operates on multiple levels to contain and report errors:

1. Scheduled Update Exception Handling

During the scheduled instance update, `FSMHandle.Update` catches exceptions thrown by `Definition.Step` (including state actions and transition evaluation) and reports them through the instance-error system. This does not mean every public API operation swallows exceptions: for example, `FSMHandle.TransitionTo` reports a transition failure and then rethrows it to the caller. Handle direct API calls according to their documented exception behavior.

2. Error Reporting

When an internal error occurs within the API, such as an exception in user code or an attempt to use an unregistered FSM, it triggers the FsmApi.Error.OnInternalApiError event. This event is your primary mechanism for receiving detailed error reports.

You can subscribe to this event to get real-time diagnostic notifications about non-FSM-specific internal errors, warnings, or significant API events. This allows you to integrate FSM errors with your application's logging or telemetry systems.

3. Instance Degradation (FUBAR'd Instances)

If an FSMHandle instance reports errors, the API increments a per-handle count in an internal dictionary. The implementation does not reset this count after a successful update; it remains until explicitly reset or the handle's count entry is removed during teardown. Therefore, the threshold is a cumulative count since the last reset—not necessarily a run of consecutive failures. When the threshold is reached, shutdown is enqueued for deferred processing.

    Instance Error Threshold: The FsmApi.Error.InstanceErrorThreshold property sets the number of reported instance errors required to enqueue shutdown. The count is cumulative until reset or cleanup. The default value is 5.

4. Definition Degradation (FUBAR'd Definitions)

If a fundamental flaw exists in an FSM Definition (the blueprint), it can cause repeated errors across multiple instances. The system tracks these occurrences. When a definition's error count reaches a certain threshold, the entire definition and all its remaining active instances are scheduled for complete destruction.

    Definition Error Threshold: The FsmApi.Error.DefinitionErrorThreshold property sets the number of times an FSM definition can cause an instance to be shut down due to errors before the entire definition is scheduled for destruction. The default value is 3.

The `IsValid` property within `IStateContext` is an execution gate. If `context.IsValid` returns false, the scheduler skips that handle while it remains registered; restoring validity allows processing to resume. Explicitly unregister or destroy the instance when it should be removed.

⚙️ Configuration and Control

As a developer, you have control over how sensitive the system is and can manually manage error counts.

Visualizing the threshold path

<a href="Visuals/Error_Threshold_Flow.svg" target="_blank"><img src="Visuals/Error_Threshold_Flow.svg" alt="Flow diagram of cumulative instance errors, deferred instance shutdown, definition error counting, definition-threshold destruction, and the different cleanup guarantees" width="100%" style="max-width: 100%; height: auto;"></a>

The diagram reflects the current implementation, including an important asymmetry: definition destruction uses `try/catch/finally` for its destruction attempt and count cleanup, while the instance-threshold callback does not wrap its full reporting-and-destruction path in an encompassing `try/finally`. Do not treat threshold handling as a guarantee that every exception is contained or every cleanup step always completes.

Adjusting Thresholds

You can modify the default thresholds to match the needs of your application. For example, in a critical system, you might set the InstanceErrorThreshold to 1 to immediately shut down a failing instance.
```csharp
// To change the InstanceErrorThreshold
FsmApi.Error.InstanceErrorThreshold = 2; // Enqueue shutdown when 2 errors have been counted

// To change the DefinitionErrorThreshold
FsmApi.Error.DefinitionErrorThreshold = 1; // Destroy the definition after just one instance fails
```

Manual Reset

The API provides methods to manually reset error counts for specific instances or definitions. This is useful for debugging and testing.

    FsmApi.Error.ResetInstanceErrorCount(FSMHandle handle): Removes the accumulated error count for a specific FSM instance; use this explicitly if your policy requires a fresh count after recovery.

    FsmApi.Error.ResetDefinitionErrorCount(string fsmDefinitionName): Resets the error count for a specific FSM definition.

    FsmApi.Error.Reset(): Clears all accumulated error counts for both FSM instances and definitions, providing a fresh state for the system.

Integer-backed runtime differences

The integer-backed runtime uses the same two threshold settings and reports diagnostics through `FsmApi.Error.OnInternalApiError`, but it keeps its counters inside each `FSMRuntime`. This is deliberately separate from the static string-backed error registry.

- `runtime.GetInstanceErrorCounts()` and `runtime.GetDefinitionErrorCounts()` return snapshots. Editing a returned dictionary does not change runtime state.
- `runtime.ResetInstanceErrorCount(handle)` and `runtime.ResetDefinitionErrorCount(fsmID)` clear individual counts. There is no global integer-runtime reset; each runtime owns its own accounting.
- When an integer handle's `Update()` path crosses its instance threshold, the runtime queues removal and increments that definition's failure count. Reaching the definition threshold queues unregistration.
- The integer runtime does not treat every public callback path identically: explicit `Initialize()` entry failures propagate without runtime instance accounting; `EvaluateConditions()` guard failures are diagnostic-only; and `TransitionTo()` target-`Enter` failures are counted by the owning runtime and then rethrown; source-`Exit` failures are diagnostic-only; paired forced-transition tests confirm target entry proceeds when the context remains valid and the instance counter is unchanged. `FirstUpdate_InitialEnterFailure_UsesRuntimeErrorAccounting` and `DirectForcedTransitionTargetEnterFailure_RecordsInstanceErrorAndWaitsForRuntimeCleanup` pin the first-update and direct-transition boundaries.
- Scheduled transition-guard failures are diagnostic-only in both runtimes: the failing candidate is skipped, the current state is retained, and no instance error count is added. The string scheduler isolates guard exceptions at the candidate boundary; the integer scheduler does so in its transition evaluator. The paired tests are `ScheduledTransitionGuardFailure_IsDiagnosticOnlyForStringRuntime` and `ScheduledTransitionGuardFailure_IsDiagnosticOnlyForIntegerRuntime`.
- An automatic transition's source-state `Exit` exception is likewise diagnostic-only. The transition is not committed, the handle stays on the source state, and the completed Exit bookkeeping leaves that state awaiting entry on a later update. The string scheduler catches this at the transition boundary rather than escalating it to instance-error accounting. See `ScheduledAutomaticTransitionExitFailure_IsDiagnosticOnlyForStringRuntime` and `ScheduledAutomaticTransitionExitFailure_IsDiagnosticOnlyForIntegerRuntime`.
- If a forced-transition target `Enter` fails in the integer runtime, the source state identity is restored but its completed `Exit` is remembered, preventing duplicate `Exit` during deferred teardown.
- The string runtime has corresponding coverage: a scheduled initial `Enter` failure is counted and cleaned up at the scheduler boundary, while a direct `TransitionTo()` failure is counted, rethrown, and cleaned up when the deferred queue is drained. See `ScheduledInitialEnterFailure_UsesStringInstanceErrorAccounting` and `DirectForcedTransitionTargetEnterFailure_UsesStringInstanceErrorAccounting`.
- Pending integer lifecycle changes are processed at the end of `runtime.Update()` / `runtime.UpdateAll()`. A direct `handle.Update()` can record the failure and queue cleanup, but cleanup waits until the owning runtime next processes its lifecycle boundary.
- Removing an integer handle clears its instance count; unregistering its definition clears its definition count. Resetting a counter does not cancel cleanup already queued.

The string-backed API differs: its getters expose live mutable dictionaries, `FsmApi.Error.Reset()` clears both string-backed registries, and threshold cleanup is queued through the string runtime's deferred-modification queue. These are observable contract differences, not interchangeable APIs.

For the full source-backed contract and current verification map, see [Error Accounting Contract](../Design/FSM_API/Error/Error.md). Neither runtime treats every direct API exception as an automatically swallowed update failure. In particular, direct lifecycle operations can report and rethrow, so callers must retain their own exception handling.

✅ Benefits for a Non-Coder

Even if you're not a coder, this system provides powerful benefits for your projects:

    Failure Containment: Scheduled instance-update failures are reported and repeatedly failing instances can be shut down, reducing the chance that one faulty FSM continues disrupting the system. This does not guarantee that the wider application cannot fail.

    Automatic Degradation: When configured error thresholds are reached, failing instances or definitions can be scheduled for shutdown/removal. This is lifecycle management, not a guarantee against every resource leak.

    Clear Diagnostics: FSM_API generates clear, structured error reports that your developers can use to quickly identify and fix issues. You can think of it as an automatic logbook for FSM failures.
    
-----

[➡️ Continue to: 08. Performance Tips & Best Practices](08_Performance_Tips.md)

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>

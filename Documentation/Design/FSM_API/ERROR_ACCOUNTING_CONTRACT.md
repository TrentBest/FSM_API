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
| Direct handle update | Error reporting schedules through the string deferred queue; cleanup waits for that queue to be drained by the owning API flow | Error reporting queues runtime-owned cleanup; direct `handle.Update()` does not itself drain the runtime queue. The next owning `Update`/`UpdateAll` provides that boundary. |

## Counter lifetime and cleanup

### String-backed

The instance counter is removed by the threshold cleanup action after the handle is destroyed. The definition counter is cleared by explicit `ResetDefinitionErrorCount`, the global `Reset`, or the definition-removal cleanup path. Global `FsmApi.Error.Reset()` clears both counter dictionaries but deliberately leaves the shared `InstanceErrorThreshold` and `DefinitionErrorThreshold` configuration unchanged. Because the public getters return live dictionaries, callers can mutate or clear internal accounting state; that mutability is observable behavior, not a read-only guarantee.

### Integer-backed

The instance and definition dictionaries belong to a specific `FSMRuntime`; two runtime instances do not share their accumulated counts even though they read the same static thresholds and report through the shared diagnostic event. Instance removal clears that handle's instance count. Definition unregister/replacement clears the corresponding definition count. Getter results are snapshots, so editing a returned dictionary does not edit runtime state. Reset methods affect only the selected key on that runtime.

A direct integer handle update can cross the threshold and mark the handle pending while it remains registered until the owning runtime reaches its mutation boundary. This is deliberate re-entrancy protection: the handle cannot safely tear itself down from inside its own update stack. Callers that invoke handle operations directly must still advance the owning runtime to drain queued lifecycle work.

## Current parity gaps and validation boundary

The following differences are real public/observable differences and must not be papered over by routing integer accounting through the string registry:

1. Static/global string counter ownership versus per-runtime integer ownership.
2. Live mutable string getter dictionaries versus integer snapshots.
3. String global reset versus integer per-key reset on a selected runtime.
4. Different deferred-cleanup owners and direct-handle cleanup timing.
5. String definition counters use names; integer counters use numeric IDs. Identity reuse and lifecycle reset semantics therefore require separate tests.

The integer error-accounting tests now cover runtime isolation, snapshot getters, direct-handle threshold timing, and a focused sibling-instance case proving that two distinct instance threshold crossings accumulate two definition failures without reaching a threshold of three. The string-backed regression `ErrorCountGetters_ExposeLiveMutableDictionaries_AndResetClearsThemInPlace` explicitly verifies that both getters return the same live dictionary instances, external mutations affect accounting state, and global reset clears those dictionaries in place. Exact-head .NET validation at [run #48250612353](https://github.com/TrentBest/FSM_API/actions/runs/48250612353) passed 527/527 tests with zero failures, skips, warnings, or errors. These focused tests do not yet establish the complete requested cross-representation fault-injection matrix across Enter, Update, Exit, transition condition, forced transition, invalid context, teardown exceptions, and multiple failing siblings in both representations. This document is a baseline contract, not an assertion that those acceptance criteria have all passed.

## Required next tests

- Inject failures independently at Enter, Update, Exit, transition-condition evaluation, forced transition, invalid-context handling, and teardown where the public operation supports the case.
- Run each applicable case through scheduler-driven and direct-handle paths; assert diagnostic order, counter value, pending state, actual removal, definition unregistration, and behavior of later updates.
- Extend the sibling-instance regression across both representations, including definition-threshold crossing, counter cleanup, and reset/teardown ordering.
- Extend the sibling-instance regression across both representations, including definition-threshold crossing, counter cleanup, and reset/teardown ordering.
- Verify per-handle and per-definition resets, global string reset, integer runtime isolation, and teardown cleanup even when Exit callbacks throw.
- Run the full suite on the exact development head and update traceability, evidence, readiness, and generated docs only from observed results.

No package identity or version change is implied. This contract does not authorize publication, deployment, or changes to `master`.

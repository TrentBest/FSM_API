<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# Tick boundaries, deferred work, and registry ownership

This implementation-focused chapter is part of the [FSM_API Theory learning path](README.md).

FSM_API has a useful deferred-mutation mechanism, but **a deferred queue is not a global lock**. Understanding that distinction matters when a host updates or disposes instances.

![Conceptual sequence diagram showing a processing-group tick followed by queued modifications, alongside immediate registry operations that must not race with the tick.](Visuals/Registry_Tick_Boundary.svg)

*Source-grounded conceptual diagram. It describes the implementation contract; it is not live telemetry and was authored as standalone SVG, not generated through GUI.SVG.*

## What an Update call guarantees

The public `Interaction.Update(processingGroup)` path calls `Internal.TickAll(processingGroup)` and then `Internal.ProcessDeferredModifications()`. This gives queued work a processing boundary after that group's tick.

It does **not** mean every structural operation is queued, and it does not synchronize arbitrary calls from other threads or overlapping ticks.

## Two paths, different timing

- **Queued mutation:** operations that explicitly use the deferred queue—such as the current `Interaction.MoveInstance` path—are applied when the queue is processed after the tick.
- **Immediate registry mutation:** creation inserts into the processing group's instance list immediately; `Interaction.DestroyInstance` calls the internal destroy path directly. Other lifecycle operations can also walk and alter registry structures immediately.

Because the registry contains mutable dictionaries and lists, callers must not allow immediate registry mutation to race with ticking or another registry mutation. The queue does not make unsynchronized access safe by itself.

## Lifecycle is a separate axis

`FSMHandle.IsValid` reflects `Context.IsValid`. Setting it false suspends scheduler processing while preserving registration; restoring validity can resume the same handle. Explicit `DestroyInstance` is a different operation: it removes and tears down the handle.

Do not use `IsValid` as proof that a handle is registered, destroyed, or safe to dispose. Do not treat deactivation as cleanup.

## Investigating an integration failure

When a consumer reports an exception during disposal:

1. Identify the exact call path and the thread that owns the update/tick.
2. Check whether disposal can overlap a tick, another destroy, or definition/group removal.
3. Trace every writer of the relevant registry list—not only the line that threw.
4. Build a deterministic regression test for the confirmed interleaving before changing synchronization semantics.

A stack trace is evidence of where a failure surfaced, not by itself proof of which competing operation caused it.

## Source references

- [`Interaction.Update` and `Interaction.MoveInstance`](https://github.com/TrentBest/FSM_API/blob/development/FSM_API/FSM_API.Interaction.cs)
- [`Internal.TickAll`, `Internal.ProcessDeferredModifications`, `Internal.QueueDeferredModification`, and `Internal.DestroyInstance`](https://github.com/TrentBest/FSM_API/blob/development/FSM_API/FSM_API.Internal.cs)
- [`Create.CreateInstance`](https://github.com/TrentBest/FSM_API/blob/development/FSM_API/FSM_API.Create.cs) (creation and registry insertion)
- [Handle validity and lifecycle](../../Design/FSM_API/FSM_API/FSMHandle/FSMHandle.md)
- [Renderer integration investigation](https://github.com/TrentBest/FSM_API/blob/development/RendererLLM.md)

The implementation and regression tests are authoritative. Revisit this document whenever the registry ownership or deferred-mutation contract changes.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>

## Integer-backed timing boundary (important distinction)

The queued `MoveInstance` description above refers to the **string-backed** runtime path. The integer runtime has its own FIFO structural-mutation queue, but its operation set and ownership model differ:

- During `Update` or `UpdateAll`, callback-originated `Register` (including replacement), `Unregister`, and `RemoveInstance` requests are queued and committed after the tick-start definition/handle snapshots have been processed.
- The currently executing handle is marked pending immediately when its own removal or matching definition replacement/unregistration is requested. It therefore stops the remainder of its current step while unrelated handles selected at tick start can finish.
- The queue remains active during teardown callbacks. Structural requests made by those callbacks join the FIFO and are drained before the runtime becomes externally mutable again.
- Nested updates on the same integer runtime are rejected. Operations called outside an update remain synchronous.
- Replacing a definition still tears down its existing handles; this is not handle-preserving replacement or rebinding. Integer `MoveInstance` is not implemented. The string API's move operation targets a compatible definition in another named group, while integer definition IDs are global direct indexes; a destination identity and compatibility contract must be designed before exposing a corresponding integer operation.

This boundary is not a global lock and does not make arbitrary cross-thread access safe. The focused registration-boundary regression is `FSMRuntime_LifecycleEdgeCase_Tests.Register_FromUpdateCallback_CommitsAtEndOfTickAndRunsOnNextTick`; exact-head .NET run [#47965195570](https://github.com/TrentBest/FSM_API/actions/runs/47965195570) passed 517/517 tests. See [the 2.0 public API contract](../../FSM_API_2.0.0_PUBLIC_API_CONTRACT.md), [API traceability](../../API_TRACEABILITY_2.0.0.md), and [the evidence ledger](../../FSM_API_2.0.0_EVIDENCE.md).

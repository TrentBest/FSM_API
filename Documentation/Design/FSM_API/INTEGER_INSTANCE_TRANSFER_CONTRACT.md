# Integer-backed instance transfer — source audit and design contract

**Status:** implemented on `development`; cohort movement is the intended scheduling model. No independent per-handle scheduler is planned by this contract.
**Reviewed against:** integer runtime, transfer tests, and the processing-group LOD design in [issue #21](https://github.com/TrentBest/FSM_API/issues/21).

## Decision: move instances between definition cohorts

FSM_API scheduling is intentionally definition/cohort based:

`FSM definition → processing group → definition ProcessRate → cohort of live instances`

A logical behavior may have several compatible definitions registered for different processing groups or levels of detail. Each definition owns its own cadence counter. Moving one live instance to another cohort means rebinding it to the destination definition; it does not require an independent cadence counter on the handle.

The earlier exploratory proposal for **per-handle scheduling-group reassignment while retaining the same definition** is superseded. The Renderer explicitly does not need a second per-instance scheduler. Do not implement a per-handle cadence override as Stage 2.

## Two representation-specific transfer surfaces

### String-backed

```csharp
FsmApi.Interaction.MoveInstance(FSMHandle instance, string processingGroup)
```

The string runtime finds the same-named definition in the requested processing group, validates that the current state name exists in the destination, moves the handle between instance buckets, and rebinds its definition/group references. The handle and caller-owned context survive. It does not replay source Exit or target Enter callbacks; existing lifecycle-entry bookkeeping is retained. The destination definition's process rate governs later scheduled updates.

### Integer-backed

```csharp
FSMRuntime.MoveInstance(
    FSMHandleInt handle,
    int targetFsmID,
    IReadOnlyDictionary<int, int> stateMapping)
```

The integer runtime requires an explicit destination definition and source-state-to-destination-state mapping. The current state must be mapped and the destination state must exist. Numeric ID equality alone is not semantic compatibility. The runtime validates the active state mapping; callers remain responsible for ensuring the destination definition's broader transition and behavior contract is appropriate for the instance.

A successful transfer preserves the same handle, handle ID, caller-owned context, and lifecycle-entry bookkeeping. It does not replay source Exit or target Enter callbacks. The destination definition's processing group and process rate govern subsequent scheduled updates, using that definition's existing cadence-counter phase. Handle-keyed instance diagnostics remain attached to the same handle; definition diagnostics remain associated with their respective definition IDs.

Callback-originated requests enter the existing FIFO structural-mutation queue. The target definition object is captured at acceptance and revalidated at commit. Unregister/removal and pending threshold teardown take precedence; a queued request can be accepted and later rejected if its prerequisites are no longer valid.

## Cohort scheduling invariants

- Process rate belongs to the definition, not an individual handle.
- Every definition has an independent cadence counter; updating another processing group does not consume that definition's cadence.
- Instances sharing a definition share its cohort cadence.
- Moving an instance changes its definition ownership and therefore its cohort, group, and cadence.
- A transfer uses the destination definition's current cadence phase; it does not reset or create a per-handle phase.
- No separate per-handle scheduler, per-handle cadence counter, or cadence override is introduced.
- The host serializes runtime interaction. The FIFO mutation queue specifies callback/tick ordering; it is not a cross-thread synchronization primitive.

## Acceptance evidence

The integer transfer regression suite covers explicit state mapping and identity preservation, missing/invalid mapping rejection, callback-boundary commit, no duplicate update, lifecycle-entry bookkeeping, destination cadence phase, unregister ordering, and threshold-unregistration precedence. Equivalent string/integer traces are compared only for behavior the public contract claims to share.

The runtime must continue to reject stale target definitions, invalid current-state mappings, and moves that would escape pending source/target threshold unregistration. A rejected transfer leaves the source handle and registration intact.

## Explicit non-goals

- Do not add a per-handle scheduler or per-handle cadence override.
- Do not infer semantic compatibility from matching numeric state IDs.
- Do not merge or port PR #42 wholesale; its compatibility check is insufficient.
- Do not change established string `MoveInstance` semantics as an implementation shortcut.
- Do not claim full string/integer interaction parity from transfer coverage alone.
- Do not imply thread safety.

## Source locations

- String public operation: `FSM_API/FSM_API.Interaction.cs` — `Interaction.MoveInstance`.
- String transfer commit: `FSM_API/FSM_API.Internal.cs` — `Internal.MoveInstance`.
- Integer runtime transfer and cohort selection: `FSM_API/IntegerBacked/FSMRuntime.cs`.
- Integer definition group/cadence properties: `FSM_API/IntegerBacked/FSM.cs`.
- Integer handle identity and definition reference: `FSM_API/IntegerBacked/FSMHandle.cs`.
- Integer transfer regressions: `Tests/IntegerBacked/FSMRuntime_InstanceTransfer_Tests.cs`.
- Broader correctness and compatibility contract: [issue #37](https://github.com/TrentBest/FSM_API/issues/37).
- Diagnostic parity contract: [issue #61](https://github.com/TrentBest/FSM_API/issues/61).
- Cohort/LOD design decision: [issue #21](https://github.com/TrentBest/FSM_API/issues/21).

## Exact-head implementation evidence — 2026-12-09

The integer definition-transfer implementation and tests are on `development`. The cadence-phase regression at [commit 8024cf6](https://github.com/TrentBest/FSM_API/commit/8024cf64426a783bd6214454c7eaf36adc592faa) passed [.NET workflow #48225984271](https://github.com/TrentBest/FSM_API/actions/runs/48225984271): 524/524 tests. The later threshold-unregistration precedence regression passed [.NET workflow #48227165725](https://github.com/TrentBest/FSM_API/actions/runs/48227165725): 525/525 tests. The subsequent sibling diagnostic regression passed [#48247003293](https://github.com/TrentBest/FSM_API/actions/runs/48247003293): 526/526 tests. The string live-getter contract regression passed [#48250612353](https://github.com/TrentBest/FSM_API/actions/runs/48250612353): 527/527 tests, zero failures/skips/warnings/errors.

The Control Room remains a browser teaching experience, not proof of live .NET execution. Pages artifact validation is not deployment. The public route remains unverified until an authorized deployment and independent route observation exist. No package publication or `master` change is implied.

# Integer-backed instance transfer — source audit and design gate

**Status:** investigation recorded; no integer transfer API is claimed or implemented by this note.  
**Reviewed against:** `development` at `94c881907570cece672f427ed4ae1ab01c546f69`.

## Why a direct port is unsafe

The string-backed public surface exposes:

```csharp
FsmApi.Interaction.MoveInstance(FSMHandle instance, string processingGroup)
```

Its implementation queues a deferred operation. At the commit boundary it:

1. Locates the source bucket from the handle's current processing group and definition name.
2. Locates a target bucket with the same definition name in the requested processing group.
3. Requires the target definition to contain the handle's current state name.
4. Removes the handle from the source bucket and adds it to the target bucket.
5. Rebinds `handle.Definition` and `handle.ProcessingGroup` to the target definition/group.

The handle and caller-owned context survive. The move does not call an explicit state migration hook or replay the target state's Enter callback. The target definition's process-rate/cadence configuration governs subsequent scheduled updates.

The integer-backed runtime has a materially different ownership model:

- `FSMRuntime` owns one definition slot per `FSM_ID`.
- `FSM.ProcessingGroupID` and `FSM.ProcessRate` are definition properties.
- `_processCounters` is indexed by definition ID.
- `FSMHandleInt` derives its FSM identity from its readonly definition reference; it has no independent processing-group property.
- `Update(groupId)` selects definitions by their `ProcessingGroupID`, then updates handles whose `FSM_ID` matches that definition.

Consequently, moving only an integer handle between groups is not representable in the current model. Reassigning a definition's group would move every instance of that definition and alter its cadence cohort. Rebinding a handle to another definition is a definition/state migration, not a simple group move.

## Required design decisions before implementation

1. **Operation identity:** decide whether the integer operation is a per-handle transfer to another registered definition, or whether the runtime should gain truly per-handle scheduling-group ownership. Do not call these equivalent designs.
2. **State compatibility:** never infer semantic equivalence from equal numeric state IDs. If transferring between definitions, require an explicit source-state to target-state mapping (or a separately designed caller-asserted compatibility contract).
3. **Lifecycle:** specify whether transfer invokes source Exit, target Enter, neither, or a dedicated migration callback. The string implementation currently preserves entry bookkeeping and does not replay Enter; that behavior must be explicitly assessed rather than accidentally copied.
4. **Scheduling:** specify which definition's process rate/counter governs the handle after transfer, and whether its existing cadence phase is inherited or starts fresh.
5. **Boundary ordering:** define FIFO behavior when transfer is requested alongside unregister/re-register, removal, threshold teardown, or multiple transfers in one update. Define the result if the target disappears before commit.
6. **Failure surface:** distinguish synchronous validation errors from deferred commit diagnostics; rejected transfers must leave the source registration and handle state intact.
7. **Identity and ownership:** define whether the same handle object and context survive, and ensure runtime membership, error-counter ownership, and handle IDs remain coherent.

## Minimum acceptance tests

- Compatible transfer preserves the specified handle/context identity and produces the documented lifecycle trace.
- Missing target and incompatible/unmapped current state leave the source untouched.
- Explicit state mapping is applied exactly once; equal numeric IDs without a mapping do not silently pass as compatible.
- Target process-rate cadence and phase match the chosen contract.
- Transfer during callbacks commits at the documented boundary and never updates one handle twice in one tick.
- Transfer combined with unregister, replacement, removal, threshold teardown, and repeated transfer requests has deterministic FIFO outcomes.
- Direct and scheduler-driven operations expose the documented validation/diagnostic behavior.
- Equivalent string/integer traces are compared where the contract claims parity; intentional differences are listed in the public API contract and traceability matrix.

## Decision gate

Do not port PR #42's integer `MoveInstance` candidate wholesale. Its same-numeric-state check is not a sufficient compatibility guarantee, and its transfer semantics must be reconciled with the current definition-owned scheduler and cadence model.

The next implementation step is to choose the ownership model and lifecycle contract above, then implement the smallest coherent change on `development` with trace-based tests. Until then, integer instance transfer remains an explicit parity gap under [FSM_API 2.0.0 correctness and compatibility](https://github.com/TrentBest/FSM_API/issues/37).

## Source locations

- String public operation: `FSM_API/FSM_API.Interaction.cs` — `Interaction.MoveInstance`.
- String transfer commit: `FSM_API/FSM_API.Internal.cs` — `Internal.MoveInstance`.
- Integer definition ownership and scheduler: `FSM_API/IntegerBacked/FSMRuntime.cs`.
- Integer definition group/cadence properties: `FSM_API/IntegerBacked/FSM.cs`.
- Integer handle identity: `FSM_API/IntegerBacked/FSMHandle.cs`.
- String transfer regression tests: `Tests/Interaction/FSM_API_Interaction_MoveInstance_Tests.cs`.

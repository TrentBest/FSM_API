# Integer-backed instance transfer — source audit and design contract

**Status:** design decision recorded; integer definition transfer and per-handle scheduling reassignment remain unimplemented.  
**Reviewed against:** current `development` source following the two-operation design review.

## Decision

There are two different operations. They must not be collapsed into one overload or given the same name merely because both affect where an instance is processed.

1. **Definition transfer** changes which registered FSM definition owns a live instance. It changes the behavior blueprint. This is the integer-backed counterpart to the established string-backed `MoveInstance(FSMHandle, string processingGroup)` behavior.
2. **Per-handle scheduling reassignment** changes the processing group/cadence for one handle without changing its definition or state machine. This is a distinct capability and requires per-handle scheduler ownership.

The established string API contract must not be silently changed to accommodate the integer model.

## Source-backed baseline

The string-backed public operation is:

```csharp
FsmApi.Interaction.MoveInstance(FSMHandle instance, string processingGroup)
```

Its deferred commit locates a target definition with the same definition name in the requested processing group, requires the current state name to exist in that target, moves the handle between instance buckets, and rebinds its definition and processing-group references. The handle and caller-owned context survive. It does not replay the target state's Enter callback or invoke a dedicated migration hook; existing entry bookkeeping is retained. The target definition's process-rate/cadence governs subsequent scheduled updates.

The integer runtime currently has a different ownership model:

- `FSMRuntime` owns one definition slot per `FSM_ID`.
- `FSM.ProcessingGroupID` and `FSM.ProcessRate` are definition properties.
- `_processCounters` are indexed by definition ID.
- At the pre-Stage-1 audit, `FSMHandleInt` obtained its FSM identity through a readonly definition reference. Stage 1 now permits runtime-controlled definition rebinding; it still has no independent per-handle scheduling-group property.
- `Update(groupId)` selects definitions by their group, then updates handles associated with each definition.

Therefore a definition transfer and a scheduling reassignment require different models and different acceptance criteria.

## Stage 1 — integer definition transfer

Implement the integer counterpart to the existing string definition transfer without weakening its contract.

- Identify the destination definition explicitly; do not infer it from a group alone if that would be ambiguous.
- Require an explicit source-state to destination-state mapping. Equal numeric state IDs do not establish semantic equivalence.
- Preserve handle and caller-owned context identity when the transfer is accepted.
- Define and test how runtime membership, definition ownership, handle IDs, error accounting, and pending state are rebound.
- Match the established string lifecycle behavior initially: do not implicitly replay Exit/Enter callbacks. Preserve entry bookkeeping unless a separately reviewed breaking contract deliberately changes this.
- After transfer, the destination definition's processing group and process rate govern scheduled updates. Specify whether cadence phase is inherited or reset; make the choice deterministic and testable.
- Commit callback-originated transfers through the existing FIFO structural-mutation boundary. A rejected transfer must leave the source registration and handle state intact.

This is a definition migration, not a per-handle scheduling-only move.

## Stage 2 — per-handle scheduling reassignment

Treat this as a separate future capability.

- The handle retains its definition, current state, lifecycle bookkeeping, and context.
- Scheduling-group membership and cadence ownership become per-handle rather than being inferred solely from the definition.
- Define per-handle cadence counters and arrival-phase behavior.
- Do not replay lifecycle callbacks for a pure scheduling reassignment.
- Preserve the one-update-per-tick guarantee and deterministic FIFO mutation ordering.
- Keep error-accounting ownership independent from scheduler counters.

Do not implement Stage 2 as an undocumented side effect of Stage 1.

## Shared ordering and failure contract

For both operations, specify and test:
- FIFO ordering with unregister, definition replacement, explicit removal, threshold teardown, and repeated transfer/reassignment requests.
- Removal or unregistration precedence over stale queued requests.
- Target removal/replacement before commit.
- No duplicate update within a tick and no re-entrant update of the same runtime.
- Deterministic validation and deferred-diagnostic behavior.
- Stable handle/context identity where the operation promises preservation.

## Minimum acceptance tests

### Stage 1
- Explicit compatible mapping transfers to the intended destination definition exactly once.
- Missing target, missing mapping, invalid mapping, and unmapped current state leave the source intact.
- Equal numeric state IDs without an explicit mapping do not silently pass.
- Handle/context identity, entry bookkeeping, lifecycle trace, error-accounting ownership, and destination cadence match the documented contract.
- Callback-originated transfer commits at the documented boundary.
- Ordering against unregister, replacement, removal, threshold teardown, and repeated requests is deterministic.
- Equivalent string/integer traces are compared only for behavior the public contract claims to share.

### Stage 2
- A single handle changes scheduling group while retaining its definition and state.
- Sibling handles of the same definition remain in their original scheduling cohort.
- Per-handle cadence phase follows the selected arrival policy.
- No lifecycle callbacks are replayed.
- FIFO ordering, removal precedence, and one-update-per-tick behavior hold under callback-originated requests.

## Explicit non-goals

- Do not merge or port PR #42 wholesale. Its same-numeric-state compatibility check is insufficient.
- Do not change the established string `MoveInstance` semantics as an implementation shortcut.
- Do not claim full string/integer interaction parity from this work alone.
- Do not imply thread safety; the structural queue defines callback/tick ordering, not cross-thread synchronization.

## Source locations

- String public operation: `FSM_API/FSM_API.Interaction.cs` — `Interaction.MoveInstance`.
- String transfer commit: `FSM_API/FSM_API.Internal.cs` — `Internal.MoveInstance`.
- Integer definition ownership and scheduler: `FSM_API/IntegerBacked/FSMRuntime.cs`.
- Integer definition group/cadence properties: `FSM_API/IntegerBacked/FSM.cs`.
- Integer handle identity: `FSM_API/IntegerBacked/FSMHandle.cs`.
- String transfer regression tests: `Tests/Interaction/FSM_API_Interaction_MoveInstance_Tests.cs`.

## Implementation gate

Stage 1 is the next runtime slice. Before coding, inspect the current facade and mutation-queue conventions, then implement the smallest coherent integer definition-rebind model and trace-based tests. Stage 2 remains separate until its per-handle scheduler model is designed. Issue [#37](https://github.com/TrentBest/FSM_API/issues/37) tracks the broader 2.0 correctness and compatibility contract; [#61](https://github.com/TrentBest/FSM_API/issues/61) tracks diagnostic parity.

## Stage 1 implementation checkpoint — 2026-12-09

The first integer definition-transfer slice is now implemented on `development`.

- Runtime API: `FSMRuntime.MoveInstance(FSMHandleInt, int targetFsmID, IReadOnlyDictionary<int,int> stateMapping)`.
- Native integer facade: `IntegerBacked.FsmApi.Interaction.MoveInstance`.
- Concise facade: `FSM_API.FsmApi.Interact.MoveInstance` overload for `FSMHandleInt`.
- The current source state must have an explicit mapping to a state present in the target definition. Missing mappings and missing destination states reject the operation without changing the source handle.
- The target definition object is captured when a request is accepted. If that definition is removed/replaced before queued commit, the request is rejected rather than silently targeting a different definition reusing the same integer ID.
- Callback-originated requests join the existing FIFO structural-mutation queue. Earlier unregister/removal wins; the queued move becomes a no-op for a handle already removed. A successful queued request reports acceptance, not guaranteed commit.
- Handle ID and context identity survive. The handle's definition and current state identity change. Existing `HasEnteredCurrentState` / exit bookkeeping is preserved; no source Exit or target Enter callback is replayed by transfer.
- The target definition's processing group and process rate govern later scheduled updates. Its existing definition-level cadence counter phase is used; it is not reset by transfer. Per-handle scheduling reassignment is not implemented.
- Handle-keyed instance error counts remain associated with the same handle. Definition-level error counters remain keyed to their respective definition IDs and are not migrated.

Initial regression coverage is in `Tests/IntegerBacked/FSMRuntime_InstanceTransfer_Tests.cs`: explicit state mapping and identity preservation, missing mapping, missing destination state, callback-boundary commit/no double update/entry-bookkeeping preservation, and unregister-before-move ordering. The exact-head .NET run must complete before these tests are counted as passing.

Stage 2 remains separate and unimplemented: per-handle scheduling-group reassignment with independent per-handle cadence ownership.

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

# FSM_API 2.0.0 — Public API and Documentation Contract

**Status:** `FsmApi` is the authoritative public entry-point type in `TheSingularityWorkshop.FSM_API`. The concise `FSM_API.FsmApi` consumer facade is also available and forwards to the same runtime. The original `FSM_API` implementation type has been renamed; the repository, package ID, and established namespaces remain unchanged. Integer-backed Error parity, full string/integer behavioral parity, and CI verification remain release gates.

## 1. Consumer-facing entry point

The concise 2.0.0 namespace is `FSM_API`. Consumers may import it once:

```csharp
using FSM_API;
```

The concise `FSM_API.FsmApi` facade exposes four modules:

- `FsmApi.Create` — define FSMs, compile definitions, and create instances.
- `FsmApi.Interact` — update, inspect, perform the exposed string-backed definition mutations, move string-backed instances between same-named definitions, explicitly transfer integer-backed instances to a mapped destination definition, and explicitly destroy supported definitions/instances. Per-handle scheduling-group reassignment is not implemented.
- `FsmApi.Transfer` — explicitly convert definitions between the independent string-backed and integer-backed representations.
- `FsmApi.Error` — configure error policy and observe/report diagnostics.

The canonical creation call is:

```csharp
using FSM_API;

var builder = FsmApi.Create.CreateFiniteStateMachine(
    "Door",
    processRate: 1,
    processingGroup: "Update");
```

The desired public shape is intentionally not `FSM_API.Create...`. `FSM_API` is the namespace; `FsmApi` is the stable, readable API type. In the established `TheSingularityWorkshop.FSM_API` namespace, the runtime interaction module is `Interaction`; the concise facade exposes it as `Interact`.

## 2. Module responsibilities

### Create

Owns the construction boundary:
- FSM definition builders and validation.
- Definition registration and lookup needed during creation.
- String-authored definition compilation.
- Deterministic name-to-ID mapping and reverse diagnostic mapping.
- Creation of live handles bound to caller-owned contexts.
- Handle construction preserves the caller-supplied context validity value. When `IsValid` is false, the handle remains registered but skips computation; setting it true later allows the same live handle to resume.
- Explicit identity and compatibility validation.

Creation must not silently start host scheduling. The host remains responsible for deciding when interaction/update work occurs.

### Interact

Owns the runtime interaction boundary. The concise `FSM_API.FsmApi.Interact` facade currently exposes:
- String-backed processing-group updates, instance movement, runtime state/transition mutation, definition and instance lookup, group removal, and explicit definition/instance destruction.
- Integer-backed processing-group update, update-all, definition lookup/presence, unregister, instance lookup, explicit instance destruction, and definition transfer via `MoveInstance(FSMHandleInt, int targetFsmID, IReadOnlyDictionary<int,int> stateMapping)`.

The concise facade does **not** currently expose a general explicit-transition request, reset, pause/resume, or integer-backed equivalents for the other string-only mutation and group-management methods. Integer `MoveInstance` is a definition-cohort transfer: it requires an explicit current-state mapping, preserves handle/context identity and lifecycle-entry bookkeeping, and uses the target definition's processing group/rate and existing cadence phase. Callback-originated transfers commit at the FIFO end-of-tick boundary. A separate per-handle scheduler or cadence override is intentionally not part of the cohort model; the Renderer LOD design uses compatible definitions as scheduling cohorts (see [issue #21](https://github.com/TrentBest/FSM_API/issues/21)). Do not infer broader parity from the module name. The exact current member inventory and evidence gaps are maintained in [API_TRACEABILITY_2.0.0.md](API_TRACEABILITY_2.0.0.md).

String and integer parity is a separate release gate, not a claim that the current facade already offers identical feature sets. For capabilities implemented in both representations, tests must compare observable behavior; for capabilities present in only one representation, record the intentional difference or implement the missing capability before claiming parity. Representation may change lookup/storage mechanics; it must not silently change callback order, transition precedence, entry timing, invalidation, exception handling, or destruction semantics.

### Error

Owns the diagnostic and error-policy boundary:
- Shared internal API diagnostics and subscriptions for runtime failures.
- String-backed instance- and definition-level error accounting. The concise facade's string counter getters return the live mutable backing dictionaries, not snapshots; `Reset()` clears only string-backed counters.
- Integer-backed instance- and definition-level error accounting. The concise facade's integer counter getters return copies; it exposes per-instance and per-definition resets, but no global integer-counter reset.
- Both runtimes use the same configured instance and definition threshold values, but counters remain representation-specific and threshold cleanup is scheduled differently: the string runtime uses its deferred-modification queue, while the integer runtime processes pending lifecycle changes at the end of its update call.
- Threshold configuration is shared, not independently configurable per representation. The concise facade does not expose a public integer-specific error-injection operation.
- Error context sufficient to identify the definition, instance, state, processing group, and callback phase, subject to the details available from each representation.
- Deterministic behavior when callbacks both invalidate/destroy an instance and throw.
- Full threshold-policy and exception-path parity remains a tracked 2.0 release gate.

**Observed integer error-accounting behavior (development; not a parity claim):**

- Both representations read the shared `InstanceErrorThreshold` and `DefinitionErrorThreshold` settings (defaults: 5 and 3). Instance counts are cumulative until reset or teardown; successful updates do not reset them. A definition count advances when an instance is removed after reaching its instance threshold.
- Integer counts belong to an individual `FSMRuntime`. Its getters return defensive snapshots; callers cannot mutate internal counters through a returned dictionary. Per-handle and per-definition resets are available, but there is no global integer-counter reset.
- An integer handle's `Update()` reports callback failures to its owning runtime and swallows the callback exception. `TransitionTo()` reports the failure and rethrows it. If either direct call crosses the instance threshold, the handle is marked pending; the owning runtime processes pending removal/unregistration at the end of its next `Update` or `UpdateAll`.
- Manual transition-guard exceptions are isolated as internal diagnostics and do not increment the handle's instance counter. Forced-transition target-entry failures reached through `ResetFSMInstance()` are reported and propagated but do not currently enter the runtime's instance counter. Direct `Initialize()` entry failures currently propagate without internal diagnostic or instance accounting.
- Teardown `Exit` failures are reported as internal diagnostics; integer runtime removal still completes. These paths are covered as current-behavior characterization in `Tests/IntegerBacked/FSMRuntime_ErrorAccounting_Tests.cs` and tracked in [issue #61](https://github.com/TrentBest/FSM_API/issues/61).

The string-backed API retains its own static counter dictionaries, live mutable getter results, global `Reset()`, and deferred-modification cleanup. Do not describe these surfaces as equivalent to the integer runtime until the issue #61 contract and fault-injection matrix are deliberately resolved.

An invalid context is an execution eligibility gate, not an implicit destruction request. Error policy may explicitly schedule shutdown; validity alone must not.

## 3. String and integer parity is a first-class release gate

2.0.0 is not complete merely because an integer-backed implementation exists. Every supported capability in the string API must have an equivalent integer-backed capability, or a documented intentional difference.

Parity evidence must compare observable traces/results, including:
- definition creation and validation;
- initial state and callback timing;
- ordinary and Any-State transition selection and precedence;
- Enter, Update, Exit ordering;
- manual, event-driven, and scheduled execution;
- process rates and processing groups;

### Process-rate cadence

`ProcessRate` counts host-driven update calls in the definition's processing group; it is not wall-clock time:

- `-1`: process on every update of that processing group.
- `0`: do not process on automatic group updates; use manual/event-driven execution.
- Positive `N`: process on every `N`th update call for that group (`2` runs on every second group update; `3` on every third).

Each definition maintains an independent cadence counter. Updating another processing group does not consume this definition's cadence. The regression suite compares `-1`, `0`, `2`, and independent `2`/`3` counters across string and integer execution.
- invalidation, suspension, resumption, and explicit destruction;
- mutation during callbacks and deferred operations;
- errors, exceptions, thresholds, and diagnostics;
- identity, lookup, and state-name reconstruction.

Tests should use equivalent inputs and assert equivalent traces. A test that merely proves both implementations do not throw is insufficient.

## 3A. Integer definition transfer

The integer runtime exposes `MoveInstance(FSMHandleInt, int targetFsmID, IReadOnlyDictionary<int,int> stateMapping)`. The mapping must contain the handle's current source-state ID and point to a state present in the target definition. Numeric ID equality alone is not compatibility. A rejected mapping leaves the source handle unchanged.

A successful transfer preserves the same handle, handle ID, caller-owned context, and current lifecycle-entry bookkeeping. It does not replay source Exit or target Enter callbacks. The target definition's processing group, process rate, and existing definition-level cadence phase govern later scheduled updates. Instance error counts remain attached to the handle; definition error counts remain keyed by definition ID. Callback-originated requests are FIFO-queued and revalidate the captured target definition at commit. A successful return during an update means accepted into the queue; a later stale-target or invalid-state rejection is reported through the diagnostic channel.

This is **definition-cohort transfer**. Process rate and cadence belong to the definition; a handle moves between cohorts by transferring to the destination definition. No separate per-handle scheduler or cadence override is intended. The established string-backed `MoveInstance(FSMHandle, string)` behavior is unchanged.

Implementation and acceptance matrix: [INTEGER_INSTANCE_TRANSFER_CONTRACT.md](Design/FSM_API/INTEGER_INSTANCE_TRANSFER_CONTRACT.md). The initial transfer regression suite passed at development commit [8024cf6](https://github.com/TrentBest/FSM_API/commit/8024cf64426a783bd6214454c7eaf36adc592faa): [workflow #48225984271](https://github.com/TrentBest/FSM_API/actions/runs/48225984271) reported 523 passed, 0 failed, 0 skipped on .NET 10, with configured library target-framework builds succeeding. Documentation generation was still running at the time of this update.

## 4. Integer definition replacement and live-instance identity

`FSMRuntime.Register(definition)` replaces an existing definition when the supplied `FSM_ID` is already registered. Replacement is deliberately **destructive**, not an in-place rebind:

- Every live handle attached to the previous definition is detached from the runtime and destroyed.
- Each old live instance receives its normal teardown/`Exit` lifecycle once; the old handle becomes unregistered and cannot be resumed by the replacement.
- The replacement definition is installed under the same integer ID and its process-rate counter is reset.
- Callers that need the new definition must create new instances explicitly. Runtime-local handle identity is never silently reused, and the runtime does not infer a state mapping between old and new definitions.

When `Register` is called from an update or lifecycle callback, the replacement request joins the runtime's FIFO structural-mutation queue. The currently executing handle is marked pending destruction immediately, but other handles selected in the tick-start snapshot may finish their current update. The replacement and teardown are committed at the end-of-tick boundary; newly created replacement instances first execute on a later update. This is a single-threaded callback reentrancy guarantee, **not** a cross-thread synchronization guarantee.

This policy avoids carrying a live state ID into a different definition where that ID could mean something else. A future state-preserving migration API would need an explicit mapping and separate compatibility contract; `Register` does not provide one.

Implementation: `FSM_API/IntegerBacked/FSMRuntime.cs` (`Register`, `RegisterNow`, `RemoveDefinitionInstances`, `ProcessPendingLifecycleChanges`). Regression coverage: `Tests/IntegerBacked/FSMRuntime_ReplacementLifecycle_Tests.cs`.

## 5. Identity contract

- Authored names remain available for readable construction, diagnostics, and tooling.
- Integer identifiers used for execution must be deterministic within their declared identity scope.
- The integer-backed runtime uses direct-indexed arrays and supports FSM definition IDs and state IDs from `0` through `FSM.MaximumSupportedArrayIndex` (`1,048,575`), inclusive. IDs outside that range are rejected before capacity growth; sparse IDs inside the range remain supported. This is a resource-safety boundary, not a recommendation to allocate every slot.
- `GetHashCode()` is not a persistent identity or cross-process identifier.
- The contract must distinguish runtime-local IDs from IDs intended for serialization, storage, or wire protocols.
- Forward and reverse mappings must be explicit, immutable to consumers, and versioned wherever persisted data depends on them.
- Integer hot paths must not repeatedly fall back to string hashing or lookup to simulate integer execution.

## 6. Documentation quality gate — Workshop standard

Existing documentation is treated as a substantial first draft, not as finished 2.0 documentation. The 2.0 documentation pass must raise it to a coherent, implementation-linked reference system:

1. **Conceptual model:** explain the domain, invariants, ownership, lifecycle, and why the architecture is shaped this way.
2. **Public API reference:** document every public type/member, parameters, defaults, exceptions, side effects, and examples.
3. **Implementation correspondence:** connect concepts to source files, tests, and executable examples. Claims must be traceable to implementation.
4. **Learning progression:** provide a deliberate path from first FSM to advanced lifecycle, identity, mutation, diagnostics, and performance.
5. **Operational truth:** explain host scheduling, thread-safety boundaries, deferred mutation, error policy, and failure modes without overstating guarantees.
6. **Visual explanation:** use purposeful diagrams and living SVGs that expose relationships and behavior, not decoration.
7. **Validation:** examples compile; links resolve; generated API docs match source; no stale 1.x claims are presented as 2.0 behavior.
8. **Maintenance:** documentation has an owner, update triggers, version scope, and a clear distinction between implemented, planned, and experimental behavior.

The standard is unusually high by design: documentation should function as a precise learning environment and an auditable companion to the implementation, not merely a collection of prose pages.

## 7. Progress accounting

The development graphic groups work by Create, Interact, and Error, while the overall percentage also accounts for cross-cutting parity, identity, verification, performance, documentation, and release governance.

A workstream earns completion only from committed implementation and relevant evidence. Documentation earns credit for accuracy, completeness, executable examples, source correspondence, and learning quality—not page count. Integer-backed parity earns credit only where the matching string capability is implemented and tested.

The overall score is a weighted engineering estimate, not code coverage or a release date. Reassess weights when the agreed 2.0.0 scope changes, record the reason, and update the README and SVG together. 100% means the release gates are evidenced and ready for owner review. It never authorizes publication by itself.

## 8. Compatibility and migration

The published 1.x package remains a separate compatibility line. Its namespace and call sites must not be silently rewritten in examples that claim to target 1.0.13. The 2.0 documentation must label version-specific examples clearly and provide a migration guide from the 1.x surface to the additive `FSM_API` namespace facade. The concise facade returns runtime types in the established namespace. Consumers using both namespaces can alias the concise entry point to keep it unambiguous. The intended call shape is:

```csharp
using FsmApi = FSM_API.FsmApi;
using TheSingularityWorkshop.FSM_API;
```

```csharp
FsmApi.Create.CreateFiniteStateMachine();
FsmApi.Interact.Update("Update");
```

No package publication, merge to `master`, or release is authorized by this contract.

A transfer cannot escape a source definition whose error threshold has already scheduled unregistration, and it cannot target a definition already pending threshold unregistration. This guard accounts for the integer runtime's separate threshold-teardown queue in addition to FIFO structural mutations. See the transfer contract and its threshold-ordering regression.

## Threshold-ordering exact-head validation — 2026-12-09

The threshold-teardown precedence guard and its regression are validated at implementation checkpoint [de0f910](https://github.com/TrentBest/FSM_API/commit/de0f91047ef44870791f066a008dcca35da6cefe). Exact-head [.NET workflow #48227165725](https://github.com/TrentBest/FSM_API/actions/runs/48227165725) passed **525/525 tests**, 0 failed, 0 skipped; the configured library target-framework build succeeded with 0 warnings/errors. This supersedes the prior 524-test result.

The Control Room Pages artifact at [workflow #48227125334](https://github.com/TrentBest/FSM_API/actions/runs/48227125334), source revision `8610ec4b478a5e1dd02b9e502c1ee4bc507b1795`, passed the deployment contract, browser behavior, source-link, DocFX, provenance, and Jazz Hands checks. Its deploy/publication jobs were skipped. The browser transfer station is a teaching model; no live Pages deployment or NuGet publication is claimed.
## Integer handle definition-member compatibility note — 2026-12-09

Stage 1 requires runtime-controlled rebinding of an integer handle's definition. Accordingly, the integer handle's public `Definition` member changed from a `public readonly` field to a public property with an internal setter. Ordinary source reads (`handle.Definition`) remain the same, but the member-kind change is a binary compatibility break for assemblies compiled against the earlier field. This is intentional for the unreleased development line and must be called out in the eventual 2.0 migration notes; do not publish the current 1.0.13 package metadata as if it were a compatible binary replacement. No package version was changed and no package was published.

# FSM_API living visuals

These diagrams are generated from semantic GUI trees by **GUI.SVG**, the SVG adapter in [TheSingularityWorkshop.GUI](https://github.com/TrentBest/TheSingularityWorkshop.GUI). FSM_API owns the behavior contract; GUI Core owns the semantic scene; GUI.SVG renders the scene as SVG. The output is a documentation artifact, not a second runtime or an authoritative execution clock. The representation diagram explains architecture and explicit conversion; it is not a sign-off that string and integer behavior is fully equivalent.

## Generated visual set

| Artifact | What it teaches | Evidence boundary |
| --- | --- | --- |
| `fsm-api-ownership.svg` | Host, caller-owned context, definition, handle, and API responsibilities | Ownership contract and public API |
| `fsm-api-lifecycle.svg` | First eligible entry, update, condition evaluation, exit, next-update entry, suspension, and explicit destruction | Runtime lifecycle tests and handle implementation |
| `fsm-api-representations.svg` | Independent string/integer registries and explicit definition transfer | Public API contract, facade, and compiler |
| `fsm-api-add-state.svg` | A proposed state becomes part of a definition while existing states remain | FSM modifier implementation and tests |
| `fsm-api-state-transition.svg` | A selected transition exits the old state; destination entry is deferred to a later eligible update | Lifecycle implementation and tests |
| `fsm-api-process-rate.svg` | Host update calls drive definition-level cadence: `-1`/`1` every call, `0` no automatic tick, and `N` every Nth call | `FSMBuilder`, `FsmApi.Internal.TickAll`, process-rate regression tests |
| `fsm-api-error-threshold.svg` | Threshold escalation queues cleanup before synchronous reporting; teardown continues through subscriber and exit-callback failures | Error API, deferred queue, teardown implementation, and error/interaction regression tests |

## Diagram gallery

### Ownership and responsibility

![FSM_API ownership boundaries](fsm-api-ownership.svg)

### Lifecycle and transition timing

![FSM_API lifecycle and deferred destination entry](fsm-api-lifecycle.svg)

### Independent runtime representations

![String-backed and integer-backed runtimes with explicit definition transfer](fsm-api-representations.svg)

## Animated storyboards

### Add a state

![Animated storyboard: a proposed state resolves into a solid definition member while the existing state remains](fsm-api-add-state.svg)

### Execute a transition

![Animated storyboard: the selected edge is traversed, exit runs, and destination entry is deferred](fsm-api-state-transition.svg)

### Process-rate scheduling

![Animated storyboard: the host advances one timeline while three definitions follow every-call, manual-only, and every-third-call policies](fsm-api-process-rate.svg)

### Error threshold and fail-safe cleanup

![Animated storyboard: threshold cleanup is queued, diagnostics are delivered, teardown continues through callback failures, and collected failures are surfaced after the queue drains](fsm-api-error-threshold.svg)

These are conceptual teaching sequences. They do not execute the .NET runtime, report live telemetry, or measure elapsed runtime. Static SVG attributes remain meaningful when animation is unsupported or reduced-motion settings suppress it.

## Reproducible generation

The generator is `FsmApiVisuals.csproj`, `Program.cs`, and `VisualSequences.cs` in this directory. `VisualSequences.WriteAll` produces the add-state, transition, process-rate, and error-threshold storyboards. It uses `GuiBuilder` from GUI Core and `SvgGuiRenderer` from GUI.SVG; it does not hand-author SVG XML.

The workflow checks out [GUI source commit `b4268c8db4e69908fb0b876f081aa323497d00d3`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/commit/b4268c8db4e69908fb0b876f081aa323497d00d3), then runs:

```bash
dotnet run --project Documentation/Visuals/FsmApiVisuals.csproj --configuration Release
```

Changing the pinned GUI commit is a dependency change. Review the SVG adapter contract, regenerate all diagrams, and inspect the generated output before changing the pin.

## Review rule

Every visual must name the implementation contract and tests it explains. Do not add a diagram for a behavior that has not been verified on the target branch. In particular, tick-atomic definition replacement is intentionally not illustrated here until its implementation and regression tests are integrated and validated on the same branch.

![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg)

# FSM_API visual coverage map

This page is the working inventory for making the documentation explain behavior visually—not just decorate prose. It records which important concepts already have a visual, what kind of claim the visual makes, and where the next useful gap appears.

**Interpretation rule:** unless a visual explicitly says otherwise, authored SVG animation is a conceptual teaching model, not a live connection to an executing FSM_API instance. Source code and tests remain authoritative for exact runtime behavior.

## Current coverage

The new [GUI.SVG living visual set](../../Visuals/README.md) adds source-generated ownership, lifecycle, representation, and animated teaching diagrams. These are conceptual explanations, not runtime telemetry.


| Concept | Visual | What it teaches | Evidence / boundary |
|---|---|---|---|
| Ownership boundaries | [GUI.SVG ownership](../../Visuals/fsm-api-ownership.svg) | Host clock, caller-owned context, definition, and live handle responsibilities. | Architecture explanation; the application retains its context and update loop. |
| Lifecycle timing | [GUI.SVG lifecycle](../../Visuals/fsm-api-lifecycle.svg) | First eligible entry, update, guard, exit, next-update entry, suspension, and explicit destruction. | Source-backed teaching model; not live runtime telemetry. |
| String/integer representations | [GUI.SVG representations](../../Visuals/fsm-api-representations.svg) | Independent registries and explicit definition transfer. | Architecture only; not a claim of complete behavioral parity. |
| Add a state | [Animated add-state storyboard](../../Visuals/fsm-api-add-state.svg) | A proposed state resolves into the definition while existing state remains. | Generated with GUI.SVG; validate against modifier tests when the implementation changes. |
| Execute a transition | [Animated transition storyboard](../../Visuals/fsm-api-state-transition.svg) | Exit belongs to the old state; destination entry occurs on the next eligible update. | Generated with GUI.SVG; lifecycle tests define the exact contract. |
| Recognize state-driven behavior in everyday life | [Everyday state model](../../User%20Guide/Theory/Visuals/Everyday_State_Model.svg) | A door moves through named phases under triggers. | Conceptual example; not a physical door controller or safety design. |
| Reusable definition, live instance, application context | [FSM_API architecture](../../User%20Guide/Visuals/FSM_API_Architecture.svg) | One blueprint can be instantiated repeatedly; each instance has its own current state and interacts with application-owned context. | Conceptual animation; see the core concepts and executable examples. |
| State lifecycle and transition timing | [State lifecycle](../../User%20Guide/Visuals/State_Lifecycle.svg) | Entry, update, condition evaluation, exit, and next-tick entry. | Must remain aligned with the lifecycle implementation and tests. |
| Guard versus action | [Guard and action](../../User%20Guide/Visuals/Guard_vs_Action.svg) | A transition condition returns a decision; state actions perform effects. | Conditions should not be used for side effects. |
| Processing groups and process rates | [Processing groups and rates](../../User%20Guide/Visuals/Processing_Groups_And_Rates.svg) · [Animated host cadence](../../Visuals/fsm-api-process-rate.svg) | Host-driven group ticks, per-definition cadence, and the meaning of rate 0, -1/1, and N. | The host owns the clock; names such as `FixedUpdate` have no special timing in core. The animated sequence is a conceptual call-count model, not a clock or benchmark. |
| Error thresholds and cleanup | [Animated fail-safe cleanup](../../Visuals/fsm-api-error-threshold.svg) · historical `../../User Guide/Visuals/Error_Threshold_Flow.svg` | Threshold scheduling, synchronous diagnostics, deferred teardown, callback-failure handling, counter cleanup, and queue draining. | The new GUI.SVG storyboard is conceptual; error/interaction regression tests define the exact contract. The older static diagram is superseded. |
| Moore versus Mealy output models | [Moore and Mealy](../../User%20Guide/Theory/Visuals/Mealy_vs_Moore.svg) | State-associated versus transition-associated output. | Theory comparison; FSM_API has no dedicated transition-output callback. |
| Combining behavior dimensions | [Behavior separation](../../User%20Guide/Theory/Visuals/Behavioral_Separation.svg) | A flat machine can multiply combinations; independent machines can separate concerns. | Separate handles do not imply parallel threads or automatic coordination. |
| Choosing an approach | [Behavior-model decision guide](../../User%20Guide/Theory/Visuals/Choosing_A_Behavior_Model.svg) | When to consider an FSM, composed FSMs, controllers, behavior trees, or planners. | Heuristic, not a strict taxonomy; approaches can be combined. |
| Tick boundaries and registry ownership | [Registry tick boundary](../../User%20Guide/Theory/Visuals/Registry_Tick_Boundary.svg) | Why mutation timing and tick ownership matter. | Conceptual animation; check implementation before inferring edge-case guarantees. |
| Handle validity | [Handle validity](../../User%20Guide/Visuals/FSMHandle_Validity.svg) | Invalid context suspends updates without itself unregistering the handle. | Must agree with the lifecycle docs and tests. |
| Handle lifecycle | [Handle lifecycle](../../User%20Guide/Visuals/FSMHandle_Lifecycle.svg) | Instance/handle lifecycle at a conceptual level. | Keep explicit destruction distinct from temporary invalidity. |
| State removal fallback | [State removal fallback](../../User%20Guide/Visuals/State_Removal_Fallback.svg) | Uses a valid requested fallback, otherwise returns affected handles to the initial state. | Regression tests cover valid and missing fallback names; the default state must be designed as a recovery path. |
| Modifier staging and application | [Modifier staging and application](../../User%20Guide/Visuals/Modifier_Staging_And_Application.svg) | Shows when fluent modifier edits take effect and the source-defined application order. | Ordered operations are not an atomic transaction; don't imply rollback guarantees. |
| String/integer runtime boundary | [GUI.SVG runtime representations](../../Visuals/fsm-api-representations.svg) · [Integer backing status](Integer_Backing_Progress.md) | Two independent registries and explicit definition transfer. | Integer-backed execution is integrated on development; full behavioral and diagnostic parity remains open. |
| API versus integrations | [API vs. integrations](../../User%20Guide/Visuals/API_vs_Integrations.png) | Core responsibilities versus host-specific adapters. | Keep engine-specific types out of core. |
| State context and application data | [Context relationship](../../User%20Guide/Visuals/FSM_Context_Relationship.png) | The machine uses application-owned context rather than owning domain data. | Context validity affects whether an instance is eligible to update. |
| Simple two-state example | [Light switch FSM](../../User%20Guide/Visuals/Light_Switch_FSM.svg) | States, conditions, and a small transition cycle. | Teaching example, not runtime telemetry. |
| Traffic-light example | [Traffic-light FSM](../../User%20Guide/Theory/Visuals/TrafficLightFSM.svg) | A familiar cycle with named states and transition timing. | Timing assumptions should be stated separately from the state diagram. |

## Next candidates to evaluate

These are candidates, not promises to create graphics for every row. A visual is worth adding only if it explains something better than prose or executable examples.

1. **Deferred runtime modification timing:** the staging/apply boundary and operation order are now visualized. Consider a separate tick-boundary visual only if a distinct, source-verified behavior remains unclear.
2. **Disposal and ownership:** show what explicit destruction/unregistration does versus invalid-context suspension.
3. **Performance and integer backing:** show current string-backed lookup versus the isolated integer runtime only where measurements and implementation details support the comparison.
4. **A source-backed, runnable walkthrough:** prefer an executable example or test-backed view over another diagram when it can prove the same concept more directly.

## Visual acceptance checklist

Before calling a concept covered, verify:

- The title, alternative text, labels, and surrounding prose make the intended concept clear.
- The relative path resolves and DocFX includes the visual in the generated artifact.
- Any animation is explicitly described as conceptual unless it is genuinely driven by runtime data.
- Reduced-motion preferences are respected for animated SVGs where applicable.
- The visual matches the source, API contract, and tests; edge cases and guarantees are not invented.
- The visual adds explanatory value and does not simply duplicate another diagram.
- Related table-of-contents links and next/previous links point to the intended documents.

---

<p align="center">
  <a href="https://github.com/TrentBest/WebPage/tree/development/TheSingularityWorkshop/wwwroot/Images" aria-label="The Singularity Workshop living avatar">
    <img src="https://raw.githubusercontent.com/TrentBest/WebPage/development/TheSingularityWorkshop/wwwroot/Images/TheSingularityWorkshopLivingAvatar.svg" alt="The Singularity Workshop living avatar — a digital vortex converging on its central eye" width="112" />
  </a><br />
  <strong>The Singularity Workshop</strong><br />
  <em>If a picture is worth a thousand words, what is a living picture worth?</em><br />
  <a href="https://github.com/TrentBest">GitHub</a> · <a href="https://www.patreon.com/TheSingularityWorkshop">Support the Workshop</a>
</p>

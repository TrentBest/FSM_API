<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# 04. FSMBuilder Deep Dive: Building Your FSMs

> The `FSMBuilder` is your primary tool for **designing and configuring the blueprint** for your Finite State Machines. It provides a fluent, step-by-step approach to define complex state behaviors and transitions.

Think of the `FSMBuilder` as a specialized workshop where you craft the detailed plans for how your FSM will operate. You'll use it to:

* **Name** your FSM blueprint.
* Define all its possible **states** and what happens when entering, updating, or exiting them.
* Establish the **transitions** (rules) for moving between these states.
* Set its **initial state** where instances will begin.
* Configure its **default update frequency** and **processing group**.

Once built, this **FSM Definition** can be used to create many live FSM instances.

> **2.0 namespace note:** The concise facade is `FSM_API.FsmApi`. In complete C# examples, alias it with `using FsmApi = FSM_API.FsmApi;` and import `TheSingularityWorkshop.FSM_API` for runtime types such as `IStateContext`.

---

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


---

## ✨ What is a Fluent API?

The `FSMBuilder` is designed with a **fluent API** pattern, meaning most of its methods return the builder instance itself. This allows you to **chain method calls** together, creating highly readable and declarative code that describes your FSM step-by-step.

**C# Example:**
```csharp
FsmApi.Create.CreateFiniteStateMachine("MyPlayerFSM")
    .State("Idle", onUpdate: ctx => Console.WriteLine("Player is idling..."))
    .State("Walking", onUpdate: ctx => Console.WriteLine("Player is walking..."))
    .WithInitialState("Idle")
    .Transition("Idle", "Walking", ctx => /* player moves */ true)
    .Transition("Walking", "Idle", ctx => /* player stops */ false)
    .BuildDefinition();
```

Each call adds to the FSM's structure in a logical, flowing manner.

-----

## 🏁 Starting the Build: `FsmApi.Create.CreateFiniteStateMachine()`

You begin defining any FSM blueprint by calling `FsmApi.Create.CreateFiniteStateMachine()`. This factory method returns an `FSMBuilder` instance, ready for your configuration.

**C\# Example:**

```csharp
var fsmBuilder = FsmApi.Create.CreateFiniteStateMachine(
    fsmName: "EnemyAI",
    processRate: 1, // Optional: default update frequency for instances of this FSM
    processingGroup: "AI" // Optional: default processing group for instances
);
```

### Parameters:

  * `fsmName` (string): **Required.** The definition name within its processing group. This is how you'll retrieve and create instances of this specific FSM later. If the same name already exists in that group, building the new definition replaces that definition in place.
  * `processRate` (int, optional): Sets the **definition-level scheduling cadence** shared by all instances of this definition.
      * `processRate = 0` (default): No automatic group ticks. For manual/event-driven processing, call `FSMHandle.Update()` for a full step or `FSMHandle.EvaluateConditions()` to evaluate transitions.
      * `processRate = -1`: Participates on every call to update its processing group.
      * `processRate = 1`: Participates on every call to update its processing group (same cadence as `-1`).
      * `processRate = N` (where N > 1): Participates on every Nth call to update its processing group (e.g., `processRate = 2` means every other group update call).
      * Values below `-1` are reported through `OnInternalApiError` and coerced to `0`.
  * `processingGroup` (string, optional): Assigns a **default processing group** name for instances created from this definition. Processing groups (e.g., "Update", "FixedUpdate", "AI\_Logic") allow you to organize and update multiple FSMs together from a single `FsmApi.Interaction.Update("GroupName")` call.
      * Default: `Update`. The host application decides when to tick this group, for example from its own update loop or an explicit C# loop.

-----

## 🟢 Defining States: `.State()`

The `.State()` method is where you define a distinct **mode or phase** for your FSM and specify the actions that occur while in that state.

**C\# Example:**

```csharp
builder.State("Patrol",
    onEnter: ctx => ((EnemyContext)ctx).StartPatrolAnimation(),
    onUpdate: ctx => ((EnemyContext)ctx).ExecutePatrolLogic(),
    onExit: ctx => ((EnemyContext)ctx).StopPatrolAnimation()
);
```

### Parameters:

  * `stateName` (string): **Required.** A unique name for this state within the FSM definition (e.g., "Idle", "Attacking", "Door\_Open").
  * `onEnter` (Action\<IStateContext\>, optional): A delegate/lambda that executes **once** when the FSM **enters** this state. Ideal for one-time setup (e.g., starting an animation, playing a sound, initializing variables).
  * `onUpdate` (Action\<IStateContext\>, optional): A delegate/lambda that executes **repeatedly** for as long as the FSM **remains** in this state. The frequency depends on the FSM's `processRate` and its processing group's update cycle. Use for continuous actions (e.g., movement, checking conditions over time).
  * `onExit` (Action\<IStateContext\>, optional): A delegate/lambda that executes **once** when the FSM **exits** this state to transition to another. Useful for cleanup (e.g., stopping animations, resetting values, triggering final actions).

### Context Parameter (`ctx` or `context`)

Notice the `ctx` (or `context`) parameter in state actions. This is your **`IStateContext`** implementation, usually a plain C# object that exposes the application-owned data and operations the state needs. FSM_API core does not require a Unity `MonoBehaviour` or another engine-specific base class.

**C\# Example:**

```csharp
.State("ChargingAttack",
    onEnter: context => {
        var enemy = (EnemyContext)context; // Cast to your specific context type
        enemy.PlayChargingSound();
        enemy.TargetPlayer();
    },
    onUpdate: context => {
        var enemy = (EnemyContext)context;
        enemy.IncreaseCharge();
        if (enemy.IsChargeMaxed()) { /* Trigger transition */ }
    }
)
```

-----

## ↩️ Setting the Start Point: `.WithInitialState()`

This method designates the **starting state** for any new `FSMHandle` instance created from this FSM definition.

**C\# Example:**

```csharp
builder.WithInitialState("Idle");
```

### Parameters:

  * `stateName` (string): The name of the state that instances of this FSM definition should begin in.
      * **Important:** This state must already be defined using the `.State()` method before calling `WithInitialState()`.

-----

## ➡️ Defining Transitions: `.Transition()`

The `.Transition()` method establishes a **directional rule** for moving from a specific "source" state to a "destination" state, based on a given condition.

**C\# Example:**

```csharp
builder.Transition("Idle", "Walking", ctx => ((PlayerContext)ctx).HasMovementInput);
```

<a href="Visuals/Guard_vs_Action.svg" target="_blank"><img src="Visuals/Guard_vs_Action.svg" alt="Diagram separating context data, pure transition guard evaluation, transition selection, and state actions, including false-condition and timing paths" width="100%" style="max-width: 100%; height: auto;"></a>

Keep the condition focused on returning a decision. Put effects such as changing application data, starting an animation, or sending a notification in the appropriate state action or explicit application logic—not inside the guard.

### Parameters:

  * `fromStateName` (string): The name of the state from which the transition originates (the "source").
  * `toStateName` (string): The name of the state to which the FSM will move (the "destination").
  * `condition` (Func\<IStateContext, bool\>): A delegate/lambda that returns `true` if the transition should occur, and `false` otherwise. This is your rule for moving between states.
      * The `condition` is checked during the `onUpdate` phase of the current state.
      * If multiple transitions from the current state become true simultaneously, **the order in which they were defined in the `FSMBuilder` determines priority.** The first true condition found will trigger its transition.

**Example with multiple conditions:**

```csharp
builder
    .State("Chasing", ...)
    .State("Attacking", ...)
    .State("Fleeing", ...)
    .Transition("Chasing", "Attacking", ctx => ((EnemyContext)ctx).IsInAttackRange()) // Checked first
    .Transition("Chasing", "Fleeing", ctx => ((EnemyContext)ctx).HealthIsLow())      // Checked second
    .Transition("Chasing", "Idle", ctx => ((EnemyContext)ctx).TargetLost());         // Checked third
```

-----

## 🌍 Global Transitions: `.AnyTransition()`

`AnyTransition()` defines a special type of transition that can occur **from any state** within the FSM to a specified destination state, provided its condition is met. These are often used for "interrupt" or "emergency" behaviors.

**C\# Example:**

```csharp
builder.AnyTransition("Dead", ctx => ((CharacterContext)ctx).CurrentHealth <= 0);
```

### Parameters:

  * `toStateName` (string): The name of the state to which the FSM will move.
  * `condition` (Func\<IStateContext, bool\>): A delegate/lambda that returns `true` if the global transition should occur.

### Important Considerations for `AnyTransition()`:

  * **Priority:** `AnyTransition()` conditions are evaluated **before** specific `Transition()` conditions from the current state. This makes them ideal for critical, high-priority state changes (e.g., "If health drops to zero, immediately go to 'Dead' state, regardless of what I was doing.").
  * **Order:** If multiple `AnyTransition()` conditions are true, their order of definition in the `FSMBuilder` determines priority.

-----

## ⏱ Controlling Update Rate: `.WithProcessRate()`

While `FsmApi.Create.CreateFiniteStateMachine()` allows you to set an initial `processRate`, you can also define or override it explicitly using `WithProcessRate()`. This method sets the definition-level cadence shared by every instance created from this FSM definition. It controls how often `onUpdate` methods and automatic transition checks run when the host updates the definition's processing group.

The default is `processRate: 0`, which disables automatic group ticks. Choose `-1` for every host update call or a positive N to participate every Nth call.

<a href="Visuals/Processing_Groups_And_Rates.svg" target="_blank"><img src="Visuals/Processing_Groups_And_Rates.svg" alt="Diagram showing host-driven processing-group ticks and how ProcessRate values 1, N greater than 1, and 0 affect automatic updates" width="100%" style="max-width: 100%; height: auto;"></a>

**C\# Example:**

```csharp
builder.WithProcessRate(5); // This definition participates on every fifth call to update its processing group.
```

### Parameters:

  * `processRate` (int): Controls automatic processing-group ticks; the host controls when each `Interaction.Update(processingGroup)` call occurs.
      * `-1`: Process on every update call.
      * `0`: Skip automatic group ticks. Use explicit stepping or interaction/event APIs when evaluation should be controlled directly.
      * `1`: Process on every update call.
      * `N` (where N > 1): Process every Nth update call for that group. This is a count of calls, not a duration in milliseconds or wall-clock time.
      * Values below `-1` are reported through `OnInternalApiError` and coerced to `0` by the factory, builder, and registration boundary.

-----

## 🏷 Naming Your FSM Blueprint: `.WithName()`

If you didn't provide a name in `FsmApi.Create.CreateFiniteStateMachine()`, or if you wish to change the FSM definition's name before building it, use `WithName()`.

**C\# Example:**

```csharp
FsmApi.Create.CreateFiniteStateMachine()
    .WithName("DynamicEnemyBehavior") // Setting the FSM's name
    .State(...)
    .BuildDefinition();
```

### Parameters:

  * `fsmName` (string): The unique name for this FSM definition.

-----

## ⚙️ Assigning a Processing Group: `.WithProcessingGroup()`

This method assigns the **default processing group** for all `FSMHandle` instances created from this FSM definition. Processing groups are critical for organizing and updating your FSMs efficiently, especially in environments with distinct update loops (like application-defined update loops).

**C\# Example:**

```csharp
builder.WithProcessingGroup("GameLogic"); // Instances will default to the "GameLogic" group
```

### Parameters:

  * `groupName` (string): The name of the processing group (e.g., "Gameplay", "UIA", "Physics").

### How the host drives processing groups

FSM_API core does not create engine-specific `Update`, `FixedUpdate`, or `LateUpdate` loops. The host chooses when to call `FsmApi.Interaction.Update(processingGroup)` and which named group to tick. Names such as `Gameplay`, `UI`, or `Physics` are conventions chosen by the application; a name like `FixedUpdate` has no special engine timing semantics inside the core library. See [Getting Started with FSM_API in pure C#](03_Getting_Started_CSharp.md) for a host-neutral example.

-----

## 🚀 Finalizing the Blueprint: `BuildDefinition()` and `Build()`

Calling `BuildDefinition()` registers the FSM definition with FSM_API. It does not return a definition object, and it does not make the definition immutable: the registered definition can be changed later through the runtime modification API.

```csharp
FsmApi.Create.CreateFiniteStateMachine("PlayerFSM")
    .State("Idle", onEnter: null, onUpdate: null, onExit: null)
    .BuildDefinition();
```

`Build()` is a concise alias for `BuildDefinition()`. A parameterless `FSMBuilder` uses the default name `UnNamedFSM`:

```csharp
new FSMBuilder().Build();
```

An empty builder is allowed. That example registers an unnamed definition with zero states and zero transitions. It is inert—not a failure. Similarly, `FsmApi.Create.CreateFiniteStateMachine("Works", -1, "Update").BuildDefinition();` registers an empty definition that participates on every call to update the `Update` processing group. An FSM with no states has no state behavior to execute; when a populated FSM needs recovery, design its initial state deliberately.

### What the build call does

- **Registers:** makes the definition available by name for later instance creation.
- **Uses an initial state:** if states exist and no initial state was specified, the first added state becomes the initial state.
- **Allows empty definitions:** with no states or transitions, the registered definition remains inert.
- **Supports later modification:** the registered blueprint can be modified at runtime; do not treat it as immutable.

-----

## 🧩 Summary of `FSMBuilder` Methods

| Method                  | Purpose                                                                                                                                                                                                                          |
| :---------------------- | :--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `State(...)`            | Defines a named state and its `onEnter`, `onUpdate`, and `onExit` actions.                                                                                                                                                   |
| `WithInitialState(...)` | Sets the default starting state for any new FSM instance created from this blueprint.                                                                                                                                          |
| `Transition(...)`       | Defines a conditional rule for moving from a specific source state to a specific destination state. Order matters for priority.                                                                                                |
| `AnyTransition(...)`    | Defines a global conditional rule for moving from *any* state to a specific destination state. These have higher priority than regular transitions.                                                                          |
| `WithProcessRate(...)`  | Sets the default update frequency (`onUpdate` calls and transition checks) for instances of this FSM definition. (e.g., every tick, every N ticks, or only when manually stepped).                                          |
| `WithName(...)`         | Assigns the unique identifier for this FSM definition blueprint.                                                                                                                                                             |
| `WithProcessingGroup(...)` | Assigns the default processing group for instances of this FSM definition, controlling when they are collectively updated by `FsmApi.Interaction.Update("GroupName")`.                                                                 |
| `BuildDefinition()`     | Registers the FSM definition. May be used with a populated or empty builder.                                                                                                                                                |
| `Build()`               | Alias for `BuildDefinition()`; useful for the parameterless `new FSMBuilder().Build()` empty-definition pattern.                                                                                                           |

`FSMBuilder` is your FSM factory — design once, reuse everywhere, and rapidly iterate on your state-driven behaviors.

-----

[➡️ Continue to: 05. Understanding and Implementing Your Context (IStateContext)](05_Context_Implementation.md)

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>

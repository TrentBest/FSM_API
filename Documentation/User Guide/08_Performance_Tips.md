<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# 08\. Performance Tips & Best Practices

> FSM\_API is designed to keep runtime overhead small and support large collections of state machines. Actual throughput depends on the host loop, transition workload, context implementation, and target runtime; use reproducible benchmarks for capacity claims. This guide focuses on practices that make those costs visible and controllable.

> **Performance evidence:** The archived `InitialBenchmark.md` is a historical workload observation, not a reproducible 2.0 benchmark. Do not use it as a current capacity or speed guarantee. The 2.0 release benchmark suite must record the exact commit, .NET 10 runtime, OS, hardware, build configuration, workload, warmup, measurement protocol, allocations, and GC data.

FSM\_API's host-driven model makes scheduling explicit: the host decides when a processing group is updated, while each definition controls how often it participates in those calls. Avoid treating an update-call count as a wall-clock guarantee.

> **2.0 namespace note:** The concise facade is `FSM_API.FsmApi`. In complete C# examples, alias it with `using FsmApi = global::FSM_API.FsmApi;` and import `TheSingularityWorkshop.FSM_API` for runtime types such as `IStateContext`.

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

## 🚀 General Principles for High Performance FSMs

### 1\. **Keep `onUpdate` Actions Lean**

The `onUpdate` delegates for states are executed every time the FSM "ticks" (based on its `processRate`). Heavy computations, excessive allocations, or frequent complex queries within `onUpdate` can quickly become a bottleneck, especially with many active FSM instances.

  * **Avoid:** Large data traversals, complex pathfinding (unless batched or optimized), or real-time physics calculations in `onUpdate` if they can be done less frequently.
  * **Prefer:** Simple checks, state variable updates, or calling optimized methods on your context.
  * **Delegate Heavy Work:** If a complex operation is needed, consider:
      * **Batching:** Collect data over several frames and process it less frequently.
      * **Asynchronous Operations:** Use coroutines (host-specific) or `async/await` (C\#) for non-blocking operations.
      * **Dedicated Systems:** Offload to manager classes or specialized systems.

### 2\. **Optimize Transition Conditions**

Transition conditions (`Func<IStateContext, bool>`) are evaluated frequently, often every tick. Just like `onUpdate`, keep these conditions as cheap as possible.

  * **Avoid:** Expensive Raycasts, `FindObjectOfType`, LINQ queries over large collections, or complex string manipulations.
  * **Prefer:** Simple property checks, boolean flags, or cached values.
  * **Order Matters:** Define your transitions from most likely/cheapest to least likely/most expensive. FSM\_API checks conditions in the order they are defined. If an early condition is met, subsequent conditions for that tick are skipped.

### 3. **Smart Use of `processRate`**

`processRate` is a **definition-level scheduling policy** shared by every instance of that definition in its processing group. It controls how often the definition participates in calls to `FsmApi.Interact.Update(processingGroup)`; it is not a per-handle setting and it is not a duration in milliseconds.

  * **`processRate = 0` (default):** No automatic group ticks. The host must explicitly evaluate the instance through the interaction API when it wants event-driven/manual processing.
  * **`processRate = -1`:** Process on every call to `FsmApi.Interact.Update(processingGroup)`. The host still controls when those calls happen.
  * **`processRate = 1`:** Process on every first update call; this has the same cadence as `-1`, but uses the positive-rate counter path.
  * **`processRate = N` (N > 1):** Process on every Nth call to update the group. For example, `processRate: 5` processes on the fifth, tenth, fifteenth, and subsequent fifth calls. If the host calls the group once per frame, that is every fifth frame.
  * **Values below `-1`:** The factory, builder, and registration boundary report the invalid value through `OnInternalApiError` and coerce it to `0`.

The cadence is counted per processing-group update call. If the host updates a group at 20 Hz, `processRate: 5` runs at 4 Hz; if the host updates it at 60 Hz, the same setting runs at 12 Hz.

![Animated process-rate storyboard showing the host clock and three definition-level scheduling policies](../Visuals/fsm-api-process-rate.svg)

There is no public per-instance `SetProcessRate` method. To change a definition's cadence, rebuild that definition with the desired rate and group using `FsmApi.Create.CreateFiniteStateMachine(name, processRate, processingGroup)` and `.BuildDefinition()`. Rebuilding replaces the definition blueprint and resets its scheduling counter; supply the complete definition again.

<!-- end list -->

```csharp
// Example: An ambient bird FSM participates every tenth group update call (every tenth frame if the host ticks once per frame)
FsmApi.Create.CreateFiniteStateMachine("AmbientBirdFSM", processRate: 10)
    .State("Flying", onUpdate: ctx => { /* ... */ })
    // ...
    .BuildDefinition();
```

-----

## 📈 Effective Update Strategies

### 1\. **Leverage Processing Groups**

As seen in **[03. Getting Started with C\#](03_Getting_Started_CSharp.md)**, processing groups allow you to organize FSMs and update them at different rates or from different sources.

  * **Host loop:** Drive groups such as "Update," "FixedUpdate," and "LateUpdate" from the application's scheduler.
      * **"Update"**: For most game logic, input, and visual updates.
      * **"FixedUpdate"**: For physics-related FSMs where precise, fixed-time-step updates are critical.
      * **"LateUpdate"**: For camera logic or actions that depend on all other updates being complete.
  * **Pure C\#:** Create custom groups (e.g., "AI\_Slow", "NetworkUpdates", "UI\_Input") and call `FsmApi.Interact.Update("GroupName")` from your own game loop, scheduler, or event handlers.
      * This allows you to update certain groups less frequently than your main loop, even for FSMs with `processRate = 1`.

<!-- end list -->

```csharp
// In a Unity MonoBehaviour. The host owns the wall-clock schedule.
private float _nextBackgroundUpdate;

private void Update()
{
    FsmApi.Interact.Update("CoreAI");

    if (Time.time >= _nextBackgroundUpdate)
    {
        FsmApi.Interact.Update("BackgroundAI");
        _nextBackgroundUpdate = Time.time + 0.5f;
    }
}
```

### 2\. **Avoid Redundant FSM Updates**

Ensure you only call `FsmApi.Interact.Update("GroupName")` once per tick for each group. Multiple calls will result in redundant processing and wasted CPU cycles. The host integration should own this cadence explicitly and ensure each group is updated only once per scheduled tick.

### 3\. **Batch Updates for Large Numbers of FSMs**

If you have thousands of FSMs, consider structuring your system so that not all FSMs in a group are "active" simultaneously or are updated every single frame.

  * **Distance Culling:** For AI, only update FSMs for characters near the player.
  * **Level of Detail (LOD):** Use different `processRate` values or even different FSM definitions based on an entity's distance from the camera or criticality.
  * **FSM\_API.Interaction.SetProcessRate():** Dynamically adjust an `FSMHandle`'s `processRate` based on game conditions (e.g., reduce update rate for far-away enemies).

-----

## 🧹 Efficient Context Implementation (`IStateContext`)

Recall that your `IStateContext` object is where your FSM reads and writes data. How you design this object and its interaction methods can impact performance.

  * **Minimize Allocations:** Avoid creating new objects (e.g., `new Vector3()`, `new List<T>()`) within your `onUpdate` or transition conditions unless absolutely necessary. Reuse existing objects or use object pools.
  * **Cache References:** If your context needs to access other components or systems frequently, cache those references rather than looking them up repeatedly (e.g., `GetComponent<T>()` in host-specific's `Awake()` or `Start()`).
  * **Simple Data Access:** Direct property access (`myContext.Health`) is faster than method calls or complex logic to retrieve data.
  * **Accurate `IsValid`:** A correctly implemented `IsValid` property is vital for performance and stability. When `IsValid` returns `false`, FSM_API skips the handle's update but leaves it registered. If the context becomes valid again, the same handle can resume. Explicitly unregister or destroy instances that should be removed permanently.
      * **host-specific Example:**
        ```csharp
        private bool _isValid = true;
    public bool IsValid
    {
        get => _isValid && this != null && gameObject.activeInHierarchy;
        set => _isValid = value;
    }
        ```
      * **Pure C\# Example:**
        ```csharp
        private bool _isValid = true;
    public bool IsValid
    {
        get => _isValid && !IsDisposed && _isRunning;
        set => _isValid = value;
    } // Custom logic
        ```

-----

## 🚫 Avoid Common Performance Traps

  * **Excessive Logging:** While debugging, extensive `Debug.Log` or `Console.WriteLine` calls in `onUpdate` can severely impact performance. Remove or gate them with `DEBUG` preprocessor directives for release builds.
  * **Unnecessary FSMs:** Not every single behavior needs an FSM. Simple, one-off logic might be better handled directly in code. FSMs shine for complex, multi-state behaviors.
  * **Large Delegates/Lambdas:** While convenient, very large and complex lambda expressions for state actions or conditions can sometimes be less readable and harder to optimize. Consider moving complex logic into private methods on your `IStateContext` class and calling those methods from the lambda.

By thoughtfully applying these performance tips and best practices, you can ensure that your FSM\_API implementation runs efficiently, contributing to a smooth and responsive user experience in your games and applications. The goal is to make FSM\_API an unobtrusive yet powerful tool in your toolkit, allowing you to focus on the exciting aspects of development without performance headaches, especially as you prepare for the general package package submission and integration into AnyApp.

-----

[➡️ Continue to: 09. Common Use Cases & Examples](09_Common_Use_Cases.md)

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>

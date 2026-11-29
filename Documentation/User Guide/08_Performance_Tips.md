<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# 08\. Performance Tips & Best Practices

> FSM\_API is built for **high performance and efficiency**, capable of managing hundreds or even thousands of active state machines simultaneously. Achieving optimal performance, however, also depends on how you design and integrate your FSMs. This guide provides best practices and tips to ensure your applications run smoothly.

FSM\_API's core design prioritizes speed and minimal overhead. By following these guidelines, you can maximize its benefits and avoid common pitfalls that might impact performance.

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

### 3\. **Smart Use of `processRate`**

The `processRate` parameter (set via `FSMBuilder.WithProcessRate()` or `FsmApi.Create.CreateFiniteStateMachine()`) controls how often an FSM instance's `onUpdate` and transition conditions are evaluated. This is your primary tool for managing CPU load.

  * **`processRate = -1`:** The scheduler processes the instance on every call to `Interaction.Update(processingGroup)`. The host still controls the timing of those calls.
  * **`processRate = 1`:** The scheduler considers the instance on every update call for its processing group. This is the default for the runtime tick cadence described by this API.
  * **`processRate = N` (N > 1):** The scheduler processes the instance every Nth call to `Interaction.Update(processingGroup)`. This is a count of update calls—not milliseconds or a wall-clock duration. For example, `processRate: 5` means every fifth call to update that group; if the host calls the group once per frame, that corresponds to every fifth frame.
  * **`processRate = 0`:** Automatic group ticking skips the instance. Use explicit stepping or event/interaction APIs when you want to control evaluation yourself; do not interpret zero as a timed interval.
  * **Values below `-1`:** The creation API coerces them to `0` and reports an internal API error. Prefer valid documented values.

<!-- end list -->

```csharp
// Example: An ambient bird FSM only needs to update every 10 frames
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
  * **Pure C\#:** Create custom groups (e.g., "AI\_Slow", "NetworkUpdates", "UI\_Input") and call `FsmApi.Interaction.Update("GroupName")` from your own game loop, scheduler, or event handlers.
      * This allows you to update certain groups less frequently than your main loop, even for FSMs with `processRate = 1`.

<!-- end list -->

```csharp
// In your main game loop or manager (Pure C#)
// Update core AI every frame
FsmApi.Interaction.Update("CoreAI");

// Update background AI less frequently
if (Time.elapsed % 0.5f == 0) // Example: update every 0.5 seconds
{
    FsmApi.Interaction.Update("BackgroundAI");
}
```

### 2\. **Avoid Redundant FSM Updates**

Ensure you only call `FsmApi.Interaction.Update("GroupName")` once per tick for each group. Multiple calls will result in redundant processing and wasted CPU cycles. The `FSM_host-specificIntegration` script is designed to handle this correctly for host-specific.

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

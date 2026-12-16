# 11\. Frequently Asked Questions (FAQ)

> This section addresses common questions about FSM\_API, its features, and how to use it effectively. We'll update this as new questions arise\!

-----

## 📚 Table of Contents

[00. Introduction to FSM_API](00_Introduction.md)

[01. Core Concepts: Your Guide to FSM_API](01_Core_Concepts.md)

[03. Getting Started with C# (Non-Unity)](03_Getting_Started_CSharp.md)

[04. FSMBuilder Deep Dive: Building Your FSMs](04_FSM_Builder_Deep_Dive.md)

[05. Understanding and Implementing Your Context (IStateContext)](05_Context_Implementation.md)

[06. FSMModifier Deep Dive: Modifying Your FSMs at Runtime](06_FSM_Modifier_Deep_Dive.md)

[07. Robust Error Handling: Cascading Degradation System](07_Error_Handling.md)

[08. Performance Tips & Best Practices](08_Performance_Tips.md)

[09. Common Use Cases & Examples](09_Common_Use_Cases.md)

[10. FSM_API for Non-Coders: A Big Picture Overview](10_Non_Coder_Overview.md)

[11. Frequently Asked Questions (FAQ)](11_FAQ.md)


-----

### **Q1: What is a Finite State Machine (FSM) and why should I use FSM\_API?**

**A1:** A Finite State Machine (FSM) is a powerful concept for managing any system or object whose behavior changes based on its current situation (its "state"). Think of a traffic light (Red, Yellow, Green) or a game character (Idle, Walking, Attacking). FSM\_API provides a clear, robust, and performant way to define and manage these states and the rules for moving between them. It helps organize complex logic, reduce bugs, and make your code easier to understand and maintain.

-----

### **Q2: Is FSM\_API only for games or Unity?**

**A2:** No\! While FSM\_API is useful for games and real-time applications, it is a general C\#/.NET library for console applications, backend services, desktop software, simulations, and other state-dependent systems. See [03. Getting Started with C\#](03_Getting_Started_CSharp.md) for details.

-----

### **Q3: What is `IStateContext` and why is it important?**

**A3:** `IStateContext` connects FSM logic to the data and behavior of the object or model being controlled. Its `IsValid` property gates scheduled processing: when false, the registered handle is skipped but not automatically removed. If the instance is permanently finished, explicitly unregister or destroy it. See [05. Understanding and Implementing Your Context (IStateContext)](05_Context_Implementation.md) for details.

-----

### **Q4: How do I ensure good performance with many FSMs?**

**A4:** FSM\_API is designed for performance, but optimal use involves some best practices:

  * **Keep State Actions Lean:** Avoid heavy computations in `onUpdate` methods.
  * **Optimize Transition Conditions:** Make conditions as simple and fast to evaluate as possible.
  * **Use `processRate` deliberately:** `-1` processes on every host update call, `0` is event-driven, and a positive value processes on every Nth call to `FsmApi.Interaction.Update` for that group. This is call-count scheduling, not a wall-clock interval.
  * **Leverage Processing Groups:** Organize definitions into groups and let the host update those groups at the cadence appropriate to the application.
    See [08. Performance Tips & Best Practices](08_Performance_Tips.md) for measurement-oriented guidance.

-----

### **Q5: What happens if my FSM code throws an error (e.g., a NullReferenceException)?**

**A5:** Error handling is operation-specific. Scheduled state-machine update failures are reported through the diagnostic event and accumulated against the affected instance; reaching the configured threshold queues deferred cleanup. Counts are cumulative until reset or teardown, not necessarily consecutive failures. Direct API operations can still throw, and the string-backed and integer-backed runtimes have different counter ownership and reset surfaces. Do not treat this as a guarantee that application exceptions or partially completed callbacks are harmless. See [07. Error Handling](07_Error_Handling.md) and the [2.0 public API contract](../FSM_API_2.0.0_PUBLIC_API_CONTRACT.md).

-----

### **Q6: Can I change an FSM's definition after it's been created?**

**A6:** The string-backed API supports runtime definition changes through its modifier and interaction surfaces. The integer-backed runtime has a different, explicitly scoped mutation surface; do not assume every string-backed operation has an integer equivalent. Callback-requested structural changes are subject to runtime mutation boundaries, and replacement/transfer behavior has specific lifecycle and identity rules. Review the [2.0 public API contract](../FSM_API_2.0.0_PUBLIC_API_CONTRACT.md) before depending on cross-runtime parity. See [06. FSMModifier Deep Dive](06_FSM_Modifier_Deep_Dive.md) for the string-backed modifier.

-----

### **Q7: Where can I get FSM\_API and is it free?**

**A7:** The source repository is public under the MIT license. The library project currently declares package ID `TheSingularityWorkshop.FSM_API` and version `1.0.13`; the active `development` branch contains the unreleased 2.0.0 development line. Do not treat development builds or Pages artifacts as a published NuGet release. Check the [repository](https://github.com/TrentBest/FSM_API), its [license](../../LICENSE.txt), and the package feed for the currently published artifact.

-----

### **Q8: How does FSM\_API compare to other FSM solutions?**

**A8:** FSM\_API is designed to be:

  * **Host-controlled:** The application owns the update loop and decides when processing advances.
  * **Decoupled:** FSM handles retain caller-owned contexts through `IStateContext`.
  * **Multiple representations:** String-backed and integer-backed runtimes serve different identity/storage needs; their capabilities are not yet fully equivalent.
  * **Explicit lifecycle:** Runtime mutation, transfer, invalidation, and error cleanup have documented boundaries.
  * **Performance-conscious:** The project includes an integer-backed representation and benchmark work, but performance claims must be supported by reproducible, equivalent-workload measurements.
    These are design and implementation characteristics, not a claim that every feature is complete or that every workload is faster than alternatives.

-----

### **Q9: What's next for FSM\_API?**

**A9:** We are actively working on:

  * Close the capability inventory and trace every public API operation to implementation and tests.
  * Complete equivalent observable-trace coverage for capabilities shared by the string-backed and integer-backed runtimes.
  * Finish the cross-runtime error-accounting and fault-injection contract.
  * Close identity, allocation/reuse, definition replacement, transfer, and serialization/versioning boundaries.
  * Validate all declared library target frameworks, package contents, and consumer-facing examples.
  * Establish reproducible performance baselines before making comparative speed claims.
  * Keep the 2.0.0 work on `development` until its correctness, compatibility, documentation, and publication gates are explicitly satisfied.

-----

### **Q10: How can I support the FSM_API project?**

**A10:** We appreciate all forms of support! You can contribute by reporting issues, submitting pull requests on our GitHub repository, or by providing financial support to help with development costs. If you'd like to contribute financially, you can do so via [PayPal](https://www.paypal.com/donate/?hosted_button_id=3Z7263LCQMV9J). Thank you for your support!



<a href="https://www.patreon.com/TheSingularityWorkshop" target="_blank">
    <img src="Branding/TheSingularityWorkshop.png" alt="Support The Singularity Workshop on Patreon" height="200" style="display: block;">
</a>

**Support the project:** [**Donate via PayPal**](https://www.paypal.com/donate/?hosted_button_id=3Z7263LCQMV9J)
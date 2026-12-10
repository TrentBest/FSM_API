using System;
using System.Collections.Generic;
using System.Linq;

namespace TheSingularityWorkshop.FSM_API
{
    /// <summary>
    /// Think of an **FSM** (Finite State Machine) as a master blueprint 🗺️.
    /// It lays out all the possible behaviors and rules for how something
    /// should act over time. This blueprint defines all the different
    /// "states" it can be in, like "Idle," "Walking," or "Attacking,"
    /// and how it moves between these states.
    /// Think of an **FSM** (Finite State Machine) as a master blueprint 🗺️.
    /// It lays out all the possible behaviors and rules for how something
    /// should act over time. This blueprint defines all the different
    /// "states" it can be in, like "Idle," "Walking," or "Attacking,"
    /// and how it moves between these states.
    /// <div class="mermaid">
    /// graph TD
    ///     A[FSM Definition] --> B(States);
    ///     A --> C(Transitions);
    ///     A --> D(Initial State);
    /// </div>
    /// </summary>
    /// <remarks>
    /// This blueprint itself doesn't actually *do* anything directly.
    /// Instead, we use it to create **instances** or "copies" of the FSM.
    /// Each copy is called an <see cref="FSMHandle"/> and is managed by
    /// our <see cref="FSM_API"/> system.
    /// <para>
    /// This `FSM` class is mainly for the internal workings of the API.
    /// You usually won't create these directly. Instead, you'll use
    /// the <see cref="FSMBuilder"/> to easily design and build your FSM blueprints.
    /// </para>
    /// </remarks>
    public class FSM
    {
        /// <summary>
        /// This is the **unique name** for this specific FSM blueprint.
        /// </summary>
        /// <remarks>
        /// This name helps the <see cref="FSM_API"/> system find and use
        /// this FSM definition. You typically set this name when you're
        /// building your FSM using the <see cref="FSMBuilder"/>.
        /// </remarks>
        public string Name { get; set; }

        /// <summary>
        /// This is the name of the **first state** your FSM will enter
        /// when it starts up.
        /// </summary>
        /// <remarks>
        /// When you create a new FSM instance (an <see cref="FSMHandle"/>)
        /// from this blueprint, it will always begin in the state specified here.
        /// Make sure this state has actually been added to your FSM definition
        /// using the <see cref="AddState(FSMState)"/> method.
        /// </remarks>
        public string InitialState { get; set; }

        /// <summary>
        /// This controls how often instances of this FSM blueprint will automatically
        /// "think" or "update" themselves.
        /// </summary>
        /// <remarks>
        /// This number tells the <see cref="FsmApi.Internal.TickAll(string)"/>
        /// method how frequently to call the FSM's <see cref="Step(string, IStateContext, out string)"/> method
        /// within its assigned <see cref="ProcessingGroup"/>.
        /// </remarks>
        /// <value>
        /// <list type="bullet">
        ///      <item><term><c>-1</c></term><description>
        ///          The FSM will update **every single time** its
        ///          <see cref="ProcessingGroup"/> is "ticked"
        ///          (e.g., every frame in a game). This is the most frequent update.
        ///      </description></item>
        ///      <item><term><c>0</c></term><description>
        ///          The FSM will **NOT** update automatically. You'll need
        ///          to manually tell it to update using events or by directly
        ///          calling <see cref="FSMHandle.Update(string)"/>.
        ///      </description></item>
        ///      <item><term><c>&gt;0</c></term><description>
        ///          The FSM will update **every Nth tick**, where N is this number.
        ///          For example, if it's 5, it updates every 5th time
        ///          <see cref="FsmApi.Internal.TickAll(string)"/> is called.
        ///      </description></item>
        /// </list>
        /// </value>
        public int ProcessRate { get; internal set; }

        /// <summary>
        /// This is the **category name** that this FSM blueprint belongs to.
        /// </summary>
        /// <remarks>
        /// Processing groups help you organize your FSMs and control when
        /// they update. You can manually trigger all FSM instances within a
        /// specific <see cref="ProcessingGroup"/> to update by calling
        /// <see cref="FsmApi.Interaction.Update(string)"/>.
        /// <para>
        /// Imagine you have a large system, like an "Arcade" FSM. You could
        /// give it its own update cycle, and within that cycle, it might
        /// tell all "PacMan" FSMs (which are in their own processing group)
        /// to update. This gives you very precise control over how your
        /// FSMs run.
        /// </para>
        /// </remarks>
        public string ProcessingGroup { get; internal set; }



        /// <summary>
        /// Creates a new, empty FSM blueprint with some default settings.
        /// </summary>
        /// <remarks>
        /// While you *can* use this directly, it's generally recommended
        /// to use the <see cref="FSMBuilder"/> to create and set up your FSMs.
        /// The builder provides an easier, step-by-step way to ensure your
        /// FSM is complete and valid.
        /// <para>
        /// Default values when created:
        /// <list type="bullet">
        ///      <item><term><see cref="Name"/></term><description> "UnnamedFSM"</description></item>
        ///      <item><term><see cref="InitialState"/></term><description> "__ANY_STATE__" (a placeholder, should be set to a real state)</description></item>
        ///      <item><term><see cref="ProcessingGroup"/></term><description> "Update"</description></item>
        /// </list>
        /// </para>
        /// </remarks>
        public FSM()
        {
            Name = "UnnamedFSM";
            InitialState = AnyStateIdentifier;
            ProcessingGroup = "Update";
        }

        /// <summary>
        /// Adds a **state** to this FSM blueprint, or updates it if a state
        /// with the same name already exists.
        /// </summary>
        /// <remarks>
        /// If you add a state whose name is already in the FSM, the old
        /// definition will be completely replaced by the new one you provide.
        /// This lets you change state behaviors even after the FSM is defined.
        /// </remarks>
        /// <param name="s">The <see cref="FSMState"/> object you want to add or update.</param>
        /// <exception cref="ArgumentNullException">
        /// This happens if you try to add a state that doesn't exist (it's `null`).
        /// An internal API error will also be triggered to help with debugging.
        /// </exception>
        public void AddState(FSMState s)
        {
            if (s == null)
            {
                FsmApi.Error.InvokeInternalApiError($"Attempted to add a null state to FSM '{Name}'.", new ArgumentNullException(nameof(s)));
                return;
            }

            _states[s.Name] = s;
            if (_states.Count == 1)
            {
                // If this is the first state added, set it as the initial state
                InitialState = s.Name;
            }
        }

        /// <summary>
        /// Adds or replaces a transition in this FSM blueprint.
        /// </summary>
        /// <remarks>
        /// A regular transition is checked only while the FSM is in its source state.
        /// When <paramref name="from"/> is <see cref="AnyStateIdentifier"/>, the transition
        /// is stored as an Any-State transition and is evaluated regardless of the current state.
        /// Adding a transition with an existing source/destination pair replaces that transition.
        /// </remarks>
        /// <param name="from">The name of the starting state for this transition.</param>
        /// <param name="to">The name of the state the FSM will move to if this transition happens.</param>
        /// <param name="cond">
        /// This is a **condition** (a function that returns `true` or `false`).
        /// The FSM will only move from <paramref name="from"/> to <paramref name="to"/>
        /// if this condition is `true`. This function receives information about the
        /// current FSM situation through an <see cref="IStateContext"/>.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// This happens if you try to add a transition without a condition (the `cond` function is `null`).
        /// An internal API error will also be triggered.
        /// </exception>
        public void AddTransition(string from, string to, Func<IStateContext, bool> cond)
        {
            if (cond == null)
            {
                FsmApi.Error.InvokeInternalApiError($"Attempted to add a transition with null condition from '{from}' to '{to}' in FSM '{Name}'.", new ArgumentNullException(nameof(cond)));
                return;
            }

            if (string.Equals(from, AnyStateIdentifier, StringComparison.Ordinal))
            {
                AddAnyStateTransition(to, cond);
                return;
            }

            // Remove an existing regular transition with the same endpoints before adding its replacement.
            _transitions.RemoveAll(t => t.From == from && t.To == to);
            _transitions.Add(new FSMTransition(from, to, cond));
        }

        /// <summary>
        /// Adds a **global "Any State" transition** to your FSM blueprint.
        /// </summary>
        /// <remarks>
        /// An "Any State" transition is special because it's checked **no matter
        /// what state** your FSM is currently in. If its condition is met,
        /// the FSM will immediately switch to the <paramref name="to"/> state.
        /// These "Any State" transitions are usually checked *before* any
        /// regular, state-specific transitions. If you define an "Any State"
        /// transition to a state that already has one, the new definition
        /// will replace the old one.
        /// </remarks>
        /// <param name="to">The name of the state the FSM will move to if this "Any State" transition happens.</param>
        /// <param name="cond">
        /// This is a **condition** (a function that returns `true` or `false`).
        /// The FSM will only move to <paramref name="to"/> if this condition is `true`.
        /// This function receives information about the current FSM situation
        /// through an <see cref="IStateContext"/>.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// This happens if you try to add an "Any State" transition without a condition (the `cond` function is `null`).
        /// An internal API error will also be triggered.
        /// </exception>
        public void AddAnyStateTransition(string to, Func<IStateContext, bool> cond)
        {
            if (cond == null)
            {
                FsmApi.Error.InvokeInternalApiError($"Attempted to add an Any-State transition with null condition to '{to}' in FSM '{Name}'.", new ArgumentNullException(nameof(cond)));
                return;
            }
            if (to == string.Empty)
            {
                FsmApi.Error.InvokeInternalApiError($"Attempted to add an Any-State transition with empty string 'to' in FSM '{Name}'.", new ArgumentNullException(nameof(cond)));
                return;
            }
            // Remove existing any-state transition if it matches 'to' state for clean updates
            _anyStateTransitions.RemoveAll(t => t.To == to);
            _anyStateTransitions.Add(new FSMTransition(AnyStateIdentifier, to, cond));
        }


        /// <summary>
        /// Adds a global "Any State" transition to your FSM blueprint using an existing <see cref="FSMTransition"/> object.
        /// </summary>
        /// <remarks>
        /// This method allows for adding or updating "Any State" transitions, which are evaluated
        /// regardless of the FSM's current state. If a transition to the same <see cref="FSMTransition.To"/>
        /// state already exists as an "Any State" transition, it will be replaced by the provided <paramref name="transition"/>.
        /// </remarks>
        /// <param name="transition">The <see cref="FSMTransition"/> object representing the "Any State" transition to add.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown if the provided <paramref name="transition"/> is `null`.
        /// An internal API error will also be triggered.
        /// </exception>
        public void AddAnyStateTransition(FSMTransition transition)
        {
            if (transition == null)
            {
                FsmApi.Error.InvokeInternalApiError($"Attempted to add a null Any-State transition to  in FSM '{Name}'.", new ArgumentNullException(nameof(transition)));
                return;
            }
            _anyStateTransitions.RemoveAll(t => t.To == transition.To);
            _anyStateTransitions.Add(transition);
        }

        /// <summary>
        /// Retrieves a list of all "Any State" transitions defined for this FSM blueprint.
        /// </summary>
        /// <remarks>
        /// These transitions are special as they are evaluated irrespective of the FSM's
        /// current state.
        /// </remarks>
        /// <returns>A <see cref="List{FSMTransition}"/> containing all "Any State" transitions. Returns an empty list if none are defined.</returns>

        public List<FSMTransition> GetAnyStateTransitions()
        {
            return _anyStateTransitions;
        }


        /// <summary>
        /// Checks if a state with the given name exists in this FSM blueprint.
        /// </summary>
        /// <param name="stateName">The name of the state you want to check for.</param>
        /// <returns>
        /// <c>true</c> if a state with <paramref name="stateName"/> is part of this FSM's definition;
        /// otherwise, <c>false</c>.
        /// </returns>
        public bool HasState(string stateName)
        {
            return _states.ContainsKey(stateName);
        }

        /// <summary>
        /// Gets a list of all the **states** defined in this FSM blueprint.
        /// </summary>
        /// <returns>
        /// A **read-only list** of all <see cref="FSMState"/> objects.
        /// You can look at them, but you can't change the FSM's states directly
        /// using this list.
        /// </returns>
        public IReadOnlyCollection<FSMState> GetAllStates()
        {
            return _states.Values.ToList().AsReadOnly();
        }

        /// <summary>
        /// Gets a list of **all transitions** (both normal and "Any State" transitions)
        /// defined within this FSM blueprint.
        /// </summary>
        /// <returns>
        /// A **read-only list** of all <see cref="FSMTransition"/> objects.
        /// You can examine these transitions, but you can't modify them
        /// directly through this list.
        /// </returns>
        public IReadOnlyCollection<FSMTransition> GetAllTransitions()
        {
            // Combine regular and any-state transitions
            var allTransitions = new List<FSMTransition>(_anyStateTransitions);
            allTransitions.AddRange(_transitions);
            return allTransitions.AsReadOnly();
        }

        /// <summary>
        /// Tells the FSM instance to **enter its initial state**.
        /// </summary>
        /// <remarks>
        /// This method is usually called internally by the system right
        /// after an <see cref="FSMHandle"/> (an FSM instance) is created.
        /// It makes sure the FSM starts in the correct <see cref="InitialState"/>.
        /// This also triggers the `Enter` action defined for that initial state.
        /// </remarks>
        /// <param name="ctx">
        /// The **context** object specific to this FSM instance.
        /// It holds any data or services the state actions might need.
        /// </param>
        /// <exception cref="ArgumentException">
        /// This error occurs if the <see cref="InitialState"/> you set in the FSM blueprint
        /// doesn't actually exist as a defined state. This means your FSM blueprint
        /// has a setup error. An internal error will also be logged.
        /// </exception>
        public void EnterInitial(IStateContext ctx)
        {
            if (!_states.TryGetValue(InitialState, out var state))
            {
                FsmApi.Error.InvokeInternalApiError(
                    $"Initial state '{InitialState}' not found for FSM '{Name}'. This indicates a corrupted FSM definition.",
                    new ArgumentException($"Initial state '{InitialState}' not found for FSM '{Name}'.", nameof(InitialState))
                );
                // Even though we invoke an error, we still return to prevent the FSM from operating in an invalid state.
                return;
            }
            state.Enter(ctx);
        }

        /// <summary>
        /// Makes the FSM instance take a single "step" or "tick,"
        /// which means it evaluates its current situation and potentially
        /// moves to a new state.
        /// </summary>
        /// <remarks>
        /// State entry is managed by the owning instance lifecycle before an update;
        /// this method itself does not execute the current state's `Enter` action.
        /// During this step, the FSM processes logic in this order:
        /// <list type="number">
        ///     <item><description>
        ///         **1. Run Current State's Update:** Execute the current state's
        ///         `Update` action. When this step belongs to a live handle, callback
        ///         exceptions enter that handle's cumulative instance-error accounting;
        ///         a threshold crossing suspends the handle immediately and queues teardown.
        ///         A definition-only step without an owning handle reports through the
        ///         internal diagnostic event.
        ///     </description></item>
        ///     <item><description>
        ///         **2. Check Any-State Transitions:** Evaluate global transitions in
        ///         their defined order. A transition whose target state does not exist
        ///         is skipped before its condition is evaluated. The first valid
        ///         matching transition exits the current state and ends this step.
        ///     </description></item>
        ///     <item><description>
        ///         **3. Check Regular Transitions:** If no Any-State transition matches,
        ///         evaluate transitions originating from the current state. Missing
        ///         targets are skipped before evaluating their conditions. The first
        ///         valid matching transition exits the current state and ends this step.
        ///     </description></item>
        /// </list>
        /// If the FSM finds itself in a state that isn't defined in its blueprint,
        /// an internal error is logged. As a recovery, it tries to force a transition
        /// back to its <see cref="InitialState"/>.
        /// </remarks>
        /// <param name="current">The name of the state the FSM instance is currently in.</param>
        /// <param name="ctx">The **context** object for this FSM instance.</param>
        /// <param name="next">
        /// This is an **output** that will contain the name of the state the FSM
        /// ends up in after this step. If no transition happens, it will be the
        /// same as <paramref name="current"/>.
        /// </param>
        public void Step(string current, IStateContext ctx, out string next)
        {
            Step(current, ctx, out next, null);
        }

        internal void Step(string current, IStateContext ctx, out string next, FSMHandle instanceHandle)
        {
            next = current; // Assume state doesn't change unless a transition fires

            if (!_states.TryGetValue(current, out var currentState))
            {
                FsmApi.Error.InvokeInternalApiError(
                    $"FSM '{Name}' instance in processing group '{ProcessingGroup}' has an invalid current state '{current}'. Attempting to recover by transitioning to initial state '{InitialState}'.", new Exception()
                );
                // Attempt to recover by transitioning to the initial state. If the
                // source Exit callback suspends the context, do not commit recovery.
                if (!TryForceTransition(current, InitialState, ctx, instanceHandle))
                {
                    next = current;
                    return;
                }
                next = InitialState;
                return;
            }

        


     
            try
            {
                currentState.Update(ctx);
            }
            catch (Exception ex)
            {
                var message = $"Error during Update logic of state '{current}' in FSM '{Name}'. Exception: {ex.Message}";
                if (instanceHandle != null)
                {
                    // Keep string-backed callback failures on the same per-instance
                    // accounting path as integer-backed runtime updates.
                    FsmApi.Error.InvokeInstanceError(instanceHandle, message, ex, ProcessingGroup);
                }
                else
                {
                    FsmApi.Error.InvokeInternalApiError(message, ex);
                }
            }

            // A threshold-crossing callback failure marks the handle pending immediately.
            // Do not run transition guards or later callbacks before deferred teardown.
            if (!ctx.IsValid || (instanceHandle != null && (instanceHandle.IsDestroyed || instanceHandle.IsPendingDestruction)))
            {
                return;
            }

            foreach (var t in _anyStateTransitions.ToArray())
            {
                // Check if the target state exists before evaluating condition
                if (!_states.ContainsKey(t.To))
                {
                    FsmApi.Error.InvokeInternalApiError(
                        $"FSM '{Name}' Any-State transition defined to non-existent state '{t.To}'. Transition skipped for safety.",
                        new Exception()
                    );
                    continue; // Skip this problematic transition
                }

                var exitStarted = false;
                try
                {
                    var conditionMatched = t.Condition(ctx);
                    if (!ctx.IsValid || (instanceHandle != null && instanceHandle.IsDestroyed))
                    {
                        return;
                    }
                    if (conditionMatched)
                    {
                        // A guard may mutate the blueprint and remove its own target.
                        // Re-check after invoking user code before exiting the current state.
                        if (!_states.ContainsKey(t.To))
                        {
                            continue;
                        }

                        exitStarted = true;
                        if (instanceHandle != null) instanceHandle.ExitState(currentState);
                        else currentState.Exit(ctx);

                        if (instanceHandle != null && instanceHandle.IsDestroyed)
                        {
                            next = current;
                            return;
                        }
                        if (!ctx.IsValid)
                        {
                            var suspendedHandle = instanceHandle ?? FsmApi.Internal.GetFSMHandle(Name, ctx, ProcessingGroup);
                            if (suspendedHandle != null)
                            {
                                suspendedHandle.HasEnteredCurrentState = false;
                            }
                            next = current;
                            return;
                        }

                        // Exit callbacks are user code too and may remove the target.
                        // Do not commit a transition to a state that no longer exists.
                        if (!_states.ContainsKey(t.To))
                        {
                            var invalidatedHandle = instanceHandle ?? FsmApi.Internal.GetFSMHandle(Name, ctx, ProcessingGroup);
                            if (invalidatedHandle != null)
                            {
                                invalidatedHandle.HasEnteredCurrentState = false;
                            }
                            next = current;
                            return;
                        }

                        var resolvedHandle = instanceHandle ?? FsmApi.Internal.GetFSMHandle(Name, ctx, ProcessingGroup);
                        if (resolvedHandle != null)
                        {
                            resolvedHandle.CurrentState = t.To; // Update the FSM handle's current state
                            resolvedHandle.HasEnteredCurrentState = false;
                        }

                        next = t.To;
                        return; // Any-State transitions take precedence over state-specific transitions.
                    }
                }
                catch (Exception ex)
                {
                    FsmApi.Error.InvokeInternalApiError(
                        $"Error evaluating Any-State transition condition from '{current}' to '{t.To}' in FSM '{Name}'. Exception: {ex.Message}",
                        ex
                    );

                    // A callback can destroy this handle and then throw. Do not continue
                    // evaluating later candidates after teardown has completed.
                    if (instanceHandle != null && instanceHandle.IsDestroyed)
                    {
                        return;
                    }
                    // A callback can invalidate and then throw. Never continue evaluating
                    // transitions after the execution gate has closed.
                    if (!ctx.IsValid)
                    {
                        if (exitStarted)
                        {
                            var suspendedHandle = instanceHandle ?? FsmApi.Internal.GetFSMHandle(Name, ctx, ProcessingGroup);
                            if (suspendedHandle != null)
                            {
                                suspendedHandle.HasEnteredCurrentState = false;
                            }
                        }
                        return;
                    }
                }
            }

           
            foreach (var t in _transitions.ToArray())
            {
               
                if (t.From == current) // Only consider transitions *from* the current state
                {
                    // Check if the target state exists before evaluating condition
                    if (!_states.ContainsKey(t.To))
                    {
                        FsmApi.Error.InvokeInternalApiError(
                            $"FSM '{Name}' regular transition defined from '{current}' to non-existent state '{t.To}'. Transition skipped for safety.",
                            new Exception()
                        );
                        continue; // Skip this problematic transition
                    }

                    var exitStarted = false;
                    try
                    {
                        var conditionMatched = t.Condition(ctx);
                        if (!ctx.IsValid || (instanceHandle != null && instanceHandle.IsDestroyed))
                        {
                            return;
                        }
                        if (conditionMatched)
                        {
                            // A guard may remove the target while it is being evaluated.
                            if (!_states.ContainsKey(t.To))
                            {
                                continue;
                            }

                            exitStarted = true;
                            if (instanceHandle != null) instanceHandle.ExitState(currentState);
                            else currentState.Exit(ctx);

                            if (instanceHandle != null && instanceHandle.IsDestroyed)
                            {
                                next = current;
                                return;
                            }
                            if (!ctx.IsValid)
                            {
                                var suspendedHandle = instanceHandle ?? FsmApi.Internal.GetFSMHandle(Name, ctx, ProcessingGroup);
                                if (suspendedHandle != null)
                                {
                                    suspendedHandle.HasEnteredCurrentState = false;
                                }
                                next = current;
                                return;
                            }

                            // Exit callbacks may also remove the target. Keep the current
                            // state identity rather than committing a stale target name.
                            if (!_states.ContainsKey(t.To))
                            {
                                var invalidatedHandle = FsmApi.Internal.GetFSMHandle(Name, ctx, ProcessingGroup);
                                if (invalidatedHandle != null)
                                {
                                    invalidatedHandle.HasEnteredCurrentState = false;
                                }
                                next = current;
                                return;
                            }

                            var resolvedHandle = instanceHandle ?? FsmApi.Internal.GetFSMHandle(Name, ctx, ProcessingGroup);
                            if (resolvedHandle != null)
                            {
                                resolvedHandle.CurrentState = t.To; // Update the FSM handle's current state
                                resolvedHandle.HasEnteredCurrentState = false;
                            }
                            next = t.To;
                            return; // Transition occurred, exit
                        }
                    }
                    catch (Exception ex)
                    {
                        FsmApi.Error.InvokeInternalApiError(
                            $"Error evaluating regular transition condition from '{current}' to '{t.To}' in FSM '{Name}'. Exception: {ex.Message}",
                            ex
                        );

                        if (instanceHandle != null && instanceHandle.IsDestroyed)
                        {
                            return;
                        }
                        if (!ctx.IsValid)
                        {
                            if (exitStarted)
                            {
                                var suspendedHandle = instanceHandle ?? FsmApi.Internal.GetFSMHandle(Name, ctx, ProcessingGroup);
                                if (suspendedHandle != null)
                                {
                                    suspendedHandle.HasEnteredCurrentState = false;
                                }
                            }
                            return;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// **Forces** an FSM instance to immediately switch from one state to another,
        /// completely ignoring any normal transition conditions.
        /// </summary>
        /// <remarks>
        /// This method will first run the `Exit` action of the <paramref name="from"/> state
        /// (if that state exists) and then immediately run the `Enter` action of the
        /// <paramref name="to"/> state. It's really useful for taking direct control
        /// or for fixing an FSM that's in a problematic state.
        /// <para>
        /// If there are errors during the state's `Exit` or `Enter` actions, they are
        /// caught and reported using <see cref="FsmApi.Error.InvokeInternalApiError(string, Exception)"/>.
        /// </para>
        /// </remarks>
        /// <param name="from">
        /// The name of the state the FSM is currently in and should exit from.
        /// If this state doesn't exist or is empty, no `Exit` action will be performed,
        /// but the FSM will still try to enter the <paramref name="to"/> state.
        /// </param>
        /// <param name="to">
        /// The name of the state the FSM should enter. This state **must** be
        /// defined in your FSM blueprint.
        /// </param>
        /// <param name="ctx">The **context** object for this FSM instance.</param>
        /// <exception cref="ArgumentException">
        /// This error occurs if the <paramref name="to"/> state you want to force
        /// a transition to does not exist in the FSM blueprint. An internal error
        /// will also be logged.
        /// </exception>
        public void ForceTransition(string from, string to, IStateContext ctx)
        {
            TryForceTransition(from, to, ctx, null);
        }

        /// <summary>
        /// Performs a forced transition while honoring context suspension between user callbacks.
        /// A completed target Enter callback counts as a completed transition even if it suspends
        /// the context; suspension during source Exit aborts the transition before target entry.
        /// </summary>
        internal bool TryForceTransition(string from, string to, IStateContext ctx, FSMHandle owner)
        {
            if (ctx == null || !ctx.IsValid || (owner != null && owner.IsDestroyed))
            {
                return false;
            }

            var exitStarted = false;
            if (!string.IsNullOrEmpty(from) && _states.TryGetValue(from, out var fromState))
            {
                exitStarted = true;
                try
                {
                    if (owner != null) owner.ExitState(fromState);
                    else fromState.Exit(ctx);
                }
                catch (Exception ex)
                {
                    FsmApi.Error.InvokeInternalApiError(
                        $"Error during Exit logic of state '{from}' during forced transition to '{to}' in FSM '{Name}'. Exception: {ex.Message}",
                        ex
                    );
                    if (!ctx.IsValid)
                    {
                        if (owner != null) owner.HasEnteredCurrentState = false;
                        return false;
                    }
                }

                if (!ctx.IsValid)
                {
                    if (owner != null) owner.HasEnteredCurrentState = false;
                    return false;
                }
            }
            else if (!string.IsNullOrEmpty(from))
            {
                FsmApi.Error.InvokeInternalApiError(
                    $"Attempted to force transition from non-existent state '{from}' for FSM '{Name}'. Exiting original state skipped.",
                    null
                );
            }

            if (owner != null && owner.IsDestroyed)
            {
                return false;
            }

            if (!_states.TryGetValue(to, out var toState))
            {
                FsmApi.Error.InvokeInternalApiError(
                    $"Target state '{to}' for forced transition does not exist in FSM '{Name}'. Forced transition failed.",
                    new ArgumentException($"Target state '{to}' for forced transition does not exist in FSM '{Name}'.", nameof(to))
                );
                if (owner != null && exitStarted) owner.HasEnteredCurrentState = false;
                return false;
            }

            // Commit the target identity before invoking its Enter callback. User code may
            // destroy the definition from Enter; teardown must then Exit the target being
            // entered, not the source state whose Exit has already completed.
            if (owner != null)
            {
                owner.CurrentState = to;
                owner.HasEnteredCurrentState = false;
                // The source state's Exit has completed. The target now owns the
                // lifecycle slot, so teardown from its Enter callback must Exit it.
                owner.HasExitedCurrentState = false;
            }

            try
            {
                toState.Enter(ctx);
            }
            catch (Exception ex)
            {
                FsmApi.Error.InvokeInternalApiError(
                    $"Error during Enter logic of state '{to}' during forced transition from '{from}' in FSM '{Name}'. Exception: {ex.Message}",
                    ex
                );
                if (owner != null && exitStarted) owner.HasEnteredCurrentState = false;
                throw;
            }

            if (owner != null && !owner.IsDestroyed)
            {
                owner.HasEnteredCurrentState = true;
            }
            return owner == null || !owner.IsDestroyed;
        }

        /// <summary>
        /// Removes a state with the given name from this FSM blueprint.
        /// </summary>
        /// <remarks>
        /// This method will also remove any regular transitions that start from or end at the removed state.
        /// Note that any-state transitions targeting this state will also be removed.
        /// </remarks>
        /// <param name="name">The name of the state you want to remove.</param>
        public void RemoveState(string name)
        {
            if (_states.ContainsKey(name))
            {
                _states.Remove(name);
                // Remove regular transitions that either start or end at the removed state
                _transitions.RemoveAll(t => t.From == name || t.To == name);
                // Remove any-state transitions that target the removed state
                _anyStateTransitions.RemoveAll(t => t.To == name);
            }
        }

        /// <summary>
        /// Checks if a regular transition or an Any-State transition exists.
        /// </summary>
        /// <param name="fromState">The name of the state where the transition starts. Use FSM.AnyStateIdentifier for Any-State transitions.</param>
        /// <param name="toState">The name of the state where the transition ends.</param>
        /// <returns>
        /// <c>true</c> if a transition exists from <paramref name="fromState"/> to
        /// <paramref name="toState"/>; otherwise, <c>false</c>.
        /// </returns>
        public bool HasTransition(string fromState, string toState)
        {
            // Check regular transitions first
            if (fromState != FSM.AnyStateIdentifier)
            {
                return _transitions.Any(s => s.From == fromState && s.To == toState);
            }
            // Check any-state transitions if the fromState is the AnyStateIdentifier
            return _anyStateTransitions.Any(s => s.To == toState);
        }

        /// <summary>
        /// Removes a regular or Any-State transition from the FSM blueprint.
        /// </summary>
        /// <param name="from">
        /// The source state, or <see cref="AnyStateIdentifier"/> for an Any-State transition.
        /// </param>
        /// <param name="to">The destination state.</param>
        public void RemoveTransition(string from, string to)
        {
            if (string.Equals(from, AnyStateIdentifier, StringComparison.Ordinal))
            {
                _anyStateTransitions.RemoveAll(t => t.To == to);
                return;
            }

            _transitions.RemoveAll(t => t.From == from && t.To == to);
        }

        /// <summary>
        /// Gets a specific **state object** from the FSM blueprint by its name.
        /// </summary>
        /// <param name="name">The name of the state you want to retrieve.</param>
        /// <returns>
        /// The <see cref="FSMState"/> object if a state with that name is found;
        /// otherwise, <c>null</c>.
        /// </returns>
        public FSMState GetState(string name)
        {
            // Corrected to use TryGetValue for efficiency and proper null handling
            if (_states.TryGetValue(name, out var state))
            {
                return state;
            }
            return null;
        }

        /// <summary>
        /// Gets a specific **normal transition object** based on its starting and ending states.
        /// </summary>
        /// <param name="transition">
        /// A special pair of names where the first item (`Item1`) is the target state
        /// and the second item (`Item2`) is the source state.
        /// </param>
        /// <returns>
        /// The <see cref="FSMTransition"/> object if a matching transition is found;
        /// otherwise, <c>null</c>.
        /// </returns>
        public FSMTransition GetTransition(Tuple<string, string> transition)
        {
            return _transitions.FirstOrDefault(s => s.To == transition.Item1 && s.From == transition.Item2);
        }

        /// <summary>
        ///  Custom string output for presenting the FSM
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            sb.AppendLine($"--- FSM Blueprint: {Name} ---");
            sb.AppendLine($"  Initial State: {InitialState}");
            sb.AppendLine($"  Processing Group: {ProcessingGroup}");
            sb.AppendLine($"  Process Rate: {(ProcessRate == -1 ? "Every Tick" : (ProcessRate == 0 ? "Manual" : $"Every {ProcessRate} Ticks"))}");

            sb.AppendLine("\n  States:");
            if (_states.Any())
            {
                foreach (var state in _states.Values)
                {
                    sb.AppendLine($"    - {state.Name}");
                }
            }
            else
            {
                sb.AppendLine("    (No states defined)");
            }

            sb.AppendLine("\n  Transitions:");
            var allTransitions = GetAllTransitions(); // Use the existing method to get all transitions
            if (allTransitions.Any())
            {
                foreach (var transition in allTransitions)
                {
                    if (transition.From == AnyStateIdentifier)
                    {
                        sb.AppendLine($"    - Any State -> {transition.To}");
                    }
                    else
                    {
                        sb.AppendLine($"    - {transition.From} -> {transition.To}");
                    }
                }
            }
            else
            {
                sb.AppendLine("    (No transitions defined)");
            }

            return sb.ToString();
        }

        /// <summary>
        /// This is a special internal text identifier (`"__ANY_STATE__"`)
        /// used to represent "Any State."
        /// </summary>
        /// <remarks>
        /// When you define a transition from "Any State," it means that
        /// transition can be triggered **no matter what state** the FSM
        /// is currently in. It's like a global rule.
        /// This unique text prevents it from clashing with any of your
        /// actual state names.
        /// </remarks>
        public const string AnyStateIdentifier = "__ANY_STATE__"; // Using a unique, unlikely string

        private readonly Dictionary<string, FSMState> _states = new Dictionary<string, FSMState>();
        private readonly List<FSMTransition> _transitions = new List<FSMTransition>(); // Regular transitions
        private readonly List<FSMTransition> _anyStateTransitions = new List<FSMTransition>(); // Any State transitions
    }
}





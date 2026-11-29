using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;




namespace TheSingularityWorkshop.FSM_API
{
    /// <summary>
    /// Provides methods for querying, managing, and interacting with live Finite State Machine (FSM)
    /// definitions and their active instances at runtime. This section enables dynamic control
    /// over your FSM ecosystem after initial setup.
    /// </summary>
    /// <remarks>
    /// This partial class, alongside others, forms the comprehensive <see cref="FsmApi"/> from The Singularity Workshop.
    /// Methods here allow users to check for the existence of FSMs, retrieve lists of defined
    /// FSMs or their running instances, initiate the FSM processing loop for specific groups,
    /// and gracefully remove FSM definitions or individual instances from the system.
    /// <para>
    /// **Important:** Modifying or destroying FSM definitions via these methods will
    /// immediately affect all active instances derived from those definitions,
    /// potentially changing or halting their behavior. Exercise caution, especially
    /// in live production environments.
    /// </para>
    /// </remarks>
    public static partial class FsmApi
    {
        /// <summary>
        /// Provides a set of methods for interacting with and managing FSM definitions and instances at runtime.
        /// This includes querying their existence, retrieving instances, ticking processing groups,
        /// and destroying definitions or individual instances.
        /// </summary>
        /// <remarks>
        /// This static class groups all operations related to the lifecycle and real-time management
        /// of FSMs once they have been defined and instantiated. It serves as the primary
        /// interface for monitoring and controlling your FSMs after their initial setup.
        /// </remarks>
        public static partial class Interaction
        {

            /// <summary>
            /// Moves one live FSM instance to a compatible processing group.
            /// The move is deferred until the current update cycle reaches a safe structural-modification boundary.
            /// </summary>
            /// <param name="instance">The live FSM instance to move.</param>
            /// <param name="processingGroup">The target processing group containing a compatible FSM definition.</param>
            /// <exception cref="ArgumentNullException">Thrown when <paramref name="instance"/> is null.</exception>
            /// <exception cref="ArgumentException">Thrown when <paramref name="processingGroup"/> is empty.</exception>
            public static void MoveInstance(FSMHandle instance, string processingGroup)
            {
                if (instance == null)
                {
                    throw new ArgumentNullException(nameof(instance));
                }

                if (string.IsNullOrWhiteSpace(processingGroup))
                {
                    throw new ArgumentException("Processing group cannot be null or empty.", nameof(processingGroup));
                }

                if (string.Equals(instance.ProcessingGroup, processingGroup, StringComparison.Ordinal))
                {
                    return;
                }

                Internal.QueueDeferredModification(() => Internal.MoveInstance(instance, processingGroup));
            }


            /// <summary>
            /// Dynamically adds a new state definition to an existing Finite State Machine blueprint
            /// at runtime.
            /// </summary>
            /// <remarks>
            /// This method allows you to extend the behavior of an FSM after it has been defined.
            /// It internally uses an <see cref="FSMModifier"/> to apply the changes.
            /// If a state with the given <paramref name="stateName"/> already exists in the FSM,
            /// its <c>onEnter</c>, <c>onUpdate</c>, and <c>onExit</c> actions will be updated.
            /// All active instances of this FSM definition will immediately reflect the added or
            /// updated state when they attempt to transition to or from it, or if they are
            /// currently in that state and its actions are modified.
            /// </remarks>
            /// <param name="fsmName">
            /// The unique name of the FSM blueprint to which the state will be added or updated.
            /// </param>
            /// <param name="stateName">
            /// The name of the state to add or update. This must be unique within the FSM.
            /// </param>
            /// <param name="processingGroup">
            /// The name of the processing group where the FSM definition is registered. Defaults to <c>"Update"</c>.
            /// </param>
            /// <param name="onEnter">
            /// An <see cref="Action{T}"/> to execute when an FSM instance enters this state. Can be <c>null</c>.
            /// </param>
            /// <param name="onUpdate">
            /// An <see cref="Action{T}"/> to execute when an FSM instance is in this state during an <see cref="Update(string)"/> call. Can be <c>null</c>.
            /// </param>
            /// <param name="onExit">
            /// An <see cref="Action{T}"/> to execute when an FSM instance exits this state. Can be <c>null</c>.
            /// </param>
            /// <exception cref="ArgumentException">
            /// Thrown if <paramref name="fsmName"/>, <paramref name="stateName"/>, or <paramref name="processingGroup"/>
            /// is null, empty, or consists only of white-space characters.
            /// </exception>
            /// <exception cref="KeyNotFoundException">
            /// Thrown if the FSM definition specified by <paramref name="fsmName"/> and <paramref name="processingGroup"/>
            /// cannot be found.
            /// </exception>
            public static void AddStateToFSM(string fsmName, string stateName, // Added stateName as a direct parameter
                Action<IStateContext> onEnter,
                Action<IStateContext> onUpdate,
                Action<IStateContext> onExit,
                string processingGroup = "Update") // Moved processingGroup to end for consistency
            {
                if (string.IsNullOrWhiteSpace(fsmName))
                {
                    throw new ArgumentException("FSM name cannot be null or empty.", nameof(fsmName));
                }
                if (string.IsNullOrWhiteSpace(stateName))
                {
                    throw new ArgumentException("State name cannot be null or empty.", nameof(stateName));
                }
                if (string.IsNullOrWhiteSpace(processingGroup))
                {
                    throw new ArgumentException("Processing group cannot be null or empty.", nameof(processingGroup));
                }

                var fsm = Internal.GetFSM(fsmName, processingGroup); // Assuming GetFSM can throw if not found
                if (fsm == null)
                {
                    throw new KeyNotFoundException($"FSM definition '{fsmName}' not found in processing group '{processingGroup}'.");
                }

                // Use the FSMBuilder instance method
                new FSMModifier(fsm).WithState(stateName, onEnter, onUpdate, onExit)
                   .ModifyDefinition(); // Builds and applies changes directly to the FSM instance
            }


            /// <summary>
            /// Dynamically adds a new transition between two states to an existing Finite State Machine blueprint.
            /// </summary>
            /// <remarks>
            /// The definition replaces any existing transition with the same source and destination.
            /// Use <see cref="FSM.AnyStateIdentifier"/> as the source to add or replace an Any-State transition.
            /// </remarks>
            /// <param name="fsmName">
            /// The unique name of the FSM blueprint to which the transition will be added or updated.
            /// </param>
            /// <param name="fromState">
            /// The name of the state from which the transition originates. Use <see cref="FSM.AnyStateIdentifier"/>
            /// to define a transition that can occur from any state.
            /// </param>
            /// <param name="toState">
            /// The name of the state to which the transition leads.
            /// </param>
            /// <param name="condition">
            /// A <see cref="Func{T, TResult}"/> that returns <c>true</c> when the transition should occur.
            /// This function operates on the <see cref="IStateContext"/>.
            /// </param>
            /// <param name="processingGroup">
            /// The name of the processing group where the FSM definition is registered. Defaults to <c>"Update"</c>.
            /// </param>
            /// <exception cref="ArgumentException">
            /// Thrown if <paramref name="fsmName"/>, <paramref name="fromState"/>, <paramref name="toState"/>,
            /// or <paramref name="processingGroup"/> is null, empty, or consists only of white-space characters,
            /// or if <paramref name="condition"/> is <c>null</c>.
            /// </exception>
            /// <exception cref="KeyNotFoundException">
            /// Thrown if the FSM definition specified by <paramref name="fsmName"/> and <paramref name="processingGroup"/>
            /// cannot be found.
            /// </exception>
            /// <exception cref="InvalidOperationException">
            /// Thrown if <paramref name="fromState"/> or <paramref name="toState"/> does not exist within the FSM's defined states,
            /// unless <paramref name="fromState"/> is <see cref="FSM.AnyStateIdentifier"/>.
            /// </exception>
            public static void AddTransition(string fsmName, string fromState, string toState, Func<IStateContext, bool> condition, string processingGroup = "Update")
            {
                if (string.IsNullOrWhiteSpace(fsmName))
                {
                    throw new ArgumentException("FSM name cannot be null or empty.", nameof(fsmName));
                }
                if (string.IsNullOrWhiteSpace(fromState))
                {
                    throw new ArgumentException("From state cannot be null or empty.", nameof(fromState));
                }
                if (string.IsNullOrWhiteSpace(toState))
                {
                    throw new ArgumentException("To state cannot be null or empty.", nameof(toState));
                }
                if (condition == null)
                {
                    throw new ArgumentException("Transition condition cannot be null.", nameof(condition));
                }
                if (string.IsNullOrWhiteSpace(processingGroup))
                {
                    throw new ArgumentException("Processing group cannot be null or empty.", nameof(processingGroup));
                }

                var fsm = Internal.GetFSM(fsmName, processingGroup);
                if (fsm == null)
                {
                    throw new KeyNotFoundException($"FSM definition '{fsmName}' not found in processing group '{processingGroup}'.");
                }

                fsm.AddTransition(fromState, toState, condition);
            }


            /// <summary>
            /// Destroys a definition and all of its registered instances in one processing group.
            /// </summary>
            /// <param name="fsmName">The definition name.</param>
            /// <param name="processingGroup">The processing group containing the definition; defaults to "Update".</param>
            /// <remarks>
            /// All handles are unregistered and counters cleared even if one or more state exit callbacks throw.
            /// Callback failures are reported to the caller after teardown completes.
            /// </remarks>
            /// <exception cref="ArgumentException">Thrown when the definition name or processing group is blank.</exception>
            /// <exception cref="AggregateException">Thrown after teardown if one or more exit callbacks fail.</exception>
            public static void DestroyFiniteStateMachine(string fsmName, string processingGroup = "Update")
            {
                if (string.IsNullOrWhiteSpace(fsmName))
                {
                    throw new ArgumentException("FSM name cannot be null or empty.", nameof(fsmName));
                }
                if (string.IsNullOrWhiteSpace(processingGroup))
                {
                    throw new ArgumentException("Processing group cannot be null or empty.", nameof(processingGroup));
                }

                if (!Internal.GetBuckets().TryGetValue(processingGroup, out var categoryBuckets))
                {
                    Error.InvokeInternalApiError($"Attempted to destroy FSM '{fsmName}' from non-existent processing group '{processingGroup}'.", null);
                    return;
                }

                if (!categoryBuckets.TryGetValue(fsmName, out var bucket))
                {
                    Error.InvokeInternalApiError($"Attempted to destroy non-existent FSM '{fsmName}' in processing group '{processingGroup}'.", null);
                    return;
                }

                var failures = new List<Exception>();
                var instances = new List<FSMHandle>(bucket.Instances);
                foreach (var instance in instances)
                {
                    try
                    {
                        instance.DestroyHandle();
                    }
                    catch (Exception ex)
                    {
                        failures.Add(ex);
                    }
                    finally
                    {
                        Error.ResetInstanceErrorCount(instance);
                    }
                }

                bucket.Instances.Clear();
                Error.ResetDefinitionErrorCount(fsmName, processingGroup);
                categoryBuckets.Remove(fsmName);

                if (failures.Count > 0)
                {
                    throw new AggregateException(
                        $"FSM definition '{fsmName}' in processing group '{processingGroup}' was removed, but one or more OnExit callbacks failed.",
                        failures);
                }
            }

            /// <summary>
            /// Checks if an FSM definition with the given name exists within the specified processing group.
            /// This is useful for verifying if an FSM blueprint has been registered before attempting
            /// to create instances or modify its definition.
            /// </summary>
            /// <param name="fsmName">
            /// The unique name of the FSM definition to check for existence.
            /// </param>
            /// <param name="processingGroup">
            /// The name of the processing group to search within. Defaults to <c>"Update"</c>.
            /// </param>
            /// <returns>
            /// <c>true</c> if the FSM definition exists in the specified group; otherwise, <c>false</c>.
            /// </returns>
            /// <exception cref="ArgumentException">
            /// Thrown if <paramref name="fsmName"/> or <paramref name="processingGroup"/> is null, empty,
            /// or consists only of white-space characters.
            /// </exception>
            public static bool Exists(string fsmName, string processingGroup = "Update")
            {
                if (string.IsNullOrWhiteSpace(fsmName))
                {
                    throw new ArgumentException("FSM name cannot be null or empty.", nameof(fsmName));
                }
                if (string.IsNullOrWhiteSpace(processingGroup))
                {
                    throw new ArgumentException("Processing group cannot be null or empty.", nameof(processingGroup));
                }

                if (!Internal.GetBuckets().TryGetValue(processingGroup, out var bucket))
                {
                    return false;
                }
                return bucket.ContainsKey(fsmName);
            }

 

            /// <summary>
            /// Retrieves the names of all FSM definitions currently registered
            /// within a specific processing group. This is useful for introspection, debugging, or
            /// for building dynamic UI elements that list available FSMs.
            /// </summary>
            /// <param name="processingGroup">
            /// The name of the processing group to query for FSM definitions. Defaults to <c>"Update"</c>.
            /// </param>
            /// <returns>
            /// A read-only collection of strings, where each string is the name of an FSM definition.
            /// If the processing group does not exist, an empty collection is returned.
            /// </returns>
            /// <exception cref="ArgumentException">
            /// Thrown if <paramref name="processingGroup"/> is null, empty, or consists only of white-space characters.
            /// </exception>
            public static IReadOnlyCollection<string> GetAllDefinitionNames(string processingGroup = "Update")
            {
                if (string.IsNullOrWhiteSpace(processingGroup))
                {
                    throw new ArgumentException("Processing group cannot be null or empty.", nameof(processingGroup));
                }

                if (!Internal.GetBuckets().TryGetValue(processingGroup, out var categoryBuckets))
                {
                    return new List<string>().AsReadOnly();
                }
                return categoryBuckets.Keys.ToList().AsReadOnly();
            }

            /// <summary>
            /// Retrieves all active, live instances of a specific FSM definition
            /// within a given processing group.
            /// </summary>
            /// <remarks>
            /// Each <see cref="FSMHandle"/> in the returned list represents a currently
            /// running Finite State Machine, bound to its own unique context object.
            /// This method allows you to inspect, manage, or interact with all live
            /// applications of a particular FSM blueprint.
            /// </remarks>
            /// <param name="fsmName">
            /// The name of the FSM definition whose active instances you want to retrieve.
            /// </param>
            /// <param name="processingGroup">
            /// The name of the processing group where the FSM definition is registered. Defaults to <c>"Update"</c>.
            /// </param>
            /// <returns>
            /// A read-only list of <see cref="FSMHandle"/> objects, each representing a live
            /// FSM instance derived from the specified definition.
            /// </returns>
            /// <exception cref="ArgumentException">
            /// Thrown if <paramref name="fsmName"/> or <paramref name="processingGroup"/> is null, empty,
            /// or consists only of white-space characters.
            /// </exception>
            /// <exception cref="KeyNotFoundException">
            /// Thrown if the FSM definition specified by <paramref name="fsmName"/> and <paramref name="processingGroup"/>
            /// cannot be found. Ensure the FSM has been defined prior to attempting to retrieve its instances.
            /// </exception>
            public static IReadOnlyList<FSMHandle> GetInstances(string fsmName, string processingGroup = "Update")
            {
                if (string.IsNullOrWhiteSpace(fsmName))
                {
                    throw new ArgumentException("FSM name cannot be null or empty.", nameof(fsmName));
                }
                if (string.IsNullOrWhiteSpace(processingGroup))
                {
                    throw new ArgumentException("Processing group cannot be null or empty.", nameof(processingGroup));
                }

                if (!Internal.GetBuckets().TryGetValue(processingGroup, out var categoryBuckets) || !categoryBuckets.TryGetValue(fsmName, out var bucket))
                {
                    
                    throw new KeyNotFoundException($"FSM definition '{fsmName}' not found in processing group '{processingGroup}'.");
                }
                return bucket.Instances.ToList().AsReadOnly();
            }


            /// <summary>
            /// Removes a processing group and tears down every definition and registered instance it contains.
            /// </summary>
            /// <param name="processingGroup">The processing group to remove.</param>
            /// <remarks>
            /// The group is removed even if one or more instance exit callbacks fail. All callback failures
            /// are collected and reported after teardown completes.
            /// </remarks>
            /// <exception cref="ArgumentException">Thrown when the processing group is blank.</exception>
            /// <exception cref="AggregateException">Thrown after group removal if one or more exit callbacks fail.</exception>
            public static void RemoveProcessingGroup(string processingGroup)
            {
                if (string.IsNullOrWhiteSpace(processingGroup))
                {
                    throw new ArgumentException("Processing group cannot be null or empty.", nameof(processingGroup));
                }

                if (!Internal.GetBuckets().TryGetValue(processingGroup, out var categoryBuckets))
                {
                    Error.InvokeInternalApiError(
                        $"Attempted to remove non-existent processing group '{processingGroup}'.",
                        null);
                    return;
                }

                var failures = new List<Exception>();
                var definitionNames = new List<string>(categoryBuckets.Keys);
                foreach (var definitionName in definitionNames)
                {
                    try
                    {
                        DestroyFiniteStateMachine(definitionName, processingGroup);
                    }
                    catch (AggregateException ex)
                    {
                        failures.AddRange(ex.InnerExceptions);
                    }
                    catch (Exception ex)
                    {
                        failures.Add(ex);
                    }
                }

                Internal.GetBuckets().Remove(processingGroup);

                if (failures.Count > 0)
                {
                    throw new AggregateException(
                        $"Processing group '{processingGroup}' was removed, but one or more OnExit callbacks failed.",
                        failures);
                }
            }

            /// <summary>
            /// Advances the FSM instance by one logical step. This involves executing the 'OnUpdate'
            /// action of the <see cref="FSMHandle.CurrentState"/> and evaluating all defined transitions
            /// from the <see cref="FSMHandle.CurrentState"/>. If a valid transition is found, the FSM will
            /// move to the next state, executing 'OnExit' for the old state and 'OnEnter' for the new state.
            /// </summary>
            /// <param name="processingGroup">Optional: A string identifying the process group for error reporting, defaults to "Update".</param>
            /// <remarks>
            /// **The Crucial Step for FSM Processing:**
            /// This <c>Update()</c> method is fundamental to the operation of an FSM instance. Without
            /// it being called, the FSM will not execute its state's update logic, evaluate transitions,
            /// or progress through its defined states. An FSM definition, no matter how intricate,
            /// remains static until its instances are actively updated.
            ///
            /// **How FSMs are "Ticked":**
            /// This method is primarily designed to be invoked by the <c>FsmApi</c>'s internal management
            /// system (e.g., via <c>FsmApi.Interaction.TickAll(string processingGroup)</c>). The API
            /// manages the periodic invocation of this method for all registered FSM instances
            /// within a given processing group, respecting their defined <c>ProcessRate</c>.
            ///
            /// **CAUTION: Manual Invocation (Advanced Use Only):**
            /// While publicly accessible, directly calling <c>Update()</c> manually from your application code
            /// should only be done by developers who possess a deep understanding of the FSM's internal
            /// processing cycle and lifecycle management. Manual invocation outside of the
            /// <c>FsmApi</c>'s managed loop can lead to:
            /// <list type="bullet">
            ///     <item><description>Unpredictable state behavior due to uncontrolled update rates.</description></item>
            ///     <item><description>Performance issues if not integrated into an efficient game loop or update scheduler.</description></item>
            ///     <item><description>Conflicts with the <c>FsmApi</c>'s internal error handling and instance management.</description></item>
            /// </list>
            /// Use with extreme care and only when building a highly customized, self-managed FSM update system.
            /// </remarks>
            public static void Update(string processingGroup = "Update")
            {
                
                var sw = Stopwatch.StartNew();
                Internal.TickAll(processingGroup);
               
                Internal.ProcessDeferredModifications();
                sw.Stop();
                if (sw.ElapsedMilliseconds > Internal.TickPerformanceWarningThresholdMs)
                {
                    string message = $"'Update' tick took {sw.ElapsedMilliseconds}ms. Threshold: {Internal.TickPerformanceWarningThresholdMs}ms.";
                    Error.InvokeInternalApiError(message, new Exception(message));
                }
            }

           

           

            /// <summary>
            /// Unregisters a specific FSM instance from the system, allowing it to be garbage collected
            /// if no other references exist. This method searches across all active FSM definitions
            /// in all groups to find and deregister the instance.
            /// </summary>
            /// <remarks>
            /// Use this method when a particular object managed by an FSM is no longer needed
            /// or is being destroyed (e.g., a game object being despawned), but its FSM definition
            /// might still be in use by other instances.
            /// <para>
            /// The instance's <see cref="FSMHandle.DestroyHandle"/> method will be called to ensure
            /// any <c>OnExit</c> logic for its current state is executed before it is removed
            /// from management.
            /// </para>
            /// If the instance is not found (e.g., it was already unregistered or never registered),
            /// a warning will be logged via <see cref="Error.InvokeInternalApiError(string, Exception)"/>.
            /// </remarks>
            /// <param name="instance">
            /// The <see cref="FSMHandle"/> of the specific live FSM instance to unregister.
            /// </param>
            /// <exception cref="ArgumentNullException">
            /// Thrown if the provided <paramref name="instance"/> is <c>null</c>.
            /// </exception>
            public static void DestroyInstance(FSMHandle instance)
            {
                if (instance == null)
                {
                    throw new ArgumentNullException(nameof(instance), "Cannot unregister a null FSM instance.");
                }

                Internal.DestroyInstance(instance);

                //bool removed = false;
                //// Iterate through all processing groups
                //foreach (var processingGroup in Internal.GetBuckets())
                //{
                //    // Iterate through all FSM definitions within each processing group
                //    foreach (var fsmBucket in processingGroup.Value.Values)
                //    {
                //        // Attempt to remove the instance from the processingGroup's list of instances
                //        if (fsmBucket.Instances.Remove(instance))
                //        {
                //            removed = true;
                //            // Call DestroyHandle to trigger OnExit logic
                //            instance.DestroyHandle();
                //            // Also remove its error count entry if it exists
                //            Error.ResetInstanceErrorCount(instance);
                //            return; // Instance found and removed, exit early.
                //        }
                //    }
                //}

                //if (!removed)
                //{
                //    // Log a warning if the instance wasn't found, indicating it might have already been removed.
                //    Error.InvokeInternalApiError(
                //        $"FSMHandle '{instance.Name}' not found in any registered FSM in any group for unregistration. It might have already been unregistered or was never registered.",
                //        null
                //    );
                //}
            }


           

            /// <summary>
            /// Dynamically removes a state definition from an existing Finite State Machine blueprint at runtime.
            /// </summary>
            /// <remarks>
            /// This method internally uses an <see cref="FSMModifier"/> to apply the changes.
            /// <para>
            /// When a state is removed, any active FSM instances currently in that state will be
            /// immediately transitioned. The transition target is determined as follows:
            /// <list type="bullet">
            ///     <item><description>If a valid <paramref name="fallbackStateName"/> is provided, instances will transition to that state.</description></item>
            ///     <item><description>If <paramref name="fallbackStateName"/> is null, empty, or consists only of white-space,
            ///           instances will instead transition to the FSM's <see cref="FSM.InitialState"/>.</description></item>
            /// </list>
            /// The `OnExit` action of the removed state will be called, followed by the `OnEnter` action
            /// of the determined fallback or initial state.
            /// </para>
            /// <para>
            /// If the specified state to remove does not exist in the FSM, a warning will be logged
            /// via <see cref="Error.InvokeInternalApiError(string, Exception)"/>.
            /// </para>
            /// </remarks>
            /// <param name="fsmName">
            /// The unique name of the FSM blueprint from which the state will be removed.
            /// </param>
            /// <param name="stateName">
            /// The name of the state to remove.
            /// </param>
            /// <param name="fallbackStateName">
            /// Preferred state for instances currently in the state being removed. If this name is
            /// missing from the FSM, null/empty/whitespace, or names the state being removed, instances
            /// fall back to the FSM's <see cref="FSM.InitialState"/>.
            /// </param>
            /// <param name="processingGroup">
            /// The name of the processing group where the FSM definition is registered. Defaults to <c>"Update"</c>.
            /// </param>
            /// <exception cref="ArgumentException">
            /// Thrown if <paramref name="fsmName"/>, <paramref name="stateName"/>, or <paramref name="processingGroup"/>
            /// is null, empty, or consists only of white-space characters.
            /// </exception>
            /// <exception cref="KeyNotFoundException">
            /// Thrown if the FSM definition specified by <paramref name="fsmName"/> and <paramref name="processingGroup"/>
            /// cannot be found.
            /// </exception>
            public static void RemoveStateFromFSM(string fsmName, string stateName, string fallbackStateName, string processingGroup = "Update")
            {
                if (string.IsNullOrWhiteSpace(fsmName))
                {
                    throw new ArgumentException("FSM name cannot be null or empty.", nameof(fsmName));
                }
                if (string.IsNullOrWhiteSpace(stateName))
                {
                    throw new ArgumentException("State name cannot be null or empty.", nameof(stateName));
                }
                if (string.IsNullOrWhiteSpace(processingGroup))
                {
                    throw new ArgumentException("Processing group cannot be null or empty.", nameof(processingGroup));
                }

                var fsm = Internal.GetFSM(fsmName, processingGroup);
                if (fsm == null)
                {
                    throw new KeyNotFoundException($"FSM definition '{fsmName}' not found in processing group '{processingGroup}'.");
                }

                // FSMModifier validates the requested fallback against the definition at application
                // time and falls back to InitialState when the requested name is absent or being removed.
                new FSMModifier(fsm)
                    .WithoutState(stateName, fallbackStateName)
                    .ModifyDefinition();
            }

           

            /// <summary>
            /// Dynamically removes a specific transition between two states from an existing Finite State Machine blueprint.
            /// </summary>
            /// <remarks>
            /// This method internally uses an <see cref="FSMModifier"/> to apply the changes.
            /// This allows for removing unwanted or obsolete paths in your FSM's logic at runtime.
            /// If the specified transition does not exist, a warning will be logged via <see cref="Error.InvokeInternalApiError(string, Exception)"/>.
            /// </remarks>
            /// <param name="fsmName">
            /// The unique name of the FSM blueprint from which the transition will be removed.
            /// </param>
            /// <param name="fromState">
            /// The name of the state from which the transition originates. Use <see cref="FSM.AnyStateIdentifier"/>
            /// to remove a transition that occurs from any state.
            /// </param>
            /// <param name="toState">
            /// The name of the state to which the transition leads.
            /// </param>
            /// <param name="processingGroup">
            /// The name of the processing group where the FSM definition is registered. Defaults to <c>"Update"</c>.
            /// </param>
            /// <exception cref="ArgumentException">
            /// Thrown if <paramref name="fsmName"/>, <paramref name="fromState"/>, <paramref name="toState"/>,
            /// or <paramref name="processingGroup"/> is null, empty, or consists only of white-space characters.
            /// </exception>
            /// <exception cref="KeyNotFoundException">
            /// Thrown if the FSM definition specified by <paramref name="fsmName"/> and <paramref name="processingGroup"/>
            /// cannot be found.
            /// </exception>
            public static void RemoveTransition(string fsmName, string fromState, string toState, string processingGroup = "Update")
            {
                if (string.IsNullOrWhiteSpace(fsmName))
                {
                    throw new ArgumentException("FSM name cannot be null or empty.", nameof(fsmName));
                }
                if (string.IsNullOrWhiteSpace(fromState))
                {
                    throw new ArgumentException("From state cannot be null or empty.", nameof(fromState));
                }
                if (string.IsNullOrWhiteSpace(toState))
                {
                    throw new ArgumentException("To state cannot be null or empty.", nameof(toState));
                }
                if (string.IsNullOrWhiteSpace(processingGroup))
                {
                    throw new ArgumentException("Processing group cannot be null or empty.", nameof(processingGroup));
                }

                var fsm = Internal.GetFSM(fsmName, processingGroup);
                if (fsm == null)
                {
                    throw new KeyNotFoundException($"FSM definition '{fsmName}' not found in processing group '{processingGroup}'.");
                }
                
                new FSMModifier(fsm).WithoutTransition(fromState, toState)
                   .ModifyDefinition();
            }

            /// <summary>
            /// Retrieves a live <see cref="FSMHandle"/> for a specific FSM instance.
            /// </summary>
            /// <remarks>
            /// This is the primary public method to access an existing, running FSM instance.
            /// It uses the provided FSM name, the unique context object associated with the instance,
            /// and its processing group to locate and return the correct handle. This allows you
            /// to check the FSM's current state or manually trigger a transition from outside
            /// of the FSM's own logic.
            /// </remarks>
            /// <param name="testFsmName">The name of the FSM blueprint, e.g., "PlayerMovementFSM".</param>
            /// <param name="context">The unique context object (e.g., your character controller or enemy AI object)
            /// that identifies a specific FSM instance.</param>
            /// <param name="processingGroup">The name of the group that this FSM instance belongs to.</param>
            /// <returns>
            /// A valid <see cref="FSMHandle"/> if a matching instance is found; otherwise, <c>null</c>.
            /// </returns>
            public static FSMHandle GetInstance(string testFsmName, IStateContext context, string processingGroup)
            {             
                return Internal.GetFSMHandle(testFsmName, context, processingGroup);
            }


            /// <summary>
            /// Returns the requested definition, creating and registering a blank definition when it does not exist.
            /// </summary>
            /// <param name="fsmName">Name of the FSM definition to retrieve or create.</param>
            /// <param name="processingGroup">Processing group in which to find or create the definition.</param>
            /// <returns>The existing definition or the newly registered blank definition.</returns>
            /// <remarks>
            /// Call <see cref="Exists(string, string)"/> first when the caller requires an already-built definition,
            /// such as before constructing an <see cref="FSMModifier"/>.
            /// </remarks>
            /// <exception cref="ArgumentException">Thrown when the definition name or processing group is invalid.</exception>
            public static FSM GetFSMDefinition(string fsmName, string processingGroup = "Update")
            {
                if (FsmApi.Internal.DoesFsmDefinitionExist(processingGroup, fsmName))
                {
                    return FsmApi.Internal.GetFSM(fsmName, processingGroup);
                }
                FSM fsm = new FSM() { Name = fsmName, ProcessingGroup = processingGroup };
                FsmApi.Internal.Register(fsmName, fsm, 0, processingGroup);
                return fsm;
            }
        
            /// <summary>Updates an integer-backed processing group.</summary>
            public static void Update(int processingGroupID)
            {
                IntegerBacked.FsmApi.Interaction.Update(processingGroupID);
            }

            /// <summary>Updates all integer-backed processing groups.</summary>
            public static void UpdateAllIntegerBacked()
            {
                IntegerBacked.FsmApi.Interaction.UpdateAll();
            }

            /// <summary>Unregisters an integer-backed definition.</summary>
            public static bool Unregister(int fsmID)
            {
                return IntegerBacked.FsmApi.Interaction.Unregister(fsmID);
            }

            /// <summary>Returns whether an integer-backed definition is registered.</summary>
            public static bool Contains(int fsmID)
            {
                return IntegerBacked.FsmApi.Interaction.Contains(fsmID);
            }

}


    }
}
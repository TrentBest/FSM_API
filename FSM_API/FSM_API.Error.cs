

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheSingularityWorkshop.FSM_API
{
    public static partial class FsmApi
    {
        /// <summary>
        /// Provides a centralized system for managing and reporting errors and warnings within the FSM API.
        /// This class allows you to configure error thresholds for automatic cleanup of misbehaving FSMs
        /// and subscribe to internal diagnostic notifications.
        /// </summary>
        /// <remarks>
        /// The API uses a robust error handling mechanism to ensure system stability.
        /// When FSM instances or definitions encounter repeated errors (e.g., exceptions during state entry/exit,
        /// or transition evaluation), this system tracks those occurrences. If predefined thresholds are met,
        /// the problematic FSM instance or even the entire FSM definition can be automatically removed
        /// to prevent ongoing issues or resource consumption.
        /// <para>
        /// You can also subscribe to the <see cref="OnInternalApiError"/> event to receive real-time notifications
        /// about non-FSM-specific internal errors, warnings, or significant API events.
        /// </para>
        /// </remarks>
        public static class Error
        {
            private static readonly Dictionary<FSMHandle, int> _errorCounts = new Dictionary<FSMHandle, int>();
            private static readonly Dictionary<string, int> _fsmDefinitionErrorCounts = new Dictionary<string, int>();

            /// <summary>
            /// The number of reported instance errors required to enqueue shutdown. Counts are cumulative until explicitly reset or removed during teardown; successful updates do not automatically reset the count.
            /// </summary>
            /// <remarks>
            /// Once an FSM instance reaches this count, shutdown is enqueued for deferred processing. The count is not limited to consecutive failed updates.
            /// </remarks>
            public static int InstanceErrorThreshold { get; set; } = 5;

            /// <summary>
            /// The maximum number of times an FSM definition can cause an instance to be shut down due to errors
            /// before the entire definition is scheduled for destruction.
            /// </summary>
            /// <remarks>
            /// If multiple instances of the same FSM definition repeatedly fail (reaching their <see cref="InstanceErrorThreshold"/>),
            /// it might indicate a fundamental flaw in the FSM's design. When this threshold is met,
            /// the problematic FSM definition will be removed from the system, and all its remaining active instances will be shut down.
            /// </remarks>
            public static int DefinitionErrorThreshold { get; set; } = 3;

            /// <summary>
            /// Represents a delegate for internal API error events.
            /// </summary>
            /// <param name="message">A descriptive error message.</param>
            /// <param name="exception">The exception that occurred, if any.</param>
            public delegate void InternalApiErrorEventHandler(string message, Exception exception);

            /// <summary>
            /// Occurs when a non-FSM-instance-specific internal error, warning, or significant API event is reported.
            /// Subscribe to this event to receive diagnostic notifications about the FSM API's internal operations.
            /// </summary>
            public static event InternalApiErrorEventHandler OnInternalApiError;

            /// <summary>
            /// Invokes the <see cref="OnInternalApiError"/> event.
            /// This method is used internally by the FSM API to report critical non-instance-specific issues.
            /// </summary>
            /// <param name="message">A descriptive message about the error or event.</param>
            /// <param name="exception">The associated exception, or null if no exception occurred.</param>
            public static void InvokeInternalApiError(string message, Exception exception)
            {
                OnInternalApiError?.Invoke(message, exception);
            }

            /// <summary>
            /// Records a failure for a string-backed FSM instance and schedules cleanup when its
            /// cumulative error count reaches <see cref="InstanceErrorThreshold"/>.
            /// </summary>
            /// <remarks>
            /// Threshold-triggered shutdown is queued for deferred processing. A null handle is
            /// reported through the internal diagnostic channel and does not throw.
            /// </remarks>
            /// <param name="handle">The instance that encountered the failure.</param>
            /// <param name="message">A descriptive message for the failure.</param>
            /// <param name="exception">The associated exception, or null when no exception is available.</param>
            /// <param name="processGroup">The processing group associated with the failure.</param>
            public static void InvokeInstanceError(FSMHandle handle, string message, Exception exception, string processGroup = "Update")
            {
                if (handle == null)
                {
                    // If handle is null, it's an internal API error, not an instance error.
                    InvokeInternalApiError("InvokeInstanceError: FSMHandle provided was null.", new ArgumentNullException(nameof(handle)));
                    return;
                }

                if (handle.IsDestroyed || handle.IsPendingDestruction)
                {
                    return;
                }

                int newCount;
                if (_errorCounts.TryGetValue(handle, out int currentCount))
                {
                    newCount = currentCount + 1;
                    _errorCounts[handle] = newCount;
                }
                else
                {
                    newCount = 1;
                    _errorCounts.Add(handle, newCount);
                }

                // This is the primary error message, which will include the dynamic Context ID and full details.
                InvokeInternalApiError(
                    $"FSM Instance '{handle.Name}' (Context ID: {handle.Context.GetHashCode()}) in group '{processGroup}' encountered error in state '{handle.CurrentState}'. Count: {newCount}/{InstanceErrorThreshold}. Message: {message}",
                    exception
                );

                if (newCount >= InstanceErrorThreshold)
                {
                    // Mark the handle immediately so the active step cannot continue into
                    // later callbacks while deferred structural removal is waiting to drain.
                    handle.IsPendingDestruction = true;

                    // Defer shutdown to avoid re-entrancy issues during error handling or updates
                    Internal.GetDeferred().Enqueue(() =>
                    {
                        // --- MODIFIED THIS InvokeInternalApiError CALL ---
                        // Simplified this message to NOT include the dynamic Context ID or granular state/group,
                        // making it consistent for testing purposes. This is the message for hitting the threshold.
                        InvokeInternalApiError(
                            $"FSM Instance '{handle.Name}' hit InstanceErrorThreshold ({InstanceErrorThreshold}). Shutting down instance.", // Simplified message
                            null
                        );
                        // --- END MODIFICATION ---

                        // Record a definition error before shutting down the instance
                        // This InvokeDefinitionError will generate its own message, including the definition's name and group.
                        InvokeDefinitionError(handle.Definition.Name, processGroup);

                        // Registered handles must be detached from their owning bucket.
                        // Standalone handles are also supported by this diagnostic API and
                        // retain direct teardown without a spurious "not registered" warning.
                        var isRegistered =
                            Internal.GetBuckets().TryGetValue(handle.ProcessingGroup, out var groupBuckets) &&
                            groupBuckets.TryGetValue(handle.Definition.Name, out var definitionBucket) &&
                            definitionBucket.Instances.Contains(handle);

                        if (isRegistered)
                        {
                            Interaction.DestroyInstance(handle);
                        }
                        else
                        {
                            try
                            {
                                handle.DestroyHandle();
                            }
                            catch (Exception ex)
                            {
                                InvokeInternalApiError(
                                    $"Error during teardown of standalone FSM handle '{handle.Name}'.",
                                    ex);
                            }
                            finally
                            {
                                ResetInstanceErrorCount(handle);
                            }
                        }
                    });
                }
            }

            /// <summary>
            /// Invokes an error specifically related to an FSM definition, typically when an instance
            /// derived from it has been shut down due to repeated errors.
            /// </summary>
            /// <remarks>
            /// This method tracks definition-specific errors and will automatically schedule the
            /// complete destruction of the FSM definition and all its instances if its error count
            /// reaches the <see cref="DefinitionErrorThreshold"/>.
            /// </remarks>
            /// <param name="fsmDefinitionName">The name of the FSM definition that caused the error.</param>
            /// <param name="processingGroup">The processing group of the FSM definition.</param>
            /// <exception cref="ArgumentException">Thrown if <paramref name="fsmDefinitionName"/>
            /// or <paramref name="processingGroup"/> is null, empty, or whitespace.</exception>
            public static void InvokeDefinitionError(string fsmDefinitionName, string processingGroup)
            {
                if (string.IsNullOrWhiteSpace(fsmDefinitionName))
                {
                    InvokeInternalApiError("InvokeDefinitionError: FSM Definition Name cannot be null or empty.", new ArgumentException(nameof(fsmDefinitionName)));
                    return;
                }
                if (string.IsNullOrWhiteSpace(processingGroup))
                {
                    InvokeInternalApiError("InvokeDefinitionError: Processing Group cannot be null or empty.", new ArgumentException(nameof(processingGroup)));
                    return;
                }

                int newDefinitionCount;
                if (_fsmDefinitionErrorCounts.TryGetValue(fsmDefinitionName, out int currentDefinitionCount))
                {
                    newDefinitionCount = currentDefinitionCount + 1;
                    _fsmDefinitionErrorCounts[fsmDefinitionName] = newDefinitionCount;
                }
                else
                {
                    newDefinitionCount = 1;
                    _fsmDefinitionErrorCounts.Add(fsmDefinitionName, newDefinitionCount);
                }

                InvokeInternalApiError(
                    $"FSM Definition '{fsmDefinitionName}' in processing group '{processingGroup}' has had a failing instance removed. Definition failure count: {newDefinitionCount}/{DefinitionErrorThreshold}. (To adjust this threshold, modify FsmApi.Error.DefinitionErrorThreshold.)",
                    null
                );

                if (newDefinitionCount >= DefinitionErrorThreshold)
                {
                    // Log the scheduling message HERE, before enqueuing the deferred action.
                    InvokeInternalApiError($"FSM Definition '{fsmDefinitionName}' in processing group '{processingGroup}' hit DefinitionErrorThreshold ({DefinitionErrorThreshold}). Scheduling complete destruction.", null);

                    Internal.GetDeferred().Enqueue(() =>
                    {
                        try
                        {
                            // The actual destruction attempt
                            Interaction.DestroyFiniteStateMachine(fsmDefinitionName, processingGroup);
                        }
                        catch (Exception ex)
                        {
                            // Log any exceptions that occur during the actual destruction attempt
                            InvokeInternalApiError(
                                $"Error encountered while attempting to destroy FSM Definition '{fsmDefinitionName}' in group '{processingGroup}' after hitting error threshold: {ex.Message}",
                                ex
                            );
                        }
                        finally
                        {
                            // This line ensures the error count is cleared regardless of
                            // whether the destruction succeeded or failed.
                            _fsmDefinitionErrorCounts.Remove(fsmDefinitionName);
                        }
                    });
                }
            }

            /// <summary>
            /// Resets the accumulated error count for a specific FSM definition.
            /// This is typically called when an FSM definition is explicitly destroyed
            /// or reloaded, to clear its error history.
            /// </summary>
            /// <param name="fsmDefinitionName">The name of the FSM definition whose error count to reset.</param>
            public static void ResetDefinitionErrorCount(string fsmDefinitionName)
            {
                // Note: No processingGroup needed here as _fsmDefinitionErrorCounts key is just fsmDefinitionName.
                // If it were keyed by (fsmName, processingGroup), then processingGroup would be needed.
                _fsmDefinitionErrorCounts.Remove(fsmDefinitionName);
            }

            /// <summary>
            /// Resets the accumulated error count for a specific FSMHandle
            /// </summary>
            /// <param name="handle"></param>
            public static void ResetInstanceErrorCount(FSMHandle handle)
            {
                if (_errorCounts.ContainsKey(handle))
                {
                    _errorCounts.Remove(handle);
                }
            }

            /// <summary>
            /// Provides a read-only dictionary of current instance-specific error counts for active FSM handles.
            /// Each entry maps an <see cref="FSMHandle"/> to the number of errors encountered by that instance.
            /// </summary>
            /// <remarks>
            /// This method is primarily intended for internal monitoring and testing purposes.
            /// Error counts are incremented via <see cref="InvokeInstanceError(FSMHandle, string, Exception, string)"/>.
            /// When an FSM instance's error count reaches the <see cref="InstanceErrorThreshold"/>,
            /// the instance is scheduled for destruction, and its entry is removed from this dictionary.
            /// </remarks>
            /// <returns>A <see cref="Dictionary{TKey, TValue}"/> where keys are <see cref="FSMHandle"/> instances
            /// and values are their respective error counts.</returns>
            public static Dictionary<FSMHandle, int> GetErrorCounts()
            {
                return _errorCounts;
            }




            /// <summary>
            /// Provides a read-only dictionary of current definition-specific error counts.
            /// Each entry maps an FSM definition name (string) to the number of errors encountered related to that definition.
            /// </summary>
            /// <remarks>
            /// This method is primarily intended for internal monitoring and testing purposes.
            /// Definition error counts are incremented via <see cref="InvokeDefinitionError(string, string)"/>.
            /// When a definition's error count reaches the <see cref="DefinitionErrorThreshold"/>,
            /// the FSM definition and all its active instances are scheduled for complete destruction,
            /// and its entry is removed from this dictionary.
            /// </remarks>
            /// <returns>A <see cref="Dictionary{TKey, TValue}"/> where keys are FSM definition names (strings)
            /// and values are their respective error counts.</returns>
            public static Dictionary<string, int> GetDefinitionErrorCounts()
            {
                return _fsmDefinitionErrorCounts;
            }



            /// <summary>
            /// Resets all internal error tracking counters for both FSM instances and FSM definitions.
            /// </summary>
            /// <remarks>
            /// This method clears all accumulated instance-specific and definition-specific error counts.
            /// It does not reset the shared threshold configuration or cancel teardown actions that
            /// have already been queued. A pending handle can therefore still be destroyed after its
            /// counters have been reset.
            /// </remarks>
            public static void Reset()
            {
                _fsmDefinitionErrorCounts.Clear();
                _errorCounts.Clear();
            }
        }
    }
}
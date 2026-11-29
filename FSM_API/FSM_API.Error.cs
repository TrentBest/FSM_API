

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
            private static readonly HashSet<FSMHandle> _pendingInstanceDestruction = new HashSet<FSMHandle>();
            private static readonly Dictionary<FSMDefinitionIdentity, int> _fsmDefinitionErrorCounts = new Dictionary<FSMDefinitionIdentity, int>();
            private static readonly HashSet<FSMDefinitionIdentity> _pendingDefinitionDestruction = new HashSet<FSMDefinitionIdentity>();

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
            /// Invokes the <see cref="OnInternalApiError"/> event synchronously.
            /// This method reports non-instance-specific errors, warnings, and significant API events.
            /// </summary>
            /// <remarks>
            /// Exceptions thrown by subscribed event handlers are not swallowed; they propagate to the caller
            /// and can interrupt the operation that raised the diagnostic.
            /// </remarks>
            /// <param name="message">A descriptive message about the error or event.</param>
            /// <param name="exception">The associated exception, or null if no exception occurred.</param>
            public static void InvokeInternalApiError(string message, Exception exception)
            {
                OnInternalApiError?.Invoke(message, exception);
            }

            /// <summary>
            /// Records an instance error and schedules deferred teardown when its cumulative threshold is reached.
            /// </summary>
            /// <param name="handle">The instance that encountered the error.</param>
            /// <param name="message">A descriptive message for the failure.</param>
            /// <param name="exception">The associated exception, or null when no exception is available.</param>
            /// <param name="processGroup">The processing group associated with the failure.</param>
            /// <remarks>
            /// A null handle is reported through <see cref="OnInternalApiError"/> and the method returns.
            /// Threshold cleanup is queued before diagnostic subscribers are invoked, so a subscriber exception
            /// does not cancel queued teardown. Exceptions from subscribers still propagate to the caller.
            /// </remarks>
            public static void InvokeInstanceError(FSMHandle handle, string message, Exception exception, string processGroup = "Update")
            {
                if (handle == null)
                {
                    InvokeInternalApiError("InvokeInstanceError: FSMHandle provided was null.", new ArgumentNullException(nameof(handle)));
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

                if (newCount >= InstanceErrorThreshold && _pendingInstanceDestruction.Add(handle))
                {
                    try
                    {
                        Internal.GetDeferred().Enqueue(() =>
                        {
                            if (!_pendingInstanceDestruction.Contains(handle))
                            {
                                return;
                            }
                            if (handle.IsDestroyed)
                            {
                                _errorCounts.Remove(handle);
                                _pendingInstanceDestruction.Remove(handle);
                                return;
                            }

                            var failures = new List<Exception>();
                            try
                            {
                                try
                                {
                                    InvokeInternalApiError(
                                        $"FSM Instance '{handle.Name}' hit InstanceErrorThreshold ({InstanceErrorThreshold}). Shutting down instance.",
                                        null);
                                }
                                catch (Exception ex)
                                {
                                    failures.Add(ex);
                                }

                                try
                                {
                                    InvokeDefinitionError(handle.Definition.Name, handle.ProcessingGroup);
                                }
                                catch (Exception ex)
                                {
                                    failures.Add(ex);
                                }

                                try
                                {
                                    if (!Internal.TryDestroyInstance(handle))
                                    {
                                        handle.DestroyHandle();
                                    }
                                }
                                catch (Exception ex)
                                {
                                    failures.Add(ex);
                                }
                            }
                            finally
                            {
                                _errorCounts.Remove(handle);
                                _pendingInstanceDestruction.Remove(handle);
                            }

                            if (failures.Count > 0)
                            {
                                throw new AggregateException(
                                    $"One or more operations failed while tearing down FSM instance '{handle.Name}'.",
                                    failures);
                            }
                        });
                    }
                    catch
                    {
                        _pendingInstanceDestruction.Remove(handle);
                        throw;
                    }
                }

                InvokeInternalApiError(
                    $"FSM Instance '{handle.Name}' (Context ID: {handle.Context.GetHashCode()}) in group '{processGroup}' encountered error in state '{handle.CurrentState}'. Count: {newCount}/{InstanceErrorThreshold}. Message: {message}",
                    exception);
            }

            /// <summary>
            /// Records a definition-level failure and schedules cleanup when its group-specific threshold is reached.
            /// </summary>
            /// <param name="fsmDefinitionName">The name of the FSM definition that caused the error.</param>
            /// <param name="processingGroup">The processing group containing that definition.</param>
            /// <remarks>
            /// Error counts are isolated by the pair of definition name and processing group.
            /// Threshold cleanup is queued before diagnostic subscribers are invoked.
            /// Invalid arguments are reported through <see cref="OnInternalApiError"/> and return without throwing.
            /// Exceptions thrown by diagnostic subscribers propagate to the caller.
            /// </remarks>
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

                var identity = new FSMDefinitionIdentity(fsmDefinitionName, processingGroup);
                int newDefinitionCount;
                if (_fsmDefinitionErrorCounts.TryGetValue(identity, out int currentDefinitionCount))
                {
                    newDefinitionCount = currentDefinitionCount + 1;
                    _fsmDefinitionErrorCounts[identity] = newDefinitionCount;
                }
                else
                {
                    newDefinitionCount = 1;
                    _fsmDefinitionErrorCounts.Add(identity, newDefinitionCount);
                }

                bool cleanupQueued = newDefinitionCount >= DefinitionErrorThreshold
                    && _pendingDefinitionDestruction.Add(identity);

                if (cleanupQueued)
                {
                    try
                    {
                        Internal.GetDeferred().Enqueue(() =>
                        {
                            if (!_pendingDefinitionDestruction.Contains(identity))
                            {
                                return;
                            }
                            if (!Interaction.Exists(fsmDefinitionName, processingGroup))
                            {
                                _fsmDefinitionErrorCounts.Remove(identity);
                                _pendingDefinitionDestruction.Remove(identity);
                                return;
                            }

                            var failures = new List<Exception>();
                            try
                            {
                                Interaction.DestroyFiniteStateMachine(fsmDefinitionName, processingGroup);
                            }
                            catch (Exception ex)
                            {
                                failures.Add(ex);
                            }
                            finally
                            {
                                _fsmDefinitionErrorCounts.Remove(identity);
                                _pendingDefinitionDestruction.Remove(identity);
                            }

                            if (failures.Count > 0)
                            {
                                try
                                {
                                    InvokeInternalApiError(
                                        $"Error encountered while destroying FSM Definition '{fsmDefinitionName}' in group '{processingGroup}' after reaching its error threshold.",
                                        new AggregateException(failures));
                                }
                                catch (Exception subscriberException)
                                {
                                    failures.Add(subscriberException);
                                }

                                throw new AggregateException(
                                    $"One or more operations failed while tearing down FSM definition '{fsmDefinitionName}' in group '{processingGroup}'.",
                                    failures);
                            }
                        });
                    }
                    catch
                    {
                        _pendingDefinitionDestruction.Remove(identity);
                        throw;
                    }
                }

                InvokeInternalApiError(
                    $"FSM Definition '{fsmDefinitionName}' in processing group '{processingGroup}' has had a failing instance removed. Definition failure count: {newDefinitionCount}/{DefinitionErrorThreshold}. (To adjust this threshold, modify FsmApi.Error.DefinitionErrorThreshold.)",
                    null);

                if (cleanupQueued)
                {
                    InvokeInternalApiError(
                        $"FSM Definition '{fsmDefinitionName}' in processing group '{processingGroup}' hit DefinitionErrorThreshold ({DefinitionErrorThreshold}). Scheduling complete destruction.",
                        null);
                }
            }

            /// <summary>
            /// Clears definition error counters for every processing group that contains the named definition. Already queued threshold destruction remains scheduled.
            /// </summary>
            /// <param name="fsmDefinitionName">The definition name whose counts should be cleared.</param>
            public static void ResetDefinitionErrorCount(string fsmDefinitionName)
            {
                if (string.IsNullOrWhiteSpace(fsmDefinitionName))
                {
                    return;
                }

                var identitiesToRemove = new HashSet<FSMDefinitionIdentity>();
                foreach (var identity in _fsmDefinitionErrorCounts.Keys)
                {
                    if (StringComparer.Ordinal.Equals(identity.Name, fsmDefinitionName))
                    {
                        identitiesToRemove.Add(identity);
                    }
                }
                foreach (var identity in _pendingDefinitionDestruction)
                {
                    if (StringComparer.Ordinal.Equals(identity.Name, fsmDefinitionName))
                    {
                        identitiesToRemove.Add(identity);
                    }
                }

                foreach (var identity in identitiesToRemove)
                {
                    _fsmDefinitionErrorCounts.Remove(identity);
                }
            }

            /// <summary>
            /// Clears the error counter for one definition identity. Already queued threshold destruction remains scheduled.
            /// </summary>
            /// <param name="fsmDefinitionName">The definition name.</param>
            /// <param name="processingGroup">The processing group containing the definition.</param>
            public static void ResetDefinitionErrorCount(string fsmDefinitionName, string processingGroup)
            {
                if (string.IsNullOrWhiteSpace(fsmDefinitionName) || string.IsNullOrWhiteSpace(processingGroup))
                {
                    return;
                }

                var identity = new FSMDefinitionIdentity(fsmDefinitionName, processingGroup);
                _fsmDefinitionErrorCounts.Remove(identity);
            }

            /// <summary>
            /// Clears the accumulated error count for a specific FSMHandle without cancelling already queued threshold destruction.
            /// </summary>
            /// <param name="handle"></param>
            public static void ResetInstanceErrorCount(FSMHandle handle)
            {
                if (handle == null)
                {
                    return;
                }

                _errorCounts.Remove(handle);
            }

            /// <summary>
            /// Returns a snapshot of the current instance-specific error counts.
            /// Each entry maps an <see cref="FSMHandle"/> to the number of errors recorded for that instance.
            /// </summary>
            /// <remarks>
            /// The returned dictionary is a copy. Mutating it does not change the API's internal counters.
            /// Counts are cumulative until explicitly reset or removed during instance teardown.
            /// </remarks>
            /// <returns>A snapshot dictionary keyed by <see cref="FSMHandle"/>.</returns>
            public static Dictionary<FSMHandle, int> GetErrorCounts()
            {
                return new Dictionary<FSMHandle, int>(_errorCounts);
            }




            /// <summary>
            /// Returns definition error counts aggregated by definition name across processing groups.
            /// </summary>
            /// <remarks>
            /// The returned dictionary is a snapshot. If the same definition name exists in multiple
            /// processing groups, its value is the sum of those independent definition counters.
            /// Use <see cref="GetDefinitionErrorCountsByIdentity"/> for exact per-group values.
            /// </remarks>
            /// <returns>A snapshot dictionary keyed by definition name.</returns>
            public static Dictionary<string, int> GetDefinitionErrorCounts()
            {
                var snapshot = new Dictionary<string, int>(StringComparer.Ordinal);
                foreach (var entry in _fsmDefinitionErrorCounts)
                {
                    if (snapshot.TryGetValue(entry.Key.Name, out int currentCount))
                    {
                        snapshot[entry.Key.Name] = currentCount + entry.Value;
                    }
                    else
                    {
                        snapshot.Add(entry.Key.Name, entry.Value);
                    }
                }

                return snapshot;
            }

            /// <summary>
            /// Returns exact definition error counts keyed by definition name and processing group.
            /// </summary>
            /// <remarks>The returned dictionary is a snapshot and does not expose internal counters.</remarks>
            /// <returns>A snapshot dictionary keyed by <see cref="FSMDefinitionIdentity"/>.</returns>
            public static Dictionary<FSMDefinitionIdentity, int> GetDefinitionErrorCountsByIdentity()
            {
                return new Dictionary<FSMDefinitionIdentity, int>(_fsmDefinitionErrorCounts);
            }

            /// <summary>
            /// Clears all accumulated string-backed instance and definition error counters.
            /// </summary>
            /// <remarks>
            /// This does not change threshold configuration or cancel already queued threshold destruction.
            /// Use the runtime reset path to discard queued work and pending teardown state.
            /// </remarks>
            public static void Reset()
            {
                _fsmDefinitionErrorCounts.Clear();
                _errorCounts.Clear();
            }

            /// <summary>
            /// Clears pending threshold-destruction markers when the runtime discards its deferred queue.
            /// </summary>
            internal static void ClearPendingThresholdDestruction()
            {
                _pendingInstanceDestruction.Clear();
                _pendingDefinitionDestruction.Clear();
            }
        }
    }
}
using Api = TheSingularityWorkshop.FSM_API.FsmApi;
using System;
using System.Collections.Generic;

namespace TheSingularityWorkshop.FSM_API.IntegerBacked
{
    /// <summary>
    /// Owns integer-backed FSM definitions and their live handles.
    /// </summary>
    /// <remarks>
    /// FSM identities are indexes into the definition array. The runtime therefore resolves an FSM
    /// definition by direct integer indexing rather than hashing an integer key. State identities use
    /// the same model inside <see cref="FSM"/>. The string-backed API remains a separate representation
    /// and is translated at the boundary rather than consulted by this runtime.
    /// </remarks>
    public sealed class FSMRuntime
    {
        private FSM[] _definitions = new FSM[0];
        private int[] _processCounters = new int[0];
        private readonly List<FSMHandleInt> _handles = new List<FSMHandleInt>();
        private readonly Dictionary<FSMHandleInt, int> _instanceErrorCounts = new Dictionary<FSMHandleInt, int>();
        private readonly Dictionary<int, int> _definitionErrorCounts = new Dictionary<int, int>();
        private readonly List<FSMHandleInt> _pendingRemovalHandles = new List<FSMHandleInt>();
        private readonly List<int> _pendingUnregisterIDs = new List<int>();
        private readonly Queue<Action> _pendingMutations = new Queue<Action>();
        private bool _isUpdating;
        private FSMHandleInt _activeHandle;
        private int _nextHandleID;

        /// <summary>
        /// Registers an integer-backed FSM definition for a processing group.
        /// Calls made from an update or lifecycle callback are committed in FIFO order at the
        /// end-of-tick structural mutation boundary.
        /// </summary>
        public void Register(FSM definition, int processingGroupID = 0)
        {
            if (definition == null)
            {
                throw new ArgumentNullException(nameof(definition));
            }

            if (definition.FSM_ID < 0 || definition.FSM_ID > FSM.MaximumSupportedArrayIndex)
            {
                throw new ArgumentOutOfRangeException(nameof(definition), "FSM IDs must be within the supported non-negative array-index range.");
            }

            if (_isUpdating)
            {
                if (_activeHandle != null && _activeHandle.FSM_ID == definition.FSM_ID)
                {
                    _activeHandle.IsPendingDestruction = true;
                }
                _pendingMutations.Enqueue(() => RegisterNow(definition, processingGroupID));
                return;
            }

            RegisterNow(definition, processingGroupID);
        }

        /// <summary>Returns whether an FSM definition is registered.</summary>
        public bool Contains(int fsmID)
        {
            return TryGetDefinition(fsmID, out _);
        }

        /// <summary>Gets a registered FSM definition by integer identity.</summary>
        public FSM GetDefinition(int fsmID)
        {
            return TryGetDefinition(fsmID, out var definition) ? definition : null;
        }

        /// <summary>Creates a live integer handle for a registered FSM definition. Initial state entry occurs on its first update.</summary>
        public FSMHandleInt CreateInstance(int fsmID, IStateContext context)
        {
            if (!TryGetDefinition(fsmID, out var definition))
            {
                throw new KeyNotFoundException($"FSM definition '{fsmID}' is not registered.");
            }

            var handle = new FSMHandleInt(definition, context, _nextHandleID++);

            // Match the string-backed lifecycle: creation registers the handle but
            // does not execute user callbacks. Initial entry runs on the first update.
            // This keeps CreateInstance side-effect-free and makes both representations
            // expose the same observable lifecycle ordering.
            handle.ErrorReporter = exception => RecordInstanceError(handle, exception);
            handle.IsRegistered = true;
            _handles.Add(handle);

            return handle;
        }

        /// <summary>Removes a live integer handle from this runtime.</summary>
        /// <returns><c>true</c> when the handle was registered with this runtime.</returns>
        public bool RemoveInstance(FSMHandleInt handle)
        {
            if (handle == null)
            {
                return false;
            }

            if (!_handles.Contains(handle))
            {
                return false;
            }

            if (_isUpdating)
            {
                if (ReferenceEquals(_activeHandle, handle))
                {
                    handle.IsPendingDestruction = true;
                }
                _pendingMutations.Enqueue(() => RemoveInstanceNow(handle));
                return true;
            }

            return RemoveInstanceNow(handle);
        }

        /// <summary>
        /// Returns the live handles belonging to an integer-backed FSM definition.
        /// </summary>
        /// <remarks>
        /// This is an inspection/modification path, not the runtime update hot path. The returned
        /// collection is a snapshot so callers can safely modify instances without invalidating the
        /// runtime's internal handle list.
        /// </remarks>
        public IReadOnlyCollection<FSMHandleInt> GetInstances(int fsmID)
        {
            var instances = new List<FSMHandleInt>();
            for (var i = 0; i < _handles.Count; i++)
            {
                if (_handles[i].FSM_ID == fsmID)
                {
                    instances.Add(_handles[i]);
                }
            }

            return instances.AsReadOnly();
        }

        /// <summary>
        /// Transfers one live handle to another registered integer-backed definition.
        /// The current source state must have an explicit entry in <paramref name="stateMapping"/>,
        /// and the mapped destination state must exist in the target definition.
        /// </summary>
        /// <remarks>
        /// The handle and context are preserved. Lifecycle entry/exit callbacks are not replayed;
        /// existing entry bookkeeping is retained to match the established string-backed transfer
        /// contract. The destination definition's processing group and cadence govern later updates.
        /// Requests made during an update are committed at the FIFO end-of-tick mutation boundary.
        /// This operation changes definition ownership; it is not per-handle scheduling reassignment.
        /// </remarks>
        /// <returns>
        /// True when the transfer commits immediately or is accepted into the mutation queue.
        /// A queued transfer can still be rejected at commit if its handle, target definition, or
        /// state mapping is no longer valid.
        /// </returns>
        public bool MoveInstance(
            FSMHandleInt handle,
            int targetFsmID,
            IReadOnlyDictionary<int, int> stateMapping)
        {
            if (handle == null || !_handles.Contains(handle) || !handle.IsRegistered ||
                handle.IsDestroyed || handle.IsPendingDestruction)
            {
                return false;
            }

            if (stateMapping == null)
            {
                throw new ArgumentNullException(nameof(stateMapping));
            }

            if (!TryGetDefinition(targetFsmID, out var targetDefinition))
            {
                return false;
            }

            var mapping = new Dictionary<int, int>();
            foreach (var pair in stateMapping)
            {
                mapping[pair.Key] = pair.Value;
            }
            if (mapping.Count == 0)
            {
                throw new ArgumentException("At least one source-to-target state mapping is required.", nameof(stateMapping));
            }

            if (_isUpdating)
            {
                _pendingMutations.Enqueue(() => MoveInstanceNow(handle, targetDefinition, mapping));
                return true;
            }

            return MoveInstanceNow(handle, targetDefinition, mapping);
        }

        /// <summary>
        /// Unregisters an FSM definition and removes its live instances from this runtime.
        /// Calls made during an update are committed after all instances selected at tick start
        /// have completed.
        /// </summary>
        /// <returns><c>true</c> when a definition was registered under the supplied ID.</returns>
        public bool Unregister(int fsmID)
        {
            if (!TryGetDefinition(fsmID, out _))
            {
                return false;
            }

            if (_isUpdating)
            {
                if (_activeHandle != null && _activeHandle.FSM_ID == fsmID)
                {
                    _activeHandle.IsPendingDestruction = true;
                }
                _pendingMutations.Enqueue(() => UnregisterNow(fsmID));
                return true;
            }

            return UnregisterNow(fsmID);
        }

        /// <summary>Updates eligible live instances in the specified processing group.</summary>
        public void Update(int processingGroupID)
        {
            BeginUpdate();
            try
            {
                // Snapshot both registries at tick start. Structural mutations requested by
                // callbacks are committed only after every selected instance has completed.
                var handlesAtTickStart = _handles.ToArray();
                var definitionsAtTickStart = (FSM[])_definitions.Clone();

                for (var i = 0; i < definitionsAtTickStart.Length; i++)
                {
                    var definition = definitionsAtTickStart[i];
                    if (definition == null || definition.ProcessingGroupID != processingGroupID || !ShouldProcess(definition))
                    {
                        continue;
                    }

                    UpdateDefinitionInstances(definition.FSM_ID, handlesAtTickStart);
                }
            }
            finally
            {
                EndUpdate();
            }
        }

        /// <summary>Updates eligible live instances regardless of processing group.</summary>
        public void UpdateAll()
        {
            BeginUpdate();
            try
            {
                var handlesAtTickStart = _handles.ToArray();
                var definitionsAtTickStart = (FSM[])_definitions.Clone();

                for (var i = 0; i < definitionsAtTickStart.Length; i++)
                {
                    var definition = definitionsAtTickStart[i];
                    if (definition != null && ShouldProcess(definition))
                    {
                        UpdateDefinitionInstances(definition.FSM_ID, handlesAtTickStart);
                    }
                }
            }
            finally
            {
                EndUpdate();
            }
        }

        /// <summary>Returns the number of live handles in a processing group.</summary>
        public int GetHandleCount(int processingGroupID)
        {
            var count = 0;
            for (var i = 0; i < _handles.Count; i++)
            {
                if (_handles[i].Definition.ProcessingGroupID == processingGroupID)
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>Returns a snapshot of accumulated integer-instance error counts.</summary>
        public Dictionary<FSMHandleInt, int> GetInstanceErrorCounts()
        {
            return new Dictionary<FSMHandleInt, int>(_instanceErrorCounts);
        }

        /// <summary>Returns a snapshot of accumulated integer-definition error counts.</summary>
        public Dictionary<int, int> GetDefinitionErrorCounts()
        {
            return new Dictionary<int, int>(_definitionErrorCounts);
        }

        /// <summary>Clears the accumulated error count for one integer-backed instance.</summary>
        public void ResetInstanceErrorCount(FSMHandleInt handle)
        {
            if (handle != null)
            {
                _instanceErrorCounts.Remove(handle);
            }
        }

        /// <summary>Clears the accumulated error count for one integer-backed definition.</summary>
        public void ResetDefinitionErrorCount(int fsmID)
        {
            _definitionErrorCounts.Remove(fsmID);
        }

        private bool ShouldProcess(FSM definition)
        {
            if (definition.ProcessRate < 0)
            {
                return true;
            }

            if (definition.ProcessRate == 0)
            {
                return false;
            }

            var counter = _processCounters[definition.FSM_ID] + 1;
            if (counter < definition.ProcessRate)
            {
                _processCounters[definition.FSM_ID] = counter;
                return false;
            }

            _processCounters[definition.FSM_ID] = 0;
            return true;
        }

        private void UpdateDefinitionInstances(int fsmID, FSMHandleInt[] handlesAtTickStart)
        {
            for (var i = 0; i < handlesAtTickStart.Length; i++)
            {
                var handle = handlesAtTickStart[i];
                if (!handle.IsRegistered || handle.IsDestroyed || handle.IsPendingDestruction ||
                    handle.FSM_ID != fsmID || !handle.IsValid)
                {
                    continue;
                }

                _activeHandle = handle;
                try
                {
                    handle.Update();
                }
                finally
                {
                    _activeHandle = null;
                }
            }
        }

        private void RecordInstanceError(FSMHandleInt handle, Exception exception)
        {
            var count = _instanceErrorCounts.TryGetValue(handle, out var current) ? current + 1 : 1;
            _instanceErrorCounts[handle] = count;
            Api.Error.InvokeInternalApiError(
                $"Integer FSM instance '{handle.FSM_ID}' (handle {handle.Id}, context ID: {handle.Context?.GetHashCode() ?? 0}) " +
                $"in processing group '{handle.Definition.ProcessingGroupID}' failed in state '{handle.CurrentStateID}'. " +
                $"Count: {count}/{Api.Error.InstanceErrorThreshold}.", exception);

            if (count < Api.Error.InstanceErrorThreshold || handle.IsPendingDestruction)
            {
                return;
            }

            handle.IsPendingDestruction = true;
            _pendingRemovalHandles.Add(handle);

            var definitionCount = _definitionErrorCounts.TryGetValue(handle.FSM_ID, out var previous) ? previous + 1 : 1;
            _definitionErrorCounts[handle.FSM_ID] = definitionCount;
            Api.Error.InvokeInternalApiError(
                $"Integer FSM definition '{handle.FSM_ID}' recorded a failing instance removal. " +
                $"Definition failure count: {definitionCount}/{Api.Error.DefinitionErrorThreshold}.", null);

            if (definitionCount >= Api.Error.DefinitionErrorThreshold && !_pendingUnregisterIDs.Contains(handle.FSM_ID))
            {
                _pendingUnregisterIDs.Add(handle.FSM_ID);
                Api.Error.InvokeInternalApiError(
                    $"Integer FSM definition '{handle.FSM_ID}' reached its definition error threshold. " +
                    "Unregistration is scheduled for the end of this update tick.", null);
            }
        }

        private void BeginUpdate()
        {
            if (_isUpdating)
            {
                throw new InvalidOperationException("Nested updates on the same integer FSM runtime are not supported.");
            }

            _isUpdating = true;
        }

        private void EndUpdate()
        {
            try
            {
                ProcessPendingLifecycleChanges();
            }
            finally
            {
                _isUpdating = false;
            }
        }

        private void ProcessPendingLifecycleChanges()
        {
            // Keep the mutation boundary active while teardown callbacks run. Any new
            // structural requests made by those callbacks join this FIFO and are drained
            // before the runtime becomes externally mutable again.
            while (_pendingMutations.Count > 0 || _pendingUnregisterIDs.Count > 0 || _pendingRemovalHandles.Count > 0)
            {
                while (_pendingMutations.Count > 0)
                {
                    _pendingMutations.Dequeue().Invoke();
                }

                if (_pendingUnregisterIDs.Count > 0)
                {
                    var definitions = _pendingUnregisterIDs.ToArray();
                    _pendingUnregisterIDs.Clear();
                    for (var i = 0; i < definitions.Length; i++)
                    {
                        UnregisterNow(definitions[i]);
                    }
                }

                if (_pendingRemovalHandles.Count > 0)
                {
                    var handles = _pendingRemovalHandles.ToArray();
                    _pendingRemovalHandles.Clear();
                    for (var i = 0; i < handles.Length; i++)
                    {
                        RemoveInstanceNow(handles[i]);
                    }
                }
            }
        }

        private bool MoveInstanceNow(
            FSMHandleInt handle,
            FSM targetDefinition,
            IReadOnlyDictionary<int, int> stateMapping)
        {
            // A prior FIFO mutation may already have removed or destroyed this handle.
            // Removal/unregistration therefore wins over a stale queued transfer.
            if (handle == null || !_handles.Contains(handle) || !handle.IsRegistered ||
                handle.IsDestroyed || handle.IsPendingDestruction ||
                _pendingRemovalHandles.Contains(handle) || _pendingUnregisterIDs.Contains(handle.FSM_ID))
            {
                return false;
            }

            if (_pendingUnregisterIDs.Contains(targetDefinition.FSM_ID))
            {
                Api.Error.InvokeInternalApiError(
                    $"Integer FSM instance transfer to definition '{targetDefinition.FSM_ID}' was rejected because target teardown is already pending.",
                    null);
                return false;
            }

            // Do not silently transfer into a replacement definition that reused the same ID
            // after this request was accepted.
            if (!TryGetDefinition(targetDefinition.FSM_ID, out var registeredTarget) ||
                !ReferenceEquals(registeredTarget, targetDefinition))
            {
                Api.Error.InvokeInternalApiError(
                    $"Integer FSM instance transfer to definition '{targetDefinition.FSM_ID}' was rejected because the target definition was removed or replaced before commit.",
                    null);
                return false;
            }

            if (ReferenceEquals(handle.Definition, targetDefinition))
            {
                return false;
            }

            var sourceStateID = handle.CurrentStateID;
            if (!stateMapping.TryGetValue(sourceStateID, out var targetStateID))
            {
                Api.Error.InvokeInternalApiError(
                    $"Integer FSM instance transfer from definition '{handle.FSM_ID}' to '{targetDefinition.FSM_ID}' was rejected: no explicit mapping exists for current source state '{sourceStateID}'.",
                    null);
                return false;
            }

            if (!targetDefinition.HasState(targetStateID))
            {
                Api.Error.InvokeInternalApiError(
                    $"Integer FSM instance transfer from definition '{handle.FSM_ID}' to '{targetDefinition.FSM_ID}' was rejected: mapped destination state '{targetStateID}' does not exist.",
                    null);
                return false;
            }

            // Preserve handle/context identity and lifecycle entry bookkeeping. As with the
            // string-backed definition transfer, target Enter is not replayed implicitly.
            handle.Definition = targetDefinition;
            handle.CurrentStateID = targetStateID;
            return true;
        }

        private void RegisterNow(FSM definition, int processingGroupID)
        {
            definition.ProcessingGroupID = processingGroupID;
            EnsureDefinitionCapacity(definition.FSM_ID + 1);

            if (_definitions[definition.FSM_ID] != null)
            {
                _definitions[definition.FSM_ID] = null;
                _definitionErrorCounts.Remove(definition.FSM_ID);
                RemoveDefinitionInstances(definition.FSM_ID);
            }

            _definitions[definition.FSM_ID] = definition;
            _processCounters[definition.FSM_ID] = 0;
        }

        private bool UnregisterNow(int fsmID)
        {
            if (!TryGetDefinition(fsmID, out _))
            {
                return false;
            }

            _definitions[fsmID] = null;
            _processCounters[fsmID] = 0;
            _definitionErrorCounts.Remove(fsmID);
            RemoveDefinitionInstances(fsmID);
            return true;
        }

        private bool RemoveInstanceNow(FSMHandleInt handle)
        {
            if (handle == null)
            {
                return false;
            }

            var index = _handles.IndexOf(handle);
            if (index < 0)
            {
                return false;
            }

            RemoveHandleAt(index);
            return true;
        }

        private void RemoveDefinitionInstances(int fsmID)
        {
            // Detach every matching handle before invoking any Exit callback. Exit
            // callbacks are user code and may re-enter this runtime; removing handles
            // one at a time while iterating _handles lets nested removals invalidate
            // the outer loop's indexes or leave siblings behind.
            var removed = new List<FSMHandleInt>();
            for (var i = _handles.Count - 1; i >= 0; i--)
            {
                var handle = _handles[i];
                if (handle.FSM_ID != fsmID)
                {
                    continue;
                }

                _handles.RemoveAt(i);
                handle.IsRegistered = false;
                handle.IsPendingDestruction = false;
                handle.ErrorReporter = null;
                _instanceErrorCounts.Remove(handle);
                removed.Add(handle);
            }

            for (var i = 0; i < removed.Count; i++)
            {
                removed[i].DestroyHandle();
            }
        }

        private void RemoveHandleAt(int index)
        {
            var handle = _handles[index];
            _handles.RemoveAt(index);
            handle.IsRegistered = false;
            handle.IsPendingDestruction = false;
            handle.ErrorReporter = null;
            _instanceErrorCounts.Remove(handle);
            handle.DestroyHandle();
        }

        private bool TryGetDefinition(int fsmID, out FSM definition)
        {
            if (fsmID >= 0 && fsmID < _definitions.Length)
            {
                definition = _definitions[fsmID];
                return definition != null;
            }

            definition = null;
            return false;
        }

        private void EnsureDefinitionCapacity(int requiredLength)
        {
            if (requiredLength <= _definitions.Length)
            {
                return;
            }

            if (requiredLength > FSM.MaximumSupportedArrayIndex + 1)
            {
                throw new ArgumentOutOfRangeException(nameof(requiredLength), "Definition array capacity exceeds the supported integer-backed limit.");
            }

            var newLength = _definitions.Length == 0 ? 4 : _definitions.Length;
            while (newLength < requiredLength)
            {
                newLength = newLength >= (FSM.MaximumSupportedArrayIndex + 1) / 2
                    ? FSM.MaximumSupportedArrayIndex + 1
                    : newLength * 2;
            }

            Array.Resize(ref _definitions, newLength);
            Array.Resize(ref _processCounters, newLength);
        }
    }
}

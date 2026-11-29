using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using NUnit.Framework;

using TheSingularityWorkshop.FSM_API;
using FsmApi = FSM_API.FsmApi;
using LegacyApi = TheSingularityWorkshop.FSM_API.FSM_API;
using TheSingularityWorkshop.FSM_API.Tests;


namespace TheSingularityWorkshop.FSM_API.Tests.Error
{
    /// <summary>
    /// 
    /// </summary>
    [TestFixture]
    public class FSM_API_ErrorAPI_Tests
    {
        // Lists to capture data from the OnInternalApiError event handler
        private List<string> _capturedErrorMessages;
        private List<Exception> _capturedExceptions;
        private int _eventInvokeCount;
        private int _previousInstanceErrorThreshold;
        private int _previousDefinitionErrorThreshold;
        /// <summary>
        /// 
        /// </summary>
        [SetUp]
        public void Setup()
        {
            _previousInstanceErrorThreshold = FsmApi.Error.InstanceErrorThreshold;
            _previousDefinitionErrorThreshold = FsmApi.Error.DefinitionErrorThreshold;
            FsmApi.Error.InstanceErrorThreshold = 5;
            FsmApi.Error.DefinitionErrorThreshold = 3;

            // Reset API for a clean slate, clearing FSMs and Handles
            LegacyApi.Internal.ResetAPI(true);

            // Explicitly reset the Error API's internal state
            FsmApi.Error.Reset();

            // Initialize capture lists and counters
            _capturedErrorMessages = new List<string>();
            _capturedExceptions = new List<Exception>();
            _eventInvokeCount = 0;

            // Subscribe to the OnInternalApiError event before each test
            FsmApi.Error.OnInternalApiError += OnInternalApiError_Handler;
        }
        /// <summary>
        /// 
        /// </summary>
        [TearDown]
        public void Teardown()
        {
            // Unsubscribe and restore static configuration to prevent cross-test interference.
            FsmApi.Error.OnInternalApiError -= OnInternalApiError_Handler;
            FsmApi.Error.Reset();
            FsmApi.Error.InstanceErrorThreshold = _previousInstanceErrorThreshold;
            FsmApi.Error.DefinitionErrorThreshold = _previousDefinitionErrorThreshold;
        }

        // Event handler to capture event data
        private void OnInternalApiError_Handler(string message, Exception exception)
        {
            _capturedErrorMessages.Add(message);
            _capturedExceptions.Add(exception);
            _eventInvokeCount++;
        }

        /// <summary>
        /// 
        /// </summary>
        [Test]
        public void InvokeInternalApiError_EventFiresAndCapturesData()
        {
            string testMessage = "This is a test internal error message.";
            var testException = new InvalidOperationException("Test exception details.");

            FsmApi.Error.InvokeInternalApiError(testMessage, testException);

            Assert.That(_eventInvokeCount, Is.EqualTo(1), "OnInternalApiError event should have been invoked exactly once.");
            Assert.That(_capturedErrorMessages.Count, Is.EqualTo(1), "Should have captured one error message.");
            Assert.That(_capturedErrorMessages[0], Is.EqualTo(testMessage), "Captured message should match the invoked message.");
            Assert.That(_capturedExceptions[0].Message, Is.EqualTo(testException.Message), "Captured exception message should match the original exception message.");
        }
        /// <summary>
        /// 
        /// </summary>
        [Test]
        public void InvokeInternalApiError_WithNullExceptionIsHandledCorrectly()
        {
            string testMessage = "Error message with no associated exception.";

            FsmApi.Error.InvokeInternalApiError(testMessage, null);

            Assert.That(_eventInvokeCount, Is.EqualTo(1), "OnInternalApiError event should have been invoked.");
            Assert.That(_capturedErrorMessages.Count, Is.EqualTo(1), "Should have captured one error message.");
            Assert.That(_capturedErrorMessages[0], Is.EqualTo(testMessage), "Captured message should match.");
            Assert.That(_capturedExceptions[0], Is.Null, "Captured exception should be null when none is provided.");
        }

        /// <summary>
        /// 
        /// </summary>
        [Test]
        public void InvokeInternalApiError_MultipleInvocationsAreAllCaptured()
        {
            FsmApi.Error.InvokeInternalApiError("Error 1", new Exception("Ex1"));
            FsmApi.Error.InvokeInternalApiError("Error 2", new InvalidOperationException("Ex2"));

            Assert.That(_eventInvokeCount, Is.EqualTo(2), "Both error invocations should trigger the event.");
            Assert.That(_capturedErrorMessages[0], Is.EqualTo("Error 1"));
            Assert.That(_capturedErrorMessages[1], Is.EqualTo("Error 2"));
            Assert.That(_capturedExceptions[0], Is.InstanceOf(typeof(Exception)), "The first captured exception should be of type Exception.");
            Assert.That(_capturedExceptions[1], Is.InstanceOf(typeof(InvalidOperationException)), "The second captured exception should be of type InvalidOperationException.");
        }


        /// <summary>
        /// 
        /// </summary>
        [Test]
        public void InvokeInstanceError_CountsErrorsCorrectlyAndIncludesThresholdInfoInMessage()
        {
            FsmApi.Error.InstanceErrorThreshold = 5; // Set a specific threshold for this test
            var mockFsm = new FSM { Name = "InstanceTestFSM" };
            // The state and group names for the message come from the FsmApi.Error.InvokeInstanceError formatting.
            var mockContext = new MockStateContext("ActiveState", mockFsm.Name);
            var handle = new FSMHandle(mockFsm, mockContext); // Create a new handle instance

            // Clear captured messages and reset event count before the first invocation for clean testing.
            _capturedErrorMessages.Clear();
            _eventInvokeCount = 0;

            // --- First Invocation ---
            FsmApi.Error.InvokeInstanceError(handle, "Instance error occurred.", null);
            Assert.That(FsmApi.Error.GetErrorCounts()[handle], Is.EqualTo(1), "Instance error count should be 1.");
            Assert.That(_eventInvokeCount, Is.EqualTo(1));

            // Assert the parts of the message that are constant,
            // allowing for the dynamic 'Context ID' in the middle.
            // Part 1: Start of the message up to "Context ID: "
            Assert.That(_capturedErrorMessages[0],
                        Does.StartWith($"FSM Instance '{mockFsm.Name}' (Context ID: "),
                        "Message should start with FSM Instance name and 'Context ID:' prefix.");

            // Part 2: The rest of the message after the dynamic Context ID
            Assert.That(_capturedErrorMessages[0],
                        Does.Contain($") in group 'Update' encountered error in state '__ANY_STATE__'. Count: 1/5. Message: Instance error occurred."),
                        "Message should contain group, state, count, and error message for first invocation, after Context ID.");

            // --- Second Invocation ---
            _capturedErrorMessages.Clear(); // Clear captured messages for the second invocation
            _eventInvokeCount = 0; // Reset event count

            FsmApi.Error.InvokeInstanceError(handle, "Another instance error.", new ApplicationException());
            Assert.That(FsmApi.Error.GetErrorCounts()[handle], Is.EqualTo(2), "Instance error count should be 2.");
            Assert.That(_eventInvokeCount, Is.EqualTo(1)); // Event count should be 1 for this second invocation

            // Assert the constant parts for the second message.
            Assert.That(_capturedErrorMessages[0],
                        Does.StartWith($"FSM Instance '{mockFsm.Name}' (Context ID: "),
                        "Message should start with FSM Instance name and 'Context ID:' prefix for second invocation.");

            Assert.That(_capturedErrorMessages[0],
                        Does.Contain($") in group 'Update' encountered error in state '__ANY_STATE__'. Count: 2/5. Message: Another instance error."),
                        "Message should contain group, state, count, and error message for second invocation, after Context ID.");
        }
        /// <summary>
        /// 
        /// </summary>
        [Test]
        public void InvokeInstanceError_ThresholdReached_SchedulesInstanceDestructionAndDefinitionError()
        {
            // Ensure FsmApi.Error.ResetAllErrorCounts() clears _fsmDefinitionErrorCounts for a clean test environment.
            FsmApi.Error.Reset();

            FsmApi.Error.InstanceErrorThreshold = 2; // Set instance threshold to 2 for easy testing
            FsmApi.Error.DefinitionErrorThreshold = 1; // Set definition threshold to 1 for this test

            var mockFsm = new FSM { Name = "FSM_Instance_To_Destroy" };
            var mockContext = new MockStateContext("StateX", mockFsm.Name);
            var handle = new FSMHandle(mockFsm, mockContext);

            // Clear captured messages and reset count before invocations for clean testing.
            _capturedErrorMessages.Clear();
            _capturedExceptions.Clear();
            _eventInvokeCount = 0;

            // --- ACT ---
            // Invoke error once (generates message 1: Instance error with count 1/2)
            FsmApi.Error.InvokeInstanceError(handle, "First instance error.", null);

            // Invoke error a second time, which should hit the instance threshold.
            // This generates message 2 (main error with count 2/2) AND enqueues deferred actions
            // (instance shutdown, definition error and its subsequent cleanup).
            FsmApi.Error.InvokeInstanceError(handle, "Second instance error - Threshold reached!", null);

            // --- ASSERTIONS AFTER INVOKE (BEFORE DEFERRED ACTION PROCESSING) ---
            // At this point, only the two direct InvokeInternalApiError calls (from each InvokeInstanceError)
            // should have been processed. The shutdown, definition errors, and destruction warnings are deferred.
            Assert.That(_eventInvokeCount, Is.EqualTo(2), "Two error events should be invoked immediately: one for each instance error.");

            // Message 1: From the first invocation of InvokeInstanceError (full detail)
            Assert.That(_capturedErrorMessages[0], Does.StartWith($"FSM Instance '{mockFsm.Name}' (Context ID: "));
            Assert.That(_capturedErrorMessages[0], Does.Contain($") in group 'Update' encountered error in state '__ANY_STATE__'. Count: 1/2. Message: First instance error."));

            // Message 2: From the second invocation of InvokeInstanceError (full detail)
            Assert.That(_capturedErrorMessages[1], Does.StartWith($"FSM Instance '{mockFsm.Name}' (Context ID: "));
            Assert.That(_capturedErrorMessages[1], Does.Contain($") in group 'Update' encountered error in state '__ANY_STATE__'. Count: 2/2. Message: Second instance error - Threshold reached!"));


            // --- PROCESS DEFERRED ACTIONS ---
            // This will execute the instance shutdown, InvokeDefinitionError, and DestroyHandle.
            // InvokeDefinitionError will itself log messages and enqueue another deferred action for definition destruction.
            LegacyApi.Internal.ProcessDeferredModifications();

            // --- ASSERTIONS AFTER DEFERRED ACTION PROCESSING ---
            // We expect 6 total messages now.
            Assert.That(_eventInvokeCount, Is.EqualTo(6), "Total event count should be 6 after deferred actions: 2 instance errors + 1 instance shutdown + 2 definition errors + 1 from DestroyHandle().");

            // Verify the handle's error count is cleared
            Assert.That(FsmApi.Error.GetErrorCounts().ContainsKey(handle), Is.False, "Instance error count for destroyed handle should be removed.");

            // Verify the definition error count is removed (as its destruction path has been triggered).
            Assert.That(FsmApi.Error.GetDefinitionErrorCounts().ContainsKey(mockFsm.Name), Is.False,
                "Definition error count for the FSM definition should be removed after its destruction is scheduled/completed.");

            // Message 3 (index 2 in the list): The simplified instance shutdown message (triggered by deferred action)
            Assert.That(_capturedErrorMessages[2],
                        Is.EqualTo($"FSM Instance '{mockFsm.Name}' hit InstanceErrorThreshold ({FsmApi.Error.InstanceErrorThreshold}). Shutting down instance."),
                        "Third captured message should be the simplified instance shutdown message (from deferred action).");

            // Message 4 (index 3 in the list): The definition error count message (from InvokeDefinitionError inside deferred action)
            Assert.That(_capturedErrorMessages[3], Does.Contain($"FSM Definition '{mockFsm.Name}' in processing group 'Update' has had a failing instance removed. Definition failure count: 1/1."), "Definition error message for count should be logged.");

            // Message 5 (index 4 in the list): The definition destruction scheduling message (from InvokeDefinitionError hitting its threshold)
            Assert.That(_capturedErrorMessages[4], Does.Contain($"FSM Definition '{mockFsm.Name}' in processing group 'Update' hit DefinitionErrorThreshold (1). Scheduling complete destruction."), "Definition destruction scheduling message should be logged.");

            // Message 6 (index 5 in the list): The error from DestroyHandle()
            // --- UPDATED THIS ASSERTION TO MATCH THE ACTUAL MESSAGE ---
            Assert.That(_capturedErrorMessages[5], Is.EqualTo($"Attempted to destroy FSM '{mockFsm.Name}' from non-existent processing group '{mockFsm.ProcessingGroup}'."));
        }

        /// <summary>
        /// 
        /// </summary>
        [Test]
        public void ResetInstanceErrorCount_ClearsSpecificHandle()
        {
            var mockFsm1 = new FSM { Name = "FSM1" };
            var handle1 = new FSMHandle(mockFsm1, new MockStateContext("S1", "FSM1"));
            var mockFsm2 = new FSM { Name = "FSM2" };
            var handle2 = new FSMHandle(mockFsm2, new MockStateContext("S2", "FSM2"));

            FsmApi.Error.InvokeInstanceError(handle1, "Error 1", null);
            FsmApi.Error.InvokeInstanceError(handle2, "Error 2", null);

            Assert.That(FsmApi.Error.GetErrorCounts()[handle1], Is.EqualTo(1));
            Assert.That(FsmApi.Error.GetErrorCounts()[handle2], Is.EqualTo(1));

            FsmApi.Error.ResetInstanceErrorCount(handle1);

            Assert.That(FsmApi.Error.GetErrorCounts().ContainsKey(handle1), Is.False, "Handle1 error count should be reset.");
            Assert.That(FsmApi.Error.GetErrorCounts().ContainsKey(handle2), Is.True, "Handle2 error count should remain.");
        }


       /// <summary>
       /// 
       /// </summary>
        [Test]
        public void InvokeDefinitionError_CountsErrorsCorrectlyAndIncludesThresholdInfoInMessage()
        {
            FsmApi.Error.DefinitionErrorThreshold = 3; // Set a specific threshold
            string fsmDefName = "MyBadFSMDef";
            string group = "Gameplay";

            FsmApi.Error.InvokeDefinitionError(fsmDefName, group);
            Assert.That(FsmApi.Error.GetDefinitionErrorCounts()[fsmDefName], Is.EqualTo(1), "Definition error count should be 1.");
            Assert.That(_eventInvokeCount, Is.EqualTo(1));
            // Corrected assertion to match the actual message format
            Assert.That(_capturedErrorMessages[0], Does.Contain($"FSM Definition '{fsmDefName}' in processing group '{group}' has had a failing instance removed. Definition failure count: 1/3. (To adjust this threshold, modify FsmApi.Error.DefinitionErrorThreshold.)"));

            _capturedErrorMessages.Clear(); // Clear captured messages for the second invocation
            _eventInvokeCount = 0; // Reset event count

            FsmApi.Error.InvokeDefinitionError(fsmDefName, group);
            Assert.That(FsmApi.Error.GetDefinitionErrorCounts()[fsmDefName], Is.EqualTo(2), "Definition error count should be 2.");
            Assert.That(_eventInvokeCount, Is.EqualTo(1)); // Event count should be 1 for this second invocation
                                                   // Corrected assertion for the second invocation
            Assert.That(_capturedErrorMessages[0], Does.Contain($"FSM Definition '{fsmDefName}' in processing group '{group}' has had a failing instance removed. Definition failure count: 2/3. (To adjust this threshold, modify FsmApi.Error.DefinitionErrorThreshold.)"));
        }
        /// <summary>
        /// 
        /// </summary>
        [Test]
        public void InvokeDefinitionError_ThresholdReached_SchedulesDefinitionDestruction()
        {
            FsmApi.Error.DefinitionErrorThreshold = 1; // Set threshold to 1 for easy testing
            string fsmDefName = "FSM_Definition_To_Destroy";
            string group = "Critical";

            // --- ACT ---
            FsmApi.Error.InvokeDefinitionError(fsmDefName, group); // This should hit the threshold immediately

            // --- ASSERTIONS AFTER INVOKE (BEFORE DEFERRED ACTION PROCESSING) ---
            // Verify that two messages were captured by the event handler:
            // 1. The regular definition error count message.
            // 2. The definition destruction scheduling message.
            Assert.That(_eventInvokeCount, Is.EqualTo(2), "Two error events should be invoked: one for error count, one for scheduling destruction.");

            // Verify the content of the first message captured
            Assert.That(_capturedErrorMessages[0],
                        Does.Contain($"FSM Definition '{fsmDefName}' in processing group '{group}' has had a failing instance removed. Definition failure count: 1/1."),
                        "First message should be the definition failure count.");

            // Verify the content of the second message captured (the one that was previously failing)
            Assert.That(_capturedErrorMessages[1],
                        Does.Contain($"FSM Definition '{fsmDefName}' in processing group '{group}' hit DefinitionErrorThreshold (1). Scheduling complete destruction."),
                        "Second message should be the definition destruction scheduling message.");

            // --- PROCESS DEFERRED ACTIONS ---
            // Process deferred actions queue to ensure destruction logic runs
            LegacyApi.Internal.ProcessDeferredModifications();

            // --- ASSERTIONS AFTER DEFERRED ACTION PROCESSING ---
            // Verify the definition error count is cleared (as it's meant to be "destroyed")
            Assert.That(FsmApi.Error.GetDefinitionErrorCounts().ContainsKey(fsmDefName), Is.False, "Definition error count should be removed after destruction.");

            // Note: To fully assert definition removal (e.g., LegacyApi.Internal.GetFSM returning null),
            // you would need access to the LegacyApi.Internal's registered definitions,
            // which may require further changes to make it testable if not already exposed.
        }
        /// <summary>
        /// 
        /// </summary>
        [Test]
        public void ResetDefinitionErrorCount_ClearsSpecificDefinition()
        {
            FsmApi.Error.InvokeDefinitionError("FSMDef1", "GroupA");
            FsmApi.Error.InvokeDefinitionError("FSMDef2", "GroupB");
            Assert.That(FsmApi.Error.GetDefinitionErrorCounts()["FSMDef1"], Is.EqualTo(1));
            Assert.That(FsmApi.Error.GetDefinitionErrorCounts()["FSMDef2"], Is.EqualTo(1));

            FsmApi.Error.ResetDefinitionErrorCount("FSMDef1");

            Assert.That(FsmApi.Error.GetDefinitionErrorCounts().ContainsKey("FSMDef1"), Is.False, "FSMDef1 error count should be reset.");
            Assert.That(FsmApi.Error.GetDefinitionErrorCounts().ContainsKey("FSMDef2"), Is.True, "FSMDef2 error count should remain.");
        }

       /// <summary>
       /// 
       /// </summary>
        [Test]
        public void Reset_ClearsAllErrorCounts_AndPreservesThresholdConfiguration()
        {
            var originalInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var originalDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;

            try
            {
                FsmApi.Error.InstanceErrorThreshold = 10;
                FsmApi.Error.DefinitionErrorThreshold = 20;

                var mockFsm = new FSM { Name = "FSM_A" };
                var handle = new FSMHandle(mockFsm, new MockStateContext("S1", "FSM_A"));
                FsmApi.Error.InvokeInstanceError(handle, "Error", null);
                FsmApi.Error.InvokeDefinitionError("Def_X", "Group_Y");

                Assert.That(FsmApi.Error.GetErrorCounts().Count, Is.EqualTo(1));
                Assert.That(FsmApi.Error.GetDefinitionErrorCounts().Count, Is.EqualTo(1));

                FsmApi.Error.Reset();

                Assert.That(FsmApi.Error.GetErrorCounts().Count, Is.Zero);
                Assert.That(FsmApi.Error.GetDefinitionErrorCounts().Count, Is.Zero);
                Assert.That(FsmApi.Error.InstanceErrorThreshold, Is.EqualTo(10));
                Assert.That(FsmApi.Error.DefinitionErrorThreshold, Is.EqualTo(20));
            }
            finally
            {
                FsmApi.Error.InstanceErrorThreshold = originalInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = originalDefinitionThreshold;
                FsmApi.Error.Reset();
            }
        }



        [Test]
        public void GetErrorCounts_ReturnsSnapshot_AndCannotMutateInternalCounters()
        {
            var definition = new FSM { Name = "SnapshotInstanceCounts" };
            var handle = new FSMHandle(definition, new MockStateContext("Active", definition.Name));

            FsmApi.Error.InvokeInstanceError(handle, "snapshot test", null);
            var snapshot = FsmApi.Error.GetErrorCounts();
            snapshot.Clear();

            Assert.That(FsmApi.Error.GetErrorCounts().ContainsKey(handle), Is.True);
        }

        [Test]
        public void GetDefinitionErrorCounts_ReturnsSnapshot_AndCannotMutateInternalCounters()
        {
            FsmApi.Error.InvokeDefinitionError("SnapshotDefinitionCounts", "SnapshotGroup");
            var snapshot = FsmApi.Error.GetDefinitionErrorCounts();
            snapshot.Clear();

            Assert.That(FsmApi.Error.GetDefinitionErrorCounts().ContainsKey("SnapshotDefinitionCounts"), Is.True);
        }

        [Test]
        public void InvokeInstanceError_NullHandle_ReportsDiagnosticAndReturns()
        {
            Assert.DoesNotThrow(() => FsmApi.Error.InvokeInstanceError(null, "invalid handle", null));

            Assert.That(_eventInvokeCount, Is.EqualTo(1));
            Assert.That(_capturedExceptions[0], Is.TypeOf<ArgumentNullException>());
        }

        [Test]
        public void InvokeDefinitionError_InvalidName_ReportsDiagnosticAndReturns()
        {
            Assert.DoesNotThrow(() => FsmApi.Error.InvokeDefinitionError(" ", "SnapshotGroup"));

            Assert.That(_eventInvokeCount, Is.EqualTo(1));
            Assert.That(_capturedExceptions[0], Is.TypeOf<ArgumentException>());
        }

        [Test]
        public void InternalApiError_PropagatesExceptionsThrownBySubscribers()
        {
            LegacyApi.Error.InternalApiErrorEventHandler throwingSubscriber =
                (_, __) => throw new InvalidOperationException("subscriber failure");
            FsmApi.Error.OnInternalApiError += throwingSubscriber;

            try
            {
                Assert.Throws<InvalidOperationException>(
                    () => FsmApi.Error.InvokeInternalApiError("event delivery", null));
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= throwingSubscriber;
            }
        }

        [Test]
        public void DefinitionErrorCounts_IsolateSameNameAcrossProcessingGroups()
        {
            FsmApi.Error.InvokeDefinitionError("SameName", "GroupA");
            FsmApi.Error.InvokeDefinitionError("SameName", "GroupB");

            var exactCounts = FsmApi.Error.GetDefinitionErrorCountsByIdentity();
            Assert.That(exactCounts.Count, Is.EqualTo(2));
            Assert.That(exactCounts[new FSMDefinitionIdentity("SameName", "GroupA")], Is.EqualTo(1));
            Assert.That(exactCounts[new FSMDefinitionIdentity("SameName", "GroupB")], Is.EqualTo(1));
            Assert.That(FsmApi.Error.GetDefinitionErrorCounts()["SameName"], Is.EqualTo(2),
                "The compatibility getter aggregates the independent group counters by name.");
        }

        [Test]
        public void ResetDefinitionErrorCount_WithGroupResetsOnlyMatchingIdentity()
        {
            FsmApi.Error.InvokeDefinitionError("SameName", "GroupA");
            FsmApi.Error.InvokeDefinitionError("SameName", "GroupB");

            FsmApi.Error.ResetDefinitionErrorCount("SameName", "GroupA");

            var exactCounts = FsmApi.Error.GetDefinitionErrorCountsByIdentity();
            Assert.That(exactCounts.ContainsKey(new FSMDefinitionIdentity("SameName", "GroupA")), Is.False);
            Assert.That(exactCounts.ContainsKey(new FSMDefinitionIdentity("SameName", "GroupB")), Is.True);
            Assert.That(FsmApi.Error.GetDefinitionErrorCounts()["SameName"], Is.EqualTo(1));
        }

        [Test]
        public void ResetDefinitionErrorCount_ByNameClearsAllProcessingGroups()
        {
            FsmApi.Error.InvokeDefinitionError("SameName", "GroupA");
            FsmApi.Error.InvokeDefinitionError("SameName", "GroupB");

            FsmApi.Error.ResetDefinitionErrorCount("SameName");

            Assert.That(FsmApi.Error.GetDefinitionErrorCountsByIdentity(), Is.Empty);
            Assert.That(FsmApi.Error.GetDefinitionErrorCounts(), Is.Empty);
        }

        [Test]
        public void DestroyFiniteStateMachine_ClearsOnlyMatchingDefinitionIdentity()
        {
            const string definitionName = "ErrorAPI.SameName";
            const string groupA = "ErrorAPI.GroupA";
            const string groupB = "ErrorAPI.GroupB";
            FsmApi.Create.CreateProcessingGroup(groupA);
            FsmApi.Create.CreateProcessingGroup(groupB);

            try
            {
                FsmApi.Create.CreateFiniteStateMachine(definitionName, processRate: -1, processingGroup: groupA)
                    .State("Idle", null, null, null)
                    .BuildDefinition();
                FsmApi.Create.CreateFiniteStateMachine(definitionName, processRate: -1, processingGroup: groupB)
                    .State("Idle", null, null, null)
                    .BuildDefinition();

                FsmApi.Error.InvokeDefinitionError(definitionName, groupA);
                FsmApi.Error.InvokeDefinitionError(definitionName, groupB);

                FsmApi.Interaction.DestroyFiniteStateMachine(definitionName, groupA);

                var exactCounts = FsmApi.Error.GetDefinitionErrorCountsByIdentity();
                Assert.That(exactCounts.ContainsKey(new FSMDefinitionIdentity(definitionName, groupA)), Is.False);
                Assert.That(exactCounts.ContainsKey(new FSMDefinitionIdentity(definitionName, groupB)), Is.True);
            }
            finally
            {
                FsmApi.Interaction.RemoveProcessingGroup(groupA);
                FsmApi.Interaction.RemoveProcessingGroup(groupB);
            }
        }

        [Test]
        public void DestroyInstance_RemovesErrorCountWhenGettersReturnSnapshots()
        {
            const string group = "ErrorAPI.DestroyInstance";
            const string definitionName = "ErrorAPI.DestroyInstance.Definition";
            FsmApi.Create.CreateProcessingGroup(group);
            FsmApi.Create.CreateFiniteStateMachine(definitionName, processRate: -1, processingGroup: group)
                .State("Idle", null, null, null)
                .BuildDefinition();
            var handle = FsmApi.Create.CreateInstance(
                definitionName, new MockStateContext("Idle", definitionName), group);

            FsmApi.Error.InvokeInstanceError(handle, "characterization", null);
            Assert.That(FsmApi.Error.GetErrorCounts().ContainsKey(handle), Is.True);

            FsmApi.Interaction.DestroyInstance(handle);

            Assert.That(FsmApi.Error.GetErrorCounts().ContainsKey(handle), Is.False);
        }

        [Test]
        public void RemoveProcessingGroup_ClearsDefinitionAndInstanceErrorCountsWithSnapshotGetters()
        {
            const string group = "ErrorAPI.RemoveGroup";
            const string definitionName = "ErrorAPI.RemoveGroup.Definition";
            FsmApi.Create.CreateProcessingGroup(group);
            FsmApi.Create.CreateFiniteStateMachine(definitionName, processRate: -1, processingGroup: group)
                .State("Idle", null, null, null)
                .BuildDefinition();
            var handle = FsmApi.Create.CreateInstance(
                definitionName, new MockStateContext("Idle", definitionName), group);

            FsmApi.Error.InvokeInstanceError(handle, "characterization", null);
            FsmApi.Error.InvokeDefinitionError(definitionName, group);
            Assert.That(FsmApi.Error.GetErrorCounts().ContainsKey(handle), Is.True);
            Assert.That(FsmApi.Error.GetDefinitionErrorCounts().ContainsKey(definitionName), Is.True);

            FsmApi.Interaction.RemoveProcessingGroup(group);

            Assert.That(FsmApi.Error.GetErrorCounts().ContainsKey(handle), Is.False);
            Assert.That(FsmApi.Error.GetDefinitionErrorCounts().ContainsKey(definitionName), Is.False);
        }

        [Test]
        public void DefinitionErrorThreshold_DestroysOnlyMatchingNameAndProcessingGroup()
        {
            var originalThreshold = FsmApi.Error.DefinitionErrorThreshold;
            const string definitionName = "ErrorAPI.ThresholdIdentity";
            const string groupA = "ErrorAPI.ThresholdGroupA";
            const string groupB = "ErrorAPI.ThresholdGroupB";
            FsmApi.Create.CreateProcessingGroup(groupA);
            FsmApi.Create.CreateProcessingGroup(groupB);

            try
            {
                FsmApi.Error.DefinitionErrorThreshold = 2;
                FsmApi.Create.CreateFiniteStateMachine(definitionName, processRate: -1, processingGroup: groupA)
                    .State("Idle", null, null, null)
                    .BuildDefinition();
                FsmApi.Create.CreateFiniteStateMachine(definitionName, processRate: -1, processingGroup: groupB)
                    .State("Idle", null, null, null)
                    .BuildDefinition();

                FsmApi.Error.InvokeDefinitionError(definitionName, groupA);
                FsmApi.Error.InvokeDefinitionError(definitionName, groupB);
                FsmApi.Error.InvokeDefinitionError(definitionName, groupA);

                FsmApi.Interaction.Update(groupA);

                Assert.That(FsmApi.Interaction.Exists(definitionName, groupA), Is.False);
                Assert.That(FsmApi.Interaction.Exists(definitionName, groupB), Is.True);
                var exactCounts = FsmApi.Error.GetDefinitionErrorCountsByIdentity();
                Assert.That(exactCounts.ContainsKey(new FSMDefinitionIdentity(definitionName, groupA)), Is.False);
                Assert.That(exactCounts[new FSMDefinitionIdentity(definitionName, groupB)], Is.EqualTo(1));
            }
            finally
            {
                FsmApi.Error.DefinitionErrorThreshold = originalThreshold;
                FsmApi.Interaction.RemoveProcessingGroup(groupA);
                FsmApi.Interaction.RemoveProcessingGroup(groupB);
            }
        }

        [Test]
        public void Reset_DoesNotCancelAlreadyQueuedInstanceThresholdCleanup()
        {
            var originalThreshold = FsmApi.Error.InstanceErrorThreshold;
            const string group = "ErrorAPI.PendingInstanceReset";
            const string definitionName = "ErrorAPI.PendingInstanceReset.Definition";
            FsmApi.Create.CreateProcessingGroup(group);

            try
            {
                FsmApi.Error.InstanceErrorThreshold = 1;
                FsmApi.Create.CreateFiniteStateMachine(definitionName, processRate: -1, processingGroup: group)
                    .State("Idle", null, null, null)
                    .BuildDefinition();
                var handle = FsmApi.Create.CreateInstance(
                    definitionName, new MockStateContext("Idle", definitionName), group);

                FsmApi.Error.InvokeInstanceError(handle, "queue shutdown", null);
                FsmApi.Error.Reset();
                LegacyApi.Internal.ProcessDeferredModifications();

                Assert.That(handle.IsDestroyed, Is.True);
                Assert.That(FsmApi.Error.GetErrorCounts().ContainsKey(handle), Is.False);
            }
            finally
            {
                FsmApi.Error.InstanceErrorThreshold = originalThreshold;
                FsmApi.Interaction.RemoveProcessingGroup(group);
            }
        }

        [Test]
        public void ResetDefinitionErrorCount_DoesNotCancelAlreadyQueuedDefinitionThresholdCleanup()
        {
            var originalThreshold = FsmApi.Error.DefinitionErrorThreshold;
            const string group = "ErrorAPI.PendingDefinitionReset";
            const string definitionName = "ErrorAPI.PendingDefinitionReset.Definition";
            FsmApi.Create.CreateProcessingGroup(group);

            try
            {
                FsmApi.Error.DefinitionErrorThreshold = 1;
                FsmApi.Create.CreateFiniteStateMachine(definitionName, processRate: -1, processingGroup: group)
                    .State("Idle", null, null, null)
                    .BuildDefinition();

                FsmApi.Error.InvokeDefinitionError(definitionName, group);
                FsmApi.Error.ResetDefinitionErrorCount(definitionName, group);
                LegacyApi.Internal.ProcessDeferredModifications();

                Assert.That(FsmApi.Interaction.Exists(definitionName, group), Is.False);
            }
            finally
            {
                FsmApi.Error.DefinitionErrorThreshold = originalThreshold;
                FsmApi.Interaction.RemoveProcessingGroup(group);
            }
        }

        [Test]
        public void InstanceThreshold_QueuesOnlyOneTeardownForRepeatedErrorsBeforeDeferredProcessing()
        {
            var originalThreshold = FsmApi.Error.InstanceErrorThreshold;
            const string group = "ErrorAPI.DuplicateInstanceThreshold";
            const string definitionName = "ErrorAPI.DuplicateInstanceThreshold.Definition";
            FsmApi.Create.CreateProcessingGroup(group);

            try
            {
                FsmApi.Error.InstanceErrorThreshold = 1;
                FsmApi.Create.CreateFiniteStateMachine(definitionName, processRate: -1, processingGroup: group)
                    .State("Idle", null, null, null)
                    .BuildDefinition();
                var handle = FsmApi.Create.CreateInstance(
                    definitionName, new MockStateContext("Idle", definitionName), group);

                FsmApi.Error.InvokeInstanceError(handle, "first failure", null);
                FsmApi.Error.InvokeInstanceError(handle, "second failure", null);
                LegacyApi.Internal.ProcessDeferredModifications();

                Assert.That(handle.IsDestroyed, Is.True);
                Assert.That(FsmApi.Error.GetErrorCounts().ContainsKey(handle), Is.False);
                Assert.That(_capturedErrorMessages.Any(message => message.Contains("was not found in its expected bucket")), Is.False);
            }
            finally
            {
                FsmApi.Error.InstanceErrorThreshold = originalThreshold;
                FsmApi.Interaction.RemoveProcessingGroup(group);
            }
        }

        [Test]
        public void DeferredProcessing_DrainsAllThresholdCleanupWhenDiagnosticSubscriberThrows()
        {
            var originalThreshold = FsmApi.Error.InstanceErrorThreshold;
            const string group = "ErrorAPI.ThrowingSubscriberQueue";
            const string definitionA = "ErrorAPI.ThrowingSubscriberQueue.A";
            const string definitionB = "ErrorAPI.ThrowingSubscriberQueue.B";
            FsmApi.Create.CreateProcessingGroup(group);

            FsmApi.Create.CreateFiniteStateMachine(definitionA, processRate: -1, processingGroup: group)
                .State("Idle", null, null, null)
                .BuildDefinition();
            FsmApi.Create.CreateFiniteStateMachine(definitionB, processRate: -1, processingGroup: group)
                .State("Idle", null, null, null)
                .BuildDefinition();
            var handleA = FsmApi.Create.CreateInstance(definitionA, new MockStateContext("Idle", definitionA), group);
            var handleB = FsmApi.Create.CreateInstance(definitionB, new MockStateContext("Idle", definitionB), group);

            LegacyApi.Error.InternalApiErrorEventHandler throwingSubscriber =
                (_, __) => throw new InvalidOperationException("diagnostic subscriber failure");

            try
            {
                FsmApi.Error.InstanceErrorThreshold = 1;
                FsmApi.Error.InvokeInstanceError(handleA, "queue A", null);
                FsmApi.Error.InvokeInstanceError(handleB, "queue B", null);
                FsmApi.Error.OnInternalApiError += throwingSubscriber;

                Assert.Throws<AggregateException>(() => LegacyApi.Internal.ProcessDeferredModifications());

                Assert.That(handleA.IsDestroyed, Is.True);
                Assert.That(handleB.IsDestroyed, Is.True);
                Assert.That(LegacyApi.Internal.TotalFsmHandleCount, Is.Zero);
                Assert.That(FsmApi.Error.GetErrorCounts(), Is.Empty);
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= throwingSubscriber;
                FsmApi.Error.InstanceErrorThreshold = originalThreshold;
                FsmApi.Interaction.RemoveProcessingGroup(group);
            }
        }

        [Test]
        public void MultipleInstanceFailures_ReachOneDefinitionThresholdAfterAllQueuedInstancesAreProcessed()
        {
            var originalInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var originalDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            const string group = "ErrorAPI.MultiHandleThreshold";
            const string definitionName = "ErrorAPI.MultiHandleThreshold.Definition";
            FsmApi.Create.CreateProcessingGroup(group);

            try
            {
                FsmApi.Error.InstanceErrorThreshold = 1;
                FsmApi.Error.DefinitionErrorThreshold = 2;
                FsmApi.Create.CreateFiniteStateMachine(definitionName, processRate: -1, processingGroup: group)
                    .State("Idle", null, null, null)
                    .BuildDefinition();

                var handleA = FsmApi.Create.CreateInstance(definitionName, new MockStateContext("Idle", definitionName), group);
                var handleB = FsmApi.Create.CreateInstance(definitionName, new MockStateContext("Idle", definitionName), group);
                var handleC = FsmApi.Create.CreateInstance(definitionName, new MockStateContext("Idle", definitionName), group);

                FsmApi.Error.InvokeInstanceError(handleA, "A failed", null);
                FsmApi.Error.InvokeInstanceError(handleB, "B failed", null);
                FsmApi.Error.InvokeInstanceError(handleC, "C failed", null);
                LegacyApi.Internal.ProcessDeferredModifications();

                Assert.That(handleA.IsDestroyed, Is.True);
                Assert.That(handleB.IsDestroyed, Is.True);
                Assert.That(handleC.IsDestroyed, Is.True);
                Assert.That(FsmApi.Interaction.Exists(definitionName, group), Is.False);
                Assert.That(LegacyApi.Internal.TotalFsmHandleCount, Is.Zero);
                Assert.That(FsmApi.Error.GetErrorCounts(), Is.Empty);
                Assert.That(FsmApi.Error.GetDefinitionErrorCountsByIdentity(), Is.Empty);
            }
            finally
            {
                FsmApi.Error.InstanceErrorThreshold = originalInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = originalDefinitionThreshold;
                FsmApi.Interaction.RemoveProcessingGroup(group);
            }
        }
    }
}
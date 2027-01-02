using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using NUnit.Framework;

using TheSingularityWorkshop.FSM_API;

using static TheSingularityWorkshop.FSM_API.FsmApi.Internal;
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

        private sealed class MutableTestContext : IStateContext
        {
            public string Name { get; set; } = "StringContextRecovery";
            public bool IsValid { get; set; } = true;
        }
        /// <summary>
        /// 
        /// </summary>
        [SetUp]
        public void Setup()
        {
            // Reset API for a clean slate, clearing FSMs and Handles
            FsmApi.Internal.ResetAPI(true);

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
            // Unsubscribe from the event after each test to prevent cross-test interference
            FsmApi.Error.OnInternalApiError -= OnInternalApiError_Handler;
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
            FsmApi.Internal.ProcessDeferredModifications();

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
            FsmApi.Internal.ProcessDeferredModifications();

            // --- ASSERTIONS AFTER DEFERRED ACTION PROCESSING ---
            // Verify the definition error count is cleared (as it's meant to be "destroyed")
            Assert.That(FsmApi.Error.GetDefinitionErrorCounts().ContainsKey(fsmDefName), Is.False, "Definition error count should be removed after destruction.");

            // Note: To fully assert definition removal (e.g., FsmApi.Internal.GetFSM returning null),
            // you would need access to the FsmApi.Internal's registered definitions,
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
        public void Reset_ClearsAllErrorCountsWithoutChangingThresholdConfiguration()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            FsmApi.Error.InstanceErrorThreshold = 10;
            FsmApi.Error.DefinitionErrorThreshold = 20;

            try
            {
                var definition = new FSM { Name = "FSM_A" };
                var handle = new FSMHandle(definition, new MockStateContext("S1", "FSM_A"));
                FsmApi.Error.InvokeInstanceError(handle, "Error", null);
                FsmApi.Error.InvokeDefinitionError("Def_X", "Group_Y");

                Assert.That(FsmApi.Error.GetErrorCounts().Count, Is.EqualTo(1));
                Assert.That(FsmApi.Error.GetDefinitionErrorCounts().Count, Is.EqualTo(1));

                FsmApi.Error.Reset();

                Assert.That(FsmApi.Error.GetErrorCounts(), Is.Empty);
                Assert.That(FsmApi.Error.GetDefinitionErrorCounts(), Is.Empty);
                Assert.That(FsmApi.Error.InstanceErrorThreshold, Is.EqualTo(10),
                    "Global reset clears counters but leaves shared policy configuration unchanged.");
                Assert.That(FsmApi.Error.DefinitionErrorThreshold, Is.EqualTo(20),
                    "Global reset clears counters but leaves shared policy configuration unchanged.");
            }
            finally
            {
                FsmApi.Error.Reset();
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void ErrorCountGetters_ExposeLiveMutableDictionaries_AndResetClearsThemInPlace()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            FsmApi.Error.InstanceErrorThreshold = 100;
            FsmApi.Error.DefinitionErrorThreshold = 100;

            try
            {
                var definition = new FSM { Name = "LiveGetterContract" };
                var handle = new FSMHandle(definition, new MockStateContext("Active", definition.Name));

                FsmApi.Error.InvokeInstanceError(handle, "live getter probe", null);
                FsmApi.Error.InvokeDefinitionError(definition.Name, "Diagnostics");

                var instanceCounts = FsmApi.Error.GetErrorCounts();
                var definitionCounts = FsmApi.Error.GetDefinitionErrorCounts();

                Assert.That(instanceCounts, Is.SameAs(FsmApi.Error.GetErrorCounts()),
                    "The string-backed instance getter intentionally exposes its live dictionary.");
                Assert.That(definitionCounts, Is.SameAs(FsmApi.Error.GetDefinitionErrorCounts()),
                    "The string-backed definition getter intentionally exposes its live dictionary.");

                instanceCounts.Remove(handle);
                definitionCounts[definition.Name] = 41;

                Assert.That(FsmApi.Error.GetErrorCounts().ContainsKey(handle), Is.False,
                    "Mutating the returned instance dictionary changes the underlying accounting state.");
                Assert.That(FsmApi.Error.GetDefinitionErrorCounts()[definition.Name], Is.EqualTo(41),
                    "Mutating the returned definition dictionary changes the underlying accounting state.");

                FsmApi.Error.Reset();

                Assert.That(instanceCounts, Is.Empty,
                    "Global reset clears the existing instance dictionary in place.");
                Assert.That(definitionCounts, Is.Empty,
                    "Global reset clears the existing definition dictionary in place.");
                Assert.That(instanceCounts, Is.SameAs(FsmApi.Error.GetErrorCounts()));
                Assert.That(definitionCounts, Is.SameAs(FsmApi.Error.GetDefinitionErrorCounts()));
            }
            finally
            {
                FsmApi.Error.Reset();
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }


        [Test]
        public void DefinitionFailureCount_AccumulatesAcrossDistinctStringHandleThresholdCrossings()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            FsmApi.Error.InstanceErrorThreshold = 1;
            FsmApi.Error.DefinitionErrorThreshold = 3;

            try
            {
                var definition = new FSM { Name = "SharedStringDefinition" };
                var firstHandle = new FSMHandle(
                    definition,
                    new MockStateContext("Active", definition.Name));
                var secondHandle = new FSMHandle(
                    definition,
                    new MockStateContext("Active", definition.Name));

                FsmApi.Error.InvokeInstanceError(firstHandle, "first instance failure", null);
                FsmApi.Error.InvokeInstanceError(secondHandle, "second instance failure", null);
                FsmApi.Internal.ProcessDeferredModifications();

                Assert.That(FsmApi.Error.GetErrorCounts().ContainsKey(firstHandle), Is.False,
                    "The first threshold-crossing handle must have its instance counter cleared.");
                Assert.That(FsmApi.Error.GetErrorCounts().ContainsKey(secondHandle), Is.False,
                    "The second threshold-crossing handle must have its instance counter cleared.");
                Assert.That(FsmApi.Error.GetDefinitionErrorCounts()[definition.Name], Is.EqualTo(2),
                    "Each distinct threshold-crossing instance contributes one definition failure.");
                Assert.That(definition.Name, Is.EqualTo("SharedStringDefinition"),
                    "Both handles must contribute against the same definition identity.");
            }
            finally
            {
                FsmApi.Error.Reset();
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }


        [Test]
        public void DefinitionFailureCount_AccumulatesAcrossDistinctScheduledStringHandleThresholdCrossings()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var updateFailure = new InvalidOperationException("shared scheduled string definition failed");
            FsmApi.Error.InstanceErrorThreshold = 1;
            FsmApi.Error.DefinitionErrorThreshold = 3;

            try
            {
                FsmApi.Create.CreateFiniteStateMachine("ScheduledSharedStringDefinition", -1, "Update")
                    .State("Active", null, _ => throw updateFailure, null)
                    .WithInitialState("Active")
                    .BuildDefinition();
                var first = FsmApi.Create.CreateInstance(
                    "ScheduledSharedStringDefinition",
                    new MockStateContext("Active", "ScheduledSharedStringDefinition"));
                var second = FsmApi.Create.CreateInstance(
                    "ScheduledSharedStringDefinition",
                    new MockStateContext("Active", "ScheduledSharedStringDefinition"));

                FsmApi.Interaction.Update("Update");

                Assert.That(first.IsDestroyed, Is.True);
                Assert.That(second.IsDestroyed, Is.True);
                Assert.That(FsmApi.Interaction.Exists("ScheduledSharedStringDefinition", "Update"), Is.True,
                    "Two distinct threshold crossings must not reach a definition threshold of three.");
                Assert.That(FsmApi.Internal.TotalFsmHandleCount, Is.Zero);
                Assert.That(FsmApi.Error.GetErrorCounts(), Is.Empty,
                    "Instance counters are cleared when their handles are removed.");
                Assert.That(FsmApi.Error.GetDefinitionErrorCounts()["ScheduledSharedStringDefinition"], Is.EqualTo(2),
                    "Each scheduled instance removal must contribute one definition failure.");
                Assert.That(_capturedExceptions.Count(exception => ReferenceEquals(exception, updateFailure)), Is.EqualTo(2),
                    "Both scheduled handles must report the original callback failure.");
            }
            finally
            {
                FsmApi.Error.Reset();
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void InstanceThresholdTeardown_RemovesRegisteredHandleWhenExitThrows()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            FsmApi.Error.InstanceErrorThreshold = 1;
            FsmApi.Error.DefinitionErrorThreshold = 3;

            try
            {
                var exitFailure = new InvalidOperationException("Exit callback failed during threshold teardown.");
                FsmApi.Create.CreateFiniteStateMachine("ThresholdExitFailure", -1, "Update")
                    .State("Active", null, null, _ => throw exitFailure)
                    .WithInitialState("Active")
                    .BuildDefinition();
                var handle = FsmApi.Create.CreateInstance(
                    "ThresholdExitFailure",
                    new MockStateContext("Active", "ThresholdExitFailure"));

                FsmApi.Error.InvokeInstanceError(handle, "trigger threshold teardown", null);
                FsmApi.Internal.ProcessDeferredModifications();

                Assert.That(handle.IsDestroyed, Is.True,
                    "The threshold-crossing handle must complete teardown even when Exit throws.");
                Assert.That(FsmApi.Internal.TotalFsmHandleCount, Is.Zero,
                    "Threshold teardown must unregister the handle from its definition bucket.");
                Assert.That(FsmApi.Error.GetErrorCounts().ContainsKey(handle), Is.False,
                    "The instance diagnostic counter must be cleared after teardown failure.");
                Assert.That(FsmApi.Interaction.Exists("ThresholdExitFailure", "Update"), Is.True,
                    "A below-threshold definition must remain registered after one instance is removed.");
                Assert.That(_capturedExceptions, Does.Contain(exitFailure),
                    "The original Exit exception must be reported through the diagnostic event.");
            }
            finally
            {
                FsmApi.Error.Reset();
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void DefinitionThresholdTeardown_ContinuesDestroyingSiblingsWhenExitThrows()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var firstUpdateFailure = new InvalidOperationException("first string sibling update failed");
            var secondUpdateFailure = new InvalidOperationException("second string sibling update failed");
            var firstExitFailure = new InvalidOperationException("first string sibling exit failed");
            var secondExitFailure = new InvalidOperationException("second string sibling exit failed");
            FsmApi.Error.InstanceErrorThreshold = 1;
            FsmApi.Error.DefinitionErrorThreshold = 2;

            try
            {
                var firstContext = new MutableTestContext { Name = "first string sibling" };
                var secondContext = new MutableTestContext { Name = "second string sibling" };
                FsmApi.Create.CreateFiniteStateMachine("StringSiblingThresholdTeardown", 0, "Update")
                    .State("Active", null, context =>
                    {
                        if (ReferenceEquals(context, firstContext))
                            throw firstUpdateFailure;

                        throw secondUpdateFailure;
                    }, context =>
                    {
                        if (ReferenceEquals(context, firstContext))
                            throw firstExitFailure;

                        throw secondExitFailure;
                    })
                    .WithInitialState("Active")
                    .BuildDefinition();

                var first = FsmApi.Create.CreateInstance("StringSiblingThresholdTeardown", firstContext);
                var second = FsmApi.Create.CreateInstance("StringSiblingThresholdTeardown", secondContext);

                // Exclude the ordinary registration diagnostic from this lifecycle trace.
                _capturedErrorMessages.Clear();
                _capturedExceptions.Clear();
                _eventInvokeCount = 0;

                Assert.DoesNotThrow(() => first.Update());
                Assert.DoesNotThrow(() => second.Update());
                FsmApi.Internal.ProcessDeferredModifications();

                Assert.That(first.IsDestroyed, Is.True);
                Assert.That(second.IsDestroyed, Is.True,
                    "A throwing Exit callback on one threshold-crossing sibling must not prevent the other's teardown.");
                Assert.That(FsmApi.Interaction.Exists("StringSiblingThresholdTeardown", "Update"), Is.False,
                    "The definition threshold must unregister after both threshold-crossing siblings are removed.");
                Assert.That(FsmApi.Internal.TotalFsmHandleCount, Is.Zero);
                Assert.That(FsmApi.Error.GetErrorCounts(), Is.Empty);
                Assert.That(FsmApi.Error.GetDefinitionErrorCounts(), Is.Empty);
                Assert.That(_capturedExceptions.Count(x => ReferenceEquals(x, firstUpdateFailure)), Is.EqualTo(1));
                Assert.That(_capturedExceptions.Count(x => ReferenceEquals(x, secondUpdateFailure)), Is.EqualTo(1));
                Assert.That(_capturedExceptions.Count(x => ReferenceEquals(x, firstExitFailure)), Is.EqualTo(1));
                Assert.That(_capturedExceptions.Count(x => ReferenceEquals(x, secondExitFailure)), Is.EqualTo(1));
            }
            finally
            {
                FsmApi.Error.Reset();
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void DefinitionTeardown_ContinuesDestroyingSiblingsWhenExitThrows()
        {
            var exitCalls = 0;
            var exitFailure = new InvalidOperationException("First sibling Exit callback failed.");

            FsmApi.Create.CreateFiniteStateMachine("SiblingExitFailure", -1, "Update")
                .State("Active", null, null, _ =>
                {
                    exitCalls++;
                    if (exitCalls == 1)
                    {
                        throw exitFailure;
                    }
                })
                .WithInitialState("Active")
                .BuildDefinition();

            var first = FsmApi.Create.CreateInstance(
                "SiblingExitFailure",
                new MockStateContext("Active", "SiblingExitFailure"));
            var second = FsmApi.Create.CreateInstance(
                "SiblingExitFailure",
                new MockStateContext("Active", "SiblingExitFailure"));

            FsmApi.Interaction.DestroyFiniteStateMachine("SiblingExitFailure", "Update");

            Assert.That(first.IsDestroyed, Is.True);
            Assert.That(second.IsDestroyed, Is.True,
                "One failing Exit callback must not prevent sibling teardown.");
            Assert.That(exitCalls, Is.EqualTo(2));
            Assert.That(FsmApi.Internal.TotalFsmHandleCount, Is.Zero);
            Assert.That(FsmApi.Interaction.Exists("SiblingExitFailure", "Update"), Is.False,
                "The definition must be unregistered after every sibling has been detached.");
            Assert.That(_capturedExceptions, Does.Contain(exitFailure),
                "The teardown exception must remain observable through diagnostics.");
        }


        [Test]
        public void ScheduledTransitionGuardFailure_IsDiagnosticOnlyForStringRuntime()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var guardFailure = new InvalidOperationException("string transition guard failed");
            FsmApi.Error.InstanceErrorThreshold = 1;
            FsmApi.Error.DefinitionErrorThreshold = 3;

            try
            {
                FsmApi.Create.CreateFiniteStateMachine("ScheduledGuardFailure", -1, "Update")
                    .State("Active", null, null, null)
                    .State("Next", null, null, null)
                    .WithInitialState("Active")
                    .Transition("Active", "Next", _ => throw guardFailure)
                    .BuildDefinition();
                var handle = FsmApi.Create.CreateInstance(
                    "ScheduledGuardFailure",
                    new MockStateContext("Active", "ScheduledGuardFailure"));

                Assert.DoesNotThrow(() => FsmApi.Interaction.Update("Update"));

                Assert.That(handle.CurrentState, Is.EqualTo("Active"));
                Assert.That(handle.IsDestroyed, Is.False);
                Assert.That(FsmApi.Error.GetErrorCounts().ContainsKey(handle), Is.False);
                Assert.That(FsmApi.Error.GetDefinitionErrorCounts().ContainsKey("ScheduledGuardFailure"), Is.False);
                Assert.That(_capturedExceptions, Does.Contain(guardFailure));
            }
            finally
            {
                FsmApi.Error.Reset();
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void TransitionGuard_DestroysDefinitionAndThrowsDuringUpdateExitsSourceOnceWithoutTransition()
        {
            var guardCalls = 0;
            var exitCalls = 0;
            var targetEnterCalls = 0;
            var guardFailure = new InvalidOperationException("string transition guard failed after definition destruction");

            FsmApi.Create.CreateFiniteStateMachine("GuardUnregisterThrow", -1, "Update")
                .State("Active", null, null, _ => exitCalls++)
                .State("Next", _ => targetEnterCalls++, null, null)
                .WithInitialState("Active")
                .Transition("Active", "Next", _ =>
                {
                    guardCalls++;
                    FsmApi.Interaction.DestroyFiniteStateMachine("GuardUnregisterThrow", "Update");
                    throw guardFailure;
                })
                .BuildDefinition();

            var handle = FsmApi.Create.CreateInstance(
                "GuardUnregisterThrow",
                new MockStateContext("Active", "GuardUnregisterThrow"));

            Assert.DoesNotThrow(() => FsmApi.Interaction.Update("Update"));

            Assert.That(guardCalls, Is.EqualTo(1));
            Assert.That(exitCalls, Is.EqualTo(1),
                "Destroying the definition from its guard must exit the active source exactly once.");
            Assert.That(targetEnterCalls, Is.Zero,
                "A throwing guard must not enter the transition target.");
            Assert.That(handle.IsDestroyed, Is.True);
            Assert.That(FsmApi.Interaction.Exists("GuardUnregisterThrow", "Update"), Is.False);
            Assert.That(FsmApi.Internal.TotalFsmHandleCount, Is.Zero);
            Assert.That(FsmApi.Error.GetErrorCounts().ContainsKey(handle), Is.False);
            Assert.That(FsmApi.Error.GetDefinitionErrorCounts().ContainsKey("GuardUnregisterThrow"), Is.False);
            Assert.That(_capturedExceptions, Does.Contain(guardFailure),
                "The original guard exception must remain observable through diagnostics.");
        }


        [Test]
        public void DirectForcedTransitionTargetEnterFailure_UsesStringInstanceErrorAccounting()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var exitFailure = new InvalidOperationException("string forced transition target Enter callback failed");
            FsmApi.Error.InstanceErrorThreshold = 1;
            FsmApi.Error.DefinitionErrorThreshold = 3;

            try
            {
                FsmApi.Create.CreateFiniteStateMachine("DirectForcedTransitionFailure", 0, "Update")
                    .State("Active", null, null, null)
                    .State("Next", _ => throw exitFailure, null, null)
                    .WithInitialState("Active")
                    .BuildDefinition();
                var handle = FsmApi.Create.CreateInstance(
                    "DirectForcedTransitionFailure",
                    new MockStateContext("Active", "DirectForcedTransitionFailure"));

                Assert.Throws<InvalidOperationException>(() => handle.TransitionTo("Next"));

                Assert.That(FsmApi.Error.GetErrorCounts()[handle], Is.EqualTo(1));
                Assert.That(handle.IsDestroyed, Is.False,
                    "A direct forced transition reports and rethrows while teardown remains deferred.");
                Assert.That(_capturedExceptions, Does.Contain(exitFailure));

                FsmApi.Internal.ProcessDeferredModifications();

                Assert.That(handle.IsDestroyed, Is.True);
                Assert.That(FsmApi.Internal.TotalFsmHandleCount, Is.Zero);
                Assert.That(FsmApi.Error.GetErrorCounts().ContainsKey(handle), Is.False);
                Assert.That(FsmApi.Error.GetDefinitionErrorCounts()["DirectForcedTransitionFailure"], Is.EqualTo(1));
            }
            finally
            {
                FsmApi.Error.Reset();
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void ScheduledInitialEnterFailure_UsesStringInstanceErrorAccounting()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var enterFailure = new InvalidOperationException("string initial Enter callback failed");
            FsmApi.Error.InstanceErrorThreshold = 1;
            FsmApi.Error.DefinitionErrorThreshold = 3;

            try
            {
                FsmApi.Create.CreateFiniteStateMachine("ScheduledEnterFailure", -1, "Update")
                    .State("Active", _ => throw enterFailure, null, null)
                    .WithInitialState("Active")
                    .BuildDefinition();
                var handle = FsmApi.Create.CreateInstance(
                    "ScheduledEnterFailure",
                    new MockStateContext("Active", "ScheduledEnterFailure"));

                FsmApi.Interaction.Update("Update");

                Assert.That(handle.IsDestroyed, Is.True,
                    "The scheduled string Update includes initial Enter and drains threshold teardown at the tick boundary.");
                Assert.That(FsmApi.Internal.TotalFsmHandleCount, Is.Zero);
                Assert.That(FsmApi.Error.GetErrorCounts().ContainsKey(handle), Is.False);
                Assert.That(FsmApi.Error.GetDefinitionErrorCounts()["ScheduledEnterFailure"], Is.EqualTo(1));
                Assert.That(_capturedExceptions, Does.Contain(enterFailure));
            }
            finally
            {
                FsmApi.Error.Reset();
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void DirectHandleUpdate_UpdateFailure_QueuesThresholdCleanupAndStopsLaterCallbacks()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var updateCalls = 0;
            var guardCalls = 0;
            var updateFailure = new InvalidOperationException("string update callback failed");
            FsmApi.Error.InstanceErrorThreshold = 1;
            FsmApi.Error.DefinitionErrorThreshold = 3;

            try
            {
                FsmApi.Create.CreateFiniteStateMachine("DirectUpdateFailure", 0, "Update")
                    .State("Active", null, _ =>
                    {
                        updateCalls++;
                        throw updateFailure;
                    }, null)
                    .State("Next", null, null, null)
                    .WithInitialState("Active")
                    .Transition("Active", "Next", _ =>
                    {
                        guardCalls++;
                        return true;
                    })
                    .BuildDefinition();
                var handle = FsmApi.Create.CreateInstance(
                    "DirectUpdateFailure",
                    new MockStateContext("Active", "DirectUpdateFailure"));

                handle.Update();

                Assert.That(FsmApi.Error.GetErrorCounts()[handle], Is.EqualTo(1));
                Assert.That(handle.IsDestroyed, Is.False);
                Assert.That(FsmApi.Internal.TotalFsmHandleCount, Is.EqualTo(1));
                Assert.That(updateCalls, Is.EqualTo(1));
                Assert.That(guardCalls, Is.Zero,
                    "A threshold-crossing Update failure must stop later transition callbacks.");

                handle.Update();
                Assert.That(updateCalls, Is.EqualTo(1),
                    "A handle pending deferred teardown must not execute again.");

                FsmApi.Internal.ProcessDeferredModifications();

                Assert.That(handle.IsDestroyed, Is.True);
                Assert.That(FsmApi.Internal.TotalFsmHandleCount, Is.Zero);
                Assert.That(FsmApi.Error.GetErrorCounts().ContainsKey(handle), Is.False);
                Assert.That(_capturedExceptions, Does.Contain(updateFailure));
            }
            finally
            {
                FsmApi.Error.Reset();
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void InteractionUpdate_ThresholdFailurePreservesDiagnosticOrderThroughThrowingExit()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var updateFailure = new InvalidOperationException("scheduled string update failed");
            var exitFailure = new InvalidOperationException("scheduled string teardown exit failed");
            FsmApi.Error.InstanceErrorThreshold = 1;
            FsmApi.Error.DefinitionErrorThreshold = 1;

            try
            {
                FsmApi.Create.CreateFiniteStateMachine("ScheduledStringThresholdFailure", -1, "Update")
                    .State("Active", null, _ => throw updateFailure, _ => throw exitFailure)
                    .WithInitialState("Active")
                    .BuildDefinition();
                var handle = FsmApi.Create.CreateInstance(
                    "ScheduledStringThresholdFailure",
                    new MockStateContext("Active", "ScheduledStringThresholdFailure"));

                // Ignore registration noise so this captures only the scheduled failure lifecycle.
                _capturedErrorMessages.Clear();
                _capturedExceptions.Clear();
                _eventInvokeCount = 0;

                Assert.DoesNotThrow(() => FsmApi.Interaction.Update("Update"));

                Assert.That(_eventInvokeCount, Is.EqualTo(5));
                Assert.That(_capturedErrorMessages[0], Does.Contain("FSM Instance 'ScheduledStringThresholdFailure'"));
                Assert.That(_capturedExceptions[0], Is.SameAs(updateFailure));
                Assert.That(_capturedErrorMessages[1], Does.Contain("hit InstanceErrorThreshold"));
                Assert.That(_capturedExceptions[1], Is.Null);
                Assert.That(_capturedErrorMessages[2], Does.Contain("has had a failing instance removed"));
                Assert.That(_capturedExceptions[2], Is.Null);
                Assert.That(_capturedErrorMessages[3], Does.Contain("hit DefinitionErrorThreshold"));
                Assert.That(_capturedExceptions[3], Is.Null);
                Assert.That(_capturedErrorMessages[4], Does.Contain("teardown"));
                Assert.That(_capturedExceptions[4], Is.SameAs(exitFailure));

                Assert.That(handle.IsDestroyed, Is.True);
                Assert.That(FsmApi.Internal.TotalFsmHandleCount, Is.Zero);
                Assert.That(FsmApi.Error.GetErrorCounts(), Is.Empty);
                Assert.That(FsmApi.Error.GetDefinitionErrorCounts(), Is.Empty);
            }
            finally
            {
                FsmApi.Error.Reset();
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void DirectHandleUpdate_ThresholdFailurePreservesDiagnosticOrderUntilDeferredTeardown()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var updateFailure = new InvalidOperationException("direct string update failed");
            var exitFailure = new InvalidOperationException("direct string teardown exit failed");
            FsmApi.Error.InstanceErrorThreshold = 1;
            FsmApi.Error.DefinitionErrorThreshold = 1;

            try
            {
                FsmApi.Create.CreateFiniteStateMachine("DirectStringThresholdFailure", 0, "Update")
                    .State("Active", null, _ => throw updateFailure, _ => throw exitFailure)
                    .WithInitialState("Active")
                    .BuildDefinition();
                var handle = FsmApi.Create.CreateInstance(
                    "DirectStringThresholdFailure",
                    new MockStateContext("Active", "DirectStringThresholdFailure"));

                // Ignore the ordinary registration diagnostic; the assertions below cover
                // only diagnostics produced by the threshold-failure lifecycle.
                _capturedErrorMessages.Clear();
                _capturedExceptions.Clear();
                _eventInvokeCount = 0;

                Assert.DoesNotThrow(() => handle.Update());

                Assert.That(_eventInvokeCount, Is.EqualTo(1),
                    "The direct string handle reports its callback failure before deferred threshold work runs.");
                Assert.That(_capturedErrorMessages[0], Does.Contain("FSM Instance 'DirectStringThresholdFailure'"));
                Assert.That(_capturedExceptions[0], Is.SameAs(updateFailure));
                Assert.That(handle.IsDestroyed, Is.False);
                Assert.That(FsmApi.Error.GetErrorCounts()[handle], Is.EqualTo(1));

                FsmApi.Internal.ProcessDeferredModifications();

                Assert.That(_eventInvokeCount, Is.EqualTo(5),
                    "Deferred instance shutdown, definition threshold scheduling, and throwing Exit must retain their diagnostic sequence.");
                Assert.That(_capturedErrorMessages[1], Does.Contain("hit InstanceErrorThreshold"));
                Assert.That(_capturedExceptions[1], Is.Null);
                Assert.That(_capturedErrorMessages[2], Does.Contain("has had a failing instance removed"));
                Assert.That(_capturedExceptions[2], Is.Null);
                Assert.That(_capturedErrorMessages[3], Does.Contain("hit DefinitionErrorThreshold"));
                Assert.That(_capturedExceptions[3], Is.Null);
                Assert.That(_capturedErrorMessages[4], Does.Contain("teardown"));
                Assert.That(_capturedExceptions[4], Is.SameAs(exitFailure));

                Assert.That(handle.IsDestroyed, Is.True);
                Assert.That(FsmApi.Internal.TotalFsmHandleCount, Is.Zero);
                Assert.That(FsmApi.Error.GetErrorCounts(), Is.Empty);
                Assert.That(FsmApi.Error.GetDefinitionErrorCounts(), Is.Empty);
            }
            finally
            {
                FsmApi.Error.Reset();
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void InteractionUpdate_UpdateFailure_DrainsThresholdCleanupAtTickBoundary()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var updateFailure = new InvalidOperationException("scheduled string update callback failed");
            FsmApi.Error.InstanceErrorThreshold = 1;
            FsmApi.Error.DefinitionErrorThreshold = 3;

            try
            {
                FsmApi.Create.CreateFiniteStateMachine("ScheduledUpdateFailure", -1, "Update")
                    .State("Active", null, _ => throw updateFailure, null)
                    .WithInitialState("Active")
                    .BuildDefinition();
                var handle = FsmApi.Create.CreateInstance(
                    "ScheduledUpdateFailure",
                    new MockStateContext("Active", "ScheduledUpdateFailure"));

                FsmApi.Interaction.Update("Update");

                Assert.That(handle.IsDestroyed, Is.True,
                    "The scheduler must drain threshold teardown at the end of its update call.");
                Assert.That(FsmApi.Internal.TotalFsmHandleCount, Is.Zero);
                Assert.That(FsmApi.Error.GetErrorCounts().ContainsKey(handle), Is.False);
                Assert.That(_capturedExceptions, Does.Contain(updateFailure));
            }
            finally
            {
                FsmApi.Error.Reset();
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }


        [Test]
        public void GlobalReset_DoesNotCancelQueuedThresholdTeardown()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var updateFailure = new InvalidOperationException("queued teardown survives global counter reset");
            FsmApi.Error.InstanceErrorThreshold = 1;
            FsmApi.Error.DefinitionErrorThreshold = 3;

            try
            {
                FsmApi.Create.CreateFiniteStateMachine("ResetBeforeTeardown", 0, "Update")
                    .State("Active", null, _ => throw updateFailure, null)
                    .WithInitialState("Active")
                    .BuildDefinition();
                var handle = FsmApi.Create.CreateInstance(
                    "ResetBeforeTeardown",
                    new MockStateContext("Active", "ResetBeforeTeardown"));

                handle.Update();

                Assert.That(FsmApi.Error.GetErrorCounts().ContainsKey(handle), Is.True);
                Assert.That(handle.IsDestroyed, Is.False);
                FsmApi.Error.Reset();

                Assert.That(FsmApi.Error.GetErrorCounts(), Is.Empty);
                Assert.That(FsmApi.Error.GetDefinitionErrorCounts(), Is.Empty);
                Assert.That(handle.IsDestroyed, Is.False,
                    "Reset clears counters but does not cancel already-queued structural teardown.");
                Assert.That(FsmApi.Internal.TotalFsmHandleCount, Is.EqualTo(1));

                FsmApi.Internal.ProcessDeferredModifications();

                Assert.That(handle.IsDestroyed, Is.True);
                Assert.That(FsmApi.Internal.TotalFsmHandleCount, Is.Zero);
                Assert.That(FsmApi.Error.GetErrorCounts(), Is.Empty);
                Assert.That(FsmApi.Error.GetDefinitionErrorCounts()["ResetBeforeTeardown"], Is.EqualTo(1),
                    "The deferred threshold action reports its definition failure after the reset boundary.");
                Assert.That(_capturedExceptions, Does.Contain(updateFailure));
            }
            finally
            {
                FsmApi.Error.Reset();
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void ScheduledAutomaticTransitionExitFailure_IsDiagnosticOnlyForStringRuntime()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var exitFailure = new InvalidOperationException("string automatic transition Exit failed");
            var exitCalls = 0;
            var reportedExceptions = new List<Exception>();
            FsmApi.Error.InternalApiErrorEventHandler handler = (_, exception) =>
            {
                if (exception != null) reportedExceptions.Add(exception);
            };
            FsmApi.Error.InstanceErrorThreshold = 1;
            FsmApi.Error.DefinitionErrorThreshold = 1;
            FsmApi.Error.OnInternalApiError += handler;

            try
            {
                FsmApi.Create.CreateFiniteStateMachine("AutomaticExitFailure", -1, "Update")
                    .State("Active", null, null, _ =>
                    {
                        exitCalls++;
                        throw exitFailure;
                    })
                    .State("Next", null, null, null)
                    .WithInitialState("Active")
                    .Transition("Active", "Next", _ => true)
                    .BuildDefinition();
                var handle = FsmApi.Create.CreateInstance(
                    "AutomaticExitFailure",
                    new MockStateContext("Active", "AutomaticExitFailure"));

                FsmApi.Interaction.Update("Update");

                Assert.That(reportedExceptions, Does.Contain(exitFailure));
                Assert.That(exitCalls, Is.EqualTo(1));
                Assert.That(handle.CurrentState, Is.EqualTo("Active"));
                Assert.That(handle.HasEnteredCurrentState, Is.False,
                    "The throwing Exit callback still completes the source state's exit bookkeeping.");
                Assert.That(handle.IsDestroyed, Is.False);
                Assert.That(FsmApi.Error.GetErrorCounts().ContainsKey(handle), Is.False,
                    "Automatic transition Exit failures are diagnostic-only, not instance-accounted.");
                Assert.That(FsmApi.Error.GetDefinitionErrorCounts().ContainsKey("AutomaticExitFailure"), Is.False);
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= handler;
                FsmApi.Error.Reset();
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void DirectForcedTransitionSourceExitFailure_IsDiagnosticOnlyForStringRuntime()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var exitFailure = new InvalidOperationException("string forced-transition source Exit failed");
            var targetEnterCalls = 0;
            Exception reportedException = null;
            FsmApi.Error.InternalApiErrorEventHandler handler = (_, exception) => reportedException = exception;
            FsmApi.Error.InstanceErrorThreshold = 1;
            FsmApi.Error.DefinitionErrorThreshold = 1;
            FsmApi.Error.OnInternalApiError += handler;

            try
            {
                FsmApi.Create.CreateFiniteStateMachine("ForcedExitFailure", 0, "Update")
                    .State("Active", null, null, _ => throw exitFailure)
                    .State("Next", _ => targetEnterCalls++, null, null)
                    .WithInitialState("Active")
                    .BuildDefinition();
                var handle = FsmApi.Create.CreateInstance(
                    "ForcedExitFailure",
                    new MockStateContext("Active", "ForcedExitFailure"));

                handle.TransitionTo("Next");

                Assert.That(reportedException, Is.SameAs(exitFailure));
                Assert.That(targetEnterCalls, Is.EqualTo(1),
                    "A source Exit exception is diagnostic-only and does not prevent target entry while context remains valid.");
                Assert.That(handle.CurrentState, Is.EqualTo("Next"));
                Assert.That(handle.IsDestroyed, Is.False);
                Assert.That(FsmApi.Error.GetErrorCounts().ContainsKey(handle), Is.False);
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= handler;
                FsmApi.Error.Reset();
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }


        [Test]
        public void DirectForcedTransition_SourceExitDestroysDefinitionAndThrowsDoesNotRepeatExitOrEnterTarget()
        {
            var sourceExitFailure = new InvalidOperationException("string forced source Exit failed after definition destruction");
            var sourceExitCalls = 0;
            var targetEnterCalls = 0;
            var diagnostics = new List<(string Message, Exception Exception)>();
            FsmApi.Error.InternalApiErrorEventHandler handler = (message, exception) =>
                diagnostics.Add((message, exception));
            FsmApi.Error.OnInternalApiError += handler;

            try
            {
                FsmApi.Create.CreateFiniteStateMachine("ForcedExitDestroyThrow", 0, "Update")
                    .State("Active", null, null, _ =>
                    {
                        sourceExitCalls++;
                        FsmApi.Interaction.DestroyFiniteStateMachine("ForcedExitDestroyThrow", "Update");
                        throw sourceExitFailure;
                    })
                    .State("Next", _ => targetEnterCalls++, null, null)
                    .WithInitialState("Active")
                    .BuildDefinition();
                var handle = FsmApi.Create.CreateInstance(
                    "ForcedExitDestroyThrow",
                    new MockStateContext("Active", "ForcedExitDestroyThrow"));
                diagnostics.Clear();

                Assert.DoesNotThrow(() => handle.TransitionTo("Next"));

                Assert.That(sourceExitCalls, Is.EqualTo(1),
                    "Re-entrant definition destruction must not invoke the throwing source Exit callback a second time.");
                Assert.That(targetEnterCalls, Is.Zero,
                    "The target must not be entered after the source Exit callback destroys its definition.");
                Assert.That(diagnostics, Has.Count.EqualTo(1),
                    "Definition destruction tears down the handle during Exit; the callback failure is reported once without a second handle-operation diagnostic.");
                Assert.That(diagnostics[0].Message, Does.Contain("Exit logic of state 'Active'"));
                Assert.That(diagnostics[0].Exception, Is.SameAs(sourceExitFailure));
                Assert.That(handle.IsDestroyed, Is.True);
                Assert.That(FsmApi.Interaction.Exists("ForcedExitDestroyThrow", "Update"), Is.False);
                Assert.That(FsmApi.Internal.TotalFsmHandleCount, Is.Zero);
                Assert.That(FsmApi.Error.GetErrorCounts(), Is.Empty);
                Assert.That(FsmApi.Error.GetDefinitionErrorCounts(), Is.Empty);
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= handler;
            }
        }

        [Test]
        public void ResetFSMInstance_TargetEntryFailure_PropagatesAndRemainsDiagnosticOnlyForStringRuntime()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var callbackException = new InvalidOperationException("string reset initial entry failed");
            Exception reportedException = null;
            FsmApi.Error.InternalApiErrorEventHandler handler = (_, exception) => reportedException = exception;
            FsmApi.Error.InstanceErrorThreshold = 5;
            FsmApi.Error.DefinitionErrorThreshold = 3;
            FsmApi.Error.OnInternalApiError += handler;

            try
            {
                FsmApi.Create.CreateFiniteStateMachine("StringResetEntryFailure", 0, "Update")
                    .State("Initial", _ => throw callbackException, null, null)
                    .State("Active", null, null, null)
                    .WithInitialState("Initial")
                    .BuildDefinition();
                var handle = FsmApi.Create.CreateInstance(
                    "StringResetEntryFailure",
                    new MockStateContext("Initial", "StringResetEntryFailure"));

                handle.TransitionTo("Active");

                Assert.Throws<InvalidOperationException>(() => handle.ResetFSMInstance());

                Assert.That(reportedException, Is.SameAs(callbackException));
                Assert.That(FsmApi.Error.GetErrorCounts().ContainsKey(handle), Is.False,
                    "A direct reset target-entry failure is diagnostic-only, not instance-accounted.");
                Assert.That(handle.IsDestroyed, Is.False);
                Assert.That(handle.CurrentState, Is.EqualTo("Initial"));
                Assert.That(handle.HasEnteredCurrentState, Is.False);
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= handler;
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void ContextInvalidatedThenThrownByInitialEnter_SuspendsStringHandleUntilReentry()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var context = new MutableTestContext();
            var enterCalls = 0;
            var updateCalls = 0;
            var guardCalls = 0;
            var callbackFailure = new InvalidOperationException("string Enter invalidated context");
            FsmApi.Error.InstanceErrorThreshold = 5;
            FsmApi.Error.DefinitionErrorThreshold = 3;

            try
            {
                FsmApi.Create.CreateFiniteStateMachine("StringContextInitialEnter", -1, "Update")
                    .State("Active", ctx =>
                    {
                        enterCalls++;
                        if (enterCalls == 1)
                        {
                            ctx.IsValid = false;
                            throw callbackFailure;
                        }
                    }, _ => updateCalls++, null)
                    .State("Next", null, null, null)
                    .WithInitialState("Active")
                    .Transition("Active", "Next", _ => { guardCalls++; return true; })
                    .BuildDefinition();
                var handle = FsmApi.Create.CreateInstance("StringContextInitialEnter", context);

                FsmApi.Interaction.Update("Update");

                Assert.That(context.IsValid, Is.False);
                Assert.That(enterCalls, Is.EqualTo(1));
                Assert.That(updateCalls, Is.Zero);
                Assert.That(guardCalls, Is.Zero);
                Assert.That(handle.CurrentState, Is.EqualTo("Active"));
                Assert.That(handle.HasEnteredCurrentState, Is.False);
                Assert.That(handle.IsDestroyed, Is.False);
                Assert.That(FsmApi.Error.GetErrorCounts()[handle], Is.EqualTo(1));
                Assert.That(_capturedExceptions, Does.Contain(callbackFailure));

                FsmApi.Interaction.Update("Update");
                Assert.That(enterCalls, Is.EqualTo(1), "An invalid context must suspend scheduled updates.");

                context.IsValid = true;
                FsmApi.Interaction.Update("Update");

                Assert.That(enterCalls, Is.EqualTo(2), "A failed Enter must be retried after context re-entry.");
                Assert.That(updateCalls, Is.EqualTo(1));
                Assert.That(guardCalls, Is.EqualTo(1));
                Assert.That(handle.CurrentState, Is.EqualTo("Next"));
                Assert.That(handle.IsDestroyed, Is.False);
                Assert.That(FsmApi.Error.GetErrorCounts()[handle], Is.EqualTo(1),
                    "A successful re-entry does not reset cumulative instance error accounting.");
            }
            finally
            {
                FsmApi.Error.Reset();
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void ContextInvalidatedThenThrownByUpdate_SuspendsStringHandleAndSkipsTransitions()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var context = new MutableTestContext();
            var updateCalls = 0;
            var guardCalls = 0;
            var callbackFailure = new InvalidOperationException("string Update invalidated context");
            FsmApi.Error.InstanceErrorThreshold = 5;
            FsmApi.Error.DefinitionErrorThreshold = 3;

            try
            {
                FsmApi.Create.CreateFiniteStateMachine("StringContextUpdate", -1, "Update")
                    .State("Active", null, ctx =>
                    {
                        updateCalls++;
                        if (updateCalls == 1)
                        {
                            ctx.IsValid = false;
                            throw callbackFailure;
                        }
                    }, null)
                    .State("Next", null, null, null)
                    .WithInitialState("Active")
                    .Transition("Active", "Next", _ => { guardCalls++; return true; })
                    .BuildDefinition();
                var handle = FsmApi.Create.CreateInstance("StringContextUpdate", context);

                FsmApi.Interaction.Update("Update");

                Assert.That(context.IsValid, Is.False);
                Assert.That(updateCalls, Is.EqualTo(1));
                Assert.That(guardCalls, Is.Zero);
                Assert.That(handle.CurrentState, Is.EqualTo("Active"));
                Assert.That(handle.HasEnteredCurrentState, Is.True);
                Assert.That(handle.IsDestroyed, Is.False);
                Assert.That(FsmApi.Error.GetErrorCounts()[handle], Is.EqualTo(1));
                Assert.That(_capturedExceptions, Does.Contain(callbackFailure));

                FsmApi.Interaction.Update("Update");
                Assert.That(updateCalls, Is.EqualTo(1), "An invalid context must suspend scheduled updates.");

                context.IsValid = true;
                FsmApi.Interaction.Update("Update");

                Assert.That(updateCalls, Is.EqualTo(2));
                Assert.That(guardCalls, Is.EqualTo(1));
                Assert.That(handle.CurrentState, Is.EqualTo("Next"));
                Assert.That(handle.IsDestroyed, Is.False);
                Assert.That(FsmApi.Error.GetErrorCounts()[handle], Is.EqualTo(1));
            }
            finally
            {
                FsmApi.Error.Reset();
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void ContextInvalidatedThenThrownByTransitionGuard_StopsStringTransitionEvaluation()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var context = new MutableTestContext();
            var firstGuardCalls = 0;
            var laterGuardCalls = 0;
            var guardFailure = new InvalidOperationException("string guard invalidated context");
            FsmApi.Error.InstanceErrorThreshold = 1;
            FsmApi.Error.DefinitionErrorThreshold = 1;

            try
            {
                FsmApi.Create.CreateFiniteStateMachine("StringContextGuard", -1, "Update")
                    .State("Active", null, null, null)
                    .State("FirstTarget", null, null, null)
                    .State("LaterTarget", null, null, null)
                    .WithInitialState("Active")
                    .Transition("Active", "FirstTarget", ctx =>
                    {
                        firstGuardCalls++;
                        if (firstGuardCalls == 1)
                        {
                            ctx.IsValid = false;
                            throw guardFailure;
                        }
                        return false;
                    })
                    .Transition("Active", "LaterTarget", _ => { laterGuardCalls++; return true; })
                    .BuildDefinition();
                var handle = FsmApi.Create.CreateInstance("StringContextGuard", context);

                FsmApi.Interaction.Update("Update");

                Assert.That(context.IsValid, Is.False);
                Assert.That(firstGuardCalls, Is.EqualTo(1));
                Assert.That(laterGuardCalls, Is.Zero);
                Assert.That(handle.CurrentState, Is.EqualTo("Active"));
                Assert.That(handle.IsDestroyed, Is.False);
                Assert.That(FsmApi.Error.GetErrorCounts().ContainsKey(handle), Is.False,
                    "Transition-condition failures remain diagnostic-only.");
                Assert.That(FsmApi.Error.GetDefinitionErrorCounts(), Is.Empty);
                Assert.That(_capturedExceptions, Does.Contain(guardFailure));

                context.IsValid = true;
                FsmApi.Interaction.Update("Update");

                Assert.That(firstGuardCalls, Is.EqualTo(2));
                Assert.That(laterGuardCalls, Is.EqualTo(1));
                Assert.That(handle.CurrentState, Is.EqualTo("LaterTarget"));
            }
            finally
            {
                FsmApi.Error.Reset();
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void ContextInvalidatedThenThrownByExit_RequiresStringHandleReentryBeforeResuming()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var context = new MutableTestContext();
            var enterCalls = 0;
            var updateCalls = 0;
            var exitCalls = 0;
            var guardCalls = 0;
            var exitFailure = new InvalidOperationException("string Exit invalidated context");
            FsmApi.Error.InstanceErrorThreshold = 1;
            FsmApi.Error.DefinitionErrorThreshold = 1;

            try
            {
                FsmApi.Create.CreateFiniteStateMachine("StringContextExit", -1, "Update")
                    .State("Active", _ => enterCalls++, _ => updateCalls++, ctx =>
                    {
                        exitCalls++;
                        if (exitCalls == 1)
                        {
                            ctx.IsValid = false;
                            throw exitFailure;
                        }
                    })
                    .State("Next", null, null, null)
                    .WithInitialState("Active")
                    .Transition("Active", "Next", _ => { guardCalls++; return true; })
                    .BuildDefinition();
                var handle = FsmApi.Create.CreateInstance("StringContextExit", context);

                FsmApi.Interaction.Update("Update");

                Assert.That(context.IsValid, Is.False);
                Assert.That(enterCalls, Is.EqualTo(1));
                Assert.That(updateCalls, Is.EqualTo(1));
                Assert.That(guardCalls, Is.EqualTo(1));
                Assert.That(exitCalls, Is.EqualTo(1));
                Assert.That(handle.CurrentState, Is.EqualTo("Active"));
                Assert.That(handle.HasEnteredCurrentState, Is.False);
                Assert.That(handle.IsDestroyed, Is.False);
                Assert.That(FsmApi.Error.GetErrorCounts().ContainsKey(handle), Is.False,
                    "Exit failures remain diagnostic-only.");
                Assert.That(FsmApi.Error.GetDefinitionErrorCounts(), Is.Empty);
                Assert.That(_capturedExceptions, Does.Contain(exitFailure));

                FsmApi.Interaction.Update("Update");
                Assert.That(enterCalls, Is.EqualTo(1), "An invalid context must suspend re-entry.");

                context.IsValid = true;
                FsmApi.Interaction.Update("Update");

                Assert.That(enterCalls, Is.EqualTo(2));
                Assert.That(updateCalls, Is.EqualTo(2));
                Assert.That(guardCalls, Is.EqualTo(2));
                Assert.That(exitCalls, Is.EqualTo(2));
                Assert.That(handle.CurrentState, Is.EqualTo("Next"));
                Assert.That(handle.IsDestroyed, Is.False);
                Assert.That(FsmApi.Error.GetErrorCounts().ContainsKey(handle), Is.False);
            }
            finally
            {
                FsmApi.Error.Reset();
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

    }
}
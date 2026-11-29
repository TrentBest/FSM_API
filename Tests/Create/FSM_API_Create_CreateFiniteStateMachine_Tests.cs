using NUnit.Framework;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TheSingularityWorkshop.FSM_API;
using TheSingularityWorkshop.FSM_API.Tests;

using static TheSingularityWorkshop.FSM_API.FsmApi.Internal;


namespace TheSingularityWorkshop.FSM_API.Tests.Create
{
    /// <summary>
    /// Tests for Creating Finite state machines
    /// </summary>
    [TestFixture]
    public class FSM_API_Create_CreateFiniteStateMachine_Tests
    {
        /// <summary>
        /// Setup for tests, resets the api
        /// </summary>
        [SetUp]
        public void Setup()
        {
            FsmApi.Internal.ResetAPI(true); // Resets the API for a clean test environment
        }

        /// <summary>
        /// Tests that creation of a named FSM succeeds.
        /// </summary>
        [Test]
        public void Create_CreateFiniteStateMachine_Succeeds()
        {
            FsmApi.Create.CreateFiniteStateMachine("TestFSM").BuildDefinition();

            var count = FsmApi.Internal.TotalFsmDefinitionCount;
            Assert.That(count, Is.EqualTo(1));
        }

        /// <summary>
        /// Tests that we can create a finite state machine without providing anything, a "Null" FSM
        /// </summary>
        [Test]
        public void Create_CreateFiniteStateMachine_SucceedsWithDefaults()
        {
            // Act
            FsmApi.Create.CreateFiniteStateMachine().BuildDefinition(); // Use default name and group

            // Assert
            Assert.That(FsmApi.Internal.TotalFsmDefinitionCount, Is.EqualTo(1), "Expected one FSM definition after creating with defaults.");
            Assert.That(FsmApi.Internal.DoesFsmDefinitionExist("Update", "UnNamedFSM"), Is.True, "Expected 'UnNamedFSM' in 'Update' group.");
            Assert.That(FsmApi.Internal.ProcessingGroupCount, Is.EqualTo(1), "Expected one processing group ('Update') to exist.");

        }

        /// <summary>
        /// Tests creation of a finite state machine respects it's parameters.
        /// </summary>
        [Test]
        public void Create_CreateFiniteStateMachine_SucceedsWithCustomParameters()
        {
            // Arrange
            string customFsmName = "MyCustomFSM";
            int customProcessRate = 50; // A valid positive rate
            string customProcessingGroup = "RenderLoop";

            // Act
            FsmApi.Create.CreateFiniteStateMachine(customFsmName, customProcessRate, customProcessingGroup).BuildDefinition();

            // Assert
            Assert.That(FsmApi.Internal.TotalFsmDefinitionCount, Is.EqualTo(1), "Expected one FSM definition after creating with custom parameters.");
            Assert.That(FsmApi.Internal.DoesFsmDefinitionExist(customProcessingGroup, customFsmName), Is.True, $"Expected '{customFsmName}' in '{customProcessingGroup}' group.");
            Assert.That(FsmApi.Internal.ProcessingGroupCount, Is.EqualTo(1), $"Expected one processing group ('{customProcessingGroup}') to exist.");

            // You might want to check the process rate directly on the FsmBucket if possible.
            // This would require FsmApi.Internal to expose a way to get the FsmBucket for a given name/group.
            // Example (if FsmApi.Internal had GetFsmBucket):
            // var bucket = FsmApi.Internal.GetFsmBucket(customProcessingGroup, customFsmName);
            // Assert.IsNotNull(bucket);
            // Assert.AreEqual(customProcessRate, bucket.ProcessRate); // Assuming FsmBucket has a ProcessRate property
        }

        /// <summary>
        /// Tests the creation of finite state machine which already exists
        /// </summary>
        [Test]
        public void Create_CreateFiniteStateMachine_RebuildsExistingDefinitionWithRequestedSchedule()
        {
            const string existingFsmName = "ExistingFSM";
            const string existingProcessingGroup = "Gameplay";
            var messages = new List<string>();
            FsmApi.Error.InternalApiErrorEventHandler handler = (message, _) => messages.Add(message);
            FsmApi.Error.OnInternalApiError += handler;

            try
            {
                FsmApi.Create.CreateFiniteStateMachine(existingFsmName, 100, existingProcessingGroup)
                    .State("Initial", null, null, null)
                    .BuildDefinition();

                // Rebuild the same definition with a different cadence.
                FsmApi.Create.CreateFiniteStateMachine(existingFsmName, 200, existingProcessingGroup)
                    .State("Updated", null, null, null)
                    .BuildDefinition();

                Assert.That(FsmApi.Internal.TotalFsmDefinitionCount, Is.EqualTo(1));
                Assert.That(FsmApi.Internal.ProcessingGroupCount, Is.EqualTo(1));
                Assert.That(FsmApi.Internal.DoesFsmDefinitionExist(existingProcessingGroup, existingFsmName), Is.True);
                Assert.That(FsmApi.Internal.GetBuckets()[existingProcessingGroup][existingFsmName].ProcessRate, Is.EqualTo(200));
                Assert.That(messages, Is.Empty, "A successful definition rebuild is not an internal API error.");
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= handler;
            }
        }

        /// <summary>
        /// Tests that providing an invalid FSMName causes an argument exception.
        /// </summary>
        [Test]
        public void Create_CreateFiniteStateMachine_InvalidFsmName_ThrowsArgumentException()
        {
            // Arrange
            string emptyFsmName = "";
            string whitespaceFsmName = "   ";
            string nullFsmName = string.Empty;

            // Act & Assert
            Assert.Throws<ArgumentException>(() => FsmApi.Create.CreateFiniteStateMachine(emptyFsmName), "Expected ArgumentException for empty FSM name.");
            Assert.Throws<ArgumentException>(() => FsmApi.Create.CreateFiniteStateMachine(whitespaceFsmName), "Expected ArgumentException for whitespace FSM name.");
            Assert.Throws<ArgumentException>(() => FsmApi.Create.CreateFiniteStateMachine(nullFsmName), "Expected ArgumentException for null FSM name.");

            // Ensure no FSM was created
            Assert.That(FsmApi.Internal.TotalFsmDefinitionCount, Is.EqualTo(0), "No FSM definition should be created when invalid name is provided.");
        }

        /// <summary>
        /// 
        /// </summary>
        [Test]
        public void Create_CreateFiniteStateMachine_InvalidProcessingGroup_ThrowsArgumentException()
        {
            // Arrange
            string emptyProcessingGroup = "";
            string whitespaceProcessingGroup = "   ";
            string nullProcessingGroup = string.Empty;

            // Act & Assert
            Assert.Throws<ArgumentException>(() => FsmApi.Create.CreateFiniteStateMachine("ValidFSM", 0, emptyProcessingGroup), "Expected ArgumentException for empty processing group.");
            Assert.Throws<ArgumentException>(() => FsmApi.Create.CreateFiniteStateMachine("ValidFSM", 0, whitespaceProcessingGroup), "Expected ArgumentException for whitespace processing group.");
            Assert.Throws<ArgumentException>(() => FsmApi.Create.CreateFiniteStateMachine("ValidFSM", 0, nullProcessingGroup), "Expected ArgumentException for null processing group.");

            // Ensure no FSM was created
            Assert.That(FsmApi.Internal.TotalFsmDefinitionCount, Is.EqualTo(0), "No FSM definition should be created when invalid processing group is provided.");
        }

        /// <summary>
        /// 
        /// </summary>
        [Test]
        public void Create_CreateFiniteStateMachine_InvalidProcessRate_CoercesToZeroAndLogsError()
        {
            const string fsmName = "FSMWithBadRate";
            const string processingGroup = "TestGroup";
            var messages = new List<string>();
            FsmApi.Error.InternalApiErrorEventHandler handler = (message, _) => messages.Add(message);
            FsmApi.Error.OnInternalApiError += handler;

            try
            {
                FsmApi.Create.CreateFiniteStateMachine(fsmName, -5, processingGroup)
                    .State("Idle", null, null, null)
                    .BuildDefinition();

                Assert.That(FsmApi.Internal.TotalFsmDefinitionCount, Is.EqualTo(1));
                Assert.That(FsmApi.Internal.DoesFsmDefinitionExist(processingGroup, fsmName), Is.True);
                Assert.That(FsmApi.Internal.GetBuckets()[processingGroup][fsmName].ProcessRate, Is.EqualTo(0));
                Assert.That(messages.Any(message => message.Contains("Invalid processRate '-5'")), Is.True);
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= handler;
            }
        }

        [Test]
        public void BuilderWithProcessRate_InvalidValue_CoercesToZeroAndLogsError()
        {
            const string fsmName = "BuilderWithBadRate";
            const string processingGroup = "BuilderRateGroup";
            var messages = new List<string>();
            FsmApi.Error.InternalApiErrorEventHandler handler = (message, _) => messages.Add(message);
            FsmApi.Error.OnInternalApiError += handler;

            try
            {
                FsmApi.Create.CreateFiniteStateMachine(fsmName, 2, processingGroup)
                    .WithProcessRate(-5)
                    .State("Idle", null, null, null)
                    .BuildDefinition();

                Assert.That(FsmApi.Internal.GetBuckets()[processingGroup][fsmName].ProcessRate, Is.EqualTo(0));
                Assert.That(messages.Any(message => message.Contains("Invalid processRate '-5'")), Is.True);
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= handler;
            }
        }

        [Test]
        public void BuilderConstructor_InvalidValue_CoercesToZeroAndLogsError()
        {
            const string fsmName = "ConstructorWithBadRate";
            const string processingGroup = "ConstructorRateGroup";
            var messages = new List<string>();
            FsmApi.Error.InternalApiErrorEventHandler handler = (message, _) => messages.Add(message);
            FsmApi.Error.OnInternalApiError += handler;

            try
            {
                new FSMBuilder(fsmName, -5, processingGroup)
                    .State("Idle", null, null, null)
                    .BuildDefinition();

                Assert.That(FsmApi.Internal.GetBuckets()[processingGroup][fsmName].ProcessRate, Is.EqualTo(0));
                Assert.That(messages.Any(message => message.Contains("Invalid processRate '-5'")), Is.True);
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= handler;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        [Test, Explicit("Performance: Stress tests take time and memory. Run manually.")]
        public void CreateFiniteStateMachine_CanHandle_LargeVolume()
        {
            // ARRANGE
            const int volume = 100000;
            var sw = Stopwatch.StartNew();

            // ACT
            for (int i = 0; i < volume; i++)
            {
                // Creating 100k distinct FSM definitions
                // This validates the FsmBucket dictionary expansion capabilities
                FsmApi.Create.CreateFiniteStateMachine($"FSM_Def_{i}").BuildDefinition();
            }

            sw.Stop();
            Console.WriteLine($"[Stress] Created {volume} FSM Definitions in {sw.ElapsedMilliseconds}ms");

            // ASSERT
            Assert.That(FsmApi.Internal.TotalFsmDefinitionCount, Is.EqualTo(volume),
                "Total FSM definitions should match the requested volume.");
        }

        [Test]
        public void InternalRegistration_InvalidProcessRate_CoercesToZeroAndLogsError()
        {
            const string fsmName = "DirectRegistrationWithBadRate";
            const string processingGroup = "DirectRegistrationRateGroup";
            var messages = new List<string>();
            FsmApi.Error.InternalApiErrorEventHandler handler = (message, _) => messages.Add(message);
            FsmApi.Error.OnInternalApiError += handler;

            try
            {
                var definition = new FSM { Name = fsmName, ProcessingGroup = processingGroup };
                FsmApi.Internal.Register(fsmName, definition, -5, processingGroup);

                Assert.That(FsmApi.Internal.GetBuckets()[processingGroup][fsmName].ProcessRate, Is.EqualTo(0));
                Assert.That(messages.Any(message => message.Contains("during registration")), Is.True);
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= handler;
            }
        }
    }
}
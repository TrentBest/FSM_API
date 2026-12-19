using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using NUnit.Framework;

using TheSingularityWorkshop.FSM_API;

namespace TheSingularityWorkshop.FSM_API.Tests
{
    /// <summary>
    /// A mock state context for testing purposes.
    /// In a real application, this would be an object with data specific to the FSM.
    /// </summary>
    public class MockStateContext : IStateContext
    {

        /// <summary>
        /// Mock Constructor
        /// </summary>
        /// <param name="value"></param>
        /// <param name="name"></param>

        public MockStateContext(string value = "TestValue", string name = "TestName")
        {
            Value = value;
            Name = name;
        }


        /// <summary>
        /// Mock Data
        /// </summary>
        public string ContextData { get; set; } = "Initial";

        /// <summary>
        /// Mock IsValid
        /// </summary>
        public bool IsValid { get; set; } = true;

        /// <summary>
        /// Mock Name
        /// </summary>
        public string Name { get; set; } = "MockState";

        /// <summary>
        /// Mock value
        /// </summary>
        public string Value { get; }
        /// <summary>
        /// 
        /// </summary>
        public bool HasEnteredCurrentState { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public bool CanTransitionToB { get; internal set; }

    }

    /// <summary>
    /// Unit tests for the FSMModifier class and its runtime behavior,
    /// using the NUnit framework.
    /// </summary>
    [TestFixture]
    public class FSM_API_FSMModifier_Tests
    {
        private const string FsmName = "TestFSM";
        private const string ProcessGroup = "Update";

        private static void FSM_Setup()
        {
            // Create a simple FSM to use for modification tests
            FsmApi.Create.CreateFiniteStateMachine(FsmName)
                .State("Idle",
                    onEnter: (ctx) => { ((MockStateContext)ctx).ContextData = "Idle"; },
                    onUpdate: null,
                    onExit: null)
                .State("Running",
                    onEnter: (ctx) => { ((MockStateContext)ctx).ContextData = "Running"; },
                    onUpdate: null,
                    onExit: null)
                .Transition("Idle", "Running", (ctx) => true)
                .Transition("Running", "Idle", (ctx) => ctx is MockStateContext mock && mock.ContextData == string.Empty)
                .BuildDefinition();
        }

        /// <summary>
        /// Setup for tests, resets the API and creates a predefined FSM for testing.
        /// </summary>

        [SetUp]
        public void Setup()
        {
            // Reset the API for a clean test environment before each test.
            FsmApi.Internal.ResetAPI(true);
            FSM_Setup();
        }
        /// <summary>
        /// 
        /// </summary>
        [Test]
        public void FSMModifier_AddState_Succeeds()
        {
            // Arrange
            
            // Act
            FsmApi.Interaction.AddStateToFSM(FsmName, "AddedState", null, null, null, "Update");
           
           //Assert
            var fsmDef = FsmApi.Internal.GetFsmDefinition(FsmName, "Update");
            Assert.That(fsmDef, Is.Not.Null, "FSM definition should not be null");
            Assert.That(fsmDef.GetAllStates().ToList().Any(s=>s.Name == "AddedState"), Is.True, "FSM should contain the newly added state");
        }


        /// <summary>
        /// Tests that a state can be removed from an FSM using the Interaction API.
        /// </summary>
        [Test]
        public void FSMModifier_RemoveStateFromFSM_Succeeds()
        {
            // Arrange
            FsmApi.Interaction.AddStateToFSM(FsmName, "StateToRemove", null, null, null, ProcessGroup);
            var fsmDef = FsmApi.Internal.GetFsmDefinition(FsmName, ProcessGroup);
            var initialCount = fsmDef.GetAllStates().Count;

            // Act
            FsmApi.Interaction.RemoveStateFromFSM(FsmName, "StateToRemove", ProcessGroup);

            // Assert
            fsmDef = FsmApi.Internal.GetFsmDefinition(FsmName, ProcessGroup);
            Assert.That(fsmDef.GetAllStates().Count, Is.EqualTo(initialCount - 1), "State count should be one less after removal.");
            Assert.That(fsmDef.HasState("StateToRemove"), Is.False, "The state should no longer exist.");
        }

        /// <summary>
        /// A valid requested fallback is used for handles currently in the removed state.
        /// </summary>
        [Test]
        public void FSMModifier_RemoveState_UsesProvidedFallbackWhenItExists()
        {
            FsmApi.Interaction.AddStateToFSM(FsmName, "Fallback", null, null, null, ProcessGroup);
            var handle = FsmApi.Create.CreateInstance(FsmName, new MockStateContext(), ProcessGroup);
            handle.TransitionTo("Running");

            FsmApi.Interaction.RemoveStateFromFSM(FsmName, "Running", "Fallback", ProcessGroup);

            Assert.That(handle.CurrentState, Is.EqualTo("Fallback"));
            Assert.That(FsmApi.Internal.GetFsmDefinition(FsmName, ProcessGroup).HasState("Running"), Is.False);
        }

        /// <summary>
        /// A missing requested fallback safely falls back to the definition's initial state.
        /// </summary>
        [Test]
        public void FSMModifier_RemoveState_UsesInitialStateWhenProvidedFallbackIsMissing()
        {
            var handle = FsmApi.Create.CreateInstance(FsmName, new MockStateContext(), ProcessGroup);
            handle.TransitionTo("Running");

            FsmApi.Interaction.RemoveStateFromFSM(FsmName, "Running", "DoesNotExist", ProcessGroup);

            Assert.That(handle.CurrentState, Is.EqualTo("Idle"));
            Assert.That(FsmApi.Internal.GetFsmDefinition(FsmName, ProcessGroup).HasState("Running"), Is.False);
        }

        /// <summary>
        /// Tests that a regular transition can be added between two states using the Interaction API.
        /// </summary>
        [Test]
        public void FSMModifier_AddTransition_Succeeds()
        {
            // Arrange
            FsmApi.Interaction.AddStateToFSM(FsmName, "StateA", null, null, null, ProcessGroup);
            FsmApi.Interaction.AddStateToFSM(FsmName, "StateB", null, null, null, ProcessGroup);
            var fsmDef = FsmApi.Internal.GetFsmDefinition(FsmName, ProcessGroup);
            var initialTransitionCount = fsmDef.GetAllTransitions().Count;

            // Act
            FsmApi.Interaction.AddTransition(FsmName, "StateA", "StateB", (ctx) => true, ProcessGroup);

            // Assert
            fsmDef = FsmApi.Internal.GetFsmDefinition(FsmName, ProcessGroup);
            Assert.That(fsmDef.GetAllTransitions().Count, Is.EqualTo(initialTransitionCount + 1), "A new transition should have been added.");
            Assert.That(fsmDef.HasTransition("StateA", "StateB"), Is.True, "The transition from StateA to StateB should exist.");
        }

        /// <summary>
        /// Tests that a regular transition can be removed using the Interaction API.
        /// </summary>
        [Test]
        public void FSMModifier_RemoveTransition_Succeeds()
        {
            // Arrange
            FsmApi.Interaction.AddStateToFSM(FsmName, "StateA", null, null, null, ProcessGroup);
            FsmApi.Interaction.AddStateToFSM(FsmName, "StateB", null, null, null, ProcessGroup);
            FsmApi.Interaction.AddTransition(FsmName, "StateA", "StateB", (ctx) => true, ProcessGroup);
            var fsmDef = FsmApi.Internal.GetFsmDefinition(FsmName, ProcessGroup);
            var initialTransitionCount = fsmDef.GetAllTransitions().Count;

            // Act
            FsmApi.Interaction.RemoveTransition(FsmName, "StateA", "StateB", ProcessGroup);

            // Assert
            fsmDef = FsmApi.Internal.GetFsmDefinition(FsmName, ProcessGroup);
            Assert.That(fsmDef.GetAllTransitions().Count, Is.EqualTo(initialTransitionCount - 1), "One transition should have been removed.");
            Assert.That(fsmDef.HasTransition("StateA", "StateB"), Is.False, "The transition from StateA to StateB should no longer exist.");
        }










        /// <summary>
        /// Scheduler changes update both registry metadata and the public FSM definition.
        /// A later modifier that changes only behavior must preserve the existing rate.
        /// </summary>
        [Test]
        public void FSMModifier_SchedulerChangesKeepDefinitionAndRegistryMetadataInSync()
        {
            var definition = FsmApi.Internal.GetFsmDefinition(FsmName, ProcessGroup);
            var handle = FsmApi.Create.CreateInstance(FsmName, new MockStateContext(), ProcessGroup);

            new FSMModifier(definition)
                .WithProcessRate(3)
                .ModifyDefinition();

            var updated = FsmApi.Internal.GetBucket(FsmName, ProcessGroup);
            Assert.That(updated.ProcessRate, Is.EqualTo(3));
            Assert.That(updated.Counter, Is.EqualTo(3),
                "A new positive process rate starts with the same cadence phase as a newly registered definition.");
            Assert.That(updated.Definition.ProcessRate, Is.EqualTo(3));

            new FSMModifier(definition)
                .WithState("Additional", null, null, null)
                .ModifyDefinition();

            Assert.That(updated.ProcessRate, Is.EqualTo(3),
                "A modifier that does not request a rate change must preserve the current scheduler rate.");
            Assert.That(updated.Definition.ProcessRate, Is.EqualTo(3));
            Assert.That(updated.Instances, Does.Contain(handle));
        }

        /// <summary>
        /// Moving a definition updates its public group metadata and registry membership.
        /// </summary>
        [Test]
        public void FSMModifier_ProcessGroupChangeKeepsDefinitionAndRegistryMetadataInSync()
        {
            var definition = FsmApi.Internal.GetFsmDefinition(FsmName, ProcessGroup);
            var handle = FsmApi.Create.CreateInstance(FsmName, new MockStateContext(), ProcessGroup);

            new FSMModifier(definition)
                .WithProcessGroup("Reassigned")
                .ModifyDefinition();

            Assert.That(FsmApi.Internal.GetBucket(FsmName, ProcessGroup), Is.Null,
                "The old processing-group bucket must no longer contain the definition.");
            var moved = FsmApi.Internal.GetBucket(FsmName, "Reassigned");
            Assert.That(moved, Is.Not.Null);
            Assert.That(moved.Definition.ProcessingGroup, Is.EqualTo("Reassigned"));
            Assert.That(moved.Instances, Does.Contain(handle));
            Assert.That(handle.ProcessingGroup, Is.EqualTo("Reassigned"),
                "Every live handle must route lifecycle operations through its new cohort.");

            FsmApi.Interaction.DestroyInstance(handle);
            Assert.That(moved.Instances, Does.Not.Contain(handle),
                "A moved handle must remain destroyable through its updated processing-group identity.");
        }

    }
    /// <summary>
    ///
    /// </summary>
    public class MockState : FSMState
    {
        /// <summary>
        /// 
        /// </summary>
        public bool ExitCalled { get; private set; }
        /// <summary>
        /// 
        /// </summary>
        public IStateContext ExitContext { get; private set; }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>

        public MockState(string name) : base(name, null, null, null) { }

    }
}

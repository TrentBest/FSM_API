using NUnit.Framework;

using System.Collections.Generic;

using TheSingularityWorkshop.FSM_API;

namespace TheSingularityWorkshop.FSM_API.Tests.Engine
{
    /// <summary>
    /// 
    /// </summary>
    [TestFixture]
    public class FSM_API_Engine_Tests
    {
        /// <summary>
        /// 
        /// </summary>
        [SetUp]
        public void Setup()
        {
            FsmApi.Internal.ResetAPI(true);
        }

        /// <summary>
        /// 
        /// </summary>
        [Test]
        public void Engine_Respects_ProcessRate_Throttling()
        {
            // ARRANGE
            // Create an FSM that only updates every 3 ticks
            int processRate = 3;
            int updateCount = 0;
            string fsmName = "ThrottledFSM";

            FsmApi.Create.CreateFiniteStateMachine(fsmName, processRate: processRate)
                .State("Idle",null,
                    onUpdate: (ctx) => updateCount++, null) // Increment counter every time Update actually runs
                .BuildDefinition();

            FsmApi.Create.CreateInstance(fsmName, new MockContext());

            // ACT
            // Simulate 10 frames of the engine
            for (int i = 0; i < 10; i++)
            {
                FsmApi.Interaction.Update();
            }

            // ASSERT
            // Rate 3 means it runs on tick 1, 4, 7, 10... (or similar, depending on exact counter logic)
            // It should definitely NOT be 10. 
            // Based on your logic: Counter starts at 3. 
            // Tick 1: Counter(2) -> Skip. 
            // Tick 2: Counter(1) -> Skip. 
            // Tick 3: Counter(0) -> Reset to 3, RUN.
            // So in 10 ticks, it should run 3 times (ticks 3, 6, 9).
            Assert.That(updateCount, Is.EqualTo(3),
                $"FSM with rate {processRate} should have updated 3 times in 10 ticks, but updated {updateCount} times.");
        }

        /// <summary>
        /// 
        /// </summary>
        [Test]
        public void Engine_Handles_Zombie_Instance_Gracefully()
        {
            // THE "ZOMBIE" SCENARIO:
            // Instance A and Instance B are in the update list.
            // Instance A updates first and DESTROYS Instance B.
            // Instance B should NOT update this frame (it is dead).

            // NOTE: This test will FAIL if your TickAll loop iterates a snapshot 
            // without checking if the instance is still valid/alive.

            // ARRANGE
            bool zombieUpdated = false;
            var ctxA = new MockContext { Name = "Killer" };
            var ctxB = new MockContext { Name = "Victim" };

            // Define FSM
            FsmApi.Create.CreateFiniteStateMachine("ZombieTestFSM", processRate: -1, "Update")
                .State("Active", null,
                    onUpdate: (ctx) =>
                    {
                        if (ctx == ctxA)
                        {
                            // A kills B
                            var handleB = FsmApi.Interaction.GetInstance("ZombieTestFSM", ctxB, "Update");
                            if (handleB != null) FsmApi.Interaction.DestroyInstance(handleB);
                        }
                        else if (ctx == ctxB)
                        {
                            // B records if it ran (it shouldn't!)
                            zombieUpdated = true;
                        }
                    }, null)
                .BuildDefinition();

            // Create instances. Ensure A is processed before B (List order usually follows creation order)
            FsmApi.Create.CreateInstance("ZombieTestFSM", ctxA);
            FsmApi.Create.CreateInstance("ZombieTestFSM", ctxB);

            // ACT
            FsmApi.Interaction.Update();

            // ASSERT
            Assert.That(zombieUpdated, Is.False,
                "CRITICAL: The victim instance executed its Update logic AFTER being destroyed in the same frame.");
        }

        /// <summary>
        /// 
        /// </summary>
        [Test]
        public void Engine_Invalid_Context_Suspends_And_Can_Resume_Same_Handle()
        {
            // Invalidating pauses execution; it does not destroy or unregister the instance.
            var context = new MockContext();
            string fsmName = "ReusableFSM";
            int updateCount = 0;

            FsmApi.Create.CreateFiniteStateMachine(fsmName, processRate: -1, processingGroup: "Update")
                .State("Active", null, onUpdate: _ => updateCount++, null)
                .BuildDefinition();
            var handle = FsmApi.Create.CreateInstance(fsmName, context);

            FsmApi.Interaction.Update();
            Assert.That(updateCount, Is.EqualTo(1));
            Assert.That(FsmApi.Internal.TotalFsmHandleCount, Is.EqualTo(1));

            context.IsValid = false;
            FsmApi.Interaction.Update();
            FsmApi.Interaction.Update();
            handle.Update();
            handle.EvaluateConditions();

            Assert.That(updateCount, Is.EqualTo(1), "Scheduled and manual execution must skip an invalid context.");
            Assert.That(FsmApi.Internal.TotalFsmHandleCount, Is.EqualTo(1),
                "Invalidating must preserve the registered handle for reuse.");
            Assert.That(handle.IsValid, Is.False);

            context.IsValid = true;
            FsmApi.Interaction.Update();

            Assert.That(updateCount, Is.EqualTo(2), "Revalidating should resume the same handle.");
            Assert.That(FsmApi.Internal.TotalFsmHandleCount, Is.EqualTo(1));
            Assert.That(FsmApi.Interaction.GetInstance(fsmName, context, "Update"), Is.SameAs(handle));
        }

        [Test]
        public void Shared_Definition_Instances_Keep_Independent_Contexts_And_Current_States()
        {
            var firstContext = new MockContext { RequestedOpen = false };
            var secondContext = new MockContext { RequestedOpen = false };

            FsmApi.Create.CreateFiniteStateMachine("SharedDoor", processRate: -1, processingGroup: "Update")
                .State("Closed", null, null, null)
                .State("Open", null, null, null)
                .WithInitialState("Closed")
                .Transition("Closed", "Open", ctx => ((MockContext)ctx).RequestedOpen)
                .Transition("Open", "Closed", ctx => !((MockContext)ctx).RequestedOpen)
                .BuildDefinition();

            var firstHandle = FsmApi.Create.CreateInstance("SharedDoor", firstContext);
            var secondHandle = FsmApi.Create.CreateInstance("SharedDoor", secondContext);

            Assert.That(FsmApi.Interaction.GetFSMDefinition("SharedDoor"),
                Is.SameAs(FsmApi.Interaction.GetFSMDefinition("SharedDoor")),
                "Both handles must be registered from the same shared definition.");
            Assert.That(firstHandle.Context, Is.SameAs(firstContext));
            Assert.That(secondHandle.Context, Is.SameAs(secondContext));
            Assert.That(firstHandle, Is.Not.SameAs(secondHandle));

            FsmApi.Interaction.Update();
            Assert.That(firstHandle.CurrentState, Is.EqualTo("Closed"));
            Assert.That(secondHandle.CurrentState, Is.EqualTo("Closed"));

            firstContext.RequestedOpen = true;
            FsmApi.Interaction.Update();
            Assert.That(firstHandle.CurrentState, Is.EqualTo("Open"),
                "The first instance should follow its own context request.");
            Assert.That(secondHandle.CurrentState, Is.EqualTo("Closed"),
                "The second instance must retain its own state when the first instance transitions.");

            secondContext.RequestedOpen = true;
            FsmApi.Interaction.Update();
            Assert.That(firstHandle.CurrentState, Is.EqualTo("Open"));
            Assert.That(secondHandle.CurrentState, Is.EqualTo("Open"));

            firstContext.RequestedOpen = false;
            FsmApi.Interaction.Update();
            Assert.That(firstHandle.CurrentState, Is.EqualTo("Closed"),
                "The first instance should be able to transition independently again.");
            Assert.That(secondHandle.CurrentState, Is.EqualTo("Open"),
                "The second instance must remain in its own state.");
        }

        [Test]
        public void Destroying_One_Handle_Preserves_Shared_Context_And_Other_Handle()
        {
            var context = new MockContext();
            int firstUpdates = 0;
            int secondUpdates = 0;
            int firstExits = 0;

            FsmApi.Create.CreateFiniteStateMachine("SharedContextA", processRate: -1, processingGroup: "Update")
                .State("Active", null, onUpdate: _ => firstUpdates++, onExit: _ => firstExits++)
                .BuildDefinition();
            FsmApi.Create.CreateFiniteStateMachine("SharedContextB", processRate: -1, processingGroup: "Update")
                .State("Active", null, onUpdate: _ => secondUpdates++, onExit: null)
                .BuildDefinition();

            var firstHandle = FsmApi.Create.CreateInstance("SharedContextA", context);
            var secondHandle = FsmApi.Create.CreateInstance("SharedContextB", context);

            FsmApi.Interaction.Update();
            Assert.That(firstUpdates, Is.EqualTo(1));
            Assert.That(secondUpdates, Is.EqualTo(1));

            FsmApi.Interaction.DestroyInstance(firstHandle);

            Assert.That(context.IsValid, Is.True,
                "Destroying an FSM handle must not invalidate the caller-owned shared context.");
            Assert.That(firstExits, Is.EqualTo(1),
                "Explicit handle destruction should still execute the target state's exit callback.");
            Assert.That(FsmApi.Internal.TotalFsmHandleCount, Is.EqualTo(1),
                "Only the explicitly targeted handle should be unregistered.");

            FsmApi.Interaction.Update();

            Assert.That(firstUpdates, Is.EqualTo(1),
                "The destroyed handle must no longer be scheduled.");
            Assert.That(secondUpdates, Is.EqualTo(2),
                "A different live handle sharing the same context must continue processing.");
            Assert.That(context.IsValid, Is.True);
            Assert.That(FsmApi.Internal.TotalFsmHandleCount, Is.EqualTo(1));
        }

        /// <summary>
        /// 
        /// </summary>
        private class MockContext : IStateContext
        {
            /// <summary>
            /// 
            /// </summary>
            public bool IsValid { get; set; } = true;
            /// <summary>
            /// 
            /// </summary>
            public string Name { get; set; }
            public bool RequestedOpen { get; set; }
        }
    }
}
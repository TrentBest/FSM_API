using NUnit.Framework;
using TheSingularityWorkshop.FSM_API;
using FsmApi = FSM_API.FsmApi;
using LegacyApi = TheSingularityWorkshop.FSM_API.FSM_API;
using CoreApi = TheSingularityWorkshop.FSM_API.FsmApi;

namespace TheSingularityWorkshop.FSM_API.Tests
{
    [TestFixture]
    public sealed class FsmApiFacadeTests
    {
        private sealed class Context : IStateContext
        {
            public bool IsValid { get; set; } = true;
            public string Name { get; set; } = "FsmApiFacadeTests";
            public int Context_ID => 321;
            public bool HasEnteredCurrentState { get; set; }
        }

        private sealed class LightSwitchContext : IStateContext
        {
            public string Name { get; set; } = "KitchenLight";
            public bool IsValid { get; set; } = true;
            public bool RequestedOn { get; set; }
            public bool IsOn { get; set; }
        }

        private sealed class DoorContext : IStateContext
        {
            public string Name { get; set; } = "FrontDoor";
            public bool IsValid { get; set; } = true;
            public bool RequestOpen { get; set; }
            public bool IsOpen { get; set; }
        }

        [Test]
        public void CreateFiniteStateMachine_OverloadsKeepStringAndIntegerBuildersDistinct()
        {
            var stringBuilder = FsmApi.Create.CreateFiniteStateMachine(
                "FsmApiFacadeTests.String", processRate: -1, processingGroup: "FsmApiFacadeTests");
            var integerBuilder = FsmApi.Create.CreateFiniteStateMachine(
                32101, processRate: -1, processingGroupID: 321);

            Assert.That(stringBuilder, Is.Not.Null);
            Assert.That(integerBuilder, Is.Not.Null);
            Assert.That(integerBuilder.State(0).BuildDefinition().FSM_ID, Is.EqualTo(32101));
        }

        [Test]
        public void TransferFacade_RoundTripsDefinitionAcrossBothRepresentations()
        {
            var namedDefinition = FsmApi.Create.CreateFiniteStateMachine(
                    "FsmApiFacadeTests.Transfer",
                    processRate: -1,
                    processingGroup: "FsmApiFacadeTests")
                .State("Idle", null, null, null)
                .State("Working", null, null, null)
                .WithInitialState("Idle")
                .Transition("Idle", "Working", _ => true)
                .BuildDefinition();

            var compiled = FsmApi.Transfer.ToInteger(namedDefinition, 32103, 323);
            var restored = FsmApi.Transfer.ToString(
                compiled.Definition,
                "FsmApiFacadeTests.Restored",
                "FsmApiFacadeTests.RestoredGroup",
                compiled.StateIDToName);

            Assert.That(compiled.Definition.FSM_ID, Is.EqualTo(32103));
            Assert.That(compiled.StateNameToID["Idle"], Is.EqualTo(0));
            Assert.That(restored.InitialState, Is.EqualTo("Idle"));
            Assert.That(restored.GetAllStates().Count, Is.EqualTo(2));
            Assert.That(restored.GetAllTransitions().Count, Is.EqualTo(1));
        }

        [Test]
        public void IntegerFacade_CreatesAndUpdatesWithoutUsingStringRegistry()
        {
            const int fsmID = 32102;
            const int groupID = 322;
            var updates = 0;

            try
            {
                var definition = FsmApi.Create.CreateFiniteStateMachine(fsmID, -1, groupID)
                    .State(0, onUpdate: _ => updates++)
                    .BuildDefinition();

                FsmApi.Create.RegisterDefinition(definition);
                FsmApi.Create.CreateInstance(fsmID, new Context());
                FsmApi.Interaction.Update(groupID);

                Assert.That(updates, Is.EqualTo(1));
                Assert.That(FsmApi.Interaction.Contains(fsmID), Is.True);
            }
            finally
            {
                FsmApi.Interaction.Unregister(fsmID);
            }
        }

        [Test]
        public void NuGetReadme_LightSwitchExample_CompilesAndShowsDeferredEntryTiming()
        {
            const string group = "FsmApiFacadeTests.NuGetReadme";
            const string definitionName = "FsmApiFacadeTests.NuGetReadme.LightSwitch";
            FsmApi.Create.CreateProcessingGroup(group);

            try
            {
                Func<IStateContext, bool> shouldTurnOn =
                    context => context is LightSwitchContext light && light.RequestedOn;
                Func<IStateContext, bool> shouldTurnOff =
                    context => context is LightSwitchContext light && !light.RequestedOn;

                FsmApi.Create.CreateFiniteStateMachine(
                        definitionName, processRate: 1, processingGroup: group)
                    .State("Off", onEnter: context =>
                    {
                        if (context is LightSwitchContext light) light.IsOn = false;
                    })
                    .State("On", onEnter: context =>
                    {
                        if (context is LightSwitchContext light) light.IsOn = true;
                    })
                    .WithInitialState("Off")
                    .Transition("Off", "On", shouldTurnOn)
                    .Transition("On", "Off", shouldTurnOff)
                    .BuildDefinition();

                var context = new LightSwitchContext { RequestedOn = true };
                var handle = FsmApi.Create.CreateInstance(definitionName, context, group);

                FsmApi.Interaction.Update(group);
                Assert.That(handle.CurrentState, Is.EqualTo("On"));
                Assert.That(context.IsOn, Is.False, "Destination OnEnter is deferred until the next eligible update.");

                FsmApi.Interaction.Update(group);
                Assert.That(context.IsOn, Is.True);

                context.RequestedOn = false;
                FsmApi.Interaction.Update(group);
                Assert.That(handle.CurrentState, Is.EqualTo("Off"));
                Assert.That(context.IsOn, Is.True, "Destination OffEnter is deferred until the next eligible update.");

                FsmApi.Interaction.Update(group);
                Assert.That(context.IsOn, Is.False);
            }
            finally
            {
                FsmApi.Interaction.RemoveProcessingGroup(group);
            }
        }

        [Test]
        public void RootReadme_DoorExample_CompilesAndRuns()
        {
            const string group = "FsmApiFacadeTests.RootReadme";
            const string definitionName = "FsmApiFacadeTests.RootReadme.Door";
            var door = new DoorContext { RequestOpen = true };

            try
            {
                LegacyApi.Create.CreateFiniteStateMachine(
                        definitionName, processRate: 1, processingGroup: group)
                    .State("Closed", onEnter: context => ((DoorContext)context).IsOpen = false)
                    .State("Open", onEnter: context => ((DoorContext)context).IsOpen = true)
                    .WithInitialState("Closed")
                    .Transition("Closed", "Open", context => ((DoorContext)context).RequestOpen)
                    .Transition("Open", "Closed", context => !((DoorContext)context).RequestOpen)
                    .BuildDefinition();

                _ = LegacyApi.Create.CreateInstance(definitionName, door, group);
                for (var tick = 0; tick < 3; tick++)
                    LegacyApi.Interaction.Update(group);

                Assert.That(door.IsOpen, Is.True);
            }
            finally
            {
                LegacyApi.Interaction.RemoveProcessingGroup(group);
            }
        }

        [Test]
        public void ConciseFacade_ExposesDefinitionAndInstanceLookup()
        {
            CoreApi.Internal.ResetAPI(true);
            const string group = "FsmApiFacadeTests.Lookup";
            const string definitionName = "FsmApiFacadeTests.Lookup.Definition";

            try
            {
                var context = new Context { Name = "LookupContext" };
                FsmApi.Create.CreateFiniteStateMachine(definitionName, -1, group)
                    .State("Idle", null, null, null)
                    .BuildDefinition();
                var handle = FsmApi.Create.CreateInstance(definitionName, context, group);

                Assert.That(FsmApi.Interaction.GetFSMDefinition(definitionName, group), Is.Not.Null);
                Assert.That(FsmApi.Interaction.GetInstances(definitionName, group), Does.Contain(handle));
                Assert.That(FsmApi.Interaction.GetInstance(definitionName, context, group), Is.SameAs(handle));
            }
            finally
            {
                CoreApi.Internal.ResetAPI(true);
            }
        }
    }
}

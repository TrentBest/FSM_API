using System;
using NUnit.Framework;
using TheSingularityWorkshop.FSM_API;
using FsmApi = FSM_API.FsmApi;
using LegacyApi = TheSingularityWorkshop.FSM_API.FSM_API;

namespace TheSingularityWorkshop.FSM_API.Tests.Interaction
{
    [TestFixture]
    public sealed class FSM_API_Interaction_Teardown_Tests
    {
        private sealed class TestContext : IStateContext
        {
            public string Name { get; set; } = "TeardownTest";
            public bool IsValid { get; set; } = true;
        }

        private int _originalInstanceThreshold;
        private int _originalDefinitionThreshold;

        [SetUp]
        public void SetUp()
        {
            _originalInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            _originalDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            FsmApi.Error.InstanceErrorThreshold = 100;
            FsmApi.Error.DefinitionErrorThreshold = 100;
            LegacyApi.Internal.ResetAPI(true);
        }

        [TearDown]
        public void TearDown()
        {
            LegacyApi.Internal.ResetAPI(true);
            FsmApi.Error.InstanceErrorThreshold = _originalInstanceThreshold;
            FsmApi.Error.DefinitionErrorThreshold = _originalDefinitionThreshold;
        }

        [Test]
        public void DestroyFiniteStateMachine_CompletesRemovalWhenExitCallbackThrows()
        {
            const string group = "Teardown.ThrowingDefinition";
            const string definitionName = "Teardown.ThrowingDefinition.FSM";
            FsmApi.Create.CreateProcessingGroup(group);
            FsmApi.Create.CreateFiniteStateMachine(definitionName, processRate: -1, processingGroup: group)
                .State("Idle", onExit: _ => throw new InvalidOperationException("exit failure"))
                .BuildDefinition();
            var handle = FsmApi.Create.CreateInstance(definitionName, new TestContext(), group);
            FsmApi.Interaction.Update(group);
            FsmApi.Error.InvokeInstanceError(handle, "record before teardown", null);

            var exception = Assert.Throws<AggregateException>(
                () => FsmApi.Interaction.DestroyFiniteStateMachine(definitionName, group));

            Assert.That(exception.InnerExceptions, Has.Count.EqualTo(1));
            Assert.That(handle.IsDestroyed, Is.True);
            Assert.That(FsmApi.Interaction.Exists(definitionName, group), Is.False);
            Assert.That(FsmApi.Error.GetErrorCounts().ContainsKey(handle), Is.False);

            FsmApi.Interaction.RemoveProcessingGroup(group);
        }

        [Test]
        public void RemoveProcessingGroup_ContinuesDestroyingDefinitionsAfterExitCallbackThrows()
        {
            const string group = "Teardown.ThrowingGroup";
            const string throwingDefinition = "Teardown.ThrowingGroup.Throwing";
            const string normalDefinition = "Teardown.ThrowingGroup.Normal";
            FsmApi.Create.CreateProcessingGroup(group);

            FsmApi.Create.CreateFiniteStateMachine(throwingDefinition, processRate: -1, processingGroup: group)
                .State("Idle", onExit: _ => throw new InvalidOperationException("exit failure"))
                .BuildDefinition();
            FsmApi.Create.CreateFiniteStateMachine(normalDefinition, processRate: -1, processingGroup: group)
                .State("Idle", null, null, null)
                .BuildDefinition();

            var throwingHandle = FsmApi.Create.CreateInstance(throwingDefinition, new TestContext(), group);
            var normalHandle = FsmApi.Create.CreateInstance(normalDefinition, new TestContext(), group);
            FsmApi.Interaction.Update(group);
            FsmApi.Error.InvokeInstanceError(throwingHandle, "record before group teardown", null);
            FsmApi.Error.InvokeInstanceError(normalHandle, "record before group teardown", null);

            var exception = Assert.Throws<AggregateException>(() => FsmApi.Interaction.RemoveProcessingGroup(group));

            Assert.That(exception.InnerExceptions, Has.Count.EqualTo(1));
            Assert.That(throwingHandle.IsDestroyed, Is.True);
            Assert.That(normalHandle.IsDestroyed, Is.True);
            Assert.That(LegacyApi.Internal.GetProcessingGroups().Contains(group), Is.False);
            Assert.That(FsmApi.Error.GetErrorCounts().ContainsKey(throwingHandle), Is.False);
            Assert.That(FsmApi.Error.GetErrorCounts().ContainsKey(normalHandle), Is.False);
        }
    }
}

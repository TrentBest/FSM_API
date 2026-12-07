using NUnit.Framework;
using TheSingularityWorkshop.FSM_API;
using IntegerFSM = TheSingularityWorkshop.FSM_API.IntegerBacked.FSM;
using IntegerFSMRuntime = TheSingularityWorkshop.FSM_API.IntegerBacked.FSMRuntime;
using IntegerFSMState = TheSingularityWorkshop.FSM_API.IntegerBacked.FSMState;

namespace TheSingularityWorkshop.FSM_API.Tests.IntegerBacked
{
    [TestFixture]
    public sealed class FSMRuntime_MutationBoundary_Tests
    {
        private sealed class TestContext : IStateContext
        {
            public string Name { get; set; } = "MutationBoundary";
            public int Context_ID => 62001;
            public bool IsValid { get; set; } = true;
        }

        [Test]
        public void RegisterReplacement_FromUpdateCallback_IsCommittedAfterCurrentTick()
        {
            var runtime = new IntegerFSMRuntime();
            var oldUpdates = 0;
            var newUpdates = 0;
            var replacementRequested = false;
            var original = new IntegerFSM(62001, processRate: -1);
            original.AddState(new IntegerFSMState(10, null, _ =>
            {
                oldUpdates++;
                if (!replacementRequested)
                {
                    replacementRequested = true;
                    var replacement = new IntegerFSM(62001, processRate: -1);
                    replacement.AddState(new IntegerFSMState(20, null, _ => newUpdates++, null));
                    runtime.Register(replacement, 7);
                }
            }, null));
            runtime.Register(original);
            var first = runtime.CreateInstance(62001, new TestContext());
            var second = runtime.CreateInstance(62001, new TestContext());

            runtime.UpdateAll();

            Assert.That(oldUpdates, Is.EqualTo(2), "All instances selected at tick start must finish against the original definition.");
            Assert.That(newUpdates, Is.Zero, "A replacement must not execute in the tick that requested it.");
            Assert.That(first.IsDestroyed, Is.True);
            Assert.That(second.IsDestroyed, Is.True);
            Assert.That(runtime.GetDefinition(62001).ProcessingGroupID, Is.EqualTo(7));
            Assert.That(runtime.GetHandleCount(7), Is.Zero);
        }

        [Test]
        public void Unregister_FromUpdateCallback_IsCommittedAfterAllTickStartInstancesRun()
        {
            var runtime = new IntegerFSMRuntime();
            var updates = 0;
            var unregisterRequested = false;
            var definition = new IntegerFSM(62002, processRate: -1);
            definition.AddState(new IntegerFSMState(10, null, _ =>
            {
                updates++;
                if (!unregisterRequested)
                {
                    unregisterRequested = true;
                    Assert.That(runtime.Unregister(62002), Is.True);
                }
            }, null));
            runtime.Register(definition);
            var first = runtime.CreateInstance(62002, new TestContext());
            var second = runtime.CreateInstance(62002, new TestContext());

            runtime.UpdateAll();

            Assert.That(updates, Is.EqualTo(2), "Unregistration requested by one callback must not suppress a sibling selected at tick start.");
            Assert.That(first.IsDestroyed, Is.True);
            Assert.That(second.IsDestroyed, Is.True);
            Assert.That(runtime.Contains(62002), Is.False);
            Assert.That(runtime.GetHandleCount(0), Is.Zero);
        }

        [Test]
        public void NestedUpdate_FromCallback_IsRejectedWithoutRecursiveStepping()
        {
            var runtime = new IntegerFSMRuntime();
            var updates = 0;
            var nestedUpdateRejected = false;
            var definition = new IntegerFSM(62003, processRate: -1);
            definition.AddState(new IntegerFSMState(10, null, _ =>
            {
                updates++;
                try
                {
                    runtime.UpdateAll();
                }
                catch (System.InvalidOperationException)
                {
                    nestedUpdateRejected = true;
                }
            }, null));
            runtime.Register(definition);
            runtime.CreateInstance(62003, new TestContext());

            runtime.UpdateAll();

            Assert.That(updates, Is.EqualTo(1));
            Assert.That(nestedUpdateRejected, Is.True);
        }
    }
}

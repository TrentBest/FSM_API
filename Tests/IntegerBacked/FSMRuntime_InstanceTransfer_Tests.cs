using System.Collections.Generic;
using NUnit.Framework;
using TheSingularityWorkshop.FSM_API;
using IntegerFSM = TheSingularityWorkshop.FSM_API.IntegerBacked.FSM;
using IntegerFSMHandle = TheSingularityWorkshop.FSM_API.IntegerBacked.FSMHandleInt;
using IntegerFSMRuntime = TheSingularityWorkshop.FSM_API.IntegerBacked.FSMRuntime;
using IntegerFSMState = TheSingularityWorkshop.FSM_API.IntegerBacked.FSMState;

namespace TheSingularityWorkshop.FSM_API.Tests.IntegerBacked
{
    [TestFixture]
    public sealed class FSMRuntime_InstanceTransfer_Tests
    {
        [Test]
        public void MoveInstance_UsesExplicitStateMappingAndPreservesHandleAndContext()
        {
            var runtime = new IntegerFSMRuntime();
            var source = CreateDefinition(1, 10, 20);
            var target = CreateDefinition(2, 100, 200);
            runtime.Register(source, 3);
            runtime.Register(target, 7);
            var context = new TestContext();
            var handle = runtime.CreateInstance(1, context);
            runtime.Update(3);

            var moved = runtime.MoveInstance(handle, 2, new Dictionary<int, int> { [10] = 100 });

            Assert.That(moved, Is.True);
            Assert.That(handle.FSM_ID, Is.EqualTo(2));
            Assert.That(handle.Definition, Is.SameAs(target));
            Assert.That(handle.CurrentStateID, Is.EqualTo(100));
            Assert.That(handle.Context, Is.SameAs(context));
            Assert.That(runtime.GetHandleCount(3), Is.Zero);
            Assert.That(runtime.GetHandleCount(7), Is.EqualTo(1));
        }

        [Test]
        public void MoveInstance_RejectsMissingCurrentStateMappingWithoutChangingSource()
        {
            var runtime = new IntegerFSMRuntime();
            var source = CreateDefinition(1, 10);
            var target = CreateDefinition(2, 100);
            runtime.Register(source, 3);
            runtime.Register(target, 7);
            var handle = runtime.CreateInstance(1, new TestContext());

            var moved = runtime.MoveInstance(handle, 2, new Dictionary<int, int> { [99] = 100 });

            Assert.That(moved, Is.False);
            Assert.That(handle.Definition, Is.SameAs(source));
            Assert.That(handle.CurrentStateID, Is.EqualTo(10));
            Assert.That(runtime.GetHandleCount(3), Is.EqualTo(1));
            Assert.That(runtime.GetHandleCount(7), Is.Zero);
        }

        [Test]
        public void MoveInstance_RejectsMissingDestinationStateWithoutChangingSource()
        {
            var runtime = new IntegerFSMRuntime();
            var source = CreateDefinition(1, 10);
            var target = CreateDefinition(2, 100);
            runtime.Register(source, 3);
            runtime.Register(target, 7);
            var handle = runtime.CreateInstance(1, new TestContext());

            var moved = runtime.MoveInstance(handle, 2, new Dictionary<int, int> { [10] = 200 });

            Assert.That(moved, Is.False);
            Assert.That(handle.Definition, Is.SameAs(source));
            Assert.That(handle.CurrentStateID, Is.EqualTo(10));
        }

        [Test]
        public void MoveInstance_UsesDestinationDefinitionsExistingCadencePhase()
        {
            var runtime = new IntegerFSMRuntime();
            var targetUpdates = 0;
            var source = CreateDefinition(1, 10);
            var target = new IntegerFSM(2, 2);
            target.AddState(new IntegerFSMState(100, null, _ => targetUpdates++, null));
            runtime.Register(source, 3);
            runtime.Register(target, 7);

            runtime.Update(7); // Advance the target definition's cadence counter to phase one.
            var handle = runtime.CreateInstance(1, new TestContext());
            runtime.MoveInstance(handle, 2, new Dictionary<int, int> { [10] = 100 });

            runtime.Update(7);

            Assert.That(targetUpdates, Is.EqualTo(1),
                "The destination definition's existing cadence phase is retained across transfer.");
        }

        [Test]
        public void MoveInstance_FromUpdateCallbackCommitsAfterTickAndPreservesEntryBookkeeping()
        {
            var runtime = new IntegerFSMRuntime();
            var sourceEnters = 0;
            var targetEnters = 0;
            var targetUpdates = 0;
            var moveAccepted = false;
            IntegerFSMHandle handle = null;

            var source = new IntegerFSM(1, -1);
            source.AddState(new IntegerFSMState(10,
                _ => sourceEnters++,
                _ => moveAccepted = runtime.MoveInstance(handle, 2, new Dictionary<int, int> { [10] = 100 }),
                null));
            var target = new IntegerFSM(2, -1);
            target.AddState(new IntegerFSMState(100,
                _ => targetEnters++,
                _ => targetUpdates++,
                null));
            runtime.Register(source, 3);
            runtime.Register(target, 7);
            handle = runtime.CreateInstance(1, new TestContext());

            runtime.Update(3);

            Assert.That(moveAccepted, Is.True);
            Assert.That(handle.FSM_ID, Is.EqualTo(2), "The queued transfer commits after the source tick completes.");
            Assert.That(handle.CurrentStateID, Is.EqualTo(100));
            Assert.That(handle.HasEnteredCurrentState, Is.True);
            Assert.That(sourceEnters, Is.EqualTo(1));
            Assert.That(targetEnters, Is.Zero, "Transfer preserves entry bookkeeping and does not replay target Enter.");
            Assert.That(targetUpdates, Is.Zero, "A transferred handle is not updated twice in the same tick.");

            runtime.Update(7);

            Assert.That(targetEnters, Is.Zero);
            Assert.That(targetUpdates, Is.EqualTo(1));
        }

        [Test]
        public void MoveInstance_AfterUnregisterRequestRejectsPendingHandle()
        {
            var runtime = new IntegerFSMRuntime();
            IntegerFSMHandle handle = null;
            var moveAccepted = false;
            var source = new IntegerFSM(1, -1);
            source.AddState(new IntegerFSMState(10, null, _ =>
            {
                runtime.Unregister(1);
                moveAccepted = runtime.MoveInstance(handle, 2, new Dictionary<int, int> { [10] = 100 });
            }, null));
            var target = CreateDefinition(2, 100);
            runtime.Register(source, 3);
            runtime.Register(target, 7);
            handle = runtime.CreateInstance(1, new TestContext());

            runtime.Update(3);

            Assert.That(moveAccepted, Is.False, "Unregister marks the active handle pending immediately, so a later move request is rejected.");
            Assert.That(handle.IsDestroyed, Is.True, "Earlier unregistration removes the handle before the queued transfer.");
            Assert.That(runtime.GetHandleCount(7), Is.Zero);
        }

        [Test]
        public void MoveInstance_DoesNotEscapeDefinitionPendingThresholdUnregistration()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            try
            {
                FsmApi.Error.InstanceErrorThreshold = 1;
                FsmApi.Error.DefinitionErrorThreshold = 1;
                var runtime = new IntegerFSMRuntime();
                var moveAccepted = false;
                IntegerFSMHandle mover = null;
                var source = new IntegerFSM(1, -1);
                source.AddState(new IntegerFSMState(10, null, context =>
                {
                    if (((TestContext)context).Name == "failing")
                    {
                        throw new System.InvalidOperationException("trigger threshold teardown");
                    }

                    moveAccepted = runtime.MoveInstance(mover, 2, new Dictionary<int, int> { [10] = 100 });
                }, null));
                var target = CreateDefinition(2, 100);
                runtime.Register(source, 3);
                runtime.Register(target, 7);
                runtime.CreateInstance(1, new TestContext { Name = "failing" });
                mover = runtime.CreateInstance(1, new TestContext { Name = "mover" });

                runtime.UpdateAll();

                Assert.That(moveAccepted, Is.True, "The callback request is accepted before the end-of-tick teardown is applied.");
                Assert.That(runtime.Contains(1), Is.False, "Definition threshold teardown must unregister the source.");
                Assert.That(mover.IsDestroyed, Is.True, "A queued move must not let an instance escape a definition already pending threshold teardown.");
                Assert.That(runtime.GetHandleCount(7), Is.Zero);
            }
            finally
            {
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        private static IntegerFSM CreateDefinition(int id, params int[] stateIDs)
        {
            var definition = new IntegerFSM(id, -1);
            for (var i = 0; i < stateIDs.Length; i++)
            {
                definition.AddState(new IntegerFSMState(stateIDs[i], null, null, null));
            }

            return definition;
        }

        private sealed class TestContext : IStateContext
        {
            public string Name { get; set; } = "transfer-test";
            public int Context_ID => 1;
            public bool IsValid { get; set; } = true;
        }
    }
}

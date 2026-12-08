using NUnit.Framework;
using TheSingularityWorkshop.FSM_API;
using FSMHandleInt = TheSingularityWorkshop.FSM_API.IntegerBacked.FSMHandleInt;

using IntegerFSM = TheSingularityWorkshop.FSM_API.IntegerBacked.FSM;
using IntegerFSMRuntime = TheSingularityWorkshop.FSM_API.IntegerBacked.FSMRuntime;
using IntegerFSMState = TheSingularityWorkshop.FSM_API.IntegerBacked.FSMState;

namespace TheSingularityWorkshop.FSM_API.Tests.IntegerBacked
{
    /// <summary>
    /// Additional lifecycle coverage for integer-backed runtime definitions and instances.
    /// </summary>
    [TestFixture]
    public sealed class FSMRuntime_LifecycleEdgeCase_Tests
    {
        [Test]
        public void Unregister_RemovesAllInstancesForDefinition()
        {
            var runtime = new IntegerFSMRuntime();
            runtime.Register(CreateFSM(7), 10);
            runtime.CreateInstance(7, new TestContext());
            runtime.CreateInstance(7, new TestContext());

            var removed = runtime.Unregister(7);

            Assert.That(removed, Is.True);
            Assert.That(runtime.Contains(7), Is.False);
            Assert.That(runtime.GetHandleCount(10), Is.Zero);
        }

        [Test]
        public void Register_ReplacementDoesNotRemoveUnrelatedDefinitionInstances()
        {
            var runtime = new IntegerFSMRuntime();
            runtime.Register(CreateFSM(1), 10);
            runtime.Register(CreateFSM(2), 10);
            runtime.CreateInstance(1, new TestContext());
            runtime.CreateInstance(2, new TestContext());

            runtime.Register(CreateFSM(1), 20);

            Assert.That(runtime.GetHandleCount(10), Is.EqualTo(1));
            Assert.That(runtime.GetDefinition(1).ProcessingGroupID, Is.EqualTo(20));
        }

        [Test]
        public void CreateInstance_UsesNextHandleIDAfterRemoval()
        {
            var runtime = new IntegerFSMRuntime();
            runtime.Register(CreateFSM(1));
            var first = runtime.CreateInstance(1, new TestContext());
            runtime.RemoveInstance(first);
            var second = runtime.CreateInstance(1, new TestContext());

            Assert.That(second.Id, Is.GreaterThan(first.Id));
        }

        [Test]
        public void Update_EmptyRuntimeIsSafe()
        {
            var runtime = new IntegerFSMRuntime();

            Assert.DoesNotThrow(() => runtime.Update(10));
        }


        [Test]
        public void RemoveInstance_RunsExitExactlyOnceAndPreventsFurtherUpdates()
        {
            var exits = 0;
            var updates = 0;
            var runtime = new IntegerFSMRuntime();
            var fsm = new IntegerFSM(8, -1);
            fsm.AddState(new IntegerFSMState(10, null, _ => updates++, _ => exits++));
            runtime.Register(fsm);
            var handle = runtime.CreateInstance(8, new TestContext());

            Assert.That(runtime.RemoveInstance(handle), Is.True);
            Assert.That(runtime.RemoveInstance(handle), Is.False);
            handle.Update();

            Assert.That(exits, Is.EqualTo(1));
            Assert.That(updates, Is.Zero);
            Assert.That(handle.IsDestroyed, Is.True);
            Assert.That(runtime.GetHandleCount(0), Is.Zero);
        }

        [Test]
        public void Unregister_RunsExitForEveryRemovedInstance()
        {
            var exits = 0;
            var runtime = new IntegerFSMRuntime();
            var fsm = new IntegerFSM(9, -1);
            fsm.AddState(new IntegerFSMState(10, null, null, _ => exits++));
            runtime.Register(fsm);
            runtime.CreateInstance(9, new TestContext());
            runtime.CreateInstance(9, new TestContext());

            Assert.That(runtime.Unregister(9), Is.True);

            Assert.That(exits, Is.EqualTo(2));
            Assert.That(runtime.GetHandleCount(0), Is.Zero);
        }

        [Test]
        public void Update_WhenStateUpdateUnregistersDefinition_DoesNotEvaluateFurtherTransitions()
        {
            var guardCalls = 0;
            var exits = 0;
            var runtime = new IntegerFSMRuntime();
            var fsm = new IntegerFSM(14, -1);
            fsm.AddState(new IntegerFSMState(10,
                null,
                _ => runtime.Unregister(14),
                _ => exits++));
            fsm.AddState(new IntegerFSMState(20, null, null, null));
            fsm.AddTransition(10, 20, _ =>
            {
                guardCalls++;
                return true;
            });
            runtime.Register(fsm);
            var handle = runtime.CreateInstance(14, new TestContext());

            Assert.DoesNotThrow(() => runtime.UpdateAll());

            Assert.That(handle.IsDestroyed, Is.True);
            Assert.That(handle.CurrentStateID, Is.EqualTo(10));
            Assert.That(guardCalls, Is.Zero);
            Assert.That(exits, Is.EqualTo(1));
            Assert.That(runtime.GetHandleCount(0), Is.Zero);
        }

        [Test]
        public void Update_WhenTargetEnterUnregistersDefinition_DoesNotContinueSteppingDestroyedHandle()
        {
            var enters = 0;
            var updates = 0;
            var exits = 0;
            var runtime = new IntegerFSMRuntime();
            var fsm = new IntegerFSM(13, -1);
            fsm.AddState(new IntegerFSMState(10, null, null, null));
            fsm.AddState(new IntegerFSMState(20,
                _ =>
                {
                    enters++;
                    runtime.Unregister(13);
                },
                _ => updates++,
                _ => exits++));
            fsm.AddTransition(10, 20, _ => true);
            runtime.Register(fsm);
            var handle = runtime.CreateInstance(13, new TestContext());

            runtime.UpdateAll();
            Assert.That(handle.CurrentStateID, Is.EqualTo(20));
            Assert.That(handle.IsDestroyed, Is.False);

            Assert.DoesNotThrow(() => runtime.UpdateAll());

            Assert.That(handle.IsDestroyed, Is.True);
            Assert.That(enters, Is.EqualTo(1));
            Assert.That(updates, Is.Zero);
            Assert.That(exits, Is.EqualTo(1));
            Assert.That(runtime.GetHandleCount(0), Is.Zero);
        }

        [Test]
        public void Update_WhenExitCallbackUnregistersDefinition_DoesNotInvokeExitTwice()
        {
            var exits = 0;
            var targetEnters = 0;
            var runtime = new IntegerFSMRuntime();
            var fsm = new IntegerFSM(15, -1);
            fsm.AddState(new IntegerFSMState(10, null, null, _ =>
            {
                exits++;
                runtime.Unregister(15);
            }));
            fsm.AddState(new IntegerFSMState(20, _ => targetEnters++, null, null));
            fsm.AddTransition(10, 20, _ => true);
            runtime.Register(fsm);
            var handle = runtime.CreateInstance(15, new TestContext());

            Assert.DoesNotThrow(() => runtime.UpdateAll());

            Assert.That(handle.IsDestroyed, Is.True);
            Assert.That(exits, Is.EqualTo(1));
            Assert.That(targetEnters, Is.Zero);
            Assert.That(runtime.GetHandleCount(0), Is.Zero);
        }

        [Test]
        public void Unregister_WhenExitCallbackRemovesSibling_DetachesAllHandlesBeforeCallbacks()
        {
            var exits = 0;
            var runtime = new IntegerFSMRuntime();
            var fsm = new IntegerFSM(12, -1);
            FSMHandleInt first = null;
            fsm.AddState(new IntegerFSMState(10, null, null, context =>
            {
                exits++;
                if (((TestContext)context).Name == "second")
                {
                    runtime.RemoveInstance(first);
                }
            }));
            runtime.Register(fsm);
            first = runtime.CreateInstance(12, new TestContext { Name = "first" });
            var second = runtime.CreateInstance(12, new TestContext { Name = "second" });

            Assert.DoesNotThrow(() => runtime.Unregister(12));

            Assert.That(exits, Is.EqualTo(2));
            Assert.That(first.IsDestroyed, Is.True);
            Assert.That(second.IsDestroyed, Is.True);
            Assert.That(runtime.GetHandleCount(0), Is.Zero);
        }

        [Test]
        public void UpdateAll_IsolatesRepeatedInstanceFailuresAndDefersTeardown()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var exits = 0;
            try
            {
                FsmApi.Error.InstanceErrorThreshold = 2;
                FsmApi.Error.DefinitionErrorThreshold = 10;
                var runtime = new IntegerFSMRuntime();
                var fsm = new IntegerFSM(10, -1);
                fsm.AddState(new IntegerFSMState(10, null, null, null));
                fsm.AddState(new IntegerFSMState(11,
                    _ => throw new System.InvalidOperationException("enter failed"), null, _ => exits++));
                fsm.AddTransition(10, 11, _ => true);
                runtime.Register(fsm);
                var handle = runtime.CreateInstance(10, new TestContext());

                // First tick transitions to state 11. Its Enter callback is attempted on the
                // following tick and fails; the runtime records rather than leaks that exception.
                Assert.DoesNotThrow(() => runtime.UpdateAll());
                Assert.That(handle.IsDestroyed, Is.False);
                Assert.That(runtime.GetHandleCount(0), Is.EqualTo(1));

                Assert.DoesNotThrow(() => runtime.UpdateAll());
                Assert.That(handle.IsDestroyed, Is.False);

                Assert.DoesNotThrow(() => runtime.UpdateAll());

                Assert.That(handle.IsDestroyed, Is.True);
                Assert.That(exits, Is.EqualTo(1));
                Assert.That(runtime.GetHandleCount(0), Is.Zero);
            }
            finally
            {
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void FirstUpdate_WhenInitialEnterUnregistersDefinition_DestroysInProgressHandle()
        {
            var exits = 0;
            var runtime = new IntegerFSMRuntime();
            var fsm = new IntegerFSM(11, -1);
            fsm.AddState(new IntegerFSMState(10,
                _ => runtime.Unregister(11), null, _ => exits++));
            runtime.Register(fsm);

            var handle = runtime.CreateInstance(11, new TestContext());

            Assert.That(runtime.Contains(11), Is.True);
            Assert.That(runtime.GetHandleCount(0), Is.EqualTo(1));
            Assert.That(handle.IsDestroyed, Is.False);
            Assert.That(exits, Is.Zero);

            Assert.DoesNotThrow(() => runtime.UpdateAll());

            Assert.That(runtime.Contains(11), Is.False);
            Assert.That(runtime.GetHandleCount(0), Is.Zero);
            Assert.That(handle.IsDestroyed, Is.True);
            Assert.That(handle.HasEnteredCurrentState, Is.False);
            Assert.That(exits, Is.EqualTo(1));
        }

        [Test]
        public void ForcedTransition_WhenTargetEnterUnregistersDefinition_ExitsTargetNotSourceAgain()
        {
            var sourceExits = 0;
            var targetEnters = 0;
            var targetExits = 0;
            var runtime = new IntegerFSMRuntime();
            var fsm = new IntegerFSM(16, -1);
            fsm.AddState(new IntegerFSMState(10, null, null, _ => sourceExits++));
            fsm.AddState(new IntegerFSMState(20,
                _ =>
                {
                    targetEnters++;
                    runtime.Unregister(16);
                },
                null,
                _ => targetExits++));
            runtime.Register(fsm);
            var handle = runtime.CreateInstance(16, new TestContext());

            handle.TransitionTo(20);

            Assert.That(handle.IsDestroyed, Is.True);
            Assert.That(handle.CurrentStateID, Is.EqualTo(20));
            Assert.That(sourceExits, Is.EqualTo(1));
            Assert.That(targetEnters, Is.EqualTo(1));
            Assert.That(targetExits, Is.EqualTo(1));
        }

        [Test]
        public void Register_FromUpdateCallback_CommitsAtEndOfTickAndRunsOnNextTick()
        {
            var runtime = new IntegerFSMRuntime();
            var visibleDuringCallback = true;
            var replacementUpdates = 0;

            var source = new IntegerFSM(17, -1);
            source.AddState(new IntegerFSMState(10, null, _ =>
            {
                var replacement = new IntegerFSM(18, -1);
                replacement.AddState(new IntegerFSMState(20, null, _ => replacementUpdates++, null));
                runtime.Register(replacement);
                visibleDuringCallback = runtime.Contains(18);
            }, null));

            runtime.Register(source);
            runtime.CreateInstance(17, new TestContext());

            runtime.UpdateAll();

            Assert.That(visibleDuringCallback, Is.False,
                "A definition registered by user code must not become visible inside the active tick.");
            Assert.That(runtime.Contains(18), Is.True,
                "The queued registration must be committed at the end-of-tick boundary.");

            runtime.CreateInstance(18, new TestContext());
            runtime.UpdateAll();

            Assert.That(replacementUpdates, Is.EqualTo(1),
                "An instance of the newly registered definition first executes on the following tick.");
        }

        private static IntegerFSM CreateFSM(int id)
        {
            var fsm = new IntegerFSM(id);
            fsm.AddState(new IntegerFSMState(10, null, null, null));
            return fsm;
        }

        private sealed class TestContext : IStateContext
        {
            public string Name { get; set; }
            public int Context_ID => Name == null ? 0 : Name.GetHashCode();
            public bool IsValid { get; set; } = true;
        }
    }
}

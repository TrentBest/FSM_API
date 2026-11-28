using NUnit.Framework;
using TheSingularityWorkshop.FSM_API;
using IntegerFSM = TheSingularityWorkshop.FSM_API.IntegerBacked.FSM;
using IntegerFSMRuntime = TheSingularityWorkshop.FSM_API.IntegerBacked.FSMRuntime;
using IntegerFSMState = TheSingularityWorkshop.FSM_API.IntegerBacked.FSMState;

namespace TheSingularityWorkshop.FSM_API.Tests.IntegerBacked
{
    [TestFixture]
    public class FSMRuntime_Tests
    {
        private sealed class TestContext : IStateContext
        {
            public string Name { get; set; }
            public int Context_ID => Name == null ? 0 : Name.GetHashCode();
            public bool IsValid { get; set; } = true;
        }

        [Test]
        public void CreateInstance_DefersInitialEntryUntilFirstUpdate()
        {
            var entered = 0;
            var updated = 0;
            var fsm = new IntegerFSM(7, processRate: -1);
            fsm.AddState(new IntegerFSMState(10, _ => entered++, _ => updated++, null));
            var runtime = new IntegerFSMRuntime();
            runtime.Register(fsm);

            var handle = runtime.CreateInstance(7, new TestContext());

            Assert.That(handle.HasEnteredCurrentState, Is.False);
            Assert.That(handle.CurrentStateID, Is.EqualTo(10));
            Assert.That(entered, Is.Zero);
            Assert.That(updated, Is.Zero);

            runtime.UpdateAll();

            Assert.That(handle.HasEnteredCurrentState, Is.True);
            Assert.That(handle.CurrentStateID, Is.EqualTo(10));
            Assert.That(entered, Is.EqualTo(1));
            Assert.That(updated, Is.EqualTo(1));
        }

        [Test]
        public void CreateInstance_AssignsUniqueInstanceIDs()
        {
            var fsm = new IntegerFSM(7);
            fsm.AddState(new IntegerFSMState(10, null, null, null));
            var runtime = new IntegerFSMRuntime();
            runtime.Register(fsm);

            var first = runtime.CreateInstance(7, new TestContext());
            var second = runtime.CreateInstance(7, new TestContext());

            Assert.That(second.Id, Is.EqualTo(first.Id + 1));
            Assert.That(runtime.GetHandleCount(0), Is.EqualTo(2));
        }

        [Test]
        public void UpdateAll_AdvancesInstancesAcrossProcessingGroups()
        {
            var firstUpdates = 0;
            var secondUpdates = 0;
            // This test exercises UpdateAll scheduling across groups, so both
            // definitions must be eligible for automatic processing.
            var first = new IntegerFSM(1, processRate: -1);
            first.AddState(new IntegerFSMState(10, null, _ => firstUpdates++, null));
            var second = new IntegerFSM(2, processRate: -1);
            second.AddState(new IntegerFSMState(20, null, _ => secondUpdates++, null));
            var runtime = new IntegerFSMRuntime();
            runtime.Register(first, 100);
            runtime.Register(second, 200);
            runtime.CreateInstance(1, new TestContext());
            runtime.CreateInstance(2, new TestContext());

            runtime.UpdateAll();

            Assert.That(firstUpdates, Is.EqualTo(1));
            Assert.That(secondUpdates, Is.EqualTo(1));
        }

        [Test]
        public void UpdateAll_SkipsInvalidContexts()
        {
            var updates = 0;
            var fsm = new IntegerFSM(7, processRate: -1);
            fsm.AddState(new IntegerFSMState(10, null, _ => updates++, null));
            var runtime = new IntegerFSMRuntime();
            runtime.Register(fsm);
            var context = new TestContext();
            var handle = runtime.CreateInstance(7, context);
            context.IsValid = false;

            runtime.UpdateAll();

            Assert.That(updates, Is.EqualTo(0));
            Assert.That(handle.IsDestroyed, Is.False);
            Assert.That(runtime.GetHandleCount(0), Is.EqualTo(1));

            context.IsValid = true;
            runtime.UpdateAll();

            Assert.That(updates, Is.EqualTo(1));
            Assert.That(handle.IsDestroyed, Is.False);
        }

        [Test]
        public void UpdateAll_InvalidationDuringOnUpdateStopsTransitionAndResumesSameHandle()
        {
            var enterCount = 0;
            var updateCount = 0;
            var guardCount = 0;
            var exitCount = 0;
            var suspendOnce = true;

            var fsm = new IntegerFSM(17, processRate: -1);
            fsm.AddState(new IntegerFSMState(10, _ => enterCount++, context =>
            {
                updateCount++;
                if (suspendOnce)
                {
                    suspendOnce = false;
                    context.IsValid = false;
                }
            }, _ => exitCount++));
            fsm.AddState(new IntegerFSMState(20, null, null, null));
            fsm.AddTransition(10, 20, _ => { guardCount++; return true; });

            var runtime = new IntegerFSMRuntime();
            runtime.Register(fsm);
            var context = new TestContext();
            var handle = runtime.CreateInstance(17, context);

            runtime.UpdateAll();

            Assert.That(context.IsValid, Is.False);
            Assert.That(updateCount, Is.EqualTo(1));
            Assert.That(guardCount, Is.Zero);
            Assert.That(exitCount, Is.Zero);
            Assert.That(handle.CurrentStateID, Is.EqualTo(10));
            Assert.That(handle.IsDestroyed, Is.False);
            Assert.That(runtime.GetHandleCount(0), Is.EqualTo(1));

            context.IsValid = true;
            runtime.UpdateAll();

            Assert.That(enterCount, Is.EqualTo(1));
            Assert.That(updateCount, Is.EqualTo(2));
            Assert.That(guardCount, Is.EqualTo(1));
            Assert.That(exitCount, Is.EqualTo(1));
            Assert.That(handle.CurrentStateID, Is.EqualTo(20));
            Assert.That(handle.IsDestroyed, Is.False);
        }

        [Test]
        public void UpdateAll_InvalidationDuringTransitionGuardPreventsExitAndCommit()
        {
            var guardCount = 0;
            var exitCount = 0;
            var suspendOnce = true;

            var fsm = new IntegerFSM(18, processRate: -1);
            fsm.AddState(new IntegerFSMState(10, null, null, _ => exitCount++));
            fsm.AddState(new IntegerFSMState(20, null, null, null));
            fsm.AddTransition(10, 20, context =>
            {
                guardCount++;
                if (suspendOnce)
                {
                    suspendOnce = false;
                    context.IsValid = false;
                    return true;
                }
                return false;
            });

            var runtime = new IntegerFSMRuntime();
            runtime.Register(fsm);
            var context = new TestContext();
            var handle = runtime.CreateInstance(18, context);

            runtime.UpdateAll();

            Assert.That(guardCount, Is.EqualTo(1));
            Assert.That(exitCount, Is.Zero);
            Assert.That(handle.CurrentStateID, Is.EqualTo(10));
            Assert.That(handle.IsDestroyed, Is.False);

            context.IsValid = true;
            runtime.UpdateAll();

            Assert.That(guardCount, Is.EqualTo(2));
            Assert.That(exitCount, Is.Zero);
            Assert.That(handle.CurrentStateID, Is.EqualTo(10));
        }

        [Test]
        public void UpdateAll_InvalidationDuringOnExitDoesNotCommitAndReentersOnResume()
        {
            var enterCount = 0;
            var exitCount = 0;
            var suspendOnce = true;

            var fsm = new IntegerFSM(19, processRate: -1);
            fsm.AddState(new IntegerFSMState(10, _ => enterCount++, null, context =>
            {
                exitCount++;
                if (suspendOnce)
                {
                    suspendOnce = false;
                    context.IsValid = false;
                }
            }));
            fsm.AddState(new IntegerFSMState(20, null, null, null));
            fsm.AddTransition(10, 20, _ => true);

            var runtime = new IntegerFSMRuntime();
            runtime.Register(fsm);
            var context = new TestContext();
            var handle = runtime.CreateInstance(19, context);

            runtime.UpdateAll();

            Assert.That(context.IsValid, Is.False);
            Assert.That(exitCount, Is.EqualTo(1));
            Assert.That(handle.CurrentStateID, Is.EqualTo(10));
            Assert.That(handle.HasEnteredCurrentState, Is.False);
            Assert.That(handle.IsDestroyed, Is.False);

            context.IsValid = true;
            runtime.UpdateAll();

            Assert.That(enterCount, Is.EqualTo(2));
            Assert.That(exitCount, Is.EqualTo(2));
            Assert.That(handle.CurrentStateID, Is.EqualTo(20));
            Assert.That(handle.IsDestroyed, Is.False);
        }

        [Test]
        public void RemoveInstance_RemovesOnlyTheSpecifiedHandle()
        {
            var fsm = new IntegerFSM(7);
            fsm.AddState(new IntegerFSMState(10, null, null, null));
            var runtime = new IntegerFSMRuntime();
            runtime.Register(fsm);
            var first = runtime.CreateInstance(7, new TestContext());
            runtime.CreateInstance(7, new TestContext());

            Assert.That(runtime.RemoveInstance(first), Is.True);
            Assert.That(runtime.GetHandleCount(0), Is.EqualTo(1));
            Assert.That(runtime.RemoveInstance(first), Is.False);
        }

        [Test]
        public void UpdateAll_RespectsPositiveProcessRate()
        {
            var updates = 0;
            var fsm = new IntegerFSM(7, processRate: 3);
            fsm.AddState(new IntegerFSMState(10, null, _ => updates++, null));
            var runtime = new IntegerFSMRuntime();
            runtime.Register(fsm);
            runtime.CreateInstance(7, new TestContext());

            for (var i = 0; i < 10; i++)
            {
                runtime.UpdateAll();
            }

            Assert.That(updates, Is.EqualTo(3));
        }

        [Test]
        public void UpdateAll_DoesNotProcessManualRate()
        {
            var updates = 0;
            var fsm = new IntegerFSM(7, processRate: 0);
            fsm.AddState(new IntegerFSMState(10, null, _ => updates++, null));
            var runtime = new IntegerFSMRuntime();
            runtime.Register(fsm);
            runtime.CreateInstance(7, new TestContext());

            runtime.UpdateAll();
            runtime.UpdateAll();

            Assert.That(updates, Is.EqualTo(0));
        }

        [Test]
        public void UpdateAll_ProcessRateIsSharedByAllInstancesOfDefinition()
        {
            var updates = 0;
            var fsm = new IntegerFSM(7, processRate: 2);
            fsm.AddState(new IntegerFSMState(10, null, _ => updates++, null));
            var runtime = new IntegerFSMRuntime();
            runtime.Register(fsm);
            runtime.CreateInstance(7, new TestContext());
            runtime.CreateInstance(7, new TestContext());

            runtime.UpdateAll();
            Assert.That(updates, Is.EqualTo(0));

            runtime.UpdateAll();
            Assert.That(updates, Is.EqualTo(2));

            runtime.UpdateAll();
            Assert.That(updates, Is.EqualTo(2));

            runtime.UpdateAll();
            Assert.That(updates, Is.EqualTo(4));
        }

        [Test]
        public void HandleUpdate_ReportsDirectAndScheduledFailuresExactlyOnce()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            FsmApi.Error.InstanceErrorThreshold = 5;
            FsmApi.Error.DefinitionErrorThreshold = 3;

            try
            {
                var fsm = new IntegerFSM(71, processRate: -1);
                fsm.AddState(new IntegerFSMState(10, null, _ => throw new System.InvalidOperationException("update failed"), null));
                var runtime = new IntegerFSMRuntime();
                runtime.Register(fsm);
                var handle = runtime.CreateInstance(71, new TestContext());

                handle.Update();
                var afterDirectUpdate = runtime.GetInstanceErrorCounts();
                Assert.That(afterDirectUpdate[handle], Is.EqualTo(1));

                runtime.UpdateAll();
                var afterScheduledUpdate = runtime.GetInstanceErrorCounts();
                Assert.That(afterScheduledUpdate[handle], Is.EqualTo(2));
                Assert.That(handle.IsDestroyed, Is.False);
            }
            finally
            {
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void TransitionTo_ReportsFailureToOwningRuntimeAndRethrows()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            FsmApi.Error.InstanceErrorThreshold = 5;
            FsmApi.Error.DefinitionErrorThreshold = 3;

            try
            {
                var fsm = new IntegerFSM(72, processRate: -1);
                fsm.AddState(new IntegerFSMState(10, null, null, null));
                fsm.AddState(new IntegerFSMState(20, _ => throw new System.InvalidOperationException("enter failed"), null, null));
                var runtime = new IntegerFSMRuntime();
                runtime.Register(fsm);
                var handle = runtime.CreateInstance(72, new TestContext());

                Assert.Throws<System.InvalidOperationException>(() => handle.TransitionTo(20));

                var counts = runtime.GetInstanceErrorCounts();
                Assert.That(counts[handle], Is.EqualTo(1));
            }
            finally
            {
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void Update_ReportsOriginalCallbackExceptionToDiagnosticSubscribers()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var callbackException = new System.InvalidOperationException("original callback failure");
            System.Exception reportedException = null;
            FsmApi.Error.InternalApiErrorEventHandler handler = (_, exception) => reportedException = exception;
            FsmApi.Error.InstanceErrorThreshold = 5;
            FsmApi.Error.DefinitionErrorThreshold = 3;
            FsmApi.Error.OnInternalApiError += handler;

            try
            {
                var fsm = new IntegerFSM(73, processRate: -1);
                fsm.AddState(new IntegerFSMState(10, null, _ => throw callbackException, null));
                var runtime = new IntegerFSMRuntime();
                runtime.Register(fsm);
                var handle = runtime.CreateInstance(73, new TestContext());

                Assert.DoesNotThrow(() => handle.Update());

                Assert.That(reportedException, Is.SameAs(callbackException),
                    "Integer-backed update diagnostics must preserve the original callback exception, matching the string-backed runtime.");
                Assert.That(runtime.GetInstanceErrorCounts()[handle], Is.EqualTo(1));
                Assert.That(handle.IsDestroyed, Is.False);
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= handler;
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

    }
}
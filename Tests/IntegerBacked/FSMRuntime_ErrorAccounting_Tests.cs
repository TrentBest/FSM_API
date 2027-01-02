using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TheSingularityWorkshop.FSM_API;
using IntegerFSM = TheSingularityWorkshop.FSM_API.IntegerBacked.FSM;
using IntegerFSMHandle = TheSingularityWorkshop.FSM_API.IntegerBacked.FSMHandleInt;
using IntegerFSMRuntime = TheSingularityWorkshop.FSM_API.IntegerBacked.FSMRuntime;
using IntegerFSMState = TheSingularityWorkshop.FSM_API.IntegerBacked.FSMState;

namespace TheSingularityWorkshop.FSM_API.Tests.IntegerBacked
{
    [TestFixture]
    public sealed class FSMRuntime_ErrorAccounting_Tests
    {
        private sealed class TestContext : IStateContext
        {
            public string Name { get; set; } = "IntegerErrorAccounting";
            public int Context_ID => 61001;
            public bool IsValid { get; set; } = true;
        }

        [Test]
        public void ErrorCounters_AreOwnedByRuntimeAndGettersReturnSnapshots()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            FsmApi.Error.InstanceErrorThreshold = 5;
            FsmApi.Error.DefinitionErrorThreshold = 3;

            try
            {
                var firstRuntime = new IntegerFSMRuntime();
                var secondRuntime = new IntegerFSMRuntime();
                var firstDefinition = CreateUpdateFailureDefinition(61001);
                var secondDefinition = CreateUpdateFailureDefinition(61001);
                firstRuntime.Register(firstDefinition);
                secondRuntime.Register(secondDefinition);

                var firstHandle = firstRuntime.CreateInstance(61001, new TestContext());
                var secondHandle = secondRuntime.CreateInstance(61001, new TestContext());

                firstRuntime.UpdateAll();
                secondRuntime.UpdateAll();

                var firstSnapshot = firstRuntime.GetInstanceErrorCounts();
                var secondSnapshot = secondRuntime.GetInstanceErrorCounts();

                Assert.That(firstSnapshot[firstHandle], Is.EqualTo(1));
                Assert.That(secondSnapshot[secondHandle], Is.EqualTo(1));

                firstSnapshot.Clear();
                secondSnapshot.Clear();

                Assert.That(firstRuntime.GetInstanceErrorCounts().ContainsKey(firstHandle), Is.True);
                Assert.That(secondRuntime.GetInstanceErrorCounts().ContainsKey(secondHandle), Is.True);
                Assert.That(firstRuntime.GetDefinitionErrorCounts(), Is.Empty);
                Assert.That(secondRuntime.GetDefinitionErrorCounts(), Is.Empty);
            }
            finally
            {
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void DirectHandleUpdate_ThresholdCrossingWaitsForOwningRuntimeUpdate()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            FsmApi.Error.InstanceErrorThreshold = 1;
            FsmApi.Error.DefinitionErrorThreshold = 3;

            try
            {
                var runtime = new IntegerFSMRuntime();
                runtime.Register(CreateUpdateFailureDefinition(61002));
                var handle = runtime.CreateInstance(61002, new TestContext());

                Assert.DoesNotThrow(() => handle.Update());

                Assert.That(runtime.GetInstanceErrorCounts()[handle], Is.EqualTo(1));
                Assert.That(handle.IsDestroyed, Is.False);
                Assert.That(runtime.GetHandleCount(0), Is.EqualTo(1));

                runtime.UpdateAll();

                Assert.That(handle.IsDestroyed, Is.True);
                Assert.That(runtime.GetHandleCount(0), Is.Zero);
                Assert.That(runtime.GetInstanceErrorCounts().ContainsKey(handle), Is.False);
            }
            finally
            {
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void DefinitionThreshold_CumulatesOneFailurePerRemovedInstance()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            FsmApi.Error.InstanceErrorThreshold = 1;
            FsmApi.Error.DefinitionErrorThreshold = 2;

            try
            {
                var runtime = new IntegerFSMRuntime();
                runtime.Register(CreateUpdateFailureDefinition(61003));
                var first = runtime.CreateInstance(61003, new TestContext());
                var second = runtime.CreateInstance(61003, new TestContext());

                runtime.UpdateAll();

                Assert.That(first.IsDestroyed, Is.True);
                Assert.That(second.IsDestroyed, Is.True);
                Assert.That(runtime.Contains(61003), Is.False);
                Assert.That(runtime.GetHandleCount(0), Is.Zero);
                Assert.That(runtime.GetInstanceErrorCounts(), Is.Empty);
                Assert.That(runtime.GetDefinitionErrorCounts(), Is.Empty);
            }
            finally
            {
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void DefinitionFailureCount_AccumulatesAcrossDistinctThresholdCrossingInstances()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            FsmApi.Error.InstanceErrorThreshold = 1;
            FsmApi.Error.DefinitionErrorThreshold = 3;

            try
            {
                var runtime = new IntegerFSMRuntime();
                runtime.Register(CreateUpdateFailureDefinition(61008));
                var first = runtime.CreateInstance(61008, new TestContext());
                var second = runtime.CreateInstance(61008, new TestContext());

                runtime.UpdateAll();

                Assert.That(first.IsDestroyed, Is.True);
                Assert.That(second.IsDestroyed, Is.True);
                Assert.That(runtime.Contains(61008), Is.True,
                    "Two threshold-crossing instances must not reach a definition threshold of three.");
                Assert.That(runtime.GetInstanceErrorCounts(), Is.Empty,
                    "Instance counters are cleared when their handles are removed.");
                Assert.That(runtime.GetDefinitionErrorCounts()[61008], Is.EqualTo(2),
                    "Each distinct instance threshold crossing contributes one definition failure.");

                runtime.ResetDefinitionErrorCount(61008);
                Assert.That(runtime.GetDefinitionErrorCounts(), Is.Empty);
                Assert.That(runtime.Contains(61008), Is.True,
                    "Resetting a diagnostic counter must not unregister the definition.");
            }
            finally
            {
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void ManualConditionGuardFailure_IsDiagnosticOnlyAndDoesNotIncrementInstanceCount()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var callbackException = new InvalidOperationException("guard failed");
            Exception reportedException = null;
            FsmApi.Error.InternalApiErrorEventHandler handler = (_, exception) => reportedException = exception;
            FsmApi.Error.InstanceErrorThreshold = 5;
            FsmApi.Error.DefinitionErrorThreshold = 3;
            FsmApi.Error.OnInternalApiError += handler;

            try
            {
                var definition = new IntegerFSM(61004, processRate: 0);
                definition.AddState(new IntegerFSMState(10, null, null, null));
                definition.AddState(new IntegerFSMState(20, null, null, null));
                definition.AddTransition(10, 20, _ => throw callbackException);

                var runtime = new IntegerFSMRuntime();
                runtime.Register(definition);
                var handle = runtime.CreateInstance(61004, new TestContext());

                Assert.DoesNotThrow(() => handle.EvaluateConditions());

                Assert.That(reportedException, Is.SameAs(callbackException));
                Assert.That(handle.CurrentStateID, Is.EqualTo(10));
                Assert.That(runtime.GetInstanceErrorCounts().ContainsKey(handle), Is.False);
                Assert.That(handle.IsDestroyed, Is.False);
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= handler;
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void ResetFSMInstance_TargetEntryFailure_PropagatesAndRemainsDiagnosticOnly()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var callbackException = new InvalidOperationException("initial entry failed");
            Exception reportedException = null;
            FsmApi.Error.InternalApiErrorEventHandler handler = (_, exception) => reportedException = exception;
            FsmApi.Error.InstanceErrorThreshold = 5;
            FsmApi.Error.DefinitionErrorThreshold = 3;
            FsmApi.Error.OnInternalApiError += handler;

            try
            {
                var definition = new IntegerFSM(61005, processRate: 0);
                definition.AddState(new IntegerFSMState(10, _ => throw callbackException, null, null));
                definition.AddState(new IntegerFSMState(20, null, null, null));

                var runtime = new IntegerFSMRuntime();
                runtime.Register(definition);
                var handle = runtime.CreateInstance(61005, new TestContext());
                handle.TransitionTo(20);

                Assert.Throws<InvalidOperationException>(() => handle.ResetFSMInstance());

                Assert.That(reportedException, Is.SameAs(callbackException));
                Assert.That(runtime.GetInstanceErrorCounts().ContainsKey(handle), Is.False);
                Assert.That(handle.IsDestroyed, Is.False);
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= handler;
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void Initialize_InitialEntryFailure_PropagatesWithoutRuntimeErrorAccounting()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var callbackException = new InvalidOperationException("initialize failed");
            Exception reportedException = null;
            FsmApi.Error.InternalApiErrorEventHandler handler = (_, exception) => reportedException = exception;
            FsmApi.Error.InstanceErrorThreshold = 5;
            FsmApi.Error.DefinitionErrorThreshold = 3;
            FsmApi.Error.OnInternalApiError += handler;

            try
            {
                var definition = new IntegerFSM(61006, processRate: 0);
                definition.AddState(new IntegerFSMState(10, _ => throw callbackException, null, null));
                var runtime = new IntegerFSMRuntime();
                runtime.Register(definition);
                var handle = runtime.CreateInstance(61006, new TestContext());

                Assert.Throws<InvalidOperationException>(() => handle.Initialize());

                Assert.That(reportedException, Is.Null);
                Assert.That(runtime.GetInstanceErrorCounts().ContainsKey(handle), Is.False);
                Assert.That(handle.IsDestroyed, Is.False);
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= handler;
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void RemoveInstance_ExitFailureIsDiagnosticOnlyAndDoesNotPreventTeardown()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var callbackException = new InvalidOperationException("exit failed");
            Exception reportedException = null;
            FsmApi.Error.InternalApiErrorEventHandler handler = (_, exception) => reportedException = exception;
            FsmApi.Error.InstanceErrorThreshold = 5;
            FsmApi.Error.DefinitionErrorThreshold = 3;
            FsmApi.Error.OnInternalApiError += handler;

            try
            {
                var definition = new IntegerFSM(61007, processRate: 0);
                definition.AddState(new IntegerFSMState(10, null, null, _ => throw callbackException));
                var runtime = new IntegerFSMRuntime();
                runtime.Register(definition);
                var handle = runtime.CreateInstance(61007, new TestContext());

                Assert.That(runtime.RemoveInstance(handle), Is.True);

                Assert.That(reportedException, Is.SameAs(callbackException));
                Assert.That(handle.IsDestroyed, Is.True);
                Assert.That(runtime.GetHandleCount(0), Is.Zero);
                Assert.That(runtime.GetInstanceErrorCounts().ContainsKey(handle), Is.False);
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= handler;
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }


        [Test]
        public void ResetInstanceErrorCount_DoesNotCancelPendingThresholdRemoval()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            FsmApi.Error.InstanceErrorThreshold = 1;
            FsmApi.Error.DefinitionErrorThreshold = 3;

            try
            {
                var runtime = new IntegerFSMRuntime();
                runtime.Register(CreateUpdateFailureDefinition(61009));
                var handle = runtime.CreateInstance(61009, new TestContext());

                Assert.DoesNotThrow(() => handle.Update());
                Assert.That(runtime.GetInstanceErrorCounts()[handle], Is.EqualTo(1));
                Assert.That(handle.IsDestroyed, Is.False);

                runtime.ResetInstanceErrorCount(handle);

                Assert.That(runtime.GetInstanceErrorCounts(), Is.Empty);
                Assert.That(handle.IsDestroyed, Is.False,
                    "Resetting a counter does not cancel lifecycle work already pending on the runtime.");

                runtime.UpdateAll();

                Assert.That(handle.IsDestroyed, Is.True);
                Assert.That(runtime.GetHandleCount(0), Is.Zero);
                Assert.That(runtime.GetInstanceErrorCounts(), Is.Empty);
                Assert.That(runtime.GetDefinitionErrorCounts()[61009], Is.EqualTo(1),
                    "The definition-level failure remains independently accounted after instance reset.");
                Assert.That(runtime.Contains(61009), Is.True);
            }
            finally
            {
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }



        [Test]
        public void ScheduledTransitionGuardFailure_IsDiagnosticOnlyForIntegerRuntime()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var guardFailure = new InvalidOperationException("integer transition guard failed");
            Exception reportedException = null;
            FsmApi.Error.InternalApiErrorEventHandler handler = (_, exception) => reportedException = exception;
            FsmApi.Error.InstanceErrorThreshold = 1;
            FsmApi.Error.DefinitionErrorThreshold = 3;
            FsmApi.Error.OnInternalApiError += handler;

            try
            {
                var definition = new IntegerFSM(61012, processRate: -1);
                definition.AddState(new IntegerFSMState(10, null, null, null));
                definition.AddState(new IntegerFSMState(20, null, null, null));
                definition.AddTransition(10, 20, _ => throw guardFailure);
                var runtime = new IntegerFSMRuntime();
                runtime.Register(definition);
                var handle = runtime.CreateInstance(61012, new TestContext());

                Assert.DoesNotThrow(() => runtime.UpdateAll());

                Assert.That(reportedException, Is.SameAs(guardFailure));
                Assert.That(handle.CurrentStateID, Is.EqualTo(10));
                Assert.That(handle.IsDestroyed, Is.False);
                Assert.That(runtime.GetInstanceErrorCounts().ContainsKey(handle), Is.False);
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= handler;
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void FirstUpdate_InitialEnterFailure_UsesRuntimeErrorAccounting()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var callbackException = new InvalidOperationException("first update enter failed");
            var reportedExceptions = new List<Exception>();
            FsmApi.Error.InternalApiErrorEventHandler handler = (_, exception) =>
            {
                if (exception != null) reportedExceptions.Add(exception);
            };
            FsmApi.Error.InstanceErrorThreshold = 1;
            FsmApi.Error.DefinitionErrorThreshold = 3;
            FsmApi.Error.OnInternalApiError += handler;

            try
            {
                var definition = new IntegerFSM(61011, processRate: -1);
                definition.AddState(new IntegerFSMState(10, _ => throw callbackException, null, null));
                var runtime = new IntegerFSMRuntime();
                runtime.Register(definition);
                var handle = runtime.CreateInstance(61011, new TestContext());

                Assert.DoesNotThrow(() => runtime.UpdateAll());

                Assert.That(reportedExceptions, Does.Contain(callbackException));
                Assert.That(handle.IsDestroyed, Is.True,
                    "The first scheduled Update includes Enter and drains threshold cleanup at the tick boundary.");
                Assert.That(runtime.GetHandleCount(0), Is.Zero);
                Assert.That(runtime.GetInstanceErrorCounts(), Is.Empty);
                Assert.That(runtime.GetDefinitionErrorCounts()[61011], Is.EqualTo(1));
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= handler;
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void DirectForcedTransitionTargetEnterFailure_RecordsInstanceErrorAndWaitsForRuntimeCleanup()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var callbackException = new InvalidOperationException("forced transition target Enter failed");
            var sourceExitCalls = 0;
            var reportedExceptions = new List<Exception>();
            FsmApi.Error.InternalApiErrorEventHandler handler = (_, exception) =>
            {
                if (exception != null) reportedExceptions.Add(exception);
            };
            FsmApi.Error.InstanceErrorThreshold = 1;
            FsmApi.Error.DefinitionErrorThreshold = 3;
            FsmApi.Error.OnInternalApiError += handler;

            try
            {
                var definition = new IntegerFSM(61010, processRate: 0);
                definition.AddState(new IntegerFSMState(10, null, null, _ => sourceExitCalls++));
                definition.AddState(new IntegerFSMState(20, _ => throw callbackException, null, null));

                var runtime = new IntegerFSMRuntime();
                runtime.Register(definition);
                var handle = runtime.CreateInstance(61010, new TestContext());
                handle.Initialize();

                Assert.Throws<InvalidOperationException>(() => handle.TransitionTo(20));

                Assert.That(reportedExceptions, Does.Contain(callbackException));
                Assert.That(runtime.GetInstanceErrorCounts()[handle], Is.EqualTo(1));
                Assert.That(handle.IsDestroyed, Is.False,
                    "A direct forced transition records and marks threshold cleanup pending but does not drain it.");
                Assert.That(runtime.GetHandleCount(0), Is.EqualTo(1));

                runtime.UpdateAll();

                Assert.That(handle.IsDestroyed, Is.True);
                Assert.That(runtime.GetHandleCount(0), Is.Zero);
                Assert.That(runtime.GetInstanceErrorCounts().ContainsKey(handle), Is.False);
                Assert.That(runtime.GetDefinitionErrorCounts()[61010], Is.EqualTo(1));
                Assert.That(sourceExitCalls, Is.EqualTo(1),
                    "The source state already exited before target Enter failed; deferred teardown must not invoke source Exit twice.");
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= handler;
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void ScheduledAutomaticTransitionExitFailure_IsDiagnosticOnlyForIntegerRuntime()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var exitFailure = new InvalidOperationException("integer automatic transition Exit failed");
            var exitCalls = 0;
            Exception reportedException = null;
            FsmApi.Error.InternalApiErrorEventHandler handler = (_, exception) => reportedException = exception;
            FsmApi.Error.InstanceErrorThreshold = 1;
            FsmApi.Error.DefinitionErrorThreshold = 1;
            FsmApi.Error.OnInternalApiError += handler;

            try
            {
                var definition = new IntegerFSM(61013, processRate: -1);
                definition.AddState(new IntegerFSMState(10, null, null, _ =>
                {
                    exitCalls++;
                    throw exitFailure;
                }));
                definition.AddState(new IntegerFSMState(20, null, null, null));
                definition.AddTransition(10, 20, _ => true);
                var runtime = new IntegerFSMRuntime();
                runtime.Register(definition);
                var handle = runtime.CreateInstance(61013, new TestContext());

                runtime.UpdateAll();

                Assert.That(reportedException, Is.SameAs(exitFailure));
                Assert.That(exitCalls, Is.EqualTo(1));
                Assert.That(handle.CurrentStateID, Is.EqualTo(10));
                Assert.That(handle.HasEnteredCurrentState, Is.False,
                    "The throwing Exit callback still completes the source state's exit bookkeeping.");
                Assert.That(handle.IsDestroyed, Is.False);
                Assert.That(runtime.GetInstanceErrorCounts().ContainsKey(handle), Is.False,
                    "Automatic transition Exit failures are diagnostic-only, not instance-accounted.");
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= handler;
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }


        [Test]
        public void DirectForcedTransitionSourceExitFailure_IsDiagnosticOnlyForIntegerRuntime()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var exitFailure = new InvalidOperationException("integer forced-transition source Exit failed");
            var targetEnterCalls = 0;
            Exception reportedException = null;
            FsmApi.Error.InternalApiErrorEventHandler handler = (_, exception) => reportedException = exception;
            FsmApi.Error.InstanceErrorThreshold = 1;
            FsmApi.Error.DefinitionErrorThreshold = 1;
            FsmApi.Error.OnInternalApiError += handler;

            try
            {
                var definition = new IntegerFSM(61014, processRate: 0);
                definition.AddState(new IntegerFSMState(10, null, null, _ => throw exitFailure));
                definition.AddState(new IntegerFSMState(20, _ => targetEnterCalls++, null, null));
                var runtime = new IntegerFSMRuntime();
                runtime.Register(definition);
                var handle = runtime.CreateInstance(61014, new TestContext());
                handle.Initialize();

                handle.TransitionTo(20);

                Assert.That(reportedException, Is.SameAs(exitFailure));
                Assert.That(targetEnterCalls, Is.EqualTo(1),
                    "A source Exit exception is diagnostic-only and does not prevent target entry while context remains valid.");
                Assert.That(handle.CurrentStateID, Is.EqualTo(20));
                Assert.That(handle.IsDestroyed, Is.False);
                Assert.That(runtime.GetInstanceErrorCounts().ContainsKey(handle), Is.False);
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= handler;
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }


        [Test]
        public void ContextInvalidatedThenThrownByInitialEnter_SuspendsIntegerHandleUntilReentry()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var context = new TestContext();
            var enterCalls = 0;
            var updateCalls = 0;
            var guardCalls = 0;
            var callbackFailure = new InvalidOperationException("integer Enter invalidated context");
            var reported = new List<Exception>();
            FsmApi.Error.InternalApiErrorEventHandler handler = (_, exception) =>
            {
                if (exception != null) reported.Add(exception);
            };
            FsmApi.Error.InstanceErrorThreshold = 5;
            FsmApi.Error.DefinitionErrorThreshold = 3;
            FsmApi.Error.OnInternalApiError += handler;

            try
            {
                var definition = new IntegerFSM(61015, processRate: -1);
                definition.AddState(new IntegerFSMState(10, ctx =>
                {
                    enterCalls++;
                    if (enterCalls == 1)
                    {
                        ctx.IsValid = false;
                        throw callbackFailure;
                    }
                }, _ => updateCalls++, null));
                definition.AddState(new IntegerFSMState(20, null, null, null));
                definition.AddTransition(10, 20, _ => { guardCalls++; return true; });

                var runtime = new IntegerFSMRuntime();
                runtime.Register(definition);
                var handle = runtime.CreateInstance(61015, context);

                runtime.UpdateAll();

                Assert.That(context.IsValid, Is.False);
                Assert.That(enterCalls, Is.EqualTo(1));
                Assert.That(updateCalls, Is.Zero);
                Assert.That(guardCalls, Is.Zero);
                Assert.That(handle.CurrentStateID, Is.EqualTo(10));
                Assert.That(handle.HasEnteredCurrentState, Is.False);
                Assert.That(handle.IsDestroyed, Is.False);
                Assert.That(runtime.GetInstanceErrorCounts()[handle], Is.EqualTo(1));
                Assert.That(reported, Does.Contain(callbackFailure));

                runtime.UpdateAll();
                Assert.That(enterCalls, Is.EqualTo(1), "An invalid context must suspend the next scheduled update.");

                context.IsValid = true;
                runtime.UpdateAll();

                Assert.That(enterCalls, Is.EqualTo(2), "A failed Enter must be retried after context re-entry.");
                Assert.That(updateCalls, Is.EqualTo(1));
                Assert.That(guardCalls, Is.EqualTo(1));
                Assert.That(handle.CurrentStateID, Is.EqualTo(20));
                Assert.That(handle.IsDestroyed, Is.False);
                Assert.That(runtime.GetInstanceErrorCounts()[handle], Is.EqualTo(1),
                    "A successful re-entry does not reset the cumulative instance error count.");
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= handler;
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void ContextInvalidatedThenThrownByUpdate_SuspendsIntegerHandleAndSkipsTransitions()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var context = new TestContext();
            var updateCalls = 0;
            var guardCalls = 0;
            var callbackFailure = new InvalidOperationException("integer Update invalidated context");
            var reported = new List<Exception>();
            FsmApi.Error.InternalApiErrorEventHandler handler = (_, exception) =>
            {
                if (exception != null) reported.Add(exception);
            };
            FsmApi.Error.InstanceErrorThreshold = 5;
            FsmApi.Error.DefinitionErrorThreshold = 3;
            FsmApi.Error.OnInternalApiError += handler;

            try
            {
                var definition = new IntegerFSM(61016, processRate: -1);
                definition.AddState(new IntegerFSMState(10, null, ctx =>
                {
                    updateCalls++;
                    if (updateCalls == 1)
                    {
                        ctx.IsValid = false;
                        throw callbackFailure;
                    }
                }, null));
                definition.AddState(new IntegerFSMState(20, null, null, null));
                definition.AddTransition(10, 20, _ => { guardCalls++; return true; });

                var runtime = new IntegerFSMRuntime();
                runtime.Register(definition);
                var handle = runtime.CreateInstance(61016, context);

                runtime.UpdateAll();

                Assert.That(context.IsValid, Is.False);
                Assert.That(updateCalls, Is.EqualTo(1));
                Assert.That(guardCalls, Is.Zero);
                Assert.That(handle.CurrentStateID, Is.EqualTo(10));
                Assert.That(handle.HasEnteredCurrentState, Is.True);
                Assert.That(handle.IsDestroyed, Is.False);
                Assert.That(runtime.GetInstanceErrorCounts()[handle], Is.EqualTo(1));
                Assert.That(reported, Does.Contain(callbackFailure));

                runtime.UpdateAll();
                Assert.That(updateCalls, Is.EqualTo(1), "An invalid context must suspend scheduled updates.");

                context.IsValid = true;
                runtime.UpdateAll();

                Assert.That(updateCalls, Is.EqualTo(2));
                Assert.That(guardCalls, Is.EqualTo(1));
                Assert.That(handle.CurrentStateID, Is.EqualTo(20));
                Assert.That(handle.IsDestroyed, Is.False);
                Assert.That(runtime.GetInstanceErrorCounts()[handle], Is.EqualTo(1));
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= handler;
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void ContextInvalidatedThenThrownByTransitionGuard_StopsIntegerTransitionEvaluation()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var context = new TestContext();
            var updateCalls = 0;
            var guardCalls = 0;
            var laterGuardCalls = 0;
            var guardFailure = new InvalidOperationException("integer guard invalidated context");
            var reported = new List<Exception>();
            FsmApi.Error.InternalApiErrorEventHandler handler = (_, exception) =>
            {
                if (exception != null) reported.Add(exception);
            };
            FsmApi.Error.InstanceErrorThreshold = 1;
            FsmApi.Error.DefinitionErrorThreshold = 1;
            FsmApi.Error.OnInternalApiError += handler;

            try
            {
                var definition = new IntegerFSM(61017, processRate: -1);
                definition.AddState(new IntegerFSMState(10, null, _ => updateCalls++, null));
                definition.AddState(new IntegerFSMState(20, null, null, null));
                definition.AddState(new IntegerFSMState(30, null, null, null));
                definition.AddAnyStateTransition(20, ctx =>
                {
                    guardCalls++;
                    ctx.IsValid = false;
                    throw guardFailure;
                });
                definition.AddAnyStateTransition(30, _ => { laterGuardCalls++; return true; });

                var runtime = new IntegerFSMRuntime();
                runtime.Register(definition);
                var handle = runtime.CreateInstance(61017, context);

                runtime.UpdateAll();

                Assert.That(context.IsValid, Is.False);
                Assert.That(updateCalls, Is.EqualTo(1));
                Assert.That(guardCalls, Is.EqualTo(1));
                Assert.That(laterGuardCalls, Is.Zero);
                Assert.That(handle.CurrentStateID, Is.EqualTo(10));
                Assert.That(handle.IsDestroyed, Is.False);
                Assert.That(runtime.GetInstanceErrorCounts().ContainsKey(handle), Is.False,
                    "Transition-condition failures remain diagnostic-only.");
                Assert.That(runtime.GetDefinitionErrorCounts(), Is.Empty);
                Assert.That(reported, Does.Contain(guardFailure));

                context.IsValid = true;
                runtime.UpdateAll();

                Assert.That(guardCalls, Is.EqualTo(2));
                Assert.That(laterGuardCalls, Is.Zero);
                Assert.That(handle.CurrentStateID, Is.EqualTo(10));
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= handler;
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void ContextInvalidatedThenThrownByExit_RequiresIntegerHandleReentryBeforeResuming()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var context = new TestContext();
            var enterCalls = 0;
            var updateCalls = 0;
            var exitCalls = 0;
            var guardCalls = 0;
            var exitFailure = new InvalidOperationException("integer Exit invalidated context");
            var reported = new List<Exception>();
            FsmApi.Error.InternalApiErrorEventHandler handler = (_, exception) =>
            {
                if (exception != null) reported.Add(exception);
            };
            FsmApi.Error.InstanceErrorThreshold = 1;
            FsmApi.Error.DefinitionErrorThreshold = 1;
            FsmApi.Error.OnInternalApiError += handler;

            try
            {
                var definition = new IntegerFSM(61018, processRate: -1);
                definition.AddState(new IntegerFSMState(10, _ => enterCalls++, _ => updateCalls++, ctx =>
                {
                    exitCalls++;
                    if (exitCalls == 1)
                    {
                        ctx.IsValid = false;
                        throw exitFailure;
                    }
                }));
                definition.AddState(new IntegerFSMState(20, null, null, null));
                definition.AddTransition(10, 20, _ => { guardCalls++; return true; });

                var runtime = new IntegerFSMRuntime();
                runtime.Register(definition);
                var handle = runtime.CreateInstance(61018, context);

                runtime.UpdateAll();

                Assert.That(context.IsValid, Is.False);
                Assert.That(enterCalls, Is.EqualTo(1));
                Assert.That(updateCalls, Is.EqualTo(1));
                Assert.That(guardCalls, Is.EqualTo(1));
                Assert.That(exitCalls, Is.EqualTo(1));
                Assert.That(handle.CurrentStateID, Is.EqualTo(10));
                Assert.That(handle.HasEnteredCurrentState, Is.False);
                Assert.That(handle.IsDestroyed, Is.False);
                Assert.That(runtime.GetInstanceErrorCounts().ContainsKey(handle), Is.False,
                    "Exit failures are diagnostic-only.");
                Assert.That(runtime.GetDefinitionErrorCounts(), Is.Empty);
                Assert.That(reported, Does.Contain(exitFailure));

                runtime.UpdateAll();
                Assert.That(enterCalls, Is.EqualTo(1), "The invalid context must suspend re-entry.");

                context.IsValid = true;
                runtime.UpdateAll();

                Assert.That(enterCalls, Is.EqualTo(2));
                Assert.That(updateCalls, Is.EqualTo(2));
                Assert.That(guardCalls, Is.EqualTo(2));
                Assert.That(exitCalls, Is.EqualTo(2));
                Assert.That(handle.CurrentStateID, Is.EqualTo(20));
                Assert.That(handle.IsDestroyed, Is.False);
                Assert.That(runtime.GetInstanceErrorCounts().ContainsKey(handle), Is.False);
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= handler;
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void ForcedTransition_UnregisterFromSourceExitDoesNotInvokeExitTwice()
        {
            var sourceExitCalls = 0;
            var targetEnterCalls = 0;
            var definition = new IntegerFSM(61024, processRate: 0);
            var runtime = new IntegerFSMRuntime();

            definition.AddState(new IntegerFSMState(10, null, null, _ =>
            {
                sourceExitCalls++;
                Assert.That(runtime.Unregister(61024), Is.True);
            }));
            definition.AddState(new IntegerFSMState(20, _ => targetEnterCalls++, null, null));

            runtime.Register(definition);
            var handle = runtime.CreateInstance(61024, new TestContext());
            handle.Initialize();

            Assert.DoesNotThrow(() => handle.TransitionTo(20));

            Assert.That(sourceExitCalls, Is.EqualTo(1),
                "Unregistering from the active Exit callback must not cause teardown to invoke that same Exit again.");
            Assert.That(targetEnterCalls, Is.Zero,
                "A forced transition must stop after its Exit callback destroys the owning handle.");
            Assert.That(handle.IsDestroyed, Is.True);
            Assert.That(runtime.Contains(61024), Is.False);
            Assert.That(runtime.GetHandleCount(0), Is.Zero);
        }

        [Test]
        public void ForcedTransition_SourceExitUnregistersAndThrowsDoesNotRepeatExitOrEnterTarget()
        {
            var sourceExitFailure = new InvalidOperationException("forced source exit failed after unregister");
            var sourceExitCalls = 0;
            var targetEnterCalls = 0;
            var diagnostics = new List<(string Message, Exception Exception)>();
            FsmApi.Error.InternalApiErrorEventHandler handler = (message, exception) =>
                diagnostics.Add((message, exception));
            FsmApi.Error.OnInternalApiError += handler;

            try
            {
                var definition = new IntegerFSM(61033, processRate: 0);
                var runtime = new IntegerFSMRuntime();
                definition.AddState(new IntegerFSMState(10, null, null, _ =>
                {
                    sourceExitCalls++;
                    Assert.That(runtime.Unregister(61033), Is.True);
                    throw sourceExitFailure;
                }));
                definition.AddState(new IntegerFSMState(20, _ => targetEnterCalls++, null, null));

                runtime.Register(definition);
                var handle = runtime.CreateInstance(61033, new TestContext());
                handle.Initialize();

                Assert.DoesNotThrow(() => handle.TransitionTo(20));

                Assert.That(sourceExitCalls, Is.EqualTo(1),
                    "Re-entrant teardown must not invoke the throwing source Exit callback a second time.");
                Assert.That(targetEnterCalls, Is.Zero,
                    "The target must not be entered after the source Exit callback unregisters its definition.");
                Assert.That(diagnostics, Has.Count.EqualTo(1));
                Assert.That(diagnostics[0].Message, Does.Contain("forced transition to '20'"));
                Assert.That(diagnostics[0].Exception, Is.SameAs(sourceExitFailure));
                Assert.That(handle.IsDestroyed, Is.True);
                Assert.That(runtime.Contains(61033), Is.False);
                Assert.That(runtime.GetHandleCount(0), Is.Zero);
                Assert.That(runtime.GetInstanceErrorCounts(), Is.Empty);
                Assert.That(runtime.GetDefinitionErrorCounts(), Is.Empty);
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= handler;
            }
        }

        [Test]
        public void DirectForcedTransition_SourceExitUnregistersDefinitionAndThrowsDoesNotRepeatExitOrEnterTarget()
        {
            var sourceExitFailure = new InvalidOperationException("integer forced source Exit failed after definition unregistration");
            var sourceExitCalls = 0;
            var targetEnterCalls = 0;
            var diagnostics = new List<(string Message, Exception Exception)>();
            FsmApi.Error.InternalApiErrorEventHandler handler = (message, exception) =>
                diagnostics.Add((message, exception));
            FsmApi.Error.OnInternalApiError += handler;

            try
            {
                var definition = new IntegerFSM(61036, processRate: 0);
                var runtime = new IntegerFSMRuntime();
                definition.AddState(new IntegerFSMState(10, null, null, _ =>
                {
                    sourceExitCalls++;
                    Assert.That(runtime.Unregister(61036), Is.True);
                    throw sourceExitFailure;
                }));
                definition.AddState(new IntegerFSMState(20, _ => targetEnterCalls++, null, null));

                runtime.Register(definition);
                var handle = runtime.CreateInstance(61036, new TestContext());
                handle.Initialize();
                diagnostics.Clear();

                Assert.DoesNotThrow(() => handle.TransitionTo(20));

                Assert.That(sourceExitCalls, Is.EqualTo(1),
                    "Re-entrant definition unregistration must not invoke the throwing source Exit callback a second time.");
                Assert.That(targetEnterCalls, Is.Zero,
                    "The target must not be entered after the source Exit callback unregisters its definition.");
                Assert.That(diagnostics, Has.Count.EqualTo(1),
                    "Definition unregistration tears down the handle during Exit; the callback failure is reported once without a second handle-operation diagnostic.");
                Assert.That(diagnostics[0].Message, Does.Contain("Exit logic of integer state '10'"));
                Assert.That(diagnostics[0].Exception, Is.SameAs(sourceExitFailure));
                Assert.That(handle.IsDestroyed, Is.True);
                Assert.That(runtime.Contains(61036), Is.False);
                Assert.That(runtime.GetHandleCount(0), Is.Zero);
                Assert.That(runtime.GetInstanceErrorCounts(), Is.Empty);
                Assert.That(runtime.GetDefinitionErrorCounts(), Is.Empty);
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= handler;
            }
        }

        [Test]
        public void ForcedTransition_UnregisterFromTargetEnterExitsCommittedTargetOnce()
        {
            var sourceExitCalls = 0;
            var targetEnterCalls = 0;
            var targetExitCalls = 0;
            var definition = new IntegerFSM(61025, processRate: 0);
            var runtime = new IntegerFSMRuntime();

            definition.AddState(new IntegerFSMState(10, null, null, _ => sourceExitCalls++));
            definition.AddState(new IntegerFSMState(20, _ =>
            {
                targetEnterCalls++;
                Assert.That(runtime.Unregister(61025), Is.True);
            }, null, _ => targetExitCalls++));

            runtime.Register(definition);
            var handle = runtime.CreateInstance(61025, new TestContext());
            handle.Initialize();

            Assert.DoesNotThrow(() => handle.TransitionTo(20));

            Assert.That(sourceExitCalls, Is.EqualTo(1));
            Assert.That(targetEnterCalls, Is.EqualTo(1));
            Assert.That(targetExitCalls, Is.EqualTo(1),
                "Re-entrant teardown from target Enter must exit the committed target, not re-exit the source.");
            Assert.That(handle.IsDestroyed, Is.True);
            Assert.That(runtime.Contains(61025), Is.False);
            Assert.That(runtime.GetHandleCount(0), Is.Zero);
        }

        [Test]
        public void ForcedTransition_TargetEnterUnregistersAndThrowsExitsCommittedTargetOnce()
        {
            var sourceExitCalls = 0;
            var targetEnterCalls = 0;
            var targetExitCalls = 0;
            var targetEnterFailure = new InvalidOperationException("forced target enter failed after unregister");
            var diagnostics = new List<(string Message, Exception Exception)>();
            FsmApi.Error.InternalApiErrorEventHandler handler = (message, exception) =>
                diagnostics.Add((message, exception));
            FsmApi.Error.OnInternalApiError += handler;

            try
            {
                var definition = new IntegerFSM(61034, processRate: 0);
                var runtime = new IntegerFSMRuntime();
                definition.AddState(new IntegerFSMState(10, null, null, _ => sourceExitCalls++));
                definition.AddState(new IntegerFSMState(20, _ =>
                {
                    targetEnterCalls++;
                    Assert.That(runtime.Unregister(61034), Is.True);
                    throw targetEnterFailure;
                }, null, _ => targetExitCalls++));

                runtime.Register(definition);
                var handle = runtime.CreateInstance(61034, new TestContext());
                handle.Initialize();

                var thrown = Assert.Throws<InvalidOperationException>(() => handle.TransitionTo(20));

                Assert.That(thrown, Is.SameAs(targetEnterFailure));
                Assert.That(sourceExitCalls, Is.EqualTo(1));
                Assert.That(targetEnterCalls, Is.EqualTo(1));
                Assert.That(targetExitCalls, Is.EqualTo(1),
                    "Re-entrant teardown must exit the committed target exactly once even when its Enter callback throws.");
                Assert.That(diagnostics, Has.Count.EqualTo(2),
                    "The FSM callback reports the Enter failure, then the direct handle reports the failed TransitionTo operation.");
                Assert.That(diagnostics[0].Message, Does.Contain("Enter logic of integer state '20'"));
                Assert.That(diagnostics[0].Exception, Is.SameAs(targetEnterFailure));
                Assert.That(diagnostics[1].Message, Does.Contain("Transition to integer state 20 failed"));
                Assert.That(diagnostics[1].Exception, Is.SameAs(targetEnterFailure));
                Assert.That(handle.IsDestroyed, Is.True);
                Assert.That(runtime.Contains(61034), Is.False);
                Assert.That(runtime.GetHandleCount(0), Is.Zero);
                Assert.That(runtime.GetInstanceErrorCounts(), Is.Empty);
                Assert.That(runtime.GetDefinitionErrorCounts(), Is.Empty);
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= handler;
            }
        }

        [Test]
        public void TransitionGuard_UnregisterDuringUpdatePreventsTransitionAndExitsSourceOnce()
        {
            var sourceExitCalls = 0;
            var guardCalls = 0;
            var targetEnterCalls = 0;
            var definition = new IntegerFSM(61026, processRate: -1);
            var runtime = new IntegerFSMRuntime();

            definition.AddState(new IntegerFSMState(10, null, null, _ => sourceExitCalls++));
            definition.AddState(new IntegerFSMState(20, _ => targetEnterCalls++, null, null));
            definition.AddAnyStateTransition(20, _ =>
            {
                guardCalls++;
                Assert.That(runtime.Unregister(61026), Is.True);
                return true;
            });

            runtime.Register(definition);
            var handle = runtime.CreateInstance(61026, new TestContext());

            runtime.UpdateAll();

            Assert.That(guardCalls, Is.EqualTo(1));
            Assert.That(sourceExitCalls, Is.EqualTo(1),
                "A pending unregister from a transition guard must tear down the active source exactly once.");
            Assert.That(targetEnterCalls, Is.Zero,
                "A transition must not proceed after its guard schedules owner teardown.");
            Assert.That(handle.IsDestroyed, Is.True);
            Assert.That(runtime.Contains(61026), Is.False);
            Assert.That(runtime.GetHandleCount(0), Is.Zero);
        }

        [Test]
        public void TransitionGuard_UnregistersAndThrowsDuringUpdateExitsSourceOnceWithoutTransition()
        {
            var sourceExitCalls = 0;
            var guardCalls = 0;
            var targetEnterCalls = 0;
            var guardFailure = new InvalidOperationException("integer transition guard unregistered then failed");
            var reported = new List<Exception>();
            FsmApi.Error.InternalApiErrorEventHandler handler = (_, exception) =>
            {
                if (exception != null) reported.Add(exception);
            };
            var definition = new IntegerFSM(61035, processRate: -1);
            var runtime = new IntegerFSMRuntime();
            FsmApi.Error.OnInternalApiError += handler;

            try
            {
                definition.AddState(new IntegerFSMState(10, null, null, _ => sourceExitCalls++));
                definition.AddState(new IntegerFSMState(20, _ => targetEnterCalls++, null, null));
                definition.AddAnyStateTransition(20, _ =>
                {
                    guardCalls++;
                    Assert.That(runtime.Unregister(61035), Is.True);
                    throw guardFailure;
                });

                runtime.Register(definition);
                var handle = runtime.CreateInstance(61035, new TestContext());

                Assert.DoesNotThrow(() => runtime.UpdateAll());

                Assert.That(guardCalls, Is.EqualTo(1));
                Assert.That(reported, Has.Count.EqualTo(1));
                Assert.That(reported[0], Is.SameAs(guardFailure));
                Assert.That(sourceExitCalls, Is.EqualTo(1),
                    "Deferred unregister teardown must exit the source once even when the transition guard throws.");
                Assert.That(targetEnterCalls, Is.Zero,
                    "A failed guard must never commit the target transition.");
                Assert.That(handle.IsDestroyed, Is.True);
                Assert.That(runtime.Contains(61035), Is.False);
                Assert.That(runtime.GetHandleCount(0), Is.Zero);
                Assert.That(runtime.GetInstanceErrorCounts(), Is.Empty);
                Assert.That(runtime.GetDefinitionErrorCounts(), Is.Empty);
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= handler;
            }
        }

        [Test]
        public void StateUpdate_UnregisterDuringRuntimeUpdateSkipsTransitionsAndExitsSourceOnce()
        {
            var updateCalls = 0;
            var sourceExitCalls = 0;
            var guardCalls = 0;
            var targetEnterCalls = 0;
            var definition = new IntegerFSM(61027, processRate: -1);
            var runtime = new IntegerFSMRuntime();

            definition.AddState(new IntegerFSMState(10, null, _ =>
            {
                updateCalls++;
                Assert.That(runtime.Unregister(61027), Is.True);
            }, _ => sourceExitCalls++));
            definition.AddState(new IntegerFSMState(20, _ => targetEnterCalls++, null, null));
            definition.AddAnyStateTransition(20, _ =>
            {
                guardCalls++;
                return true;
            });

            runtime.Register(definition);
            var handle = runtime.CreateInstance(61027, new TestContext());

            runtime.UpdateAll();

            Assert.That(updateCalls, Is.EqualTo(1));
            Assert.That(sourceExitCalls, Is.EqualTo(1),
                "Unregistering from the active state's Update callback must tear down that source exactly once.");
            Assert.That(guardCalls, Is.Zero,
                "Transition guards must not run after the active state's Update callback schedules teardown.");
            Assert.That(targetEnterCalls, Is.Zero);
            Assert.That(handle.IsDestroyed, Is.True);
            Assert.That(runtime.Contains(61027), Is.False);
            Assert.That(runtime.GetHandleCount(0), Is.Zero);
        }

        [Test]
        public void ScheduledTransition_UnregisterDuringSourceExitDoesNotEnterTargetOrExitSourceTwice()
        {
            var guardCalls = 0;
            var sourceExitCalls = 0;
            var targetEnterCalls = 0;
            var definition = new IntegerFSM(61028, processRate: -1);
            var runtime = new IntegerFSMRuntime();

            definition.AddState(new IntegerFSMState(10, null, null, _ =>
            {
                sourceExitCalls++;
                Assert.That(runtime.Unregister(61028), Is.True);
            }));
            definition.AddState(new IntegerFSMState(20, _ => targetEnterCalls++, null, null));
            definition.AddAnyStateTransition(20, _ =>
            {
                guardCalls++;
                return true;
            });

            runtime.Register(definition);
            var handle = runtime.CreateInstance(61028, new TestContext());

            runtime.UpdateAll();

            Assert.That(guardCalls, Is.EqualTo(1));
            Assert.That(sourceExitCalls, Is.EqualTo(1),
                "A scheduled transition whose source Exit unregisters the definition must not repeat that Exit during deferred teardown.");
            Assert.That(targetEnterCalls, Is.Zero,
                "The target must not be entered after the source Exit callback schedules owner teardown.");
            Assert.That(handle.IsDestroyed, Is.True);
            Assert.That(runtime.Contains(61028), Is.False);
            Assert.That(runtime.GetHandleCount(0), Is.Zero);
        }

        [Test]
        public void ScheduledStateTransition_UnregisterDuringSourceExitDoesNotEnterTargetOrExitSourceTwice()
        {
            var conditionCalls = 0;
            var sourceExitCalls = 0;
            var targetEnterCalls = 0;
            var definition = new IntegerFSM(61029, processRate: -1);
            var runtime = new IntegerFSMRuntime();

            definition.AddState(new IntegerFSMState(10, null, null, _ =>
            {
                sourceExitCalls++;
                Assert.That(runtime.Unregister(61029), Is.True);
            }));
            definition.AddState(new IntegerFSMState(20, _ => targetEnterCalls++, null, null));
            definition.AddTransition(10, 20, _ =>
            {
                conditionCalls++;
                return true;
            });

            runtime.Register(definition);
            var handle = runtime.CreateInstance(61029, new TestContext());

            runtime.UpdateAll();

            Assert.That(conditionCalls, Is.EqualTo(1));
            Assert.That(sourceExitCalls, Is.EqualTo(1),
                "A scheduled state transition whose source Exit unregisters the definition must not repeat that Exit during deferred teardown.");
            Assert.That(targetEnterCalls, Is.Zero,
                "The target must not be entered after the source Exit callback schedules owner teardown.");
            Assert.That(handle.IsDestroyed, Is.True);
            Assert.That(runtime.Contains(61029), Is.False);
            Assert.That(runtime.GetHandleCount(0), Is.Zero);
        }

        [Test]
        public void ScheduledStateTransition_SourceExitUnregistersAndThrowsDoesNotRepeatExitOrEnterTarget()
        {
            var conditionCalls = 0;
            var sourceExitCalls = 0;
            var targetEnterCalls = 0;
            var sourceExitFailure = new InvalidOperationException("source exit failed after unregister");
            var diagnostics = new List<Exception>();
            FsmApi.Error.InternalApiErrorEventHandler handler = (_, exception) =>
            {
                if (exception != null) diagnostics.Add(exception);
            };
            FsmApi.Error.OnInternalApiError += handler;

            try
            {
                var definition = new IntegerFSM(61032, processRate: -1);
                var runtime = new IntegerFSMRuntime();

                definition.AddState(new IntegerFSMState(10, null, null, _ =>
                {
                    sourceExitCalls++;
                    Assert.That(runtime.Unregister(61032), Is.True);
                    throw sourceExitFailure;
                }));
                definition.AddState(new IntegerFSMState(20, _ => targetEnterCalls++, null, null));
                definition.AddTransition(10, 20, _ =>
                {
                    conditionCalls++;
                    return true;
                });

                runtime.Register(definition);
                var handle = runtime.CreateInstance(61032, new TestContext());

                runtime.UpdateAll();

                Assert.That(conditionCalls, Is.EqualTo(1));
                Assert.That(sourceExitCalls, Is.EqualTo(1),
                    "Deferred teardown must not invoke a source Exit callback again after it unregisters and throws.");
                Assert.That(targetEnterCalls, Is.Zero,
                    "A target must not be entered when its source Exit callback fails.");
                Assert.That(diagnostics, Has.Count.EqualTo(1));
                Assert.That(diagnostics[0], Is.SameAs(sourceExitFailure));
                Assert.That(handle.IsDestroyed, Is.True);
                Assert.That(runtime.Contains(61032), Is.False);
                Assert.That(runtime.GetHandleCount(0), Is.Zero);
                Assert.That(runtime.GetInstanceErrorCounts(), Is.Empty);
                Assert.That(runtime.GetDefinitionErrorCounts(), Is.Empty);
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= handler;
            }
        }

        [Test]
        public void ScheduledTransition_TargetEnterUnregistersDefinitionAndExitsTargetOnce()
        {
            var guardCalls = 0;
            var sourceExitCalls = 0;
            var targetEnterCalls = 0;
            var targetExitCalls = 0;
            var definition = new IntegerFSM(61030, processRate: -1);
            var runtime = new IntegerFSMRuntime();

            definition.AddState(new IntegerFSMState(10, null, null, _ => sourceExitCalls++));
            definition.AddState(new IntegerFSMState(20, _ =>
            {
                targetEnterCalls++;
                Assert.That(runtime.Unregister(61030), Is.True);
            }, null, _ => targetExitCalls++));
            definition.AddTransition(10, 20, _ =>
            {
                guardCalls++;
                return true;
            });

            runtime.Register(definition);
            var handle = runtime.CreateInstance(61030, new TestContext());

            runtime.UpdateAll();
            Assert.That(handle.CurrentStateID, Is.EqualTo(20));
            Assert.That(handle.HasEnteredCurrentState, Is.False);

            runtime.UpdateAll();

            Assert.That(guardCalls, Is.EqualTo(1));
            Assert.That(sourceExitCalls, Is.EqualTo(1));
            Assert.That(targetEnterCalls, Is.EqualTo(1));
            Assert.That(targetExitCalls, Is.EqualTo(1),
                "Unregister during scheduled target entry must tear down the committed target exactly once.");
            Assert.That(handle.IsDestroyed, Is.True);
            Assert.That(runtime.Contains(61030), Is.False);
            Assert.That(runtime.GetHandleCount(0), Is.Zero);
        }

        [Test]
        public void ScheduledTransition_TargetEnterUnregistersAndThrowsStillExitsTargetOnce()
        {
            var guardCalls = 0;
            var sourceExitCalls = 0;
            var targetEnterCalls = 0;
            var targetExitCalls = 0;
            var expected = new InvalidOperationException("target entry failed after unregister");
            var definition = new IntegerFSM(61031, processRate: -1);
            var runtime = new IntegerFSMRuntime();

            definition.AddState(new IntegerFSMState(10, null, null, _ => sourceExitCalls++));
            definition.AddState(new IntegerFSMState(20, _ =>
            {
                targetEnterCalls++;
                Assert.That(runtime.Unregister(61031), Is.True);
                throw expected;
            }, null, _ => targetExitCalls++));
            definition.AddTransition(10, 20, _ =>
            {
                guardCalls++;
                return true;
            });

            runtime.Register(definition);
            var handle = runtime.CreateInstance(61031, new TestContext());

            runtime.UpdateAll();
            Assert.That(handle.CurrentStateID, Is.EqualTo(20));
            Assert.That(handle.HasEnteredCurrentState, Is.False);

            runtime.UpdateAll();

            Assert.That(guardCalls, Is.EqualTo(1));
            Assert.That(sourceExitCalls, Is.EqualTo(1));
            Assert.That(targetEnterCalls, Is.EqualTo(1));
            Assert.That(targetExitCalls, Is.EqualTo(1),
                "Deferred teardown must exit the committed target once even when its Enter callback unregisters and throws.");
            Assert.That(handle.IsDestroyed, Is.True);
            Assert.That(runtime.Contains(61031), Is.False);
            Assert.That(runtime.GetHandleCount(0), Is.Zero);
        }

        [Test]
        public void Unregister_ContinuesDestroyingSiblingHandlesWhenExitThrows()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var exitFailure = new InvalidOperationException("one sibling Exit failed");
            Exception reportedException = null;
            var exitCalls = new List<string>();
            FsmApi.Error.InternalApiErrorEventHandler handler = (_, exception) =>
            {
                if (exception != null) reportedException = exception;
            };
            FsmApi.Error.InstanceErrorThreshold = 5;
            FsmApi.Error.DefinitionErrorThreshold = 3;
            FsmApi.Error.OnInternalApiError += handler;

            try
            {
                var definition = new IntegerFSM(61019, processRate: 0);
                definition.AddState(new IntegerFSMState(10, null, null, context =>
                {
                    exitCalls.Add(context.Name);
                    if (context.Name == "throwing sibling")
                    {
                        throw exitFailure;
                    }
                }));

                var runtime = new IntegerFSMRuntime();
                runtime.Register(definition);
                var firstContext = new TestContext { Name = "first sibling" };
                var throwingContext = new TestContext { Name = "throwing sibling" };
                var first = runtime.CreateInstance(61019, firstContext);
                var throwing = runtime.CreateInstance(61019, throwingContext);

                Assert.That(runtime.Unregister(61019), Is.True);

                Assert.That(reportedException, Is.SameAs(exitFailure));
                Assert.That(exitCalls, Is.EquivalentTo(new[] { "first sibling", "throwing sibling" }));
                Assert.That(first.IsDestroyed, Is.True);
                Assert.That(throwing.IsDestroyed, Is.True);
                Assert.That(runtime.GetHandleCount(0), Is.Zero);
                Assert.That(runtime.GetInstanceErrorCounts(), Is.Empty);
                Assert.That(runtime.GetDefinitionErrorCounts(), Is.Empty);
                Assert.That(runtime.Contains(61019), Is.False);
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= handler;
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void Unregister_ClearsDefinitionErrorCountBeforeSameIdIsRegisteredAgain()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            FsmApi.Error.InstanceErrorThreshold = 1;
            FsmApi.Error.DefinitionErrorThreshold = 5;

            try
            {
                var runtime = new IntegerFSMRuntime();
                runtime.Register(CreateUpdateFailureDefinition(61020));
                var failingHandle = runtime.CreateInstance(61020, new TestContext());
                runtime.UpdateAll();

                Assert.That(failingHandle.IsDestroyed, Is.True);
                Assert.That(runtime.GetDefinitionErrorCounts()[61020], Is.EqualTo(1));

                Assert.That(runtime.Unregister(61020), Is.True);
                Assert.That(runtime.GetDefinitionErrorCounts(), Is.Empty);

                var replacement = new IntegerFSM(61020, processRate: -1);
                replacement.AddState(new IntegerFSMState(10, null, null, null));
                runtime.Register(replacement);
                var replacementHandle = runtime.CreateInstance(61020, new TestContext());
                runtime.UpdateAll();

                Assert.That(replacementHandle.IsDestroyed, Is.False);
                Assert.That(runtime.GetDefinitionErrorCounts(), Is.Empty,
                    "A reused numeric definition ID starts with a fresh definition error lifetime.");
            }
            finally
            {
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void ScheduledThresholdFailure_PreservesDiagnosticEventOrderThroughThrowingExit()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var updateFailure = new InvalidOperationException("scheduled update failed");
            var exitFailure = new InvalidOperationException("teardown exit failed");
            var diagnostics = new List<(string Message, Exception Exception)>();
            FsmApi.Error.InternalApiErrorEventHandler handler = (message, exception) =>
                diagnostics.Add((message, exception));
            FsmApi.Error.InstanceErrorThreshold = 1;
            FsmApi.Error.DefinitionErrorThreshold = 1;
            FsmApi.Error.OnInternalApiError += handler;

            try
            {
                var definition = new IntegerFSM(61021, processRate: -1);
                definition.AddState(new IntegerFSMState(
                    10,
                    null,
                    _ => throw updateFailure,
                    _ => throw exitFailure));

                var runtime = new IntegerFSMRuntime();
                runtime.Register(definition);
                var handle = runtime.CreateInstance(61021, new TestContext());

                runtime.UpdateAll();

                Assert.That(diagnostics, Has.Count.EqualTo(4));
                Assert.That(diagnostics[0].Message, Does.Contain("Integer FSM instance '61021'"));
                Assert.That(diagnostics[0].Exception, Is.SameAs(updateFailure));
                Assert.That(diagnostics[1].Message, Does.Contain("recorded a failing instance removal"));
                Assert.That(diagnostics[1].Exception, Is.Null);
                Assert.That(diagnostics[2].Message, Does.Contain("reached its definition error threshold"));
                Assert.That(diagnostics[2].Exception, Is.Null);
                Assert.That(diagnostics[3].Message, Does.Contain("Error during teardown of integer FSM '61021'"));
                Assert.That(diagnostics[3].Exception, Is.SameAs(exitFailure));

                Assert.That(handle.IsDestroyed, Is.True);
                Assert.That(runtime.Contains(61021), Is.False);
                Assert.That(runtime.GetHandleCount(0), Is.Zero);
                Assert.That(runtime.GetInstanceErrorCounts(), Is.Empty);
                Assert.That(runtime.GetDefinitionErrorCounts(), Is.Empty);
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= handler;
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void DirectThresholdFailure_PreservesDiagnosticOrderUntilOwningRuntimeProcessesRemoval()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var updateFailure = new InvalidOperationException("direct update failed");
            var exitFailure = new InvalidOperationException("direct teardown exit failed");
            var diagnostics = new List<(string Message, Exception Exception)>();
            FsmApi.Error.InternalApiErrorEventHandler handler = (message, exception) =>
                diagnostics.Add((message, exception));
            FsmApi.Error.InstanceErrorThreshold = 1;
            FsmApi.Error.DefinitionErrorThreshold = 1;
            FsmApi.Error.OnInternalApiError += handler;

            try
            {
                var definition = new IntegerFSM(61022, processRate: -1);
                definition.AddState(new IntegerFSMState(
                    10,
                    null,
                    _ => throw updateFailure,
                    _ => throw exitFailure));

                var runtime = new IntegerFSMRuntime();
                runtime.Register(definition);
                var handle = runtime.CreateInstance(61022, new TestContext());

                Assert.DoesNotThrow(() => handle.Update());

                Assert.That(diagnostics, Has.Count.EqualTo(3),
                    "The direct handle reports instance failure, definition failure, and threshold scheduling immediately; structural teardown remains pending.");
                Assert.That(diagnostics[0].Message, Does.Contain("Integer FSM instance '61022'"));
                Assert.That(diagnostics[0].Exception, Is.SameAs(updateFailure));
                Assert.That(diagnostics[1].Message, Does.Contain("recorded a failing instance removal"));
                Assert.That(diagnostics[1].Exception, Is.Null);
                Assert.That(diagnostics[2].Message, Does.Contain("reached its definition error threshold"));
                Assert.That(diagnostics[2].Exception, Is.Null);
                Assert.That(handle.IsDestroyed, Is.False);
                Assert.That(runtime.GetInstanceErrorCounts()[handle], Is.EqualTo(1));

                runtime.UpdateAll();

                Assert.That(diagnostics, Has.Count.EqualTo(4));
                Assert.That(diagnostics[3].Message, Does.Contain("Error during teardown of integer FSM '61022'"));
                Assert.That(diagnostics[3].Exception, Is.SameAs(exitFailure));

                Assert.That(handle.IsDestroyed, Is.True);
                Assert.That(runtime.Contains(61022), Is.False);
                Assert.That(runtime.GetHandleCount(0), Is.Zero);
                Assert.That(runtime.GetInstanceErrorCounts(), Is.Empty);
                Assert.That(runtime.GetDefinitionErrorCounts(), Is.Empty);
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= handler;
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        [Test]
        public void DefinitionThresholdTeardown_ContinuesRemovingSiblingHandlesWhenExitThrows()
        {
            var previousInstanceThreshold = FsmApi.Error.InstanceErrorThreshold;
            var previousDefinitionThreshold = FsmApi.Error.DefinitionErrorThreshold;
            var firstUpdateFailure = new InvalidOperationException("first sibling update failed");
            var secondUpdateFailure = new InvalidOperationException("second sibling update failed");
            var firstExitFailure = new InvalidOperationException("first sibling exit failed");
            var secondExitFailure = new InvalidOperationException("second sibling exit failed");
            var diagnostics = new List<(string Message, Exception Exception)>();
            FsmApi.Error.InternalApiErrorEventHandler handler = (message, exception) =>
                diagnostics.Add((message, exception));
            FsmApi.Error.InstanceErrorThreshold = 1;
            FsmApi.Error.DefinitionErrorThreshold = 2;
            FsmApi.Error.OnInternalApiError += handler;

            try
            {
                var firstContext = new TestContext { Name = "first sibling" };
                var secondContext = new TestContext { Name = "second sibling" };
                var definition = new IntegerFSM(61023, processRate: -1);
                definition.AddState(new IntegerFSMState(
                    10,
                    null,
                    context =>
                    {
                        if (ReferenceEquals(context, firstContext))
                            throw firstUpdateFailure;

                        throw secondUpdateFailure;
                    },
                    context =>
                    {
                        if (ReferenceEquals(context, firstContext))
                            throw firstExitFailure;

                        throw secondExitFailure;
                    }));
                var runtime = new IntegerFSMRuntime();
                runtime.Register(definition);
                var first = runtime.CreateInstance(61023, firstContext);
                var second = runtime.CreateInstance(61023, secondContext);

                runtime.UpdateAll();

                Assert.That(first.IsDestroyed, Is.True);
                Assert.That(second.IsDestroyed, Is.True,
                    "A throwing Exit callback on one sibling must not prevent teardown of the other.");
                Assert.That(runtime.Contains(61023), Is.False,
                    "The definition threshold must unregister after both threshold-crossing siblings are removed.");
                Assert.That(runtime.GetHandleCount(0), Is.Zero);
                Assert.That(runtime.GetInstanceErrorCounts(), Is.Empty);
                Assert.That(runtime.GetDefinitionErrorCounts(), Is.Empty);
                Assert.That(diagnostics.Count(x => ReferenceEquals(x.Exception, firstUpdateFailure)), Is.EqualTo(1));
                Assert.That(diagnostics.Count(x => ReferenceEquals(x.Exception, secondUpdateFailure)), Is.EqualTo(1));
                Assert.That(diagnostics.Count(x => ReferenceEquals(x.Exception, firstExitFailure)), Is.EqualTo(1));
                Assert.That(diagnostics.Count(x => ReferenceEquals(x.Exception, secondExitFailure)), Is.EqualTo(1));
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= handler;
                FsmApi.Error.InstanceErrorThreshold = previousInstanceThreshold;
                FsmApi.Error.DefinitionErrorThreshold = previousDefinitionThreshold;
            }
        }

        private static IntegerFSM CreateUpdateFailureDefinition(int fsmID)
        {
            var definition = new IntegerFSM(fsmID, processRate: -1);
            definition.AddState(new IntegerFSMState(
                10,
                null,
                _ => throw new InvalidOperationException("update failed"),
                null));
            return definition;
        }
    }
}

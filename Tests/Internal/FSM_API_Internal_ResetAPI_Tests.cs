using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using NUnit.Framework;

using TheSingularityWorkshop.FSM_API;
using FsmApi = FSM_API.FsmApi;
using LegacyApi = TheSingularityWorkshop.FSM_API.FSM_API;
using TheSingularityWorkshop.FSM_API.Tests;


namespace TheSingularityWorkshop.FSM_API.Tests.Internal
{
    /// <summary>
    /// 
    /// </summary>
    [TestFixture]
    public class FSM_API_Internal_ResetAPI_Tests
    {
        /// <summary>
        /// 
        /// </summary>
        [SetUp]
        public void Setup()
        {
            LegacyApi.Internal.ResetAPI(true);
        }

        /// <summary>
        /// 
        /// </summary>
        [Test]
        public void SoftResetAPI_RemovesProcessingGroupTest()
        {
            FsmApi.Create.CreateProcessingGroup("TestPG");

            LegacyApi.Internal.ResetAPI();
            var count = LegacyApi.Internal.GetProcessingGroups().Count;
            Console.WriteLine($"count:  {count}");
            Assert.That(count, Is.EqualTo(0));
        }

        /// <summary>
        /// 
        /// </summary>
        [Test]
        public void SoftResetAPI_RemovesFSMTest()
        {
            FsmApi.Create.CreateFiniteStateMachine("TestFSM").BuildDefinition();

            LegacyApi.Internal.ResetAPI();

            var count = LegacyApi.Internal.GetBuckets().Count;
            Console.WriteLine($"count:  {count}");

            Assert.That(count, Is.EqualTo(0));
        }

        /// <summary>
        /// 
        /// </summary>
        [Test]
        public void SoftResetAPI_RemovesFSMInstanceTest()
        {
            FsmApi.Create.CreateFiniteStateMachine("TestFSM").BuildDefinition();
            var handle = FsmApi.Create.CreateInstance("TestFSM", new FSMTestContext());
            LegacyApi.Internal.ResetAPI();

            Assert.That(LegacyApi.Internal.TotalFsmHandleCount, Is.EqualTo(0));
        }

        /// <summary>
        /// 
        /// </summary>
        [Test]
        public void HardResetAPI_RemovesProcessingGroupTest()
        {
            FsmApi.Create.CreateProcessingGroup("TestPG");

            LegacyApi.Internal.ResetAPI(true);
            var count = LegacyApi.Internal.GetProcessingGroups().Count;
            Console.WriteLine($"count:  {count}");
            Assert.That(count, Is.EqualTo(0));
        }

        /// <summary>
        /// 
        /// </summary>
        [Test]
        public void HardResetAPI_RemovesFSMTest()
        {
            FsmApi.Create.CreateFiniteStateMachine("TestFSM").BuildDefinition();

            LegacyApi.Internal.ResetAPI(true);

            var count = LegacyApi.Internal.GetBuckets().Count;
            Console.WriteLine($"count:  {count}");

            Assert.That(count, Is.EqualTo(0));
        }

        /// <summary>
        /// 
        /// </summary>
        [Test]
        public void HardResetAPI_RemovesFSMInstanceAndMarksHandleDestroyedWithoutInvalidatingContext()
        {
            FsmApi.Create.CreateFiniteStateMachine("TestFSM").BuildDefinition();
            var context = new FSMTestContext();
            var handle = FsmApi.Create.CreateInstance("TestFSM", context);

            LegacyApi.Internal.ResetAPI(true);

            Assert.That(LegacyApi.Internal.TotalFsmHandleCount, Is.EqualTo(0));
            Assert.That(handle.IsDestroyed, Is.True);
            Assert.That(context.IsValid, Is.True, "A hard reset must not invalidate caller-owned context.");
        }

        [Test]
        public void SoftResetAPI_PreservesErrorHistory_ButClearsQueuedThresholdWork()
        {
            FsmApi.Create.CreateFiniteStateMachine("SoftResetErrorHistory", processRate: -1).BuildDefinition();
            var handle = FsmApi.Create.CreateInstance("SoftResetErrorHistory", new FSMTestContext());
            var originalThreshold = FsmApi.Error.InstanceErrorThreshold;
            FsmApi.Error.InstanceErrorThreshold = 1;
            var diagnosticCount = 0;
            LegacyApi.Error.InternalApiErrorEventHandler handler = (_, __) => diagnosticCount++;
            FsmApi.Error.OnInternalApiError += handler;

            try
            {
                FsmApi.Error.InvokeInstanceError(handle, "trigger pending shutdown", null);
                Assert.That(diagnosticCount, Is.EqualTo(1));
                Assert.That(FsmApi.Error.GetErrorCounts().ContainsKey(handle), Is.True);

                LegacyApi.Internal.ResetAPI();
                LegacyApi.Internal.ProcessDeferredModifications();

                Assert.That(handle.IsDestroyed, Is.True);
                Assert.That(LegacyApi.Internal.TotalFsmHandleCount, Is.Zero);
                Assert.That(FsmApi.Error.GetErrorCounts().ContainsKey(handle), Is.True,
                    "Soft reset preserves error history for diagnosis.");
                Assert.That(diagnosticCount, Is.EqualTo(1),
                    "The queued threshold action must not run after the runtime reset discards deferred work.");
            }
            finally
            {
                FsmApi.Error.OnInternalApiError -= handler;
                FsmApi.Error.InstanceErrorThreshold = originalThreshold;
                FsmApi.Error.Reset();
            }
        }

        [Test]
        public void HardResetAPI_ClearsErrorHistory()
        {
            FsmApi.Create.CreateFiniteStateMachine("HardResetErrorHistory", processRate: -1).BuildDefinition();
            var handle = FsmApi.Create.CreateInstance("HardResetErrorHistory", new FSMTestContext());
            FsmApi.Error.InvokeInstanceError(handle, "record history", null);

            LegacyApi.Internal.ResetAPI(true);

            Assert.That(handle.IsDestroyed, Is.True);
            Assert.That(FsmApi.Error.GetErrorCounts().ContainsKey(handle), Is.False);
            Assert.That(FsmApi.Error.GetDefinitionErrorCounts(), Is.Empty);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class FSMTestContext : IStateContext
    {
        /// <summary>
        /// 
        /// </summary>
        public bool IsValid { get; set; } = true;
        /// <summary>
        /// 
        /// </summary>
        public string Name { get; set; } = "TestContext";
        /// <summary>
        /// 
        /// </summary>
        public bool HasEntered { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public bool HasEnteredCurrentState { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int TestData { get; set; }
    }
}

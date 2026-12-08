using System.Reflection;
using NUnit.Framework;
using TheSingularityWorkshop.FSM_API;
using IntegerFSM = TheSingularityWorkshop.FSM_API.IntegerBacked.FSM;
using IntegerFSMHandleInt = TheSingularityWorkshop.FSM_API.IntegerBacked.FSMHandleInt;
using IntegerFSMRuntime = TheSingularityWorkshop.FSM_API.IntegerBacked.FSMRuntime;
using IntegerFSMState = TheSingularityWorkshop.FSM_API.IntegerBacked.FSMState;

namespace TheSingularityWorkshop.FSM_API.Tests.IntegerBacked
{
    [TestFixture]
    public sealed class FSMRuntime_ReplacementLifecycle_Tests
    {
        private sealed class TestContext : IStateContext
        {
            public string Name { get; set; } = "ReplacementContext";
            public int Context_ID => 0;
            public bool IsValid { get; set; } = true;
        }

        [Test]
        public void Register_ReplacementMarksRemovedHandlesUnregistered()
        {
            var exits = 0;
            var runtime = new IntegerFSMRuntime();
            var definition = new IntegerFSM(7, -1);
            definition.AddState(new IntegerFSMState(0, null, null, _ => exits++));
            runtime.Register(definition);
            IntegerFSMHandleInt handle = runtime.CreateInstance(7, new TestContext());

            Assert.That(GetRegistrationFlag(handle), Is.True);

            var replacement = new IntegerFSM(7, -1);
            replacement.AddState(new IntegerFSMState(0, null, null, null));
            runtime.Register(replacement);

            Assert.That(runtime.GetHandleCount(0), Is.Zero);
            Assert.That(GetRegistrationFlag(handle), Is.False,
                "Replacing a definition removes its handles, so their registration flag must be cleared too.");
            Assert.That(handle.IsDestroyed, Is.True);
            Assert.That(exits, Is.EqualTo(1), "Replacement must tear down the old definition's live instance exactly once.");
        }


        [Test]
        public void Register_ReplacementFromUpdateCallback_CommitsAfterTickAndDestroysOldInstances()
        {
            var runtime = new IntegerFSMRuntime();
            var firstUpdates = 0;
            var secondUpdates = 0;
            var replacementUpdates = 0;
            var oldDefinitionExits = 0;
            IntegerFSM replacement = null;

            var original = new IntegerFSM(8, -1);
            original.AddState(new IntegerFSMState(
                0,
                null,
                context =>
                {
                    if (((TestContext)context).Name == "first")
                    {
                        firstUpdates++;
                        if (replacement == null)
                        {
                            replacement = new IntegerFSM(8, -1);
                            replacement.AddState(new IntegerFSMState(
                                0, null, _ => replacementUpdates++, null));
                            runtime.Register(replacement);
                        }
                    }
                    else
                    {
                        secondUpdates++;
                    }
                },
                _ => oldDefinitionExits++));
            runtime.Register(original);

            var first = runtime.CreateInstance(8, new TestContext { Name = "first" });
            var second = runtime.CreateInstance(8, new TestContext { Name = "second" });

            runtime.UpdateAll();

            Assert.That(firstUpdates, Is.EqualTo(1));
            Assert.That(secondUpdates, Is.EqualTo(1),
                "The sibling selected at tick start completes its update before replacement commits.");
            Assert.That(oldDefinitionExits, Is.EqualTo(2),
                "Replacement is committed after the tick and exits every old instance exactly once.");
            Assert.That(first.IsDestroyed, Is.True);
            Assert.That(second.IsDestroyed, Is.True);
            Assert.That(GetRegistrationFlag(first), Is.False);
            Assert.That(GetRegistrationFlag(second), Is.False);
            Assert.That(runtime.GetDefinition(8), Is.SameAs(replacement));
            Assert.That(runtime.GetHandleCount(0), Is.Zero);

            var current = runtime.CreateInstance(8, new TestContext());
            runtime.UpdateAll();

            Assert.That(replacementUpdates, Is.EqualTo(1),
                "The replacement definition becomes executable on the next tick.");
            Assert.That(current.IsDestroyed, Is.False);
        }

        private static bool GetRegistrationFlag(IntegerFSMHandleInt handle)
        {
            var property = typeof(IntegerFSMHandleInt).GetProperty(
                "IsRegistered", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.That(property, Is.Not.Null, "The runtime registration flag should remain an internal implementation detail.");
            return (bool)property.GetValue(handle);
        }
    }
}

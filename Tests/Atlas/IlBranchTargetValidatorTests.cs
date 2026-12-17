using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection.Emit;
using FsmApi.Atlas;
using NUnit.Framework;

namespace FSM_API.Tests.Atlas
{
    [TestFixture]
    public sealed class IlBranchTargetValidatorTests
    {
        [Test]
        public void ShortBranchUsesSignedDisplacementFromEndOfOperand()
        {
            var targets = IlBranchTargetValidator.GetTargets(
                OperandType.ShortInlineBrTarget,
                new byte[] { 0x2B, 0xFE },
                1, 1, 0, 0x06000001);

            Assert.That(targets, Is.EqualTo(new[] { (0, 0) }));
        }

        [Test]
        public void LongBranchUsesSignedFourByteDisplacementFromEndOfOperand()
        {
            var targets = IlBranchTargetValidator.GetTargets(
                OperandType.InlineBrTarget,
                new byte[] { 0x38, 0x02, 0x00, 0x00, 0x00 },
                1, 4, 0, 0x06000001);

            Assert.That(targets, Is.EqualTo(new[] { (0, 7) }));
        }

        [Test]
        public void SwitchTargetsAreRelativeToEndOfEntireSwitchInstruction()
        {
            var targets = IlBranchTargetValidator.GetTargets(
                OperandType.InlineSwitch,
                new byte[] { 0x45, 0x02, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x02, 0x00, 0x00, 0x00 },
                1, 12, 0, 0x06000001);

            Assert.That(targets, Is.EqualTo(new[] { (0, 13), (0, 15) }));
        }

        [Test]
        public void ValidTargetsMustLandOnDecodedInstructionBoundaries()
        {
            Assert.DoesNotThrow(() => IlBranchTargetValidator.ValidateTargets(
                8, new HashSet<int> { 0, 2, 5 }, new[] { (0, 2), (5, 5) }, 0x06000001));
        }

        [TestCase(-1)]
        [TestCase(8)]
        [TestCase(3)]
        public void RejectsNegativeOutOfRangeAndMidInstructionTargets(int target)
        {
            var error = Assert.Throws<InvalidDataException>(() =>
                IlBranchTargetValidator.ValidateTargets(
                    8, new HashSet<int> { 0, 2, 5 }, new[] { (0, target) }, 0x06000001));

            Assert.That(error.Message, Does.Contain("instruction boundary"));
            Assert.That(error.Message, Does.Contain("0x06000001"));
        }

        [Test]
        public void RejectsTruncatedSwitchTable()
        {
            Assert.Throws<InvalidDataException>(() =>
                IlBranchTargetValidator.GetTargets(
                    OperandType.InlineSwitch,
                    new byte[] { 0x45, 0x02, 0x00, 0x00, 0x00 },
                    1, 12, 0, 0x06000001));
        }
    }
}

using System.Buffers.Binary;
using System.Reflection.Emit;

namespace FsmApi.Atlas;

/// <summary>Decodes and validates static IL branch destinations without executing the method.</summary>
public static class IlBranchTargetValidator
{
    public static IReadOnlyList<(int SourceOffset, int TargetOffset)> GetTargets(
        OperandType operandType,
        byte[] il,
        int operandOffset,
        int operandSize,
        int instructionOffset,
        int methodMetadataToken)
    {
        if (operandType == OperandType.ShortInlineBrTarget)
        {
            var displacement = unchecked((sbyte)il[operandOffset]);
            return new[] { (instructionOffset, checked(operandOffset + operandSize + displacement)) };
        }

        if (operandType == OperandType.InlineBrTarget)
        {
            var displacement = BinaryPrimitives.ReadInt32LittleEndian(il.AsSpan(operandOffset, 4));
            return new[] { (instructionOffset, checked(operandOffset + operandSize + displacement)) };
        }

        if (operandType == OperandType.InlineSwitch)
        {
            var count = BinaryPrimitives.ReadInt32LittleEndian(il.AsSpan(operandOffset, 4));
            if (count < 0 || count > (il.Length - operandOffset - 4) / 4)
            {
                throw new InvalidDataException($"Invalid IL switch table in method 0x{methodMetadataToken:X8}.");
            }

            var nextInstructionOffset = checked(operandOffset + operandSize);
            var targets = new (int SourceOffset, int TargetOffset)[count];
            for (var index = 0; index < count; index++)
            {
                var displacement = BinaryPrimitives.ReadInt32LittleEndian(il.AsSpan(operandOffset + 4 + (index * 4), 4));
                targets[index] = (instructionOffset, checked(nextInstructionOffset + displacement));
            }

            return targets;
        }

        return Array.Empty<(int SourceOffset, int TargetOffset)>();
    }

    public static void ValidateTargets(
        int ilLength,
        IReadOnlyCollection<int> instructionOffsets,
        IEnumerable<(int SourceOffset, int TargetOffset)> branchTargets,
        int methodMetadataToken)
    {
        var boundaries = instructionOffsets as ISet<int> ?? new HashSet<int>(instructionOffsets);
        foreach (var branch in branchTargets)
        {
            if (branch.TargetOffset < 0 || branch.TargetOffset >= ilLength || !boundaries.Contains(branch.TargetOffset))
            {
                throw new InvalidDataException(
                    $"Invalid IL branch target IL_{branch.TargetOffset:X4} from IL_{branch.SourceOffset:X4} in method 0x{methodMetadataToken:X8}; targets must land on an instruction boundary.");
            }
        }
    }
}

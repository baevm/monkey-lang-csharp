using System.Buffers.Binary;
using System.Text;

namespace MonkeyLang.Compiler;

public sealed record Definition
{
    public required string Name { get; init; }
    public required int[] OperandWidths { get; init; }

    public (List<int>, int) ReadOperands(byte[] instruction)
    {
        var operands = new List<int>(OperandWidths.Length);
        var offset = 0;

        foreach (var byteWidth in OperandWidths)
        {
            switch (byteWidth)
            {
                case 1:
                    byte byteNum = new byte[] { instruction[offset] }[0];
                    operands.Add(byteNum);
                    break;
                case 2:
                    ushort shortNum = BinaryPrimitives.ReadUInt16BigEndian(instruction[offset..(offset + 2)]);
                    operands.Add(shortNum);
                    break;
                default:
                    continue;
            }

            offset += byteWidth;
        }

        return (operands, offset);
    }
}

public readonly record struct Instructions(byte[] Value)
{
    public static string FormatInstruction(Definition def, List<int> operands)
    {
        var operandCount = def.OperandWidths.Length;

        if (operandCount != operands.Count)
        {
            return $"ERROR: operand length {operands.Count} does not match defined {operandCount}";
        }

        return operandCount switch
        {
            0 => def.Name,
            1 => $"{def.Name} {operands[0]}",
            2 => $"{def.Name} {operands[0]} {operands[1]}",
            _ => $"ERROR: unhandled operandCount for {def.Name}"
        };
    }

    public override string ToString()
    {
        var sb = new StringBuilder();

        var i = 0;

        while (i < Value.Length)
        {
            var opcode = OpcodeExtensions.BuildFromByte(Value[i]);

            var def = opcode.GetDefinition();

            var (operands, readBytes) = def.ReadOperands(Value[(i + 1)..]);

            sb.Append($"{i:D4} {FormatInstruction(def, operands)} \n");
            i += 1 + readBytes;
        }

        return sb.ToString();
    }
};
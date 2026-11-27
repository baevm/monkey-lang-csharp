using System.Text;

namespace MonkeyLang.Compiler;

public readonly record struct Instructions(List<byte> Value)
{
    public Instructions() : this([])
    {
    }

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

        while (i < Value.Count)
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
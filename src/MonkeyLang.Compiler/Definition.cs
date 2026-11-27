using System.Buffers.Binary;

namespace MonkeyLang.Compiler;

public sealed record Definition
{
    public required string Name { get; init; }
    public required int[] OperandWidths { get; init; }

    public (List<int>, int) ReadOperands(List<byte> instruction)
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
                    ushort shortNum = BinaryPrimitives.ReadUInt16BigEndian(instruction[offset..(offset + 2)].ToArray());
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

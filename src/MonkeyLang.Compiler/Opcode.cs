using System.Buffers.Binary;

namespace MonkeyLang.Compiler;

public enum Opcode : byte
{
    OpConstant = 0,
    OpPop = 1,
    OpAdd = 2,
    OpSub = 3,
    OpMul = 4,
    OpDiv = 5,
    OpTrue = 6,
    OpFalse = 7,
    OpEqual = 8,
    OpNotEqual = 9,
    OpGreaterThan = 10,
    OpMinus = 11,
    OpBang = 12,
    OpJumpNotTruthy = 13, // jump if value on top of stack is not truthy
    OpJump = 14,          // jump at offset
    OpNull = 15,
    OpGetGlobal = 16,
    OpSetGlobal = 17,
    OpArray = 18,
    OpHash = 19,
    OpIndex = 20,
    OpCall = 21,
    OpReturnValue = 22, // function return with value
    OpReturn = 23,      // function return with no value (null)
    OpGetLocal = 24,
    OpSetLocal = 25,
    OpGetBuiltin = 26,
    OpClosure = 27,
    OpGetFree = 28,
    OpCurrentClosure = 29,
}

public static class OpcodeExtensions
{
    public static byte[] Make(this Opcode opcode, int[] operands)
    {
        var definition = opcode.GetDefinition();

        int instructionLength = 1 + definition.OperandWidths.Sum();
        byte[] instruction = new byte[instructionLength];

        instruction[0] = (byte)opcode;

        int offset = 1;

        for (int i = 0; i < operands.Length; i++)
        {
            int width = definition.OperandWidths[i];
            int operand = operands[i];

            switch (width)
            {
                case 1:
                    instruction[offset] = (byte)operand;
                    break;

                case 2:
                    BinaryPrimitives.WriteUInt16BigEndian(
                        instruction.AsSpan(offset, 2),
                        (ushort)operand
                    );
                    break;
            }

            offset += width;
        }

        return instruction;
    }

    public static Definition GetDefinition(this Opcode opcode)
    {
        return opcode switch
        {
            Opcode.OpConstant => new Definition
            {
                Name = "OpConstant",
                OperandWidths = [2],
            },
            Opcode.OpPop => new Definition
            {
                Name = "OpPop",
                OperandWidths = [],
            },
            Opcode.OpAdd => new Definition
            {
                Name = "OpAdd",
                OperandWidths = [],
            },
            Opcode.OpSub => new Definition
            {
                Name = "OpSub",
                OperandWidths = [],
            },
            Opcode.OpMul => new Definition
            {
                Name = "OpMul",
                OperandWidths = [],
            },
            Opcode.OpDiv => new Definition
            {
                Name = "OpDiv",
                OperandWidths = [],
            },
            Opcode.OpTrue => new Definition
            {
                Name = "OpTrue",
                OperandWidths = [],
            },
            Opcode.OpFalse => new Definition
            {
                Name = "OpFalse",
                OperandWidths = [],
            },
            Opcode.OpEqual => new Definition
            {
                Name = "OpEqual",
                OperandWidths = [],
            },
            Opcode.OpNotEqual => new Definition
            {
                Name = "OpNotEqual",
                OperandWidths = [],
            },
            Opcode.OpGreaterThan => new Definition
            {
                Name = "OpGreaterThan",
                OperandWidths = [],
            },
            Opcode.OpMinus => new Definition
            {
                Name = "OpMinus",
                OperandWidths = [],
            },
            Opcode.OpBang => new Definition
            {
                Name = "OpBang",
                OperandWidths = [],
            },
            Opcode.OpJumpNotTruthy => new Definition
            {
                Name = "OpJumpNotTruthy",
                OperandWidths = [2],
            },
            Opcode.OpJump => new Definition
            {
                Name = "OpJump",
                OperandWidths = [2],
            },
            Opcode.OpNull => new Definition
            {
                Name = "OpNull",
                OperandWidths = [],
            },
            Opcode.OpSetGlobal => new Definition
            {
                Name = "OpSetGlobal",
                OperandWidths = [2],
            },
            Opcode.OpGetGlobal => new Definition
            {
                Name = "OpGetGlobal",
                OperandWidths = [2],
            },
            Opcode.OpArray => new Definition
            {
                Name = "OpArray",
                OperandWidths = [2],
            },
            Opcode.OpHash => new Definition
            {
                Name = "OpHash",
                OperandWidths = [2],
            },
            Opcode.OpIndex => new Definition
            {
                Name = "OpIndex",
                OperandWidths = [],
            },
            Opcode.OpCall => new Definition
            {
                Name = "OpCall",
                OperandWidths = [1],
            },
            Opcode.OpReturnValue => new Definition
            {
                Name = "OpReturnValue",
                OperandWidths = [],
            },
            Opcode.OpReturn => new Definition
            {
                Name = "OpReturn",
                OperandWidths = [],
            },
            Opcode.OpGetLocal => new Definition
            {
                Name = "OpGetLocal",
                OperandWidths = [1],
            },
            Opcode.OpSetLocal => new Definition
            {
                Name = "OpSetLocal",
                OperandWidths = [1],
            },
            Opcode.OpGetBuiltin => new Definition
            {
                Name = "OpGetBuiltin",
                OperandWidths = [1],
            },
            Opcode.OpClosure => new Definition
            {
                Name = "OpClosure",
                // first operand - constant index
                // second operand - "free variables" on stack
                OperandWidths = [2, 1],
            },
            Opcode.OpGetFree => new Definition
            {
                Name = "OpGetFree",
                OperandWidths = [1],
            },
            Opcode.OpCurrentClosure => new Definition
            {
                Name = "OpCurrentClosure",
                OperandWidths = [],
            },
            _ => throw new ArgumentException("Invalid opcode")
        };
    }

    public static Opcode BuildFromByte(byte value)
    {
        return value switch
        {
            0 => Opcode.OpConstant,
            1 => Opcode.OpPop,
            2 => Opcode.OpAdd,
            3 => Opcode.OpSub,
            4 => Opcode.OpMul,
            5 => Opcode.OpDiv,
            6 => Opcode.OpTrue,
            7 => Opcode.OpFalse,
            8 => Opcode.OpEqual,
            9 => Opcode.OpNotEqual,
            10 => Opcode.OpGreaterThan,
            11 => Opcode.OpMinus,
            12 => Opcode.OpBang,
            13 => Opcode.OpJumpNotTruthy,
            14 => Opcode.OpJump,
            15 => Opcode.OpNull,
            16 => Opcode.OpGetGlobal,
            17 => Opcode.OpSetGlobal,
            18 => Opcode.OpArray,
            19 => Opcode.OpHash,
            20 => Opcode.OpIndex,
            21 => Opcode.OpCall,
            22 => Opcode.OpReturnValue,
            23 => Opcode.OpReturn,
            24 => Opcode.OpGetLocal,
            25 => Opcode.OpSetLocal,
            26 => Opcode.OpGetBuiltin,
            27 => Opcode.OpClosure,
            28 => Opcode.OpGetFree,
            29 => Opcode.OpCurrentClosure,
            _ => throw new ArgumentException($"Invalid byte: {value}"),
        };
    }
}
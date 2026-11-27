namespace MonkeyLang.Compiler.Tests;

public sealed class MakeTests
{
    private static IEnumerable<TestCaseData> MakeTestCases()
    {
        yield return new TestCaseData(
            Opcode.OpConstant,
            new[] { 65534 },
            new byte[] { (byte)Opcode.OpConstant, 255, 254 }
        );

        yield return new TestCaseData(
            Opcode.OpAdd,
            Array.Empty<int>(),
            new byte[] { (byte)Opcode.OpAdd }
        );

        yield return new TestCaseData(
            Opcode.OpGetLocal,
            new[] { 255 },
            new byte[] { (byte)Opcode.OpGetLocal, 255 }
        );

        yield return new TestCaseData(
            Opcode.OpClosure,
            new[] { 65534, 255 },
            new byte[] { (byte)Opcode.OpClosure, 255, 254, 255 }
        );
    }

    [TestCaseSource(nameof(MakeTestCases))]
    public void MakeTest(Opcode opcode, int[] operands, byte[] expected)
    {
        byte[] actual = opcode.Make(operands);

        Assert.That(actual, Is.EqualTo(expected));
    }

    [Test]
    public void InstructionsStringTest()
    {
        byte[][] instructions = {
            Opcode.OpAdd.Make([]),
            Opcode.OpGetLocal.Make([1]),
            Opcode.OpConstant.Make([2]),
            Opcode.OpConstant.Make([65535]),
            Opcode.OpClosure.Make([65535, 255]),
        };

        Instructions concated = new Instructions(instructions.SelectMany((i) => i).ToList());

        var expected = "0000 OpAdd \n0001 OpGetLocal 1 \n0003 OpConstant 2 \n0006 OpConstant 65535 \n0009 OpClosure 65535 255 \n";
        Assert.That(expected, Is.EqualTo(concated.ToString()));
    }

    private static IEnumerable<TestCaseData> MakeReadOperandsTestCases()
    {
        yield return new TestCaseData(
            Opcode.OpConstant,
            new[] { 65535 },
            2
        );

        yield return new TestCaseData(
            Opcode.OpGetLocal,
            new[] { 255 },
           1
        );

        yield return new TestCaseData(
            Opcode.OpClosure,
            new[] { 65535, 255 },
            3
        );
    }

    [TestCaseSource(nameof(MakeReadOperandsTestCases))]
    public void TestReadOperands(Opcode opcode, int[] operands, int bytesRead)
    {
        var instruction = opcode.Make(operands);
        var def = opcode.GetDefinition();

        var (operandsRead, n) = def.ReadOperands(instruction[1..].ToList());

        Assert.That(n, Is.EqualTo(bytesRead), $"N wrong. want {bytesRead}, got: {n}");

        for (var i = 0; i < operands.Length; i++)
        {
            var operand = operands[i];
            Assert.That(operandsRead[i], Is.EqualTo(operand), $"Operands wrong. Want: {operandsRead[i]}, got: {operand}");
        }
    }
}

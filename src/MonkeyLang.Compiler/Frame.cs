using MonkeyLang.Compiler.Runtime;

namespace MonkeyLang.Compiler;

public sealed class Frame
{
    public ClosureValue Closure { get; }
    public int Ip { get; set; }
    public int BasePointer { get; }

    public byte[] Instructions => Closure.Func.Instructions;

    public Frame(ClosureValue fn, int basePointer)
    {
        Closure = fn;
        Ip = 0;
        BasePointer = basePointer;
    }
}
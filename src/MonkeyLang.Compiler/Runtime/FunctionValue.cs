using MonkeyLang.Core.Parsing.Ast;

namespace MonkeyLang.Compiler.Runtime;

public sealed record FunctionValue
{
    public required List<Identifier> Parameters { get; init; }
    public required BlockStatement Body { get; init; }
    public required Environment Env { get; init; }
}

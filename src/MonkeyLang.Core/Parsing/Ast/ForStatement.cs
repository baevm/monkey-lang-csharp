namespace MonkeyLang.Core.Parsing.Ast;

public sealed record ForStatement
{
    public required Statement Init { get; init; }
    public required Expression Test { get; init; }
    public required Expression Update { get; init; }
    public required BlockStatement Body { get; init; }

    public override string ToString() => $"for({Init};{Test};{Update}) \n {Body} \n";
}
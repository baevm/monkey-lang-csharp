using System.Reflection.Emit;
using MonkeyLang.Compiler.Runtime;
using MonkeyLang.Core.Lexing;
using MonkeyLang.Core.Parsing.Ast;

namespace MonkeyLang.Compiler;

public readonly struct EmittedInstruction
{
    public required Opcode Opcode { get; init; }
    public required int Position { get; init; }
}

public class Bytecode
{
    public required Instructions Instructions { get; init; }
    public required List<RuntimeValue> Constants { get; init; }
}

public class CompilationScope
{
    public required Instructions instructions { get; set; }
    public required EmittedInstruction? lastInstruction { get; set; }
    public required EmittedInstruction? prevInstruction { get; set; }
}

public class MonkeyCompiler
{
    /// <summary>
    /// Constant pool
    /// </summary>
    private List<RuntimeValue> _constants;
    public SymbolTable SymbolTable { get; private set; }

    private List<CompilationScope> _scopes { get; set; }
    public int ScopeIndex { get; private set; }

    public CompilationScope CurrentScope => _scopes[ScopeIndex];

    private Instructions _currentInstructions => CurrentScope.instructions;

    public MonkeyCompiler()
    {
        var mainScope = new CompilationScope
        {
            instructions = new Instructions(),
            lastInstruction = null,
            prevInstruction = null,
        };

        var symbolTable = new SymbolTable();
        symbolTable.DefineBuiltins();

        _constants = [];
        SymbolTable = symbolTable;
        _scopes = [mainScope];
        ScopeIndex = 0;
    }

    public MonkeyCompiler(SymbolTable symbolTable, List<RuntimeValue> constants) : this()
    {
        SymbolTable = symbolTable;
        _constants = constants;
    }

    public Result<CompilerError> Compile(Program program)
    {
        foreach (var stmt in program.Body)
        {
            var res = CompileStatement(stmt);

            if (res.IsErr())
            {
                return res;
            }
        }

        return new Success();
    }

    public Bytecode GetBytecode() => new()
    {
        Instructions = _currentInstructions,
        Constants = _constants,
    };

    internal int Emit(Opcode opcode, int[] operands)
    {
        var instruction = opcode.Make(operands);
        var position = AddInstruction(instruction);
        SetLastInstruction(opcode, position);

        return position;
    }

    private void SetLastInstruction(Opcode opcode, int position)
    {
        var prev = _scopes[ScopeIndex].lastInstruction;
        var last = new EmittedInstruction
        {
            Opcode = opcode,
            Position = position,
        };

        _scopes[ScopeIndex].prevInstruction = prev;
        _scopes[ScopeIndex].lastInstruction = last;
    }
    private int AddInstruction(byte[] instruction)
    {
        var posNewInstruction = _currentInstructions.Value.Count;

        _scopes[ScopeIndex].instructions.Value.AddRange(instruction);
        return posNewInstruction;
    }

    private int AddConstant(RuntimeValue val)
    {
        _constants.Add(val);
        return _constants.Count - 1;
    }

    private void RemoveLastPop()
    {
        var last = _scopes[ScopeIndex].lastInstruction;
        var prev = _scopes[ScopeIndex].prevInstruction;

        var lastPos = last?.Position ?? 0;

        var old = _currentInstructions.Value;
        var newIns = old[..lastPos];

        _scopes[ScopeIndex].instructions = new Instructions(newIns);
        _scopes[ScopeIndex].lastInstruction = prev;
    }

    private bool IsLastInstruction(Opcode opcode)
    {
        if (_currentInstructions.Value.Count == 0) return false;

        return _scopes[ScopeIndex].lastInstruction?.Opcode == opcode;
    }

    private void ChangeOperand(int opPosition, int operand)
    {
        var opcode = OpcodeExtensions.BuildFromByte(_currentInstructions.Value[opPosition]);

        var newInstruction = opcode.Make([operand]);
        ReplaceInstruction(opPosition, newInstruction);
    }

    private void ReplaceInstruction(int pos, byte[] newInstruction)
    {
        for (var i = 0; i < newInstruction.Length; i++)
        {
            _scopes[ScopeIndex].instructions.Value[pos + i] = newInstruction[i];
        }
    }

    internal void EnterScope()
    {
        var scope = new CompilationScope
        {
            instructions = new Instructions(),
            lastInstruction = null,
            prevInstruction = null,
        };

        _scopes.Add(scope);
        ScopeIndex += 1;
        SymbolTable = new SymbolTable(SymbolTable);
    }

    private Result<CompilerError> CompileStatement(Statement stmt)
    {
        return stmt switch
        {
            ExpressionStatement v => CompileExpressionStatement(v),
            LetStatement v => CompileLetStatement(v),
            ReturnStatement v => CompileReturnStatement(v),
            BlockStatement v => CompileBlockStatement(v),
            ForStatement v => CompileForStatement(v),
        };
    }

    private Result<CompilerError> CompileExpressionStatement(ExpressionStatement v)
    {
        if (v.Expression.HasValue)
        {
            var res = CompileExpression(v.Expression.Value);

            if (res.IsErr())
            {
                return res;
            }

            Emit(Opcode.OpPop, []);

            return new Success();
        }

        return new Err<CompilerError>(CompilerError.Unknown);
    }

    private Result<CompilerError> CompileExpression(Expression expr)
    {
        return expr switch
        {
            IntegerLiteral v => CompileIntegerLiteral(v),
            BooleanLiteral v => CompileBooleanLiteral(v),
            StringLiteral v => CompileStringLiteral(v),
            ArrayLiteral v => CompileArrayLiteral(v),
            CallExpression v => CompileCallExpression(v),
            IndexExpression v => CompileIndexExpression(v),
            Identifier v => CompileIdentifier(v),
            PrefixExpression v => CompilePrefixExpression(v),
            HashLiteral v => CompileHashLiteral(v),
            InfixExpression v => CompileInfixExpression(v),
            IfExpression v => CompileIfExpression(v),
            FunctionLiteral v => CompileFunctionLiteral(v),
        };
    }

    private Result<CompilerError> CompileFunctionLiteral(FunctionLiteral v)
    {
        EnterScope();

        if (v.Name != "")
        {
            SymbolTable.DefineFunctionName(v.Name);
        }

        foreach (var param in v.Parameters)
        {
            SymbolTable.Define(param.Value);
        }

        var res = CompileBlockStatement(v.Body);
        if (res.IsErr()) return res;

        if (IsLastInstruction(Opcode.OpPop))
        {
            ReplaceLastPopWithReturn();
        }

        if (!IsLastInstruction(Opcode.OpReturnValue))
        {
            Emit(Opcode.OpReturn, []);
        }

        var freeSymbols = SymbolTable.FreeSymbols;
        var numLocals = SymbolTable.NumDefinitions;
        var instructions = LeaveScope();

        foreach (var symbol in freeSymbols)
        {
            switch (symbol.Scope)
            {
                case SymbolScope.Global: Emit(Opcode.OpGetGlobal, [symbol.Index]); break;
                case SymbolScope.Local: Emit(Opcode.OpGetLocal, [symbol.Index]); break;
                case SymbolScope.Builtin: Emit(Opcode.OpGetBuiltin, [symbol.Index]); break;
                case SymbolScope.Free: Emit(Opcode.OpGetFree, [symbol.Index]); break;
                case SymbolScope.Function: Emit(Opcode.OpCurrentClosure, []); break;
            }
        }

        var compiledFn = new CompiledFunctionValue
        {
            Instructions = instructions.Value.ToArray(),
            NumLocals = numLocals,
            NumParameters = v.Parameters.Count,
        };

        var constant = AddConstant(compiledFn);
        Emit(Opcode.OpClosure, [constant, freeSymbols.Count]);

        return new Success();
    }

    internal Instructions LeaveScope()
    {
        var instructions = _currentInstructions;

        _scopes.RemoveAt(_scopes.Count - 1);
        ScopeIndex -= 1;

        SymbolTable = SymbolTable.Outer!;

        return instructions;
    }

    private void ReplaceLastPopWithReturn()
    {
        var lastPos = _scopes[ScopeIndex]?.lastInstruction?.Position ?? 0;

        ReplaceInstruction(lastPos, Opcode.OpReturnValue.Make([]));

        _scopes[ScopeIndex].lastInstruction = new EmittedInstruction
        {
            Opcode = Opcode.OpReturnValue,
            Position = lastPos,
        };
    }

    private Result<CompilerError> CompileIfExpression(IfExpression v)
    {
        var resExpr = CompileExpression(v.Condition);
        if (resExpr.IsErr()) return resExpr;

        var jumpNotTruthyPos = Emit(Opcode.OpJumpNotTruthy, [9999]);

        var resBlockStmt = CompileBlockStatement(v.Consequence);
        if (resBlockStmt.IsErr()) return resBlockStmt;

        if (IsLastInstruction(Opcode.OpPop))
        {
            RemoveLastPop();
        }

        var jumpPos = Emit(Opcode.OpJump, [9999]);

        var afterConseqPosition = _currentInstructions.Value.Count;
        ChangeOperand(jumpNotTruthyPos, afterConseqPosition);

        if (v.Alternative is BlockStatement alt)
        {
            var res = CompileBlockStatement(alt);
            if (res.IsErr()) return res;

            if (IsLastInstruction(Opcode.OpPop))
            {
                RemoveLastPop();
            }
        }
        else
        {
            Emit(Opcode.OpNull, []);
        }

        var afterAltPos = _currentInstructions.Value.Count;
        ChangeOperand(jumpPos, afterAltPos);

        return new Success();
    }

    private Result<CompilerError> CompileInfixExpression(InfixExpression v)
    {
        if (v.Operator is Kind.Lt)
        {
            var resRight = CompileExpression(v.Right);
            if (resRight.IsErr()) return resRight;

            var resLeft = CompileExpression(v.Left);
            if (resLeft.IsErr()) return resLeft;

            Emit(Opcode.OpGreaterThan, []);
            return new Success();
        }

        if (v.Operator is Kind.Assign)
        {
            if (v.Left is not Identifier ident) return new Err<CompilerError>(CompilerError.Unknown);

            var symbol = SymbolTable.Resolve(ident.Value);
            if (symbol is null) return new Err<CompilerError>(CompilerError.Unknown);

            var resRight = CompileExpression(v.Right);
            if (resRight.IsErr()) return resRight;

            if (symbol.Scope is SymbolScope.Global)
            {
                Emit(Opcode.OpSetGlobal, [symbol.Index]);
            }
            else if (symbol.Scope is SymbolScope.Local)
            {
                Emit(Opcode.OpSetLocal, [symbol.Index]);
            }
            else
            {
                return new Err<CompilerError>(CompilerError.Unknown);
            }

            return new Success();
        }

        var resExpr1 = CompileExpression(v.Left);
        if (resExpr1.IsErr()) return resExpr1;

        var resExpr2 = CompileExpression(v.Right);
        if (resExpr2.IsErr()) return resExpr2;

        switch (v.Operator)
        {
            case Kind.Plus: Emit(Opcode.OpAdd, []); break;
            case Kind.Minus: Emit(Opcode.OpSub, []); break;
            case Kind.Asterisk: Emit(Opcode.OpMul, []); break;
            case Kind.Slash: Emit(Opcode.OpDiv, []); break;
            case Kind.Gt: Emit(Opcode.OpGreaterThan, []); break;
            case Kind.Eq: Emit(Opcode.OpEqual, []); break;
            case Kind.NotEq: Emit(Opcode.OpNotEqual, []); break;
        }

        return new Success();
    }

    private Result<CompilerError> CompileHashLiteral(HashLiteral v)
    {
        var keys = v.Pairs.Select((k) => k.Key).ToArray();

        for (var i = 0; i < keys.Length; i++)
        {
            var resKey = CompileExpression(keys[i]);
            if (resKey.IsErr()) return resKey;

            var value = v.Pairs[i].Value;

            var resVal = CompileExpression(value);
            if (resVal.IsErr()) return resVal;
        }

        Emit(Opcode.OpHash, [v.Pairs.Count * 2]);

        return new Success();
    }

    private Result<CompilerError> CompileIdentifier(Identifier v)
    {
        var resolvedSymbol = SymbolTable.Resolve(v.Value);

        if (resolvedSymbol is not Symbol symbol) return new Err<CompilerError>(CompilerError.UndefinedVariable);

        switch (symbol.Scope)
        {
            case SymbolScope.Global: Emit(Opcode.OpGetGlobal, [symbol.Index]); break;
            case SymbolScope.Local: Emit(Opcode.OpGetLocal, [symbol.Index]); break;
            case SymbolScope.Builtin: Emit(Opcode.OpGetBuiltin, [symbol.Index]); break;
            case SymbolScope.Free: Emit(Opcode.OpGetFree, [symbol.Index]); break;
            case SymbolScope.Function: Emit(Opcode.OpCurrentClosure, []); break;
        }

        return new Success();
    }

    private Result<CompilerError> CompileIndexExpression(IndexExpression v)
    {
        var resLeft = CompileExpression(v.Left);
        if (resLeft.IsErr()) return resLeft;

        var resRight = CompileExpression(v.Index);
        if (resRight.IsErr()) return resLeft;

        Emit(Opcode.OpIndex, []);

        return new Success();
    }

    private Result<CompilerError> CompileCallExpression(CallExpression v)
    {
        var res = CompileExpression(v.Function);
        if (res.IsErr()) return res;

        foreach (var elem in v.Arguments)
        {
            var elemRes = CompileExpression(elem);
            if (elemRes.IsErr()) return elemRes;
        }

        Emit(Opcode.OpCall, [v.Arguments.Count]);
        return new Success();
    }

    private Result<CompilerError> CompileArrayLiteral(ArrayLiteral v)
    {
        foreach (var elem in v.Elements)
        {
            var res = CompileExpression(elem);
            if (res.IsErr()) return res;
        }

        Emit(Opcode.OpArray, [v.Elements.Count]);

        return new Success();
    }

    private Result<CompilerError> CompileStringLiteral(StringLiteral v)
    {
        var str = new StringValue
        {
            Value = v.Value,
        };
        var constant = AddConstant(str);
        Emit(Opcode.OpConstant, [constant]);

        return new Success();
    }

    private Result<CompilerError> CompileBooleanLiteral(BooleanLiteral v)
    {
        if (v.Value)
        {
            Emit(Opcode.OpTrue, []);
        }
        else
        {
            Emit(Opcode.OpFalse, []);
        }

        return new Success();
    }

    private Result<CompilerError> CompilePrefixExpression(PrefixExpression v)
    {
        var res = CompileExpression(v.Right);
        if (res.IsErr()) return res;

        switch (v.Operator)
        {
            case Kind.Bang: Emit(Opcode.OpBang, []); break;
            case Kind.Minus: Emit(Opcode.OpMinus, []); break;
            default:
                return new Err<CompilerError>(CompilerError.Unknown);
        }

        return new Success();
    }

    private Result<CompilerError> CompileIntegerLiteral(IntegerLiteral v)
    {
        var integer = new IntegerValue
        {
            Value = v.Value
        };

        var index = AddConstant(integer);
        Emit(Opcode.OpConstant, [index]);
        return new Success();
    }

    private Result<CompilerError> CompileForStatement(ForStatement v) => throw new NotImplementedException();

    private Result<CompilerError> CompileBlockStatement(BlockStatement v)
    {
        foreach (var stmt in v.Statements)
        {
            var res = CompileStatement(stmt);

            if (res.IsErr()) return res;
        }

        return new Success();
    }

    private Result<CompilerError> CompileReturnStatement(ReturnStatement v)
    {
        if (v.ReturnValue.HasValue)
        {
            var res = CompileExpression(v.ReturnValue.Value);

            if (res.IsErr())
            {
                return res;
            }

            Emit(Opcode.OpReturnValue, []);
        }
        else
        {
            Emit(Opcode.OpReturn, []);
        }

        return new Success();
    }

    private Result<CompilerError> CompileLetStatement(LetStatement v)
    {
        if (!v.Value.HasValue) return new Err<CompilerError>(CompilerError.Unknown);

        var letVal = v.Value.Value;
        var symbol = SymbolTable.Define(v.Name.Value);

        var res = CompileExpression(letVal);

        if (res.IsErr()) return res;

        if (symbol.IsGlobalScope)
        {
            Emit(Opcode.OpSetGlobal, [symbol.Index]);
        }
        else
        {
            Emit(Opcode.OpSetLocal, [symbol.Index]);
        }

        return new Success();
    }
}

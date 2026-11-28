using System.Buffers.Binary;
using MonkeyLang.Compiler.Runtime;

namespace MonkeyLang.Compiler;

public class VM
{
    private const int STACK_SIZE = 2048;
    private const int MAX_FRAMES = 1024;
    public const int GLOBALS_SIZE = 65536;

    private List<RuntimeValue> _constants;
    private List<RuntimeValue> _stack;

    /// <summary>
    /// Stack Pointer
    /// </summary>
    private int _sp;
    public List<RuntimeValue> Globals { get; }
    private readonly Frame[] _frames = new Frame[MAX_FRAMES];
    private int _frameIndex;

    private ref Frame _currentFrame => ref _frames[_frameIndex - 1];
    private int _currentFrameBasePointer => _currentFrame.BasePointer;

    public RuntimeValue? GetRunResult => _sp >= 0 && _sp < _stack.Count ? _stack[_sp] : (RuntimeValue?)null;

    private static readonly Result<VMError> SuccessResult = new Success();
    private static readonly RuntimeValue TrueValue = new BooleanValue { Value = true };
    private static readonly RuntimeValue FalseValue = new BooleanValue { Value = false };

    public VM(Bytecode bytecode)
    {
        var mainFunc = new CompiledFunctionValue
        {
            Instructions = bytecode.Instructions.Value.ToArray(),
            NumLocals = 0,
            NumParameters = 0,
        };

        var mainClosure = new ClosureValue
        {
            Free = [],
            Func = mainFunc,
        };

        var mainFrame = new Frame(mainClosure, 0);
        _frames[0] = mainFrame;
        _frameIndex = 1;

        RuntimeValue nullValue = new NullValue();

        List<RuntimeValue> globals = Enumerable.Repeat(nullValue, STACK_SIZE).ToList();
        List<RuntimeValue> stack = Enumerable.Repeat(nullValue, GLOBALS_SIZE).ToList();

        _constants = bytecode.Constants;
        _stack = stack;
        _sp = 0;
        Globals = globals;
    }

    public VM(Bytecode bytecode, List<RuntimeValue> globals) : this(bytecode)
    {
        Globals = globals;
    }

    public Result<VMError> Run()
    {
        int i;
        byte[] ins;
        Opcode? opcode;

        while (_currentFrame.Ip < _currentFrame.Instructions.Length)
        {
            i = _currentFrame.Ip;
            ins = _currentFrame.Instructions;
            opcode = OpcodeExtensions.BuildFromByte(ins[i]);

            if (opcode is null)
            {
                UpdateFramePointer(1);
                continue;
            }

            switch (opcode)
            {
                case Opcode.OpConstant:
                {
                    var constIndex = BinaryPrimitives.ReadUInt16BigEndian(ins.AsSpan()[(i + 1)..(i + 3)]);
                    UpdateFramePointer(3);

                    var constant = _constants[constIndex];
                    var resConstant = Push(constant);
                    if (resConstant.IsErr()) return resConstant;
                    break;
                }
                case Opcode.OpAdd:
                case Opcode.OpSub:
                case Opcode.OpMul:
                case Opcode.OpDiv:
                {
                    var right = Pop();
                    var left = Pop();

                    switch (left.Value, right.Value)
                    {
                        case (IntegerValue l, IntegerValue r):
                        {
                            var leftVal = l.Value;
                            var rightVal = r.Value;

                            int res = opcode switch
                            {
                                Opcode.OpAdd => leftVal + rightVal,
                                Opcode.OpSub => leftVal - rightVal,
                                Opcode.OpMul => leftVal * rightVal,
                                Opcode.OpDiv => leftVal / rightVal,
                                _ => throw new ArgumentException("unreachable"),
                            };

                            var pushRes = Push(new IntegerValue { Value = res });
                            if (pushRes.IsErr()) return pushRes;
                            break;
                        }
                        case (StringValue l, StringValue r):
                        {
                            var newStr = l.Value + r.Value;
                            var pushRes = Push(new StringValue { Value = newStr });
                            if (pushRes.IsErr()) return pushRes;
                            break;
                        }
                        default:
                            return new Err<VMError>(VMError.InvalidType);
                    }

                    UpdateFramePointer(1);

                    break;
                }
                case Opcode.OpPop:
                {
                    Pop();
                    UpdateFramePointer(1);
                    break;
                }
                case Opcode.OpTrue:
                case Opcode.OpFalse:
                {
                    var pushRes = Push(new BooleanValue { Value = opcode is Opcode.OpTrue });
                    if (pushRes.IsErr()) return pushRes;
                    UpdateFramePointer(1);
                    break;
                }
                case Opcode.OpEqual:
                case Opcode.OpNotEqual:
                case Opcode.OpGreaterThan:
                {
                    var res = ExecuteComparison(opcode);
                    if (res.IsErr()) return res;
                    UpdateFramePointer(1);
                    break;
                }
                case Opcode.OpMinus:
                {
                    var res = ExecuteMinusOperator();
                    if (res.IsErr()) return res;
                    UpdateFramePointer(1);
                    break;
                }
                case Opcode.OpBang:
                {
                    var res = ExecuteBangOperator();
                    if (res.IsErr()) return res;
                    UpdateFramePointer(1);
                    break;
                }
                case Opcode.OpJumpNotTruthy:
                {
                    var pos = BinaryPrimitives.ReadUInt16BigEndian(ins.AsSpan()[(i + 1)..(i + 3)]);
                    UpdateFramePointer(3);

                    var cond = Pop();

                    if (!IsTruthy(cond))
                    {
                        SetFramePointer(pos);
                    }
                    break;
                }
                case Opcode.OpJump:
                {
                    var pos = BinaryPrimitives.ReadUInt16BigEndian(ins.AsSpan()[(i + 1)..(i + 3)]);
                    SetFramePointer(pos);
                    break;
                }
                case Opcode.OpNull:
                {
                    var res = Push(new NullValue());
                    if (res.IsErr()) return res;
                    UpdateFramePointer(1);
                    break;
                }
                case Opcode.OpSetGlobal:
                {
                    var globalIdx = BinaryPrimitives.ReadUInt16BigEndian(ins.AsSpan()[(i + 1)..(i + 3)]);
                    UpdateFramePointer(3);

                    var value = Pop();
                    Globals[globalIdx] = value;
                    var res = Push(value);
                    if (res.IsErr()) return res;
                    break;
                }
                case Opcode.OpGetGlobal:
                {
                    var globalIdx = BinaryPrimitives.ReadUInt16BigEndian(ins.AsSpan()[(i + 1)..(i + 3)]);
                    UpdateFramePointer(3);

                    var obj = Globals[globalIdx];
                    var res = Push(obj);
                    if (res.IsErr()) return res;
                    break;
                }
                case Opcode.OpArray:
                {
                    var numElements = BinaryPrimitives.ReadUInt16BigEndian(ins.AsSpan()[(i + 1)..(i + 3)]);
                    UpdateFramePointer(3);

                    var arr = BuildArray(_sp - numElements, _sp);
                    _sp -= numElements;

                    var res = Push(arr);
                    if (res.IsErr()) return res;
                    break;
                }
                case Opcode.OpHash:
                {
                    var numElements = BinaryPrimitives.ReadUInt16BigEndian(ins.AsSpan()[(i + 1)..(i + 3)]);
                    UpdateFramePointer(3);

                    var hash = BuildHash(_sp - numElements, _sp);
                    if (hash.Value is VMError vMError) return new Err<VMError>(vMError);

                    _sp -= numElements;

                    var res = Push(hash.Unwrap());
                    if (res.IsErr()) return res;
                    break;
                }
                case Opcode.OpIndex:
                {
                    var index = Pop();
                    var left = Pop();

                    var res = ExecuteIndexExpression(left, index);
                    if (res.IsErr()) return res;

                    UpdateFramePointer(1);
                    break;
                }
                case Opcode.OpCall:
                {
                    byte numArgs = ins[i + 1];
                    UpdateFramePointer(2);

                    var res = ExecuteCall(numArgs);
                    if (res.IsErr()) return res;
                    break;
                }
                case Opcode.OpReturn:
                {
                    var frame = PopFrame();
                    _sp = frame.BasePointer - 1;

                    var res = Push(new NullValue());
                    if (res.IsErr()) return res;
                    break;
                }
                case Opcode.OpReturnValue:
                {
                    var returnVal = Pop();
                    var frame = PopFrame();
                    _sp = frame.BasePointer - 1;

                    var res = Push(returnVal);
                    if (res.IsErr()) return res;
                    break;
                }
                case Opcode.OpSetLocal:
                {
                    byte localIndex = ins[i + 1];
                    UpdateFramePointer(2);

                    var bp = _currentFrameBasePointer;
                    _stack[bp + localIndex] = Pop();
                    break;
                }
                case Opcode.OpGetLocal:
                {
                    byte localIndex = ins[i + 1];
                    UpdateFramePointer(2);

                    var bp = _currentFrameBasePointer;
                    var obj = _stack[bp + localIndex];

                    var res = Push(obj);
                    if (res.IsErr()) return res;
                    break;
                }
                case Opcode.OpGetBuiltin:
                {
                    byte builtinIndex = ins[i + 1];
                    UpdateFramePointer(2);

                    var builtinName = SymbolTable.GetBuiltin(builtinIndex);

                    if (builtinName is null) return new Err<VMError>(VMError.CallingNonFunction);

                    var builtin = BuiltinValue.GetByIdentifier(builtinName);

                    if (builtin is null) return new Err<VMError>(VMError.CallingNonFunction);

                    var res = Push(builtin);
                    if (res.IsErr()) return res;
                    break;
                }
                case Opcode.OpClosure:
                {
                    var constIndex = BinaryPrimitives.ReadUInt16BigEndian(ins.AsSpan()[(i + 1)..(i + 3)]);
                    byte numFree = ins[i + 3];

                    UpdateFramePointer(4);

                    var res = PushClosure(constIndex, numFree);
                    if (res.IsErr()) return res;
                    break;
                }
                case Opcode.OpGetFree:
                {
                    byte freeIndex = ins[i + 1];
                    UpdateFramePointer(2);

                    var currentClosure = _currentFrame.Closure;
                    var res = Push(currentClosure.Free[freeIndex]);
                    if (res.IsErr()) return res;
                    break;
                }
                case Opcode.OpCurrentClosure:
                {
                    var currentClosure = _currentFrame.Closure;
                    var res = Push(currentClosure);
                    if (res.IsErr()) return res;
                    UpdateFramePointer(1);
                    break;
                }
            }
        }

        return SuccessResult;
    }

    private Result<VMError> ExecuteCall(byte numArgs)
    {
        var callee = _stack[_sp - 1 - numArgs];

        return callee switch
        {
            ClosureValue closureVal => CallClosure(closureVal, numArgs),
            BuiltinValue builtinVal => CallBuiltinFunction(builtinVal, numArgs),
            _ => new Err<VMError>(VMError.CallingNonFunction),
        };
    }

    private Result<VMError> ExecuteIndexExpression(RuntimeValue left, RuntimeValue index)
    {
        return (left, index) switch
        {
            (ArrayValue arrayValue, IntegerValue intIndex) => ExecuteArrayIndex(arrayValue, intIndex),
            (HashObjectValue hashObjectValue, _) => ExecuteHashIndex(hashObjectValue, index),
            _ => new Err<VMError>(VMError.UnsupportedIndexOperator),
        };
    }

    private Result<VMError> ExecuteHashIndex(HashObjectValue hashObjectValue, RuntimeValue index)
    {
        var indexHash = index.GetHashKey();
        if (!indexHash.HasValue) return new Err<VMError>(VMError.UnusableAsHashKey);

        var isFound = hashObjectValue.Pairs.TryGetValue(indexHash.Value, out var pair);
        if (!isFound) return Push(new NullValue());

        return Push(pair.Value);
    }

    private Result<VMError> ExecuteArrayIndex(ArrayValue arrayValue, IntegerValue intIndex)
    {
        var i = intIndex.Value;

        if (arrayValue.Elements.Length < 1) return Push(new NullValue());

        var max = arrayValue.Elements.Length - 1;

        if (i < 0 || i > max) return Push(new NullValue());

        return Push(arrayValue.Elements[i]);
    }

    private Result<RuntimeValue, VMError> BuildHash(int start, int end)
    {
        var hashedPairs = new Dictionary<HashKey, HashPair>();

        for (var i = start; i < end; i += 2)
        {
            var key = _stack[i];
            var val = _stack[i + 1];

            var pair = new HashPair
            {
                Key = key,
                Value = val,
            };

            var hashKey = key.GetHashKey();
            if (!hashKey.HasValue) return new Err<VMError>(VMError.UnusableAsHashKey);

            hashedPairs.Add(hashKey.Value, pair);
        }

        return new Ok<RuntimeValue>(new HashObjectValue
        {
            Pairs = hashedPairs,
        });
    }

    private RuntimeValue BuildArray(int start, int end)
    {
        var elements = new List<RuntimeValue>(end - start);

        for (var i = start; i < end; i++)
        {
            elements.Add(_stack[i]);
        }

        return new ArrayValue
        {
            Elements = elements.ToArray(),
        };
    }

    private Result<VMError> ExecuteMinusOperator()
    {
        var operand = Pop();

        if (operand is not IntegerValue integerValue)
        {
            return new Err<VMError>(VMError.InvalidType);
        }

        return Push(new IntegerValue { Value = -integerValue.Value });
    }

    private Result<VMError> ExecuteComparison(Opcode? opcode)
    {
        var right = Pop();
        var left = Pop();

        if (right is IntegerValue rightInt && left is IntegerValue leftInt)
        {
            return ExecuteIntegerComparison(opcode, leftInt, rightInt);
        }

        if (right is BooleanValue rightBool && left is BooleanValue leftBool)
        {
            return opcode switch
            {
                Opcode.OpEqual => Push(NativeBooleanToBooleanObject(rightBool.Value == leftBool.Value)),
                Opcode.OpNotEqual => Push(NativeBooleanToBooleanObject(rightBool.Value != leftBool.Value)),
                // Opcode.OpGreaterThan => Push(NativeBooleanToBooleanObject(rightBool.Value > leftBool.Value)),
                _ => new Err<VMError>(VMError.UnknownOperator),
            };
        }

        return SuccessResult;
    }

    private static RuntimeValue NativeBooleanToBooleanObject(bool v) => v ? TrueValue : FalseValue;

    private Result<VMError> ExecuteIntegerComparison(Opcode? opcode, IntegerValue leftInt, IntegerValue rightInt)
    {
        return opcode switch
        {
            Opcode.OpEqual => Push(NativeBooleanToBooleanObject(rightInt.Value == leftInt.Value)),
            Opcode.OpNotEqual => Push(NativeBooleanToBooleanObject(rightInt.Value != leftInt.Value)),
            Opcode.OpGreaterThan => Push(NativeBooleanToBooleanObject(leftInt.Value > rightInt.Value)),
            _ => new Err<VMError>(VMError.UnknownOperator),
        };
    }

    private void UpdateFramePointer(int toAdd)
    {
        _frames[_frameIndex - 1].Ip += toAdd;
    }

    private void SetFramePointer(int offset)
    {
        _frames[_frameIndex - 1].Ip = offset;
    }

    private Result<VMError> Push(RuntimeValue val)
    {
        if (_sp >= STACK_SIZE) return new Err<VMError>(VMError.StackOverflow);

        _stack[_sp] = val;
        _sp += 1;

        return SuccessResult;
    }

    private RuntimeValue Pop()
    {
        _sp -= 1;
        return _stack[_sp];
    }

    private void PushFrame(Frame frame)
    {
        _frames[_frameIndex] = frame;
        _frameIndex++;
    }

    private Frame PopFrame()
    {
        _frameIndex -= 1;
        return _frames[_frameIndex];
    }

    private static bool IsTruthy(RuntimeValue runtimeValue)
    {
        if (runtimeValue is BooleanValue booleanValue) return booleanValue.Value;
        if (runtimeValue is NullValue) return false;
        return true;
    }

    private Result<VMError> ExecuteBangOperator()
    {
        var operand = Pop();

        if (operand is BooleanValue booleanValue)
        {
            if (booleanValue.Value)
            {
                return Push(new BooleanValue { Value = false });
            }
            else
            {
                return Push(new BooleanValue { Value = true });
            }
        }
        else if (operand is NullValue)
        {
            return Push(new BooleanValue { Value = true });
        }
        else
        {
            return Push(new BooleanValue { Value = false });
        }
    }

    private Result<VMError> CallClosure(ClosureValue closure, int numArgs)
    {
        if (closure.Func.NumParameters != numArgs) return new Err<VMError>(VMError.WrongNumberOfArgs);
        if (_frameIndex >= _frames.Length) return new Err<VMError>(VMError.StackOverflow);

        var basePointer = _sp - numArgs;
        _frames[_frameIndex++] = new Frame(closure, basePointer);
        _sp = basePointer + closure.Func.NumLocals;

        return SuccessResult;
    }

    private Result<VMError> CallBuiltinFunction(BuiltinValue builtinVal, byte numArgs)
    {
        var args = _stack[(_sp - numArgs).._sp].ToArray();

        var res = builtinVal.Func(args);
        _sp = _sp - numArgs - 1;

        if (res is NullValue nullValue)
        {
            return Push(nullValue);
        }

        return Push(res);
    }

    private Result<VMError> PushClosure(int constIndex, int numFree)
    {
        var constant = _constants[constIndex];

        if (constant is not CompiledFunctionValue compiledFn) return new Err<VMError>(VMError.InvalidType);

        var free = new List<RuntimeValue>(numFree);

        for (var i = 0; i < free.Capacity; i++)
        {
            free.Add(_stack[_sp - numFree + i]);
        }

        _sp = _sp - numFree;

        var closure = new ClosureValue
        {
            Free = free.ToArray(),
            Func = compiledFn,
        };

        return Push(closure);
    }

}

namespace MonkeyLang.Compiler;

public union Result<T, E>(Ok<T>, Err<E>)
{
    public T Unwrap() => Value switch
    {
        Ok<T> ok => ok.Value,
        Err<E> => throw new InvalidOperationException(
            "Called Unwrap() on an Err result"
        )
    };
};

public union Result<E>(Success, Err<E>);

public sealed record Ok<T>(T Value);
public sealed record Err<E>(E Error);
public readonly record struct Success;

public static class ResultExtensions
{
    public static bool IsErr<T, E>(this Result<T, E> result)
    {
        return result.Value is Err<E>;
    }

    public static bool IsOk<T, E>(this Result<T, E> result)
    {
        return result.Value is Ok<T>;
    }

    public static bool IsErr<E>(this Result<E> result)
    {
        return result.Value is Err<E>;
    }

    public static bool IsOk<E>(this Result<E> result)
    {
        return result.Value is Ok<Success>;
    }
}
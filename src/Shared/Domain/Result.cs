namespace EduAllocate.Shared.Domain;

/// <summary>Outcome of an operation that can fail in an expected way.</summary>
public sealed class Result<T, TError>
{
    private readonly bool _isSuccess;
    private readonly T? _value;
    private readonly TError? _error;

    private Result(bool isSuccess, T? value, TError? error) => (_isSuccess, _value, _error) = (isSuccess, value, error);

    public static Result<T, TError> Success(T value) => new(true, value, default);
    public static Result<T, TError> Failure(TError error) => new(false, default, error);

    public TResult Match<TResult>(Func<T, TResult> success, Func<TError, TResult> failure) =>
        _isSuccess ? success(_value!) : failure(_error!);

    public Result<TOut, TError> Map<TOut>(Func<T, TOut> map) =>
        Match(v => Result<TOut, TError>.Success(map(v)), Result<TOut, TError>.Failure);

    /// <summary>Turns a single error into a list, so that several results can be combined.</summary>
    public Result<T, IReadOnlyList<TOut>> ToErrorList<TOut>(Func<TError, TOut> map) =>
        Match(Result<T, IReadOnlyList<TOut>>.Success, e => Result<T, IReadOnlyList<TOut>>.Failure([map(e)]));
}

/// <summary>Combines independent results and keeps all their errors.</summary>
public static class Result
{
    public static Result<TOut, IReadOnlyList<TError>> Combine<T1, T2, TError, TOut>(
        Result<T1, IReadOnlyList<TError>> first,
        Result<T2, IReadOnlyList<TError>> second,
        Func<T1, T2, TOut> combine) =>
        first.Match(
            a => second.Match(
                b => Result<TOut, IReadOnlyList<TError>>.Success(combine(a, b)),
                Result<TOut, IReadOnlyList<TError>>.Failure),
            firstErrors => Result<TOut, IReadOnlyList<TError>>.Failure(
                second.Match(_ => firstErrors, secondErrors => [.. firstErrors, .. secondErrors])));

    public static Result<TOut, IReadOnlyList<TError>> Combine<T1, T2, T3, TError, TOut>(
        Result<T1, IReadOnlyList<TError>> first,
        Result<T2, IReadOnlyList<TError>> second,
        Result<T3, IReadOnlyList<TError>> third,
        Func<T1, T2, T3, TOut> combine) =>
        Combine(Combine(first, second, (a, b) => (a, b)), third, (ab, c) => combine(ab.a, ab.b, c));
}

namespace TaskManagement.Domain.Common;

/// <summary>Represents the outcome of an operation without a return value.</summary>
public class Result
{
    public bool IsSuccess { get; protected init; }
    public string? Error { get; protected init; }
    public ResultErrorType ErrorType { get; protected init; }

    protected Result() { }

    public static Result Success() =>
        new() { IsSuccess = true };

    public static Result Failure(string error, ResultErrorType errorType = ResultErrorType.General) =>
        new() { IsSuccess = false, Error = error, ErrorType = errorType };
}

/// <summary>Represents the outcome of an operation with a return value of type <typeparamref name="T"/>.</summary>
public sealed class Result<T> : Result
{
    public T? Value { get; private init; }

    private Result() { }

    public static Result<T> Success(T value) =>
        new() { IsSuccess = true, Value = value };

    public new static Result<T> Failure(string error, ResultErrorType errorType = ResultErrorType.General) =>
        new() { IsSuccess = false, Error = error, ErrorType = errorType };
}

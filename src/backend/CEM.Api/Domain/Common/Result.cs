using System.Diagnostics.CodeAnalysis;

namespace CEM.Api.Domain.Common;

public sealed class Result<T>
{
    private Result(T? value, Error? error, bool isSuccess)
    {
        Value = value;
        Error = error;
        IsSuccess = isSuccess;
    }

    public T? Value { get; }

    public Error? Error { get; }

    [MemberNotNullWhen(true, nameof(Value))]
    [MemberNotNullWhen(false, nameof(Error))]
    public bool IsSuccess { get; }

    [MemberNotNullWhen(false, nameof(Value))]
    [MemberNotNullWhen(true, nameof(Error))]
    public bool IsFailure => !IsSuccess;

    public static Result<T> Success(T value)
        => new(value, null, true);

    public static Result<T> Failure(Error error)
        => new(default, error, false);
    
    public static implicit operator Result<T>(Error error)
        => Failure(error);
}

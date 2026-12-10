namespace CEM.Api.Domain.Common;

public enum ErrorType
{
    Validation,
    Conflict,
    NotFound,
    Failure
}

public sealed record Error(
    string Code,
    string Description,
    ErrorType Type = ErrorType.Failure);

using CEM.Api.Domain.Common;

namespace CEM.Api.ErrorHandling;

public static class ErrorHttpExtensions
{
    public static IResult ToHttpResult(this Error error)
    {
        var (statusCode, title) = error.Type switch
        {
            ErrorType.Validation => (StatusCodes.Status400BadRequest, "Bad Request"),
            ErrorType.Conflict => (StatusCodes.Status409Conflict, "Conflict"),
            ErrorType.NotFound => (StatusCodes.Status404NotFound, "Not Found"),
            _ => (StatusCodes.Status500InternalServerError, "Internal Server Error")
        };

        return Results.Problem(
            statusCode: statusCode,
            title: title,
            detail: error.Description);
    }
}

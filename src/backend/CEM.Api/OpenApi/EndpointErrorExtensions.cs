using System.Text.Json.Nodes;
using CEM.Api.Domain.Common;

namespace CEM.Api.OpenApi;

public sealed record ErrorResponse(
    string Title,
    int Status,
    string? Detail = null,
    string? TraceId = null,
    Dictionary<string, string[]>? Errors = null);

public static class EndpointErrorExtensions
{
    public static RouteHandlerBuilder ProducesError(
        this RouteHandlerBuilder builder,
        int statusCode,
        Error error)
    {
        return builder
            .Produces<ErrorResponse>(statusCode)
            .AddOpenApiOperationTransformer((operation, _, _) =>
            {
                var key = statusCode.ToString();

                if (operation.Responses?.TryGetValue(key, out var response) == true &&
                    response.Content?.TryGetValue("application/json", out var mediaType) == true)
                {
                    mediaType.Example = statusCode == StatusCodes.Status400BadRequest
                        ? ValidationProblemExample(statusCode, error)
                        : ProblemExample(statusCode, error);
                }

                return Task.CompletedTask;
            });
    }

    private static JsonObject ValidationProblemExample(int statusCode, Error error)
    {
        return new JsonObject
        {
            ["title"] = "One or more validation errors occurred.",
            ["status"] = statusCode,
            ["errors"] = new JsonObject
            {
                ["Name"] = new JsonArray(error.Description)
            },
            ["traceId"] = TraceIdExample
        };
    }

    private static JsonObject ProblemExample(int statusCode, Error error)
    {
        return new JsonObject
        {
            ["title"] = statusCode switch
            {
                StatusCodes.Status400BadRequest => "Bad Request",
                StatusCodes.Status409Conflict => "Conflict",
                StatusCodes.Status404NotFound => "Not Found",
                _ => "Internal Server Error"
            },
            ["status"] = statusCode,
            ["detail"] = error.Description,
            ["traceId"] = TraceIdExample
        };
    }

    private const string TraceIdExample = "0HN7G8R2V6QJ3:00000002";
}

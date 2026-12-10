using System.Text.Json.Nodes;
using CEM.Api.Domain.Common;

namespace CEM.Api.OpenApi;

public sealed record ErrorResponse(
    string Title,
    int Status,
    string Code);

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
                    mediaType.Example = new JsonObject
                    {
                        ["title"] = error.Description,
                        ["status"] = statusCode,
                        ["code"] = error.Code
                    };
                }

                return Task.CompletedTask;
            });
    }
}

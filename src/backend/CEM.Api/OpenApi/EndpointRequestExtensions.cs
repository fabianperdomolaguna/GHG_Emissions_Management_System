using System.Text.Json;
using Microsoft.AspNetCore.Http.Json;

namespace CEM.Api.OpenApi;

public static class EndpointRequestExtensions
{
    private static readonly JsonSerializerOptions DefaultCamelCaseOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public static RouteHandlerBuilder ProducesRequestExample<T>(
        this RouteHandlerBuilder builder,
        T example)
    {
        return builder.AddOpenApiOperationTransformer((operation, context, _) =>
        {
            if (operation.RequestBody?.Content?.TryGetValue("application/json", out var mediaType) == true)
            {
                var serializerOptions = context.ApplicationServices
                    .GetService<Microsoft.Extensions.Options.IOptions<JsonOptions>>()?
                    .Value.SerializerOptions ?? DefaultCamelCaseOptions;

                mediaType.Example = JsonSerializer.SerializeToNode(example, serializerOptions);
            }

            return Task.CompletedTask;
        });
    }
}

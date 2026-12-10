using System.Text.Json;
using Microsoft.AspNetCore.Http.Json;

namespace CEM.Api.OpenApi;

public static class EndpointExampleExtensions
{
    private static readonly JsonSerializerOptions DefaultCamelCaseOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public static RouteHandlerBuilder ProducesExample<T>(
        this RouteHandlerBuilder builder,
        int statusCode,
        T example)
    {
        return builder.AddOpenApiOperationTransformer((operation, context, _) =>
        {
            var key = statusCode.ToString();

            if (operation.Responses?.TryGetValue(key, out var response) == true &&
                response.Content?.TryGetValue("application/json", out var mediaType) == true)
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

using Scalar.AspNetCore;

namespace CEM.Api.Configuration;

public static class OpenApiConfiguration
{
    public static IServiceCollection AddApiDocumentation(this IServiceCollection services)
    {
        services.AddOpenApi();
        return services;
    }

    public static WebApplication MapApiDocumentation(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
        {
            return app;
        }

        app.MapOpenApi();

        app.MapScalarApiReference(options =>
        {
            options
                .WithTitle("Carbon Emissions Management API")
                .WithClassicLayout()
                .ExpandAllTags()
                .SortTagsAlphabetically();
        });

        return app;
    }
}
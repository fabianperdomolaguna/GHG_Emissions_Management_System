using Scalar.AspNetCore;

namespace CEM.Api.OpenApi;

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
                .WithTitle("CEM API - Documentation")
                .WithDefaultHttpClient(ScalarTarget.JavaScript, ScalarClient.Fetch)
                .ExpandAllTags()
                .AddHeaderContent("""
                    <style>
                        .response-card .tab:nth-child(1) {
                            color: #16a34a !important;
                            background-color: #dcfce7 !important;
                            padding: 4px 8px !important;
                            border-radius: 4px;
                        }

                        .response-card .tab:nth-child(n+2) {
                            color: #dc2626 !important;
                            background-color: #fee2e2 !important;
                            padding: 4px 8px !important;
                            border-radius: 4px;
                        }
                    </style>
                    """);
        });

        return app;
    }
}

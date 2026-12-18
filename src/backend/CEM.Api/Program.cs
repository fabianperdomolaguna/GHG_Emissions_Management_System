using Carter;
using CEM.Api.Configuration;
using CEM.Api.ErrorHandling;
using CEM.Api.Extensions;
using CEM.Api.OpenApi;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApiDocumentation();

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Info = new OpenApiInfo
        {
            Title = "Carbon Emissions Management API - Documentation",
            Version = "v1",
            Description = "The Carbon Emissions Management API lets you record emission activities, calculate GHG emissions for defined source emissions, and retrieve data records and emission reports. It is designed for server-side use and supports monthly reporting."
        };
        return Task.CompletedTask;
    });
});

builder.Services.AddApiExceptionHandling();
builder.Services.AddDatabase(builder.Configuration);
builder.Services.AddFrontendCors(builder.Configuration);
builder.Services.AddCarter();
builder.Services.AddHandlersAndValidatorsFromAssemblyContaining(typeof(Program));

var app = builder.Build();

app.UseCors(CorsConfiguration.FrontendPolicy);

app.UseExceptionHandler();

app.MapApiDocumentation();

app.MapCarter();

app.Run();

public partial class Program;

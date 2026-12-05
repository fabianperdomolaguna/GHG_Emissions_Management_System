using Microsoft.AspNetCore.Diagnostics;
using System.Diagnostics;

namespace CEM.Api.Configuration;

public static class ExceptionHandlingConfiguration
{
    public static IServiceCollection AddApiExceptionHandling(
        this IServiceCollection services)
    {
        services.AddExceptionHandler<ApiExceptionHandler>();

        services.AddProblemDetails();

        return services;
    }
}

public sealed class ApiExceptionHandler
    : IExceptionHandler
{
    private readonly ILogger<ApiExceptionHandler> _logger;

    public ApiExceptionHandler(ILogger<ApiExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var statusCode = exception is BadHttpRequestException badRequest
            ? badRequest.StatusCode
            : StatusCodes.Status500InternalServerError;

        httpContext.Response.Clear();
        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(
            new
            {
                status = statusCode,
                title = TitleFor(statusCode),
                traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier
            },
            cancellationToken);

        return true;
    }

    private static string TitleFor(int statusCode)
    {
        return statusCode == StatusCodes.Status500InternalServerError
            ? "An unexpected error occurred."
            : "The request is invalid.";
    }
}
using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace CEM.Api.ErrorHandling;

public sealed class ApiExceptionHandler(
    ILogger<ApiExceptionHandler> logger,
    IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var statusCode = exception is BadHttpRequestException badRequest
            ? badRequest.StatusCode
            : StatusCodes.Status500InternalServerError;

        var isServerError =
            statusCode >= StatusCodes.Status500InternalServerError;

        logger.Log(
            isServerError ? LogLevel.Error : LogLevel.Warning,
            exception,
            "Request failed while processing {Method} {Path} (trace {TraceId}).",
            httpContext.Request.Method,
            httpContext.Request.Path,
            Activity.Current?.Id ?? httpContext.TraceIdentifier);

        httpContext.Response.StatusCode = statusCode;

        return await problemDetailsService.TryWriteAsync(
            new ProblemDetailsContext
            {
                HttpContext = httpContext,
                Exception = exception,
                ProblemDetails = new ProblemDetails
                {
                    Status = statusCode,
                    Title = isServerError
                        ? "An unexpected error occurred."
                        : "The request is invalid.",
                    Instance = httpContext.Request.Path
                }
            });
    }
}

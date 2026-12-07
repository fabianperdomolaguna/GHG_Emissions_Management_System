using Microsoft.AspNetCore.Mvc;

namespace CEM.Api.ErrorHandling;

public static class ExceptionHandlingConfiguration
{
    public static IServiceCollection AddApiExceptionHandling(
        this IServiceCollection services)
    {
        services.AddExceptionHandler<ApiExceptionHandler>();
        services.AddProblemDetails(options =>
        {
            // DefaultProblemDetailsWriter adds `type` and `traceId` before this runs.
            // The trace id is logged by ApiExceptionHandler instead of sent to the client.
            options.CustomizeProblemDetails = context =>
            {
                context.ProblemDetails.Type = null;
                context.ProblemDetails.Extensions.Remove("traceId");
            };
        });

        return services;
    }
}

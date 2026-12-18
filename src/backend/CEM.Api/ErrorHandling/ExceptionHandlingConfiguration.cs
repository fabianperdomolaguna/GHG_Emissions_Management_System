namespace CEM.Api.ErrorHandling;

public static class ExceptionHandlingConfiguration
{
    public static IServiceCollection AddApiExceptionHandling(
        this IServiceCollection services)
    {
        services.AddExceptionHandler<ApiExceptionHandler>();
        services.AddProblemDetails(options =>
        {
            options.CustomizeProblemDetails = context =>
            {
                context.ProblemDetails.Type = null;
            };
        });

        return services;
    }
}

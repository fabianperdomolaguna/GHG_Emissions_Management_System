using FluentValidation;

namespace CEM.Api.Extensions;

public static class HandlerRegistrationExtensions
{
    // Registers every class that implements <see cref="IHandler"/> against its own
    // handler interface.
    public static IServiceCollection RegisterHandlersFromAssemblyContaining(
        this IServiceCollection services,
        Type marker)
    {
        var assembly = marker.Assembly;

        var handlerTypes = assembly.GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false }
                && t.IsAssignableTo(typeof(IHandler)))
            .ToList();

        foreach (var implementationType in handlerTypes)
        {
            var interfaceType = implementationType.GetInterfaces()
                .FirstOrDefault(i => i != typeof(IHandler) && i.IsAssignableTo(typeof(IHandler)));

            if (interfaceType is not null)
                services.AddScoped(interfaceType, implementationType);
        }

        return services;
    }

    public static IServiceCollection AddHandlersAndValidatorsFromAssemblyContaining(
        this IServiceCollection services,
        Type marker)
    {
        services.RegisterHandlersFromAssemblyContaining(marker);
        services.AddValidatorsFromAssembly(marker.Assembly);

        return services;
    }
}

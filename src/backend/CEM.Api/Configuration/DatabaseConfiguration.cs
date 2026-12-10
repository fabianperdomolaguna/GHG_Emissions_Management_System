using CEM.Api.DataContext;
using Microsoft.EntityFrameworkCore;

namespace CEM.Api.Configuration;

public static class DatabaseConfiguration
{
    private const string ConnectionStringName = "EmissionsData";

    public static IServiceCollection AddDatabase(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(ConnectionStringName);

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"Connection string '{ConnectionStringName}' is not configured. " +
                $"Set ConnectionStrings__{ConnectionStringName} (see .devcontainer/compose.yml).");
        }

        services.AddDbContext<CemDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
            {
                sql.EnableRetryOnFailure(maxRetryCount: 3);
                sql.CommandTimeout(30);
            }));

        return services;
    }
}

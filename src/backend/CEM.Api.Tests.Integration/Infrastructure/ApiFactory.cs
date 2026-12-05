using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CEM.Api.Tests.Integration.Infrastructure;

public sealed class ApiFactory(string containerConnectionString)
    : WebApplicationFactory<Program>
{
    private readonly string _connectionString =
        DatabaseSchema.ToApplicationConnectionString(containerConnectionString);

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting(
            "ConnectionStrings:EmissionsData",
            _connectionString);
    }

    public Task InitializeDatabaseAsync()
    {
        return DatabaseSchema.ApplyAsync(containerConnectionString);
    }
}

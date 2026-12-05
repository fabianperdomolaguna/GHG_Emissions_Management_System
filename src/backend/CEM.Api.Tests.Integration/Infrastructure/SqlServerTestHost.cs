using Testcontainers.MsSql;

namespace CEM.Api.Tests.Integration.Infrastructure;

public sealed class SqlServerFixture : IAsyncLifetime
{
    private readonly MsSqlContainer _container = new MsSqlBuilder(
        "mcr.microsoft.com/mssql/server:2025-CU11-ubuntu-24.04"
    ).Build();

    public Task InitializeAsync() => _container.StartAsync();

    public Task DisposeAsync() => _container.DisposeAsync().AsTask();

    public string ConnectionString => _container.GetConnectionString();
}

[CollectionDefinition(Name)]
public sealed class SqlServerCollection : ICollectionFixture<SqlServerFixture>
{
    public const string Name = "SQL Server";
}

public abstract class IntegrationTestBase : IAsyncLifetime
{
    protected ApiFactory Factory { get; }

    protected HttpClient Client { get; }

    protected IntegrationTestBase(SqlServerFixture sqlServer)
    {
        Factory = new ApiFactory(sqlServer.ConnectionString);
        Client = Factory.CreateClient();
    }

    public Task InitializeAsync() => Factory.InitializeDatabaseAsync();

    public async Task DisposeAsync()
    {
        Client.Dispose();
        await Factory.DisposeAsync();
    }
}
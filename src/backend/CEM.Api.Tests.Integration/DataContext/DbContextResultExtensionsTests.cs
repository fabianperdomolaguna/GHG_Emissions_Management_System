using CEM.Api.DataContext;
using CEM.Api.Features.Companies;
using CEM.Api.Tests.Integration.Data;
using CEM.Api.Tests.Integration.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CEM.Api.Tests.Integration.DataContext;

[Collection(SqlServerCollection.Name)]
public sealed class DbContextResultExtensionsTests(SqlServerFixture sqlServer)
{
    [Fact]
    public async Task AddAndSaveAsync_WithNewCompany_ReturnsSuccessAndPersistsIt()
    {
        var company = Company.Create(
            $"Persisted {Guid.NewGuid():N}",
            "Created through the adapter",
            "Created through the adapter").Value!;

        await using var scope = sqlServer.Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<CemDbContext>();

        var result = await db.AddAndSaveAsync(
            company,
            CompanyErrors.DuplicateName);

        Assert.True(result.IsSuccess);
        Assert.Same(company, result.Value);
        Assert.NotEqual((short)0, company.Id);

        var persisted = await db.Companies
            .AsNoTracking()
            .AnyAsync(c => c.Id == company.Id);

        Assert.True(persisted);
    }

    [Fact]
    public async Task AddAndSaveAsync_WithDuplicateName_ReturnsFailureAndDetachesEntity()
    {
        var name = $"Duplicate {Guid.NewGuid():N}";

        await using var scope = sqlServer.Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<CemDbContext>();

        await TestData.CreateCompanyAsync(db, name, "Country", "First");

        var duplicate = Company.Create(name, "New Country", "Second").Value!;

        var result = await db.AddAndSaveAsync(
            duplicate,
            CompanyErrors.DuplicateName);

        Assert.True(result.IsFailure);
        Assert.Equal(CompanyErrors.DuplicateName, result.Error);
        Assert.Equal(EntityState.Detached, db.Entry(duplicate).State);
    }

    [Fact]
    public async Task AddAndSaveAsync_WithOtherDatabaseError_RethrowsIt()
    {
        await using var scope = sqlServer.Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<CemDbContext>();

        var longerThanColumn = Company.CreateUnsafe(
            new string('A', 256),
            description: "Longer than the column");

        await Assert.ThrowsAsync<DbUpdateException>(() =>
            db.AddAndSaveAsync(
                longerThanColumn,
                CompanyErrors.DuplicateName));
    }
}

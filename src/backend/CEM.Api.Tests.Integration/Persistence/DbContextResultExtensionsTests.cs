using CEM.Api.DataContext;
using CEM.Api.Domain;
using CEM.Api.Domain.Entities;
using CEM.Api.Tests.Integration.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CEM.Api.Tests.Integration.Persistence;

[Collection(SqlServerCollection.Name)]
public sealed class DbContextResultExtensionsTests(
    SqlServerFixture sqlServer)
    : IntegrationTestBase(sqlServer)
{
    [Fact]
    public async Task AddAndSaveAsync_WithNewCompany_ReturnsSuccessAndPersistsIt()
    {
        // Arrange
        var company = new Company
        {
            Name = $"Persisted {Guid.NewGuid():N}",
            Description = "Created through the adapter"
        };

        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<CemDbContext>();

        // Act
        var result = await db.AddAndSaveAsync(
            company,
            CompanyErrors.DuplicateName);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Same(company, result.Value);
        Assert.NotEqual((byte)0, company.Id);

        var persisted = await db.Companies
            .AsNoTracking()
            .AnyAsync(c => c.Id == company.Id);

        Assert.True(persisted);
    }

    [Fact]
    public async Task AddAndSaveAsync_WithDuplicateName_ReturnsFailureAndDetachesEntity()
    {
        // Arrange
        var name = $"Duplicate {Guid.NewGuid():N}";

        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<CemDbContext>();

        db.Companies.Add(new Company
        {
            Name = name,
            Description = "First"
        });

        await db.SaveChangesAsync();

        var duplicate = new Company
        {
            Name = name,
            Description = "Second"
        };

        // Act
        var result = await db.AddAndSaveAsync(
            duplicate,
            CompanyErrors.DuplicateName);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(CompanyErrors.DuplicateName, result.Error);
        Assert.Equal(EntityState.Detached, db.Entry(duplicate).State);
    }

    [Fact]
    public async Task AddAndSaveAsync_WithOtherDatabaseError_RethrowsIt()
    {
        // Arrange
        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<CemDbContext>();

        var longerThanColumn = new Company
        {
            Name = new string('A', 256),
            Description = "Longer than the column"
        };

        // Act & Assert
        await Assert.ThrowsAsync<DbUpdateException>(() =>
            db.AddAndSaveAsync(
                longerThanColumn,
                CompanyErrors.DuplicateName));
    }
}

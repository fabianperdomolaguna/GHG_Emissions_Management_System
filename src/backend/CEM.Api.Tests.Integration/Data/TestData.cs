using CEM.Api.DataContext;
using CEM.Api.Features.Companies;

namespace CEM.Api.Tests.Integration.Data;

public static class TestData
{
    public static async Task<Company> CreateCompanyAsync(
        CemDbContext db,
        string? name = null,
        string? country = "Test company country",
        string? description = "Test company description")
    {
        var company = Company.Create(
            name ?? $"Company {Guid.NewGuid():N}",
            country,
            description).Value!;

        db.Companies.Add(company);
        await db.SaveChangesAsync();

        return company;
    }
}
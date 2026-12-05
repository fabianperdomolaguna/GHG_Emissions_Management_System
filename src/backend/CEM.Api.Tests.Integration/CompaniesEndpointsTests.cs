using System.Net;
using System.Net.Http.Json;
using System.Text;
using CEM.Api.DataContext;
using CEM.Api.Domain.Entities;
using CEM.Api.Endpoints;
using CEM.Api.Tests.Integration.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CEM.Api.Tests.Integration;

[Collection(SqlServerCollection.Name)]
public sealed class CompaniesEndpointsTests(
    SqlServerFixture sqlServer)
    : IntegrationTestBase(sqlServer)
{
    [Fact]
    public async Task GetCompanies_ShouldReturnAllCompanies()
    {
        // Arrange
        await using (var scope = Factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider
                .GetRequiredService<CemDbContext>();

            await db.Database.ExecuteSqlRawAsync("DELETE FROM Companies");

            db.Companies.AddRange(
                new Company
                {
                    Name = "Company B",
                    Description = "Second company"
                },
                new Company
                {
                    Name = "Company A",
                    Description = "First company"
                });

            await db.SaveChangesAsync();
        }

        // Act
        var response = await Client.GetAsync("/api/companies");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var companies = await response.Content
            .ReadFromJsonAsync<List<Company>>();

        Assert.NotNull(companies);
        Assert.Equal(2, companies.Count);

        Assert.Equal("Company A", companies[0].Name);
        Assert.Equal("Company B", companies[1].Name);
    }

        [Fact]
    public async Task GetCompanyById_ShouldReturnCompany()
    {
        // Arrange
        byte companyId;

        await using (var scope = Factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider
                .GetRequiredService<CemDbContext>();

            var company = new Company
            {
                Name = "Company By Id",
                Description = "Company description"
            };

            await db.Database.ExecuteSqlRawAsync(
                "DELETE FROM Companies");

            db.Companies.Add(company);
            await db.SaveChangesAsync();

            companyId = company.Id;
        }

        // Act
        var response = await Client.GetAsync($"/api/companies/{companyId}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var companyResponse = await response.Content
            .ReadFromJsonAsync<Company>();

        Assert.NotNull(companyResponse);
        Assert.Equal(companyId, companyResponse.Id);
        Assert.Equal("Company By Id", companyResponse.Name);
    }

    [Fact]
    public async Task GetCompanyById_ShouldReturnNotFound_WhenCompanyDoesNotExist()
    {
        // Act
        var response = await Client.GetAsync("/api/companies/255");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData(256)]
    [InlineData(300)]
    [InlineData(-1)]
    public async Task GetCompanyById_ShouldReturnNotFound_WhenIdIsOutOfRange(int id)
    {
        // Act
        var response = await Client.GetAsync($"/api/companies/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateCompany_ShouldReturnCreated_WhenRequestIsValid()
    {
        // Arrange
        var request = new CreateCompanyRequest(
            "New Company",
            "Company description");

        // Act
        var response = await Client.PostAsJsonAsync(
            "/api/companies",
            request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var company = await response.Content.ReadFromJsonAsync<Company>();

        Assert.NotNull(company);
        Assert.True(company.Id > 0);
        Assert.Equal(request.Name, company.Name);
        Assert.Equal(request.Description, company.Description);

        Assert.Equal(
            $"/api/companies/{company.Id}",
            response.Headers.Location?.OriginalString);
    }

    [Fact]
    public async Task CreateCompany_ShouldReturnBadRequest_WhenNameIsEmpty()
    {
        // Arrange
        var request = new CreateCompanyRequest(
            "",
            "Company description");

        // Act
        var response = await Client.PostAsJsonAsync(
            "/api/companies",
            request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateCompany_ShouldReturnBadRequest_WhenBodyIsMalformedJson()
    {
        // Arrange
        using var content = new StringContent(
            "{\"name\": \"Acme\",",
            Encoding.UTF8,
            "application/json");

        // Act
        var response = await Client.PostAsync("/api/companies", content);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateCompany_ShouldReturnBadRequest_WhenNameExceedsSchemaLimit()
    {
        // Arrange
        var request = new CreateCompanyRequest(
            new string('A', 300),
            "Company description");

        // Act
        var response = await Client.PostAsJsonAsync(
            "/api/companies",
            request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateCompany_ShouldReturnConflict_WhenNameAlreadyExists()
    {
        // Arrange
        var companyName = $"Existing Company {Guid.NewGuid():N}";

        await using (var scope = Factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider
                .GetRequiredService<CemDbContext>();

            db.Companies.Add(new Company
            {
                Name = companyName,
                Description = "Original description"
            });

            await db.SaveChangesAsync();
        }

        var request = new CreateCompanyRequest(
            companyName,
            "Another description");

        // Act
        var response = await Client.PostAsJsonAsync(
            "/api/companies",
            request);

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task CreateCompany_ShouldReturnConflict_WhenNameDiffersOnlyByTrailingSpace()
    {
        // Arrange
        var companyName = $"Trailing Space {Guid.NewGuid():N}";

        await using (var scope = Factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider
                .GetRequiredService<CemDbContext>();

            db.Companies.Add(new Company
            {
                Name = companyName,
                Description = "Original description"
            });

            await db.SaveChangesAsync();
        }

        var request = new CreateCompanyRequest(
            $"{companyName} ",
            "Another description");

        // Act
        var response = await Client.PostAsJsonAsync(
            "/api/companies",
            request);

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task CreateCompany_ShouldReturnConflict_WhenNameExistsWithDifferentCase()
    {
        // Arrange
        await using (var scope = Factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider
                .GetRequiredService<CemDbContext>();

            db.Companies.Add(new Company
            {
                Name = "Existing Company",
                Description = "Original description"
            });

            await db.SaveChangesAsync();
        }

        var request = new CreateCompanyRequest(
            "EXISTING COMPANY",
            "Another description");

        // Act
        var response = await Client.PostAsJsonAsync(
            "/api/companies",
            request);

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }
}
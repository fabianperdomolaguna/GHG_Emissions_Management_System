using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using CEM.Api.DataContext;
using CEM.Api.Domain.Entities;
using CEM.Api.Endpoints;
using CEM.Api.Tests.Integration.Data;
using CEM.Api.Tests.Integration.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace CEM.Api.Tests.Integration;

[Collection(SqlServerCollection.Name)]
public sealed class CompaniesEndpointsTests(SqlServerFixture sqlServer)
{
    [Fact]
    public async Task GetCompanies_ShouldIncludeCreatedCompaniesOrderedByName()
    {
        var prefix = Guid.NewGuid().ToString("N")[..8];
        var nameB = $"{prefix}-Company-B";
        var nameA = $"{prefix}-Company-A";

        await using (var scope = sqlServer.Factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<CemDbContext>();
            await TestData.CreateCompanyAsync(db, nameB, "Second company");
            await TestData.CreateCompanyAsync(db, nameA, "First company");
        }

        var response = await sqlServer.Client.GetAsync("/api/companies");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var companies = await response.Content.ReadFromJsonAsync<List<CompanyResponse>>();
        Assert.NotNull(companies);

        var filtered = companies
            .Where(c => c.Name == nameA || c.Name == nameB)
            .ToList();

        Assert.Equal(2, filtered.Count);
        Assert.Equal(nameA, filtered[0].Name);
        Assert.Equal(nameB, filtered[1].Name);
    }

    [Fact]
    public async Task GetCompanyById_ShouldReturnCompany()
    {
        byte companyId;
        var name = $"Company By Id {Guid.NewGuid():N}";

        await using (var scope = sqlServer.Factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<CemDbContext>();
            var company = await TestData.CreateCompanyAsync(db, name, "Company description");
            companyId = company.Id;
        }

        var response = await sqlServer.Client.GetAsync($"/api/companies/{companyId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var companyResponse = await response.Content.ReadFromJsonAsync<CompanyResponse>();
        Assert.NotNull(companyResponse);
        Assert.Equal(companyId, companyResponse.Id);
        Assert.Equal(name, companyResponse.Name);
    }

    [Fact]
    public async Task GetCompanyById_ShouldReturnNotFound_WhenCompanyDoesNotExist()
    {
        var response = await sqlServer.Client.GetAsync("/api/companies/255");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData(256)]
    [InlineData(-1)]
    public async Task GetCompanyById_ShouldReturnNotFound_WhenIdIsOutOfRange(int id)
    {
        var response = await sqlServer.Client.GetAsync($"/api/companies/{id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateCompany_ShouldReturnCreated_WhenRequestIsValid()
    {
        var request = new CreateCompanyRequest(
            $"New Company {Guid.NewGuid():N}",
            "Company description");

        var response = await sqlServer.Client.PostAsJsonAsync(
            "/api/companies",
            request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var company = await response.Content.ReadFromJsonAsync<CompanyResponse>();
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
        var request = new CreateCompanyRequest("", "Company description");

        var response = await sqlServer.Client.PostAsJsonAsync(
            "/api/companies",
            request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateCompany_ShouldReturnBadRequest_WhenBodyIsMalformedJson()
    {
        using var content = new StringContent(
            "{\"name\": \"Acme\",",
            Encoding.UTF8,
            "application/json");

        var response = await sqlServer.Client.PostAsync("/api/companies", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateCompany_ShouldReturnBadRequest_WhenNameExceedsSchemaLimit()
    {
        var request = new CreateCompanyRequest(
            new string('A', 300),
            "Company description");

        var response = await sqlServer.Client.PostAsJsonAsync(
            "/api/companies",
            request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateCompany_ShouldReturnConflict_WhenNameAlreadyExists()
    {
        var companyName = $"Existing Company {Guid.NewGuid():N}";

        await using (var scope = sqlServer.Factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<CemDbContext>();
            await TestData.CreateCompanyAsync(db, companyName, "Original description");
        }

        var response = await sqlServer.Client.PostAsJsonAsync(
            "/api/companies",
            new CreateCompanyRequest(companyName, "Another description"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(409, body.GetProperty("status").GetInt32());
        Assert.Equal(CompanyErrors.DuplicateName.Description, body.GetProperty("title").GetString());
        Assert.Equal(CompanyErrors.DuplicateName.Code, body.GetProperty("code").GetString());
        Assert.False(body.TryGetProperty("type", out _));
        Assert.False(body.TryGetProperty("traceId", out _));
    }

    [Fact]
    public async Task CreateCompany_ShouldReturnConflict_WhenNameDiffersOnlyByTrailingSpace()
    {
        var companyName = $"Trailing Space {Guid.NewGuid():N}";

        await using (var scope = sqlServer.Factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<CemDbContext>();
            await TestData.CreateCompanyAsync(db, companyName, "Original description");
        }

        var response = await sqlServer.Client.PostAsJsonAsync(
            "/api/companies",
            new CreateCompanyRequest($"{companyName} ", "Another description"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task CreateCompany_ShouldReturnConflict_WhenNameExistsWithDifferentCase()
    {
        var companyName = $"Case Company {Guid.NewGuid():N}";

        await using (var scope = sqlServer.Factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<CemDbContext>();
            await TestData.CreateCompanyAsync(db, companyName, "Original description");
        }

        var response = await sqlServer.Client.PostAsJsonAsync(
            "/api/companies",
            new CreateCompanyRequest(companyName.ToUpperInvariant(), "Another description"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }
}

using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using CEM.Api.DataContext;
using CEM.Api.Features.Companies;
using CEM.Api.Tests.Integration.Data;
using CEM.Api.Tests.Integration.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace CEM.Api.Tests.Integration.Features.Companies;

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

    [Fact]
    public async Task UpdateCompany_ShouldReturnOk_WhenRequestIsValid()
    {
        byte companyId;
        var initialName = $"Initial Company {Guid.NewGuid():N}";
        var updatedName = $"Updated Company {Guid.NewGuid():N}";

        await using (var scope = sqlServer.Factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<CemDbContext>();
            var company = await TestData.CreateCompanyAsync(db, initialName, "Initial description");
            companyId = company.Id;
        }

        var response = await sqlServer.Client.PutAsJsonAsync(
            $"/api/companies/{companyId}",
            new UpdateCompanyRequest(updatedName, "  Updated description  "));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var updatedCompany = await response.Content.ReadFromJsonAsync<CompanyResponse>();
        Assert.NotNull(updatedCompany);
        Assert.Equal(companyId, updatedCompany.Id);
        Assert.Equal(updatedName, updatedCompany.Name);
        Assert.Equal("Updated description", updatedCompany.Description);
    }

    [Fact]
    public async Task UpdateCompany_ShouldReturnNotFound_WhenCompanyDoesNotExist()
    {
        var response = await sqlServer.Client.PutAsJsonAsync(
            "/api/companies/255",
            new UpdateCompanyRequest("Updated Name", "Updated description"));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData(256)]
    [InlineData(-1)]
    public async Task UpdateCompany_ShouldReturnNotFound_WhenIdIsOutOfRange(int id)
    {
        var response = await sqlServer.Client.PutAsJsonAsync(
            $"/api/companies/{id}",
            new UpdateCompanyRequest("Updated Name", "Updated description"));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UpdateCompany_ShouldReturnBadRequest_WhenNameIsEmpty()
    {
        byte companyId;
        var initialName = $"Company Empty Name {Guid.NewGuid():N}";
        const string initialDescription = "Initial description";

        await using (var scope = sqlServer.Factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<CemDbContext>();
            var company = await TestData.CreateCompanyAsync(db, initialName, initialDescription);
            companyId = company.Id;
        }

        var response = await sqlServer.Client.PutAsJsonAsync(
            $"/api/companies/{companyId}",
            new UpdateCompanyRequest("", "Updated description"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var current = await sqlServer.Client.GetFromJsonAsync<CompanyResponse>($"/api/companies/{companyId}");
        Assert.NotNull(current);
        Assert.Equal(initialName, current.Name);
        Assert.Equal(initialDescription, current.Description);
    }

    [Fact]
    public async Task UpdateCompany_ShouldReturnConflict_WhenNameExistsWithDifferentCase()
    {
        byte targetCompanyId;
        var existingName = $"Existing Case {Guid.NewGuid():N}";
        var targetInitialName = $"Target Company {Guid.NewGuid():N}";
        const string targetInitialDescription = "Target initial description";

        await using (var scope = sqlServer.Factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<CemDbContext>();
            await TestData.CreateCompanyAsync(db, existingName, "Existing description");
            var target = await TestData.CreateCompanyAsync(db, targetInitialName, targetInitialDescription);
            targetCompanyId = target.Id;
        }

        var response = await sqlServer.Client.PutAsJsonAsync(
            $"/api/companies/{targetCompanyId}",
            new UpdateCompanyRequest(existingName.ToUpperInvariant(), "Updated description"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);

        var current = await sqlServer.Client.GetFromJsonAsync<CompanyResponse>($"/api/companies/{targetCompanyId}");
        Assert.NotNull(current);
        Assert.Equal(targetInitialName, current.Name);
        Assert.Equal(targetInitialDescription, current.Description);
    }

    [Fact]
    public async Task UpdateCompany_ShouldReturnBadRequest_WhenNameExceedsSchemaLimit()
    {
        byte companyId;
        var initialName = $"Company Long Name {Guid.NewGuid():N}";
        const string initialDescription = "Initial description";

        await using (var scope = sqlServer.Factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<CemDbContext>();
            var company = await TestData.CreateCompanyAsync(db, initialName, initialDescription);
            companyId = company.Id;
        }

        var response = await sqlServer.Client.PutAsJsonAsync(
            $"/api/companies/{companyId}",
            new UpdateCompanyRequest(new string('A', 300), "Updated description"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var current = await sqlServer.Client.GetFromJsonAsync<CompanyResponse>($"/api/companies/{companyId}");
        Assert.NotNull(current);
        Assert.Equal(initialName, current.Name);
        Assert.Equal(initialDescription, current.Description);
    }

    [Fact]
    public async Task UpdateCompany_ShouldReturnBadRequest_WhenBodyIsMalformedJson()
    {
        byte companyId;
        var initialName = $"Company Malformed Json {Guid.NewGuid():N}";
        const string initialDescription = "Initial description";

        await using (var scope = sqlServer.Factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<CemDbContext>();
            var company = await TestData.CreateCompanyAsync(db, initialName, initialDescription);
            companyId = company.Id;
        }

        using var content = new StringContent(
            "{\"name\": \"Acme\",",
            Encoding.UTF8,
            "application/json");

        var response = await sqlServer.Client.PutAsync($"/api/companies/{companyId}", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var current = await sqlServer.Client.GetFromJsonAsync<CompanyResponse>($"/api/companies/{companyId}");
        Assert.NotNull(current);
        Assert.Equal(initialName, current.Name);
        Assert.Equal(initialDescription, current.Description);
    }

    [Fact]
    public async Task DeleteCompany_ShouldReturnNoContent_WhenCompanyExists()
    {
        byte companyId;
        var name = $"Company To Delete {Guid.NewGuid():N}";

        await using (var scope = sqlServer.Factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<CemDbContext>();
            var company = await TestData.CreateCompanyAsync(db, name, "Company to delete");
            companyId = company.Id;
        }

        var response = await sqlServer.Client.DeleteAsync($"/api/companies/{companyId}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var getResponse = await sqlServer.Client.GetAsync($"/api/companies/{companyId}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task DeleteCompany_ShouldReturnNotFound_WhenCompanyDoesNotExist()
    {
        var response = await sqlServer.Client.DeleteAsync("/api/companies/255");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData(256)]
    [InlineData(-1)]
    public async Task DeleteCompany_ShouldReturnNotFound_WhenIdIsOutOfRange(int id)
    {
        var response = await sqlServer.Client.DeleteAsync($"/api/companies/{id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}

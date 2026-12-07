using CEM.Api.DataContext;
using CEM.Api.Domain.Entities;
using CEM.Api.ErrorHandling;
using Microsoft.EntityFrameworkCore;

namespace CEM.Api.Endpoints;

public sealed record CreateCompanyRequest(
    string? Name,
    string? Description = null
);

public sealed record CompanyResponse(
    byte Id,
    string Name,
    string? Description = null
);

public static class CompanyMappings
{
    public static CompanyResponse ToResponse(this Company company) =>
        new(company.Id, company.Name, company.Description);
}

public static class CompaniesEndpoints
{
    public static IEndpointRouteBuilder MapCompaniesEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("api/companies")
            .WithTags("Companies");
        
        group.MapGet("/", async (
            CemDbContext db,
            CancellationToken cancellationToken) =>
        {
            var companies = await db.Companies
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync(cancellationToken);

            return Results.Ok(companies.Select(c => c.ToResponse()).ToList());
        })
        .WithName("GetCompanies")
        .Produces<List<CompanyResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{id:int}", async (
            int id,
            CemDbContext db,
            CancellationToken cancellationToken) =>
        {
            if (id < 0 || id > byte.MaxValue)
            {
                return Results.NotFound();
            }

            var company = await db.Companies
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == (byte)id, cancellationToken);

            return company is null
                ? CompanyErrors.NotFound.ToHttpResult()
                : Results.Ok(company.ToResponse());
        })
        .WithName("GetCompanyById")
        .Produces<CompanyResponse>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound);
        
        group.MapPost("/", async (
            CreateCompanyRequest request,
            CemDbContext db,
            CancellationToken cancellationToken) =>
        {
            var result = Company.Create(request.Name, request.Description);
            if (result.IsFailure)
            {
                return result.Error.ToHttpResult();
            }

            var company = result.Value;
            var saved = await db.AddAndSaveAsync(
                company,
                CompanyErrors.DuplicateName,
                cancellationToken);

            if (saved.IsFailure)
            {
                return saved.Error.ToHttpResult();
            }

            return Results.Created(
                $"/api/companies/{company.Id}",
                company.ToResponse());
        })
        .WithName("CreateCompany")
        .Produces<CompanyResponse>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status409Conflict);

        return endpoints;
    }
}

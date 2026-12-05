using CEM.Api.DataContext;
using CEM.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace CEM.Api.Endpoints;

public sealed record CreateCompanyRequest(
    string? Name,
    string? Description
);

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

            return Results.Ok(companies);
        });

        group.MapGet("/{id:int}", async (
            int id,
            CemDbContext db,
            CancellationToken cancellationToken) =>
        {
            if (id < byte.MinValue || id > byte.MaxValue)
            {
                return Results.NotFound();
            }

            var company = await db.Companies
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == (byte)id, cancellationToken);

            return company is null
                ? Results.NotFound()
                : Results.Ok(company);
        });
        
        group.MapPost("/", async (
            CreateCompanyRequest request,
            CemDbContext db,
            CancellationToken cancellationToken) =>
        {
            var existingNames = await db.Companies
                .AsNoTracking()
                .Select(c => c.Name)
                .ToListAsync(cancellationToken);
            
            var result = CompanyCreator.Create(
                request.Name,
                request.Description,
                existingNames);
            
            if (result.IsFailure)
            {
                return result.Error!.Code switch
                {
                    "Company.InvalidName" or "Company.NameTooLong" =>
                        Results.BadRequest(result.Error.Description),

                    "Company.DuplicateName" =>
                        Results.Conflict(result.Error.Description),

                    _ => Results.Problem()
                };
            }
            
            var company = result.Value!;

            var saved = await db.AddAndSaveAsync(
                company,
                CompanyErrors.DuplicateName,
                cancellationToken);

            if (saved.IsFailure)
            {
                return Results.Conflict(saved.Error!.Description);
            }

            return Results.Created(
                $"/api/companies/{company.Id}",
                company);
        });
        
        return endpoints;
    }
}

using CEM.Api.DataContext;
using CEM.Api.ErrorHandling;
using CEM.Api.OpenApi;
using Microsoft.EntityFrameworkCore;

namespace CEM.Api.Features.Companies;

public sealed record CreateCompanyRequest(
    string? Name,
    string? Description = null
);

public sealed record UpdateCompanyRequest(
    string? Name,
    string? Description = null
);

public sealed record CompanyResponse(
    byte Id,
    string Name,
    string? Description = null
);

public static class CompanyResponseMapper
{
    public static CompanyResponse ToResponse(this Company company) =>
        new(company.Id, company.Name, company.Description);
}

public static class CompanyEndpoints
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
        .WithTags("Companies")
        .WithSummary("Retrieves a list of companies")
        .WithDescription("""
            Returns a list of all companies sorted alphabetically by name.<br><br>
            Returns an empty list when no companies exist.
            """)
        .Produces<List<CompanyResponse>>(StatusCodes.Status200OK)
        .ProducesExample(StatusCodes.Status200OK, new List<CompanyResponse>
        {
            new(1, "Lumina", "Chemical production company"),
            new(2, "Bocado", "Oil&Gas company")
        });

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
        .WithTags("Companies")
        .WithSummary("Retrieves a company by its ID")
        .WithDescription("""
            Returns a single company by its unique identifier.<br><br>
            Returns 404 if not found.
            """)
        .Produces<CompanyResponse>(StatusCodes.Status200OK)
        .ProducesExample(StatusCodes.Status200OK, new CompanyResponse(1, "Lumina", "Chemical production company"))
        .ProducesError(StatusCodes.Status404NotFound, CompanyErrors.NotFound);

        group.MapPost("/", async (
            CreateCompanyRequest request,
            CemDbContext db,
            CancellationToken cancellationToken) =>
        {
            var result = Company.Create(request.Name, request.Description);
            if (result.IsFailure)
                return result.Error.ToHttpResult();

            var company = result.Value;
            var saved = await db.AddAndSaveAsync(
                company,
                CompanyErrors.DuplicateName,
                cancellationToken);

            if (saved.IsFailure)
                return saved.Error.ToHttpResult();

            return Results.Created(
                $"/api/companies/{company.Id}",
                company.ToResponse());
        })
        .WithName("CreateCompany")
        .WithTags("Companies")
        .WithSummary("Create a new company")
        .WithDescription("""
            Creates a new company and returns the created resource with its assigned ID
            and Location header (/api/companies/{id}).<br><br>
            Returns 400 Bad Request if the name is invalid or the name is too long, and
            409 Conflict if a company with that name already exists.
            """)
        .Accepts<CreateCompanyRequest>("application/json")
        .ProducesRequestExample(new CreateCompanyRequest("Zanahoria Oil", "Oil Midstream Company"))
        .Produces<CompanyResponse>(StatusCodes.Status201Created)
        .ProducesExample(StatusCodes.Status201Created, new CompanyResponse(3, "Zanahoria Oil", "Oil Midstream Company"))
        .ProducesError(StatusCodes.Status400BadRequest, CompanyErrors.InvalidName)
        .ProducesError(StatusCodes.Status409Conflict, CompanyErrors.DuplicateName);

        group.MapPut("/{id:int}", async (
            int id,
            UpdateCompanyRequest request,
            CemDbContext db,
            CancellationToken cancellationToken) =>
        {
            if (id < 0 || id > byte.MaxValue)
                return CompanyErrors.NotFound.ToHttpResult();

            var company = await db.Companies
                .FirstOrDefaultAsync(c => c.Id == (byte)id, cancellationToken);

            if (company is null)
                return CompanyErrors.NotFound.ToHttpResult();

            var updateResult = company.Update(request.Name, request.Description);
            if (updateResult.IsFailure)
                return updateResult.Error.ToHttpResult();

            var saveResult = await db.SaveChangesWithConflictAsync(
                CompanyErrors.DuplicateName,
                cancellationToken);

            if (saveResult.IsFailure)
                return saveResult.Error.ToHttpResult();

            return Results.Ok(company.ToResponse());
        })
        .WithName("UpdateCompany")
        .WithTags("Companies")
        .WithSummary("Updates an existing company")
        .WithDescription("""
            Updates an existing company and returns the updated resource with its ID.<br><br>
            Returns 400 Bad Request if the name is invalid or the name is too long,
            404 Not Found if company does not exist or
            409 Conflict if a company with that name already exists.
            """)
        .Accepts<UpdateCompanyRequest>("application/json")
        .ProducesRequestExample(new UpdateCompanyRequest("Lumina Change", "Chemical production company"))
        .Produces<CompanyResponse>(StatusCodes.Status200OK)
        .ProducesExample(StatusCodes.Status200OK, new CompanyResponse(1, "Lumina Change", "Chemical production company"))
        .ProducesError(StatusCodes.Status400BadRequest, CompanyErrors.InvalidName)
        .ProducesError(StatusCodes.Status404NotFound, CompanyErrors.NotFound)
        .ProducesError(StatusCodes.Status409Conflict, CompanyErrors.DuplicateName);

        group.MapDelete("/{id:int}", async (
            int id,
            CemDbContext db,
            CancellationToken cancellationToken) =>
        {
            if (id < 0 || id > byte.MaxValue)
                return CompanyErrors.NotFound.ToHttpResult();

            var company = await db.Companies
                .FirstOrDefaultAsync(c => c.Id == (byte)id, cancellationToken);

            if (company is null)
                return CompanyErrors.NotFound.ToHttpResult();

            db.Companies.Remove(company);
            await db.SaveChangesAsync(cancellationToken);

            return Results.NoContent();
        })
        .WithName("DeleteCompany")
        .WithTags("Companies")
        .WithSummary("Deletes an existing company")
        .WithDescription("""
            Deletes an existing company by its unique identifier.<br><br>
            Returns 204 No Content when deleted, or 404 Not Found if the company does not exist.
            """)
        .Produces(StatusCodes.Status204NoContent)
        .ProducesError(StatusCodes.Status404NotFound, CompanyErrors.NotFound);

        return endpoints;
    }
}

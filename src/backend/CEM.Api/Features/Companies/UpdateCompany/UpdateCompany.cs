using Carter;
using CEM.Api.ErrorHandling;
using CEM.Api.OpenApi;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace CEM.Api.Features.Companies.UpdateCompany;

public sealed record UpdateCompanyRequest(
    string? Name,
    string? Country = null,
    string? Description = null
);

public class UpdateCompanyEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/companies/{id}", Handle)
            .WithName("UpdateCompany")
            .WithTags("Companies")
            .WithSummary("Updates an existing company")
            .WithDescription("""
                Updates an existing company and returns the updated resource with its ID.<br><br>
                Returns 400 Bad Request if the name is invalid or the name or country is too long,
                404 Not Found if company does not exist or
                409 Conflict if a company with that name already exists.
                """)
            .Accepts<UpdateCompanyRequest>("application/json")
            .ProducesRequestExample(new UpdateCompanyRequest("Lumina Change", "United States", "Chemical production company"))
            .Produces<CompanyResponse>(StatusCodes.Status200OK)
            .ProducesExample(StatusCodes.Status200OK, new CompanyResponse(1, "Lumina Change", "United States", "Chemical production company"))
            .ProducesError(StatusCodes.Status400BadRequest, CompanyErrors.InvalidName)
            .ProducesError(StatusCodes.Status404NotFound, CompanyErrors.NotFound)
            .ProducesError(StatusCodes.Status409Conflict, CompanyErrors.DuplicateName);
    }

    private static async Task<IResult> Handle(
        [FromRoute] int id,
        [FromBody] UpdateCompanyRequest request,
        IValidator<UpdateCompanyRequest> validator,
        IUpdateCompanyHandler handler,
        CancellationToken cancellationToken)
    {
        if (id < short.MinValue || id > short.MaxValue)
            return CompanyErrors.NotFound.ToHttpResult();

        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
            return Results.ValidationProblem(validationResult.ToDictionary());

        var result = await handler.HandleAsync((short)id, request, cancellationToken);
        if (result.IsFailure)
            return result.Error.ToHttpResult();

        return Results.Ok(result.Value);
    }
}

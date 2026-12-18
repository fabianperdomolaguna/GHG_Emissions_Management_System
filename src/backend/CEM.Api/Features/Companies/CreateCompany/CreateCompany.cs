using Carter;
using CEM.Api.ErrorHandling;
using CEM.Api.OpenApi;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace CEM.Api.Features.Companies.CreateCompany;

public sealed record CreateCompanyRequest(
    string? Name,
    string? Country = null,
    string? Description = null
);

public class CreateCompanyEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/companies", Handle)
            .WithName("CreateCompany")
            .WithTags("Companies")
            .WithSummary("Create a new company")
            .WithDescription("""
                Creates a new company and returns the created resource with its assigned ID
                and Location header (/api/companies/{id}).<br><br>
                Returns 400 Bad Request if the name is invalid or the name or country is too long, and
                409 Conflict if a company with that name already exists.
                """)
            .Accepts<CreateCompanyRequest>("application/json")
            .ProducesRequestExample(new CreateCompanyRequest("Zanahoria Oil", "United States", "Oil Midstream Company"))
            .Produces<CompanyResponse>(StatusCodes.Status201Created)
            .ProducesExample(StatusCodes.Status201Created, new CompanyResponse(3, "Zanahoria Oil", "United States", "Oil Midstream Company"))
            .ProducesError(StatusCodes.Status400BadRequest, CompanyErrors.InvalidName)
            .ProducesError(StatusCodes.Status409Conflict, CompanyErrors.DuplicateName);
    }

    private static async Task<IResult> Handle(
        [FromBody] CreateCompanyRequest request,
        IValidator<CreateCompanyRequest> validator,
        ICreateCompanyHandler handler,
        CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
            return Results.ValidationProblem(validationResult.ToDictionary());

        var result = await handler.HandleAsync(request, cancellationToken);
        if (result.IsFailure)
            return result.Error.ToHttpResult();

        var company = result.Value;
        return Results.Created($"/api/companies/{company.Id}", company);
    }
}

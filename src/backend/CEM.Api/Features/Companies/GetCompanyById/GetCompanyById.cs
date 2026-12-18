using Carter;
using CEM.Api.ErrorHandling;
using CEM.Api.OpenApi;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace CEM.Api.Features.Companies.GetCompanyById;

public class GetCompanyByIdEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/companies/{id}", Handle)
            .WithName("GetCompanyById")
            .WithTags("Companies")
            .WithSummary("Retrieves a company by its ID")
            .WithDescription("""
                Returns a single company by its unique identifier.<br><br>
                Returns 404 if not found.
                """)
            .Produces<CompanyResponse>(StatusCodes.Status200OK)
            .ProducesExample(StatusCodes.Status200OK, new CompanyResponse(1, "Lumina", "United States", "Chemical production company"))
            .ProducesError(StatusCodes.Status404NotFound, CompanyErrors.NotFound);
    }

    private static async Task<IResult> Handle(
        [FromRoute] int id,
        IGetCompanyByIdHandler handler,
        CancellationToken cancellationToken)
    {
        if (id < short.MinValue || id > short.MaxValue)
            return CompanyErrors.NotFound.ToHttpResult();

        var result = await handler.HandleAsync((short)id, cancellationToken);

        return result.IsFailure
            ? result.Error.ToHttpResult()
            : Results.Ok(result.Value);
    }
}

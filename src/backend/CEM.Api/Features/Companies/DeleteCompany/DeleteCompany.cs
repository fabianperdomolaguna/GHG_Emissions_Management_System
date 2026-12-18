using Carter;
using CEM.Api.ErrorHandling;
using CEM.Api.OpenApi;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace CEM.Api.Features.Companies.DeleteCompany;

public class DeleteCompanyEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/companies/{id}", Handle)
            .WithName("DeleteCompany")
            .WithTags("Companies")
            .WithSummary("Deletes an existing company")
            .WithDescription("""
                Deletes an existing company by its unique identifier.<br><br>
                Returns 204 No Content when deleted,
                404 Not Found if the company does not exist, or
                409 Conflict if the company has locations.
                """)
            .Produces(StatusCodes.Status204NoContent)
            .ProducesError(StatusCodes.Status404NotFound, CompanyErrors.NotFound)
            .ProducesError(StatusCodes.Status409Conflict, CompanyErrors.HasLocations);
    }

    private static async Task<IResult> Handle(
        [FromRoute] int id,
        IDeleteCompanyHandler handler,
        CancellationToken cancellationToken)
    {
        if (id < short.MinValue || id > short.MaxValue)
            return CompanyErrors.NotFound.ToHttpResult();

        var result = await handler.HandleAsync((short)id, cancellationToken);

        return result.IsFailure
            ? result.Error.ToHttpResult()
            : Results.NoContent();
    }
}

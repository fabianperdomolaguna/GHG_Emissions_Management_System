using Carter;
using CEM.Api.OpenApi;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace CEM.Api.Features.Companies.GetCompanies;

public class GetCompaniesEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/companies", Handle)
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
                new(1, "Lumina", "United States", "Chemical production company"),
                new(2, "Bocado", "Canada", "Oil&Gas company")
            });
    }

    private static async Task<IResult> Handle(
        IGetCompaniesHandler handler,
        CancellationToken cancellationToken)
    {
        var response = await handler.HandleAsync(cancellationToken);
        return Results.Ok(response);
    }
}

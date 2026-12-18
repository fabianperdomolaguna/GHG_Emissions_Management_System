namespace CEM.Api.Features.Companies;

public sealed record CompanyResponse(
    short Id,
    string Name,
    string? Country = null,
    string? Description = null);

public static class CompanyResponseMapper
{
    public static CompanyResponse ToResponse(this Company company) =>
        new(company.Id, company.Name, company.Country, company.Description);
}

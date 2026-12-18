using CEM.Api.DataContext;
using CEM.Api.Extensions;
using Microsoft.EntityFrameworkCore;

namespace CEM.Api.Features.Companies.GetCompanies;

internal interface IGetCompaniesHandler : IHandler
{
    Task<List<CompanyResponse>> HandleAsync(CancellationToken cancellationToken);
}

internal sealed class GetCompaniesHandler(CemDbContext db) : IGetCompaniesHandler
{
    public async Task<List<CompanyResponse>> HandleAsync(CancellationToken cancellationToken)
    {
        var companies = await db.Companies
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);

        return companies.Select(c => c.ToResponse()).ToList();
    }
}

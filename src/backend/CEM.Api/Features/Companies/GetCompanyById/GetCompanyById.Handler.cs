using CEM.Api.DataContext;
using CEM.Api.Domain.Common;
using CEM.Api.Extensions;
using Microsoft.EntityFrameworkCore;

namespace CEM.Api.Features.Companies.GetCompanyById;

internal interface IGetCompanyByIdHandler : IHandler
{
    Task<Result<CompanyResponse>> HandleAsync(short id, CancellationToken cancellationToken);
}

internal sealed class GetCompanyByIdHandler(CemDbContext db) : IGetCompanyByIdHandler
{
    public async Task<Result<CompanyResponse>> HandleAsync(short id, CancellationToken cancellationToken)
    {
        var company = await db.Companies
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        return company is null
            ? CompanyErrors.NotFound
            : Result<CompanyResponse>.Success(company.ToResponse());
    }
}

using CEM.Api.DataContext;
using CEM.Api.Domain.Common;
using CEM.Api.Extensions;
using Microsoft.EntityFrameworkCore;

namespace CEM.Api.Features.Companies.UpdateCompany;

internal interface IUpdateCompanyHandler : IHandler
{
    Task<Result<CompanyResponse>> HandleAsync(short id, UpdateCompanyRequest request, CancellationToken cancellationToken);
}

internal sealed class UpdateCompanyHandler(CemDbContext db) : IUpdateCompanyHandler
{
    public async Task<Result<CompanyResponse>> HandleAsync(
        short id,
        UpdateCompanyRequest request,
        CancellationToken cancellationToken)
    {
        var company = await db.Companies
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (company is null)
            return CompanyErrors.NotFound;

        var updateResult = company.Update(request.Name, request.Country, request.Description);
        if (!updateResult.IsSuccess)
            return updateResult.Error;

        var saveResult = await db.SaveChangesWithConflictAsync(
            CompanyErrors.DuplicateName,
            cancellationToken);

        if (!saveResult.IsSuccess)
            return saveResult.Error;

        return Result<CompanyResponse>.Success(company.ToResponse());
    }
}

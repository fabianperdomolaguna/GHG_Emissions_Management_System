using CEM.Api.DataContext;
using CEM.Api.Domain.Common;
using CEM.Api.Extensions;

namespace CEM.Api.Features.Companies.CreateCompany;

internal interface ICreateCompanyHandler : IHandler
{
    Task<Result<CompanyResponse>> HandleAsync(CreateCompanyRequest request, CancellationToken cancellationToken);
}

internal sealed class CreateCompanyHandler(CemDbContext db) : ICreateCompanyHandler
{
    public async Task<Result<CompanyResponse>> HandleAsync(
        CreateCompanyRequest request,
        CancellationToken cancellationToken)
    {
        var result = Company.Create(request.Name, request.Country, request.Description);
        if (!result.IsSuccess)
            return result.Error;

        var company = result.Value;
        var saved = await db.AddAndSaveAsync(
            company,
            CompanyErrors.DuplicateName,
            cancellationToken);

        if (!saved.IsSuccess)
            return saved.Error;

        return Result<CompanyResponse>.Success(company.ToResponse());
    }
}

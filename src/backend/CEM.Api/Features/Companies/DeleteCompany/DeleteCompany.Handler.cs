using CEM.Api.DataContext;
using CEM.Api.Domain.Common;
using CEM.Api.Extensions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CEM.Api.Features.Companies.DeleteCompany;

internal interface IDeleteCompanyHandler : IHandler
{
    Task<Result<bool>> HandleAsync(short id, CancellationToken cancellationToken);
}

internal sealed class DeleteCompanyHandler(CemDbContext db) : IDeleteCompanyHandler
{
    public async Task<Result<bool>> HandleAsync(short id, CancellationToken cancellationToken)
    {
        var company = await db.Companies
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (company is null)
            return CompanyErrors.NotFound;

        db.Companies.Remove(company);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        // SQL Server error 547: the row is referenced by a foreign key.
        // Temporary: deletion rules for related data will be evaluated later.
        catch (DbUpdateException exception)
            when (exception.InnerException is SqlException { Number: 547 })
        {
            return CompanyErrors.HasLocations;
        }

        return Result<bool>.Success(true);
    }
}

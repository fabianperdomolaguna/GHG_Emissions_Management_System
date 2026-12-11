using CEM.Api.Domain.Common;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CEM.Api.DataContext;

public static class DbContextResultExtensions
{
    /// Adds the entity and saves it. A unique index or constraint violation is
    /// returned as a failed <see cref="Result{T}"/> instead of an exception, so
    /// callers keep composing results. Any other database error still throws.
    public static async Task<Result<T>> AddAndSaveAsync<T>(
        this DbContext db,
        T entity,
        Error uniqueViolationError,
        CancellationToken cancellationToken = default)
        where T : class
    {
        db.Set<T>().Add(entity);

        try
        {
            await db.SaveChangesAsync(cancellationToken);

            return Result<T>.Success(entity);
        }
        // SQL Server error 2601: duplicate key in a unique index,
        // 2627: unique constraint. The in-memory checks read a snapshot,
        // so only the index knows which competing insert wins.
        catch (DbUpdateException exception)
            when (IsUniqueViolation(exception))
        {
            db.Entry(entity).State = EntityState.Detached;

            return Result<T>.Failure(uniqueViolationError);
        }
    }

    public static async Task<Result<bool>> SaveChangesWithConflictAsync(
        this DbContext db,
        Error uniqueViolationError,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await db.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true);
        }
        // 2627: unique constraint.
        catch (DbUpdateException exception)
            when (IsUniqueViolation(exception))
        {
            return Result<bool>.Failure(uniqueViolationError);
        }
    }

    private static bool IsUniqueViolation(DbUpdateException exception)
        => exception.InnerException is SqlException { Number: 2601 or 2627 };
}

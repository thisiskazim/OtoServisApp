using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace OtoServis.Infrastructure.Persistence;

internal static class DbContextSaveExtensions
{
    public static async Task<TResult> SaveWithConflictHandlingAsync<TResult>(
        this DbContext dbContext,
        TResult success,
        IReadOnlyDictionary<string, TResult> expectedConflicts,
        CancellationToken cancellationToken)
    {
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            return success;
        }
        catch (DbUpdateException ex) when (
            ex.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation,
                ConstraintName: string constraint
            } && expectedConflicts.TryGetValue(constraint, out var conflict))
        {
            return conflict;
        }
    }
}

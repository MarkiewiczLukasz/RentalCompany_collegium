using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Data.Persistence;

internal abstract class Repository(IServiceScopeFactory scopeFactory)
{
    protected async Task<T> UseDbAsync<T>(Func<RentalDbContext, Task<T>> work)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<RentalDbContext>();
        try
        {
            return await work(db);
        }
        catch (Exception exception)
        {
            var postgresError = exception as PostgresException ?? exception.InnerException as PostgresException;
            var kind = postgresError is null ? null : ToConstraintKind(postgresError.SqlState);
            if (kind is null)
            {
                throw;
            }

            throw new DataConstraintException(kind.Value, postgresError!.ConstraintName ?? "nieznane", exception);
        }
    }

    private static ConstraintKind? ToConstraintKind(string sqlState)
    {
        if (sqlState == PostgresErrorCodes.UniqueViolation)
        {
            return ConstraintKind.Unique;
        }

        if (sqlState == PostgresErrorCodes.CheckViolation)
        {
            return ConstraintKind.Check;
        }

        if (sqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            return ConstraintKind.ForeignKey;
        }

        return null;
    }
}

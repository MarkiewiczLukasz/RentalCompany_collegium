using Microsoft.Extensions.DependencyInjection;

namespace Data.Persistence;

internal abstract class Repository(IServiceScopeFactory scopeFactory)
{
    protected async Task<T> UseDbAsync<T>(Func<RentalDbContext, Task<T>> work)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<RentalDbContext>();
        return await work(db);
    }
}

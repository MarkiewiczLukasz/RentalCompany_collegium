using Core.Authentication;

namespace Tests.Catalog;

internal sealed class FakeUserAccess(bool isAdmin) : IUserAccess
{
    public Task<CurrentUser> RequireUserAsync(CancellationToken cancellationToken = default)
    {
        var role = isAdmin ? AppRoles.Admin : AppRoles.User;
        return Task.FromResult(new CurrentUser("user-1", "test@rental.local", [role]));
    }

    public Task<CurrentUser> RequireAdminAsync(CancellationToken cancellationToken = default)
    {
        if (!isAdmin)
        {
            throw new UnauthorizedAccessException("Operacja wymaga roli Admin.");
        }

        return RequireUserAsync(cancellationToken);
    }
}

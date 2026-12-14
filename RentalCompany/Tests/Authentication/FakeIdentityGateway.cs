using System.Security.Claims;
using Data.Authentication;

namespace Tests.Authentication;

internal sealed class FakeIdentityGateway : IIdentityGateway
{
    public RegistrationStatus RegistrationResult { get; set; } = RegistrationStatus.Succeeded;

    public string? RegisteredEmail { get; private set; }

    public string? RegisteredFirstName { get; private set; }

    public string? RegisteredLastName { get; private set; }

    public Task<IdentityLogin?> AuthenticateAsync(string email, string password, TimeSpan lifetime, CancellationToken cancellationToken = default)
        => Task.FromResult<IdentityLogin?>(null);

    public Task<bool> IsSessionValidAsync(ClaimsPrincipal principal, CancellationToken cancellationToken = default)
        => Task.FromResult(true);

    public Task RevokeSessionAsync(ClaimsPrincipal principal, CancellationToken cancellationToken = default)
        => Task.CompletedTask;

    public Task<RegistrationStatus> RegisterAsync(string email, string password, string firstName, string lastName,
        CancellationToken cancellationToken = default)
    {
        RegisteredEmail = email;
        RegisteredFirstName = firstName;
        RegisteredLastName = lastName;
        return Task.FromResult(RegistrationResult);
    }
}

using System.Net.Mail;
using System.Security.Claims;
using Data.Authentication;
using Microsoft.Extensions.Options;

namespace Core.Authentication;

internal sealed class AccountService(IIdentityGateway identity, IOptions<SessionOptions> options) : IAccountService
{
    private const string LoginError = "Nie udało się zalogować. Sprawdź dane lub spróbuj ponownie za kilka minut.";
    private const string PasswordError = "Hasło musi mieć co najmniej 12 znaków, w tym wielką i małą literę, cyfrę i znak specjalny.";

    public async Task<LoginResult> LoginAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email) || email.Length > 254 || !MailAddress.TryCreate(email.Trim(), out _)
            || string.IsNullOrEmpty(password) || password.Length > 1024)
        {
            return new LoginResult(null, null, LoginError);
        }

        var result = await identity.AuthenticateAsync(email.Trim(), password, TimeSpan.FromMinutes(options.Value.LifetimeMinutes), cancellationToken);
        return result is null
            ? new LoginResult(null, null, LoginError)
            : new LoginResult(result.Principal, result.ExpiresAt, null);
    }

    public Task<bool> IsSessionValidAsync(ClaimsPrincipal principal, CancellationToken cancellationToken = default)
        => identity.IsSessionValidAsync(principal, cancellationToken);

    public Task LogoutAsync(ClaimsPrincipal principal, CancellationToken cancellationToken = default)
        => identity.RevokeSessionAsync(principal, cancellationToken);

    public async Task RegisterAsync(string email, string password, string firstName, string lastName,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email) || email.Trim().Length > 254 || !MailAddress.TryCreate(email.Trim(), out _))
        {
            throw new BusinessRuleException("Podaj poprawny adres e-mail.");
        }

        if (string.IsNullOrWhiteSpace(firstName) || firstName.Trim().Length > 100)
        {
            throw new BusinessRuleException("Imię musi mieć od 1 do 100 znaków.");
        }

        if (string.IsNullOrWhiteSpace(lastName) || lastName.Trim().Length > 100)
        {
            throw new BusinessRuleException("Nazwisko musi mieć od 1 do 100 znaków.");
        }

        if (string.IsNullOrEmpty(password) || password.Length > 1024)
        {
            throw new BusinessRuleException(PasswordError);
        }

        var status = await identity.RegisterAsync(email.Trim(), password, firstName.Trim(), lastName.Trim(), cancellationToken);
        if (status == RegistrationStatus.EmailTaken)
        {
            throw new BusinessRuleException("Konto z tym adresem e-mail już istnieje.");
        }

        if (status == RegistrationStatus.WeakPassword)
        {
            throw new BusinessRuleException(PasswordError);
        }
    }
}

public sealed class SessionOptions
{
    public int LifetimeMinutes { get; set; } = 480;
}

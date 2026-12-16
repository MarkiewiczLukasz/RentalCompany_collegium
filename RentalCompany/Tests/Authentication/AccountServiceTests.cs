using Core;
using Core.Authentication;
using Data.Authentication;
using Microsoft.Extensions.Options;
using Xunit;

namespace Tests.Authentication;

public sealed class AccountServiceTests
{
    private const string ValidPassword = "Haslo123456!";

    private readonly FakeIdentityGateway gateway = new();

    private AccountService CreateService() => new(gateway, Options.Create(new SessionOptions()));

    [Fact]
    public async Task Register_TrimsDataAndCreatesAccount()
    {
        await CreateService().RegisterAsync("  anna@test.pl ", ValidPassword, " Anna ", " Nowak ");

        Assert.Equal("anna@test.pl", gateway.RegisteredEmail);
        Assert.Equal("Anna", gateway.RegisteredFirstName);
        Assert.Equal("Nowak", gateway.RegisteredLastName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("to-nie-email")]
    public async Task Register_WithInvalidEmail_Throws(string email)
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().RegisterAsync(email, ValidPassword, "Anna", "Nowak"));
        Assert.Null(gateway.RegisteredEmail);
    }

    [Theory]
    [InlineData("", "Nowak")]
    [InlineData("Anna", "   ")]
    public async Task Register_WithEmptyName_Throws(string firstName, string lastName)
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().RegisterAsync("anna@test.pl", ValidPassword, firstName, lastName));
        Assert.Null(gateway.RegisteredEmail);
    }

    [Fact]
    public async Task Register_WhenEmailTaken_Throws()
    {
        gateway.RegistrationResult = RegistrationStatus.EmailTaken;

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().RegisterAsync("anna@test.pl", ValidPassword, "Anna", "Nowak"));

        Assert.Equal("Konto z tym adresem e-mail już istnieje.", error.Message);
    }

    [Fact]
    public async Task Register_WhenIdentityRejectsEmail_Throws()
    {
        gateway.RegistrationResult = RegistrationStatus.InvalidEmail;

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().RegisterAsync("anna@test.pl", ValidPassword, "Anna", "Nowak"));

        Assert.Equal("Podaj poprawny adres e-mail.", error.Message);
    }

    [Fact]
    public async Task Register_WhenPasswordTooWeak_Throws()
    {
        gateway.RegistrationResult = RegistrationStatus.WeakPassword;

        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().RegisterAsync("anna@test.pl", "abc", "Anna", "Nowak"));
    }
}

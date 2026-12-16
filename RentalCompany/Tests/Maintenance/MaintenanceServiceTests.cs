using Core;
using Core.Maintenance;
using Tests.Fakes;
using Xunit;

namespace Tests.Maintenance;

public sealed class MaintenanceServiceTests
{
    private readonly FakeMaintenanceRepository repository = new();

    private MaintenanceService CreateService(bool isAdmin = true) => new(repository, new FakeUserAccess(isAdmin));

    [Fact]
    public async Task GetOpen_ReturnsModelName()
    {
        var records = await CreateService().GetOpenAsync();

        Assert.Equal("HRX 476", records[0].ModelName);
    }

    [Fact]
    public async Task Start_TrimsDescription()
    {
        await CreateService().StartAsync(5, "  Wymiana noża  ");

        Assert.Equal("Wymiana noża", repository.StartedDescription);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Start_WithEmptyDescription_Throws(string description)
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().StartAsync(5, description));
        Assert.Null(repository.StartedDescription);
    }

    [Fact]
    public async Task Start_WhenUnitCannotGoToMaintenance_Throws()
    {
        repository.Result = false;

        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().StartAsync(5, "Wymiana noża"));
    }

    [Fact]
    public async Task Finish_WhenAlreadyFinished_Throws()
    {
        repository.Result = false;

        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().FinishAsync(3));
    }

    [Fact]
    public async Task Start_AsCustomer_Throws()
    {
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => CreateService(isAdmin: false).StartAsync(5, "Wymiana noża"));
    }
}

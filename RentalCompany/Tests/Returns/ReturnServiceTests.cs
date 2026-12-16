using Core;
using Core.Returns;
using Tests.Fakes;
using Xunit;

namespace Tests.Returns;

public sealed class ReturnServiceTests
{
    private readonly FakeReturnRepository repository = new();

    private ReturnService CreateService(bool isAdmin = true) => new(repository, new FakeUserAccess(isAdmin));

    [Fact]
    public async Task Return_SavesInspectionForEveryItem()
    {
        await CreateService().ReturnOrderAsync(5, [new ReturnItemDto(1, false, 0m, "  "), new ReturnItemDto(2, true, 150m, " Pęknięta obudowa ")]);

        Assert.NotNull(repository.SavedInspections);
        Assert.Equal(2, repository.SavedInspections.Count);
        Assert.Null(repository.SavedInspections[0].Notes);
        Assert.Equal("Pęknięta obudowa", repository.SavedInspections[1].Notes);
        Assert.Equal(150m, repository.SavedInspections[1].DamageCharge);
    }

    [Fact]
    public async Task Return_AsCustomer_Throws()
    {
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => CreateService(isAdmin: false).ReturnOrderAsync(5, [new ReturnItemDto(1, false, 0m, null)]));
    }

    [Fact]
    public async Task Return_WithoutItems_Throws()
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().ReturnOrderAsync(5, []));
    }

    [Fact]
    public async Task Return_WithSameItemTwice_Throws()
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().ReturnOrderAsync(5, [new ReturnItemDto(1, false, 0m, null), new ReturnItemDto(1, true, 10m, null)]));
        Assert.Null(repository.SavedInspections);
    }

    [Fact]
    public async Task Return_ChargeForUndamagedItem_Throws()
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().ReturnOrderAsync(5, [new ReturnItemDto(1, false, 50m, null)]));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(10.555)]
    [InlineData(100_000.01)]
    public async Task Return_WithInvalidCharge_Throws(decimal charge)
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().ReturnOrderAsync(5, [new ReturnItemDto(1, true, charge, null)]));
    }

    [Fact]
    public async Task Return_WhenOrderIsNotActive_Throws()
    {
        repository.Result = false;

        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().ReturnOrderAsync(5, [new ReturnItemDto(1, false, 0m, null)]));
    }
}

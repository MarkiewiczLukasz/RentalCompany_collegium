using Core;
using Core.Orders;
using Data.Entities;
using Tests.Fakes;
using Xunit;

namespace Tests.Orders;

public sealed class OrderServiceTests
{
    private static readonly DateOnly Tomorrow = DateOnly.FromDateTime(DateTime.Today.AddDays(1));

    private readonly FakeOrderRepository repository = new();

    private OrderService CreateService(bool isAdmin = false) => new(repository, new FakeUserAccess(isAdmin));

    [Fact]
    public async Task PlaceOrder_PassesCustomerPeriodAndLinesToRepository()
    {
        await CreateService().PlaceOrderAsync(Tomorrow, Tomorrow.AddDays(2), [new OrderLineDto(1, 2), new OrderLineDto(2, 1)]);

        Assert.True(repository.OrderCreated);
        Assert.Equal(1, repository.CreatedForCustomerId);
        Assert.Equal(Tomorrow, repository.CreatedStartDate);
        Assert.Equal([(1, 2), (2, 1)], repository.CreatedLines);
    }

    [Fact]
    public async Task PlaceOrder_StartingInPast_Throws()
    {
        var yesterday = DateOnly.FromDateTime(DateTime.Today.AddDays(-1));

        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().PlaceOrderAsync(yesterday, Tomorrow, [new OrderLineDto(1, 1)]));
        Assert.False(repository.OrderCreated);
    }

    [Fact]
    public async Task PlaceOrder_EndBeforeStart_Throws()
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().PlaceOrderAsync(Tomorrow.AddDays(3), Tomorrow, [new OrderLineDto(1, 1)]));
    }

    [Fact]
    public async Task PlaceOrder_ForExactly30Days_Works()
    {
        await CreateService().PlaceOrderAsync(Tomorrow, Tomorrow.AddDays(29), [new OrderLineDto(1, 1)]);

        Assert.True(repository.OrderCreated);
    }

    [Fact]
    public async Task PlaceOrder_For31Days_Throws()
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().PlaceOrderAsync(Tomorrow, Tomorrow.AddDays(30), [new OrderLineDto(1, 1)]));
    }

    [Fact]
    public async Task PlaceOrder_WithoutLines_Throws()
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().PlaceOrderAsync(Tomorrow, Tomorrow, []));
    }

    [Fact]
    public async Task PlaceOrder_WithMoreThan10Units_Throws()
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().PlaceOrderAsync(Tomorrow, Tomorrow, [new OrderLineDto(1, 6), new OrderLineDto(2, 5)]));
    }

    [Fact]
    public async Task PlaceOrder_WithSameModelTwice_Throws()
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().PlaceOrderAsync(Tomorrow, Tomorrow, [new OrderLineDto(1, 1), new OrderLineDto(1, 2)]));
    }

    [Fact]
    public async Task PlaceOrder_WithoutCustomerProfile_Throws()
    {
        repository.CustomerId = null;

        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().PlaceOrderAsync(Tomorrow, Tomorrow, [new OrderLineDto(1, 1)]));
        Assert.False(repository.OrderCreated);
    }

    [Fact]
    public async Task PlaceOrder_WhenNotEnoughUnits_Throws()
    {
        repository.Result = false;

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().PlaceOrderAsync(Tomorrow, Tomorrow, [new OrderLineDto(1, 1)]));

        Assert.Equal("Brak wystarczającej liczby wolnych egzemplarzy w wybranym terminie.", error.Message);
    }

    [Fact]
    public async Task GetMyOrders_CalculatesTotalPriceForWholePeriod()
    {
        repository.Orders.Add(TestOrders.Create(new DateOnly(2026, 12, 20), new DateOnly(2026, 12, 22), dailyRates: [80m, 30m]));

        var orders = await CreateService().GetMyOrdersAsync();

        Assert.Equal(330m, orders[0].TotalPrice);
        Assert.Equal(OrderStatus.Pending, orders[0].Status);
        Assert.Equal("Jan Kowalski", orders[0].CustomerName);
        Assert.Equal([1, 2], orders[0].Items.Select(item => item.Id));
    }

    [Fact]
    public async Task GetMyOrders_WithoutCustomerProfile_ReturnsEmptyList()
    {
        repository.CustomerId = null;

        Assert.Empty(await CreateService().GetMyOrdersAsync());
    }

    [Fact]
    public async Task GetAllOrders_AsCustomer_Throws()
    {
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => CreateService().GetAllOrdersAsync());
    }

    [Fact]
    public async Task CancelOrder_AsCustomer_CancelsOnlyOwnOrder()
    {
        await CreateService().CancelOrderAsync(5);

        Assert.Equal(1, repository.CancelledForCustomerId);
    }

    [Fact]
    public async Task CancelOrder_AsAdmin_CancelsAnyOrder()
    {
        await CreateService(isAdmin: true).CancelOrderAsync(5);

        Assert.True(repository.CancelCalled);
        Assert.Null(repository.CancelledForCustomerId);
    }

    [Fact]
    public async Task CancelOrder_WhenNotPossible_Throws()
    {
        repository.Result = false;

        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().CancelOrderAsync(5));
    }

    [Fact]
    public async Task GetAvailability_InPast_Throws()
    {
        var yesterday = DateOnly.FromDateTime(DateTime.Today.AddDays(-1));

        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().GetAvailabilityAsync(1, yesterday, Tomorrow));
    }

    [Fact]
    public async Task GetMyOrders_ShowsRentalAndDamageChargesSeparately()
    {
        var order = TestOrders.Create(new DateOnly(2026, 12, 20), new DateOnly(2026, 12, 22), RentalOrderStatus.Returned, dailyRates: [80m, 30m]);
        order.Items[1].Inspection = new ReturnInspection { IsDamaged = true, DamageCharge = 150m };
        repository.Orders.Add(order);

        var result = (await CreateService().GetMyOrdersAsync())[0];

        Assert.Equal([new ChargeDto("Wypożyczenie", 330m), new ChargeDto("Szkody", 150m)], result.Charges);
        Assert.Equal(480m, result.TotalPrice);
    }

    [Fact]
    public async Task AddItem_ToOwnPendingOrder_AddsModel()
    {
        repository.Order = TestOrders.Create(Tomorrow, Tomorrow, dailyRates: [80m]);

        await CreateService().AddItemAsync(5, 7);

        Assert.Equal(7, repository.AddedModelId);
    }

    [Fact]
    public async Task AddItem_ToPaidOrder_Throws()
    {
        repository.Order = TestOrders.Create(Tomorrow, Tomorrow, RentalOrderStatus.Active, dailyRates: [80m]);

        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().AddItemAsync(5, 7));
        Assert.Null(repository.AddedModelId);
    }

    [Fact]
    public async Task AddItem_ToOrderOfAnotherCustomer_Throws()
    {
        repository.Order = TestOrders.Create(Tomorrow, Tomorrow, customerId: 2, dailyRates: [80m]);

        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().AddItemAsync(5, 7));
    }

    [Fact]
    public async Task AddItem_WhenNoFreeUnit_Throws()
    {
        repository.Order = TestOrders.Create(Tomorrow, Tomorrow, dailyRates: [80m]);
        repository.Result = false;

        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().AddItemAsync(5, 7));
    }

    [Fact]
    public async Task RemoveItem_RemovesChosenItem()
    {
        repository.Order = TestOrders.Create(Tomorrow, Tomorrow, dailyRates: [80m, 30m]);

        await CreateService().RemoveItemAsync(5, 2);

        Assert.Equal(2, repository.RemovedItemId);
    }

    [Fact]
    public async Task RemoveItem_LastItem_Throws()
    {
        repository.Order = TestOrders.Create(Tomorrow, Tomorrow, dailyRates: [80m]);

        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().RemoveItemAsync(5, 1));
        Assert.Null(repository.RemovedItemId);
    }

    [Fact]
    public async Task RemoveItem_NotInOrder_Throws()
    {
        repository.Order = TestOrders.Create(Tomorrow, Tomorrow, dailyRates: [80m, 30m]);

        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().RemoveItemAsync(5, 99));
    }

    [Fact]
    public async Task GetAllOrders_TranslatesPageToSkipAndTake()
    {
        await CreateService(isAdmin: true).GetAllOrdersAsync(page: 3, pageSize: 20);

        Assert.Equal(40, repository.RequestedSkip);
        Assert.Equal(20, repository.RequestedTake);
    }

    [Theory]
    [InlineData(0, 20)]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    public async Task GetAllOrders_WithInvalidPage_Throws(int page, int pageSize)
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService(isAdmin: true).GetAllOrdersAsync(page, pageSize));
    }
}

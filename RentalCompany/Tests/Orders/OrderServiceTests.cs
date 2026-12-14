using Core;
using Core.Orders;
using Data.Entities;
using Data.Orders;
using Tests.Catalog;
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
        await CreateService().PlaceOrderAsync(Tomorrow, Tomorrow.AddDays(2), [new OrderLine(1, 2), new OrderLine(2, 1)]);

        Assert.NotNull(repository.CreatedOrder);
        Assert.Equal(1, repository.CreatedOrder.CustomerId);
        Assert.Equal(Tomorrow, repository.CreatedOrder.StartDate);
        Assert.Equal([new NewOrderLine(1, 2), new NewOrderLine(2, 1)], repository.CreatedOrder.Lines);
    }

    [Fact]
    public async Task PlaceOrder_StartingInPast_Throws()
    {
        var yesterday = DateOnly.FromDateTime(DateTime.Today.AddDays(-1));

        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().PlaceOrderAsync(yesterday, Tomorrow, [new OrderLine(1, 1)]));
        Assert.Null(repository.CreatedOrder);
    }

    [Fact]
    public async Task PlaceOrder_EndBeforeStart_Throws()
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().PlaceOrderAsync(Tomorrow.AddDays(3), Tomorrow, [new OrderLine(1, 1)]));
    }

    [Fact]
    public async Task PlaceOrder_ForExactly30Days_Works()
    {
        await CreateService().PlaceOrderAsync(Tomorrow, Tomorrow.AddDays(29), [new OrderLine(1, 1)]);

        Assert.NotNull(repository.CreatedOrder);
    }

    [Fact]
    public async Task PlaceOrder_For31Days_Throws()
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().PlaceOrderAsync(Tomorrow, Tomorrow.AddDays(30), [new OrderLine(1, 1)]));
    }

    [Fact]
    public async Task PlaceOrder_WithoutLines_Throws()
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().PlaceOrderAsync(Tomorrow, Tomorrow, []));
    }

    [Fact]
    public async Task PlaceOrder_WithMoreThan10Units_Throws()
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().PlaceOrderAsync(Tomorrow, Tomorrow, [new OrderLine(1, 6), new OrderLine(2, 5)]));
    }

    [Fact]
    public async Task PlaceOrder_WithSameModelTwice_Throws()
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().PlaceOrderAsync(Tomorrow, Tomorrow, [new OrderLine(1, 1), new OrderLine(1, 2)]));
    }

    [Fact]
    public async Task PlaceOrder_WithoutCustomerProfile_Throws()
    {
        repository.CustomerId = null;

        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().PlaceOrderAsync(Tomorrow, Tomorrow, [new OrderLine(1, 1)]));
        Assert.Null(repository.CreatedOrder);
    }

    [Fact]
    public async Task PlaceOrder_WhenNotEnoughUnits_Throws()
    {
        repository.Result = false;

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().PlaceOrderAsync(Tomorrow, Tomorrow, [new OrderLine(1, 1)]));

        Assert.Equal("Brak wystarczającej liczby wolnych egzemplarzy w wybranym terminie.", error.Message);
    }

    [Fact]
    public async Task GetMyOrders_CalculatesTotalPriceForWholePeriod()
    {
        repository.Orders.Add(new OrderDto(5, new DateOnly(2026, 12, 20), new DateOnly(2026, 12, 22), RentalOrderStatus.Pending,
            DateTime.UtcNow, "Jan Kowalski", [new OrderItemDto(1, "HRX 476", 80m), new OrderItemDto(7, "Wiertarka", 30m)]));

        var orders = await CreateService().GetMyOrdersAsync();

        Assert.Equal(330m, orders[0].TotalPrice);
        Assert.Equal(OrderStatus.Pending, orders[0].Status);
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
}

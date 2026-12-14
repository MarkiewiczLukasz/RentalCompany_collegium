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
        repository.Orders.Add(new RentalOrder
        {
            Id = 5,
            StartDate = new DateOnly(2026, 12, 20),
            EndDate = new DateOnly(2026, 12, 22),
            Status = RentalOrderStatus.Pending,
            Customer = new CustomerProfile { FirstName = "Jan", LastName = "Kowalski" },
            Items =
            [
                new RentalOrderItem { UnitId = 1, DailyRate = 80m, Unit = new EquipmentUnit { Model = new EquipmentModel { Name = "HRX 476" } } },
                new RentalOrderItem { UnitId = 7, DailyRate = 30m, Unit = new EquipmentUnit { Model = new EquipmentModel { Name = "Wiertarka" } } }
            ]
        });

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

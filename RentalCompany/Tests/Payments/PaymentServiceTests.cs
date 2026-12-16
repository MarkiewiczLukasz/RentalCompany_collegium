using Core;
using Core.Payments;
using Data.Entities;
using Tests.Fakes;
using Xunit;

namespace Tests.Payments;

public sealed class PaymentServiceTests
{
    private static readonly DateOnly Tomorrow = DateOnly.FromDateTime(DateTime.Today.AddDays(1));

    private readonly FakeOrderRepository orders = new();
    private readonly FakePaymentRepository payments = new();

    private PaymentService CreateService() => new(orders, payments, new FakePaymentGateway(), new FakeUserAccess(isAdmin: false));

    [Fact]
    public async Task Pay_ForOwnPendingOrder_ChargesTotalPrice()
    {
        orders.Order = TestOrders.Create(Tomorrow, Tomorrow.AddDays(2), dailyRates: [80m, 30m]);

        var result = await CreateService().PayAsync(5);

        Assert.True(result.Succeeded);
        Assert.Equal(330m, result.Amount);
        Assert.Equal(330m, payments.RecordedAmount);
        Assert.True(payments.RecordedApproved);
    }

    [Fact]
    public async Task Pay_AboveLimit_IsDeclinedButRecorded()
    {
        orders.Order = TestOrders.Create(Tomorrow, Tomorrow.AddDays(9), dailyRates: [1_000.01m]);

        var result = await CreateService().PayAsync(5);

        Assert.False(result.Succeeded);
        Assert.True(payments.PaymentRecorded);
        Assert.False(payments.RecordedApproved);
    }

    [Fact]
    public async Task Pay_ForOrderOfAnotherCustomer_Throws()
    {
        orders.Order = TestOrders.Create(Tomorrow, Tomorrow, customerId: 2, dailyRates: [80m]);

        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().PayAsync(5));
        Assert.False(payments.PaymentRecorded);
    }

    [Fact]
    public async Task Pay_ForMissingOrder_Throws()
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().PayAsync(5));
    }

    [Theory]
    [InlineData(RentalOrderStatus.Active)]
    [InlineData(RentalOrderStatus.Returned)]
    [InlineData(RentalOrderStatus.Cancelled)]
    public async Task Pay_ForOrderThatIsNotPending_Throws(RentalOrderStatus status)
    {
        orders.Order = TestOrders.Create(Tomorrow, Tomorrow, status, dailyRates: [80m]);

        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().PayAsync(5));
        Assert.False(payments.PaymentRecorded);
    }

    [Fact]
    public async Task Pay_AfterStartDate_Throws()
    {
        var yesterday = DateOnly.FromDateTime(DateTime.Today.AddDays(-1));
        orders.Order = TestOrders.Create(yesterday, Tomorrow, dailyRates: [80m]);

        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().PayAsync(5));
    }

    [Fact]
    public async Task Pay_WhenOrderChangedMeanwhile_Throws()
    {
        orders.Order = TestOrders.Create(Tomorrow, Tomorrow, dailyRates: [80m]);
        payments.Result = false;

        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().PayAsync(5));
    }

    [Theory]
    [InlineData(10_000, true)]
    [InlineData(10_000.01, false)]
    public void Gateway_ApprovesUpToLimit(decimal amount, bool expected)
    {
        Assert.Equal(expected, new FakePaymentGateway().Authorize(amount));
    }
}

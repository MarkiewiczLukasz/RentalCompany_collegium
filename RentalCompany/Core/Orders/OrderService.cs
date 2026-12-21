using Core.Authentication;
using Core.Domain;
using Data.Entities;
using Data.Orders;

namespace Core.Orders;

internal sealed class OrderService(IOrderRepository orders, IUserAccess userAccess) : IOrderService
{
    private const string NotEditableError = "Zmieniać można tylko własne zamówienie, które nie zostało jeszcze opłacone.";

    public async Task<int> GetAvailabilityAsync(int modelId, DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default)
    {
        await userAccess.RequireUserAsync(cancellationToken);
        RentalDraft.EnsureValidPeriod(new RentalPeriod(startDate, endDate), BusinessDate.Today);
        return await orders.CountAvailableUnitsAsync(modelId, startDate, endDate, cancellationToken);
    }

    public async Task PlaceOrderAsync(DateOnly startDate, DateOnly endDate, IReadOnlyList<OrderLineDto> lines,
        CancellationToken cancellationToken = default)
    {
        var user = await userAccess.RequireUserAsync(cancellationToken);
        var draft = new RentalDraft(new RentalPeriod(startDate, endDate), BusinessDate.Today);
        foreach (var line in lines)
        {
            draft.AddLine(line.ModelId, line.Quantity);
        }

        var confirmedLines = draft.Confirm();
        var customerId = await orders.RequireCustomerIdAsync(user.Id, cancellationToken);
        var orderLines = confirmedLines.Select(line => (line.ModelId, line.Quantity)).ToList();
        if (!await DataErrors.TranslateAsync(() => orders.CreateOrderAsync(customerId, startDate, endDate, orderLines, cancellationToken)))
        {
            throw new BusinessRuleException("Brak wystarczającej liczby wolnych egzemplarzy w wybranym terminie.");
        }
    }

    public async Task AddItemAsync(int orderId, int modelId, CancellationToken cancellationToken = default)
    {
        var order = await RequireEditableOrderAsync(orderId, cancellationToken);
        if (order.Items.Count >= RentalDraft.MaxUnits)
        {
            throw new BusinessRuleException($"Jedno zamówienie może mieć najwyżej {RentalDraft.MaxUnits} sztuk sprzętu.");
        }

        if (!await DataErrors.TranslateAsync(() => orders.AddItemAsync(orderId, modelId, cancellationToken)))
        {
            throw new BusinessRuleException("Brak wolnego egzemplarza tego modelu w terminie zamówienia.");
        }
    }

    public async Task RemoveItemAsync(int orderId, int itemId, CancellationToken cancellationToken = default)
    {
        var order = await RequireEditableOrderAsync(orderId, cancellationToken);
        if (order.Items.All(item => item.Id != itemId))
        {
            throw new BusinessRuleException("Nie ma takiej pozycji w zamówieniu.");
        }

        if (order.Items.Count == 1)
        {
            throw new BusinessRuleException("Zamówienie musi mieć co najmniej jedną pozycję. Anuluj je zamiast usuwać ostatnią.");
        }

        if (!await DataErrors.TranslateAsync(() => orders.RemoveItemAsync(orderId, itemId, cancellationToken)))
        {
            throw new BusinessRuleException(NotEditableError);
        }
    }

    public async Task<IReadOnlyList<OrderDto>> GetMyOrdersAsync(int page = 1, int pageSize = 50, CancellationToken cancellationToken = default)
    {
        var user = await userAccess.RequireUserAsync(cancellationToken);
        var (skip, take) = Guard.Page(page, pageSize);
        var customerId = await orders.GetCustomerIdAsync(user.Id, cancellationToken);
        if (customerId is null)
        {
            return [];
        }

        var list = await orders.GetOrdersAsync(customerId, skip, take, cancellationToken);
        return list.Select(ToDto).ToList();
    }

    public async Task<IReadOnlyList<OrderDto>> GetAllOrdersAsync(int page = 1, int pageSize = 50, CancellationToken cancellationToken = default)
    {
        await userAccess.RequireAdminAsync(cancellationToken);
        var (skip, take) = Guard.Page(page, pageSize);
        var list = await orders.GetOrdersAsync(null, skip, take, cancellationToken);
        return list.Select(ToDto).ToList();
    }

    public async Task CancelOrderAsync(int orderId, CancellationToken cancellationToken = default)
    {
        var user = await userAccess.RequireUserAsync(cancellationToken);
        int? customerId = user.Roles.Contains(AppRoles.Admin)
            ? null
            : await orders.RequireCustomerIdAsync(user.Id, cancellationToken);
        if (!await DataErrors.TranslateAsync(() => orders.CancelOrderAsync(orderId, customerId, cancellationToken)))
        {
            throw new BusinessRuleException("Można anulować tylko własne zamówienie, które nie zostało jeszcze opłacone.");
        }
    }

    private async Task<RentalOrder> RequireEditableOrderAsync(int orderId, CancellationToken cancellationToken)
    {
        var user = await userAccess.RequireUserAsync(cancellationToken);
        var customerId = await orders.RequireCustomerIdAsync(user.Id, cancellationToken);
        var order = await orders.RequireOwnOrderAsync(orderId, customerId, cancellationToken);
        if (order.Status != RentalOrderStatus.Pending)
        {
            throw new BusinessRuleException(NotEditableError);
        }

        return order;
    }

    internal static OrderDto ToDto(RentalOrder order)
    {
        var items = order.Items.Select(item => new OrderItemDto(item.Id, item.UnitId, item.Unit.Model.Name, item.DailyRate)).ToList();
        var charges = OrderCharges.Calculate(order);
        var customerName = $"{order.Customer.FirstName} {order.Customer.LastName}";
        return new OrderDto(order.Id, order.StartDate, order.EndDate, ToStatus(order.Status), order.CreatedAt,
            customerName, items, charges, charges.Sum(charge => charge.Amount));
    }

    internal static OrderStatus ToStatus(RentalOrderStatus status) => status switch
    {
        RentalOrderStatus.Pending => OrderStatus.Pending,
        RentalOrderStatus.Active => OrderStatus.Active,
        RentalOrderStatus.Returned => OrderStatus.Returned,
        RentalOrderStatus.Cancelled => OrderStatus.Cancelled,
        _ => throw new InvalidOperationException($"Nieznany status zamówienia: {status}.")
    };
}

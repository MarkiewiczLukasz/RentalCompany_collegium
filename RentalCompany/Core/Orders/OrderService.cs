using Core.Authentication;
using Data.Entities;
using Data.Orders;

namespace Core.Orders;

internal sealed class OrderService(IOrderRepository orders, IUserAccess userAccess) : IOrderService
{
    private const int MaxRentalDays = 30;
    private const int MaxUnitsPerOrder = 10;

    public async Task<int> GetAvailabilityAsync(int modelId, DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default)
    {
        await userAccess.RequireUserAsync(cancellationToken);
        ValidatePeriod(startDate, endDate);
        return await orders.CountAvailableUnitsAsync(modelId, startDate, endDate, cancellationToken);
    }

    public async Task PlaceOrderAsync(DateOnly startDate, DateOnly endDate, IReadOnlyList<OrderLineDto> lines,
        CancellationToken cancellationToken = default)
    {
        var user = await userAccess.RequireUserAsync(cancellationToken);
        ValidatePeriod(startDate, endDate);
        ValidateLines(lines);

        var customerId = await orders.RequireCustomerIdAsync(user.Id, cancellationToken);
        var orderLines = lines.Select(line => (line.ModelId, line.Quantity)).ToList();
        if (!await orders.CreateOrderAsync(customerId, startDate, endDate, orderLines, cancellationToken))
        {
            throw new BusinessRuleException("Brak wystarczającej liczby wolnych egzemplarzy w wybranym terminie.");
        }
    }

    public async Task<IReadOnlyList<OrderDto>> GetMyOrdersAsync(CancellationToken cancellationToken = default)
    {
        var user = await userAccess.RequireUserAsync(cancellationToken);
        var customerId = await orders.GetCustomerIdAsync(user.Id, cancellationToken);
        if (customerId is null)
        {
            return [];
        }

        var list = await orders.GetOrdersAsync(customerId, cancellationToken);
        return list.Select(ToDto).ToList();
    }

    public async Task<IReadOnlyList<OrderDto>> GetAllOrdersAsync(CancellationToken cancellationToken = default)
    {
        await userAccess.RequireAdminAsync(cancellationToken);
        var list = await orders.GetOrdersAsync(null, cancellationToken);
        return list.Select(ToDto).ToList();
    }

    public async Task CancelOrderAsync(int orderId, CancellationToken cancellationToken = default)
    {
        var user = await userAccess.RequireUserAsync(cancellationToken);
        int? customerId = user.Roles.Contains(AppRoles.Admin)
            ? null
            : await orders.RequireCustomerIdAsync(user.Id, cancellationToken);
        if (!await orders.CancelOrderAsync(orderId, customerId, cancellationToken))
        {
            throw new BusinessRuleException("Można anulować tylko własne zamówienie, które nie zostało jeszcze opłacone.");
        }
    }

    private static void ValidatePeriod(DateOnly startDate, DateOnly endDate)
    {
        if (startDate < BusinessDate.Today)
        {
            throw new BusinessRuleException("Wypożyczenie nie może zaczynać się w przeszłości.");
        }

        if (endDate < startDate)
        {
            throw new BusinessRuleException("Data końca nie może być wcześniejsza niż data początku.");
        }

        if (RentalPricing.RentalDays(startDate, endDate) > MaxRentalDays)
        {
            throw new BusinessRuleException($"Wypożyczenie może trwać najwyżej {MaxRentalDays} dni.");
        }
    }

    private static void ValidateLines(IReadOnlyList<OrderLineDto> lines)
    {
        if (lines.Count == 0)
        {
            throw new BusinessRuleException("Wybierz co najmniej jeden sprzęt.");
        }

        if (lines.Any(line => line.Quantity < 1))
        {
            throw new BusinessRuleException("Ilość sprzętu musi być większa od 0.");
        }

        if (lines.Sum(line => line.Quantity) > MaxUnitsPerOrder)
        {
            throw new BusinessRuleException($"Jedno zamówienie może mieć najwyżej {MaxUnitsPerOrder} sztuk sprzętu.");
        }

        if (lines.Select(line => line.ModelId).Distinct().Count() != lines.Count)
        {
            throw new BusinessRuleException("Każdy model może wystąpić w zamówieniu tylko raz.");
        }
    }

    private static OrderDto ToDto(RentalOrder order)
    {
        var items = order.Items.Select(item => new OrderItemDto(item.Id, item.UnitId, item.Unit.Model.Name, item.DailyRate)).ToList();
        var customerName = $"{order.Customer.FirstName} {order.Customer.LastName}";
        return new OrderDto(order.Id, order.StartDate, order.EndDate, ToStatus(order.Status), order.CreatedAt,
            customerName, items, RentalPricing.TotalPrice(order));
    }

    private static OrderStatus ToStatus(RentalOrderStatus status) => status switch
    {
        RentalOrderStatus.Pending => OrderStatus.Pending,
        RentalOrderStatus.Active => OrderStatus.Active,
        RentalOrderStatus.Returned => OrderStatus.Returned,
        RentalOrderStatus.Cancelled => OrderStatus.Cancelled,
        _ => throw new InvalidOperationException($"Nieznany status zamówienia: {status}.")
    };
}

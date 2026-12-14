namespace Data.Orders;

public sealed record NewOrder(int CustomerId, DateOnly StartDate, DateOnly EndDate, IReadOnlyList<NewOrderLine> Lines);

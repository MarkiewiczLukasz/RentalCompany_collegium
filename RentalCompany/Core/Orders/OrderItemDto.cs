namespace Core.Orders;

public sealed record OrderItemDto(int UnitId, string ModelName, decimal DailyRate);

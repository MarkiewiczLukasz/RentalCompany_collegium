namespace Core.Orders;

public sealed record OrderItemDto(int Id, int UnitId, string ModelName, decimal DailyRate);

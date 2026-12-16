namespace Core.Returns;

public sealed record ReturnItemDto(int OrderItemId, bool IsDamaged, decimal DamageCharge, string? Notes);

namespace Core.Payments;

public sealed record PaymentResultDto(bool Succeeded, decimal Amount);

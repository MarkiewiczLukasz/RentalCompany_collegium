namespace Core.Domain;

internal sealed record ChargeContext(RentalPeriod Period, IReadOnlyList<Money> DailyRates, IReadOnlyList<Money> DamageCharges);

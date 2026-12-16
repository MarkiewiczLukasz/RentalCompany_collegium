namespace Core.Domain;

internal sealed class RentalFeeRule : ChargeRule
{
    public override string Name => "Wypożyczenie";

    public override Money Calculate(ChargeContext context) => Money.Sum(context.DailyRates) * context.Period.Days;
}

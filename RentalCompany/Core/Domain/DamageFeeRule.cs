namespace Core.Domain;

internal sealed class DamageFeeRule : ChargeRule
{
    public override string Name => "Szkody";

    public override Money Calculate(ChargeContext context) => Money.Sum(context.DamageCharges);
}

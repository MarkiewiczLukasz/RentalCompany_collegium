namespace Core.Domain;

internal abstract class ChargeRule
{
    public abstract string Name { get; }

    public abstract Money Calculate(ChargeContext context);
}

namespace Core.Domain;

internal readonly record struct Money
{
    public static readonly Money Zero = new(0m);

    public Money(decimal amount)
    {
        if (amount < 0)
        {
            throw new BusinessRuleException("Kwota nie może być ujemna.");
        }

        if (decimal.Round(amount, 2) != amount)
        {
            throw new BusinessRuleException("Kwota może mieć najwyżej 2 miejsca po przecinku.");
        }

        Amount = amount;
    }

    public decimal Amount { get; }

    public static Money operator +(Money left, Money right)
    {
        return new Money(left.Amount + right.Amount);
    }

    public static Money operator *(Money money, int times)
    {
        return new Money(money.Amount * times);
    }

    public static Money Sum(IEnumerable<Money> values)
    {
        var total = Zero;
        foreach (var value in values)
        {
            total = total + value;
        }

        return total;
    }
}

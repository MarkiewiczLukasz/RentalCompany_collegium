namespace Core.Payments;

internal sealed class FakePaymentGateway : IPaymentGateway
{
    public const decimal Limit = 10_000m;

    public bool Authorize(decimal amount) => amount <= Limit;
}

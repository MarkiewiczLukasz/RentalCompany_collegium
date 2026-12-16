namespace Core.Payments;

internal interface IPaymentGateway
{
    bool Authorize(decimal amount);
}

using Data.Payments;

namespace Tests.Payments;

internal sealed class FakePaymentRepository : IPaymentRepository
{
    public bool Result { get; set; } = true;

    public bool PaymentRecorded { get; private set; }

    public decimal RecordedAmount { get; private set; }

    public bool RecordedApproved { get; private set; }

    public Task<bool> RecordPaymentAsync(int orderId, decimal amount, bool approved, CancellationToken cancellationToken = default)
    {
        PaymentRecorded = true;
        RecordedAmount = amount;
        RecordedApproved = approved;
        return Task.FromResult(Result);
    }
}

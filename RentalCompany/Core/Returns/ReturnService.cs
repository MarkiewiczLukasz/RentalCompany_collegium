using Core.Authentication;
using Data.Entities;
using Data.Returns;

namespace Core.Returns;

internal sealed class ReturnService(IReturnRepository returns, IUserAccess userAccess) : IReturnService
{
    public async Task ReturnOrderAsync(int orderId, IReadOnlyList<ReturnItemDto> items, CancellationToken cancellationToken = default)
    {
        await userAccess.RequireAdminAsync(cancellationToken);
        if (items.Count == 0)
        {
            throw new BusinessRuleException("Podaj wynik oględzin dla każdej pozycji zamówienia.");
        }

        if (items.Select(item => item.OrderItemId).Distinct().Count() != items.Count)
        {
            throw new BusinessRuleException("Każda pozycja zamówienia może być sprawdzona tylko raz.");
        }

        var inspections = items.Select(ToInspection).ToList();
        if (!await DataErrors.TranslateAsync(() => returns.ReturnOrderAsync(orderId, inspections, cancellationToken)))
        {
            throw new BusinessRuleException("Zwrot możliwy jest tylko dla wypożyczonego zamówienia, z oględzinami wszystkich jego pozycji.");
        }
    }

    private static ReturnInspection ToInspection(ReturnItemDto item)
    {
        Guard.Money(item.DamageCharge, 0m, "Opłata za uszkodzenie musi wynosić od 0 do 100 000 zł i mieć najwyżej 2 miejsca po przecinku.");
        if (!item.IsDamaged && item.DamageCharge > 0)
        {
            throw new BusinessRuleException("Opłatę za uszkodzenie można naliczyć tylko za uszkodzony sprzęt.");
        }

        return new ReturnInspection
        {
            OrderItemId = item.OrderItemId,
            IsDamaged = item.IsDamaged,
            DamageCharge = item.DamageCharge,
            Notes = Guard.OptionalText(item.Notes, 500, "Uwagi mogą mieć najwyżej 500 znaków.")
        };
    }
}

using Data.Persistence;

namespace Core;

internal static class DataErrors
{
    private static readonly Dictionary<string, string> Messages = new()
    {
        ["IX_EquipmentCategories_Name"] = "Kategoria o tej nazwie już istnieje.",
        ["IX_RentalOrderItems_OrderId_UnitId"] = "Ten egzemplarz jest już w zamówieniu.",
        ["IX_ReturnInspections_OrderItemId"] = "Ta pozycja ma już protokół zwrotu.",
        ["IX_CustomerProfiles_UserId"] = "To konto ma już profil klienta.",
        ["CK_EquipmentModels_DailyRate"] = "Cena za dzień musi być większa od 0.",
        ["CK_RentalOrderItems_DailyRate"] = "Cena za dzień musi być większa od 0.",
        ["CK_RentalOrders_Period"] = "Data końca nie może być wcześniejsza niż data początku.",
        ["CK_ReturnInspections_DamageCharge"] = "Opłata za uszkodzenie nie może być ujemna.",
        ["CK_MaintenanceRecords_Period"] = "Koniec naprawy nie może być przed jej początkiem.",
        ["CK_Payments_Amount"] = "Kwota płatności musi być większa od 0."
    };

    public static async Task<T> TranslateAsync<T>(Func<Task<T>> databaseCall)
    {
        try
        {
            return await databaseCall();
        }
        catch (DataConstraintException exception)
        {
            throw new BusinessRuleException(MessageFor(exception));
        }
    }

    public static string MessageFor(DataConstraintException exception)
    {
        if (Messages.TryGetValue(exception.ConstraintName, out var message))
        {
            return message;
        }

        if (exception.Kind == ConstraintKind.Unique)
        {
            return "Taki wpis już istnieje.";
        }

        if (exception.Kind == ConstraintKind.Check)
        {
            return "Dane nie spełniają reguł bazy danych.";
        }

        return "Rekord jest powiązany z innymi danymi albo wskazany rekord nie istnieje.";
    }
}

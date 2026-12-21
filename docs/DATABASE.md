# Dane demonstracyjne OBIEG

PostgreSQL 16 działa w usłudze `db` z [compose.yaml](../compose.yaml). [Instrukcja uruchomienia i importu](../README.md) zawiera polecenia dla obu zestawów. Powiązania tabel opisuje [diagram ERD](ERD.md).

## Kolejność uruchamiania

1. Uruchom aplikację. [Inicjalizator](../RentalCompany/Data/Persistence/DatabaseInitializer.cs) stosuje [migracje](../RentalCompany/Data/Persistence/Migrations) i przygotowuje role oraz konta z [DemoAccounts](../RentalCompany/RentalCompany/appsettings.json). Nie ma publicznej rejestracji. [schema.sql](../database/schema.sql) to zapis schematu do wglądu. Nie wykonuj go drugi raz na bazie po migracjach.
2. W oddzielnej bazie demonstracyjnej wgraj [seed.sql](../database/seed.sql). Skrypt czyści tabele domenowe przez `TRUNCATE` i odtwarza dane testowe. Zachowuje konta logowania demo. Nie służy do aktualizacji bazy zawierającej własne zamówienia.
3. Opcjonalnie wgraj [seed-bulk.sql](../database/seed-bulk.sql). Skrypt korzysta z 20 rodzin sprzętu z zestawu podstawowego. Jeśli wykryje stare kategorie numerowane lub konflikt z własną kategorią, przerywa import. Użyj świeżej bazy testowej i powtórz kroki od początku.

## Kontrola wyników

| Tabela | Po seed.sql | Po dodaniu seed-bulk.sql |
|---|---:|---:|
| EquipmentCategories | 20 | 120 |
| EquipmentModels | 20 | 2 020 |
| EquipmentUnits | 40 | 20 040 |
| RentalOrders | 30 | 60 030 |

Wartości dotyczą świeżego importu przed użyciem aplikacji. Katalog pomija 40 zarchiwizowanych modeli z dużego zestawu. Wyświetla więc 1 980 modeli. W widoku administratora sprawdź także archiwum.

Każda rodzina ma pięć dodatkowych kategorii zastosowań, np. „Wiertarki – kątowe”. Są to oddzielne wiersze w płaskim słowniku. Producent OBIEG Demo i nazwy serii to dane syntetyczne. [ModelCard](../RentalCompany/RentalCompany/Components/Pages/ModelCard.cs) przypisuje kategoriom miniaturę rodziny. [Skrypt kontrolny](../scripts/check-categories.py) sprawdza nazwy i pliki WebP.

Duże zamówienia testowe pochodzą z 2025 roku. W raporcie wybierz okres od 1 stycznia do 31 grudnia 2025. Ponowny import dużego zestawu odtwarza wygenerowane rekordy, w tym użytkowników oznaczonych wzorcem `masowyNNNNN@rental.local`. Nie edytuj tych danych, jeżeli planujesz ponowny import.

## Co pokazuje zestaw podstawowy

- zamówienia we wszystkich statusach: zwrócone, wypożyczone, oczekujące na płatność, anulowane
- zamówienia z wieloma pozycjami (relacja N:M)
- płatności udane i trzy odrzucone (kwota powyżej 10 000 zł)
- protokoły zwrotu, w tym uszkodzenia z opłatą, które automatycznie trafiły do naprawy
- naprawy zakończone i dwie trwające (egzemplarze 37 i 39 są niedostępne)
- jeden zarchiwizowany egzemplarz (40)

## Ograniczenia w bazie

- **PK** w każdej tabeli domenowej, **FK** z RESTRICT (CASCADE tylko zamówienie → pozycje → protokoły)
- **UNIQUE:** nazwa kategorii, profil na konto, egzemplarz raz w zamówieniu, jeden protokół na pozycję
- **CHECK:** ceny i kwoty większe od 0 (opłata za szkodę ≥ 0), koniec wypożyczenia i naprawy nie przed początkiem
- **NOT NULL** na wszystkich wymaganych kolumnach

Naruszenie CHECK, UNIQUE lub FK jest rozpoznawane w [Repository.cs](../RentalCompany/Data/Persistence/Repository.cs) (kody PostgreSQL
23514, 23505, 23503) i zamieniane w Core ([DataErrors](../RentalCompany/Core/DataErrors.cs)) na komunikat dla użytkownika.

## Zapytania z raportów

Oba raporty są w [ReportRepository.cs](../RentalCompany/Data/Reports/ReportRepository.cs), zapisane w LINQ, które EF Core tłumaczy na SQL.
Odpowiednik w SQL:

```sql
-- Liczba wypożyczeń według modelu (JOIN + GROUP BY)
SELECT m."Name", c."Name", COUNT(*)
FROM "RentalOrderItems" i
JOIN "RentalOrders" o ON o."Id" = i."OrderId"
JOIN "EquipmentUnits" u ON u."Id" = i."UnitId"
JOIN "EquipmentModels" m ON m."Id" = u."ModelId"
JOIN "EquipmentCategories" c ON c."Id" = m."CategoryId"
WHERE o."Status" IN (1, 2) AND o."StartDate" BETWEEN @from AND @to
GROUP BY m."Name", c."Name"
ORDER BY COUNT(*) DESC, m."Name", c."Name";

-- Miesięczne wpływy z udanych płatności (GROUP BY po miesiącu)
SELECT date_part('month', p."CreatedAt"), COUNT(*), SUM(p."Amount")
FROM "Payments" p
WHERE p."Status" = 0 AND p."CreatedAt" >= @from AND p."CreatedAt" < @to
GROUP BY date_part('month', p."CreatedAt");
```

Wszystkie wartości z formularzy trafiają do zapytań jako parametry, a nie jako doklejony tekst.

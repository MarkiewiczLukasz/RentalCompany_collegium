# Baza danych

PostgreSQL 16 działa w Dockerze (`compose.yaml`), connection string jest w `RentalCompany/RentalCompany/appsettings.json`.
Diagram i opis relacji: [ERD.md](ERD.md).

## Pliki

| Plik | Zawartość |
|---|---|
| `database/schema.sql` | pełny schemat wygenerowany z migracji EF Core (`dotnet ef migrations script`) |
| `database/seed.sql` | dane demonstracyjne: min. 20 wierszy w każdej głównej tabeli |
| `database/seed-bulk.sql` | opcjonalny duży zestaw do testów wydajności: dziesiątki tysięcy rekordów |

## Uruchomienie od zera

Schemat tworzy się w jeden z dwóch sposobów. Nie używaj obu naraz na tej samej bazie.

1. **Zalecane: przez aplikację.** Przy starcie `DatabaseInitializer` wykonuje migracje, tworzy role Admin i User
   oraz konta demo (`admin@rental.local`, `user@rental.local`).
2. **Ręcznie:** `schema.sql` na pustej bazie. Zawiera też wpisy w `__EFMigrationsHistory`, więc aplikacja
   uruchomiona później nie będzie tworzyć tabel drugi raz.

Dane demo ładuje się **po pierwszym starcie aplikacji**, bo seed korzysta z ról i konta `user@rental.local`:

```powershell
docker compose up -d db
Get-Content database/seed.sql | docker compose exec -T db psql -U rental -d rental_company
```

Skrypt można uruchamiać wielokrotnie. Na początku czyści tabele domenowe i klientów `klientNN@rental.local`, więc przywraca
bazę demonstracyjną do stanu początkowego. Konta logowania admina i użytkownika demo zostają.
Na końcu wypisuje liczbę wierszy w każdej głównej tabeli.

Klienci `klient01..klient20@rental.local` mają Id w formacie GUID, tak jak konta tworzone przez Identity, ale nie mają hasła. Służą jako dane w raportach i zamówieniach.
Do logowania używa się kont demo z `appsettings.json` albo nowego konta z rejestracji.

## Duży zestaw danych

`seed-bulk.sql` uruchamia się **po** `seed.sql`. Generuje dane w samym PostgreSQL (`generate_series`),
więc plik jest mały, a ładowanie trwa kilkadziesiąt sekund:

```powershell
Get-Content database/seed-bulk.sql | docker compose exec -T db psql -U rental -d rental_company
```

| Tabela | Wiersze po załadowaniu |
|---|---|
| EquipmentCategories | 120 |
| EquipmentModels | ok. 2 000 |
| EquipmentUnits | ok. 20 000 |
| CustomerProfiles | ok. 10 000 |
| RentalOrders, RentalOrderItems | ok. 60 000 |
| Payments, ReturnInspections | ok. 51 000 |
| MaintenanceRecords | ok. 2 600 |

Masowe zamówienia są z 2025 roku (zwrócone albo anulowane), więc nie blokują sprzętu w bieżących terminach.
Każdy egzemplarz ma swoje zamówienia w odstępach 21 dni, żeby terminy się nie nakładały. Skrypt można
uruchamiać wielokrotnie, bo najpierw usuwa dane z poprzedniego uruchomienia (kategorie „Kategoria NNN” i klienci `masowyNNNNN@rental.local`) i cofa liczniki Id, więc numeracja zostaje ciągła.

Listy zamówień i modeli są stronicowane w bazie (`Skip`/`Take`), więc przy takich ilościach aplikacja
pobiera tylko jedną stronę. Zmierzone czasy na tym zestawie: strona zamówień ok. 55–180 ms, wyszukiwanie
w katalogu ok. 15 ms, dostępność modelu ok. 40 ms, raporty GROUP BY ok. 75 ms, złożenie zamówienia ok. 260 ms.

## Co pokazują dane demo

- zamówienia we wszystkich statusach: zwrócone, wypożyczone, oczekujące na płatność, anulowane
- zamówienia z wieloma pozycjami (relacja N:M)
- płatności udane i trzy odrzucone (kwota powyżej 10 000 zł)
- protokoły zwrotu, w tym uszkodzenia z opłatą, które automatycznie trafiły do naprawy
- naprawy zakończone i dwie trwające (egzemplarze 37 i 39 są niedostępne)
- jeden zarchiwizowany egzemplarz (40)

## Ograniczenia w bazie

- **PK** w każdej tabeli, **FK** z RESTRICT (CASCADE tylko zamówienie → pozycje → protokoły)
- **UNIQUE:** nazwa kategorii, profil na konto, egzemplarz raz w zamówieniu, jeden protokół na pozycję
- **CHECK:** ceny i kwoty większe od 0 (opłata za szkodę ≥ 0), koniec wypożyczenia i naprawy nie przed początkiem
- **NOT NULL** na wszystkich wymaganych kolumnach

Naruszenie CHECK, UNIQUE lub FK jest rozpoznawane w `Data/Persistence/Repository.cs` (kody PostgreSQL
23514, 23505, 23503) i zamieniane w Core (`DataErrors`) na komunikat dla użytkownika.

## Zapytania z raportów

Oba raporty są w `Data/Reports/ReportRepository.cs`, zapisane w LINQ, które EF Core tłumaczy na SQL.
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
ORDER BY COUNT(*) DESC;

-- Miesięczne wpływy z udanych płatności (GROUP BY po miesiącu)
SELECT date_part('month', p."CreatedAt"), COUNT(*), SUM(p."Amount")
FROM "Payments" p
WHERE p."Status" = 0 AND p."CreatedAt" >= @from AND p."CreatedAt" < @to
GROUP BY date_part('month', p."CreatedAt");
```

Wszystkie wartości z formularzy trafiają do zapytań jako parametry, a nie jako doklejony tekst.

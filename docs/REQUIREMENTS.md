# Realizacja wymagań BD i PO2

Ścieżki są względem `RentalCompany/`. Macierz zadań: Jira KAN-40.

## Bazy danych

| Wymaganie | Gdzie w projekcie |
|---|---|
| Min. 4 tabele, relacje 1:N i N:M | `Data/Entities/*`, tabela łącząca `RentalOrderItem`, [ERD](ERD.md) |
| Schemat w 3NF | [ERD.md](ERD.md), sekcja 3NF |
| PK, FK, NOT NULL, CHECK, UNIQUE | atrybuty w `Data/Entities/*`, CHECK w `Data/Persistence/RentalDbContext.cs` |
| PostgreSQL w Dockerze, połączenie w konfiguracji | `compose.yaml`, `RentalCompany/appsettings.json` |
| `schema.sql` i `seed.sql` | `../database/schema.sql`, `../database/seed.sql` |
| Min. 20 wierszy w głównych tabelach | `../database/seed.sql` (na końcu zapytanie COUNT) |
| Pełny CRUD dwóch tabel z FK | `Core/Catalog/CatalogService.cs`: modele i egzemplarze (dodaj, odczytaj, zmień, usuń nieużywane, archiwizuj używane) |
| Wybór wartości FK z listy | `ICatalogService.GetCategoriesAsync` (kategoria modelu), `GetModelsAsync` (model egzemplarza) |
| Lista z JOIN | `Data/Catalog/CatalogRepository.cs` (`Include(model => model.Category)`), `Data/Orders/OrderRepository.cs` |
| Dodawanie i usuwanie powiązań N:M | `IOrderService.AddItemAsync` / `RemoveItemAsync`, `Data/Orders/OrderRepository.cs` |
| Raport GROUP BY | `Data/Reports/ReportRepository.cs`, `Core/Reports/ReportService.cs` |
| Filtrowanie i stronicowanie po stronie bazy | `CatalogRepository.GetModelsAsync` (ILIKE po nazwie i producencie, filtr kategorii, `Skip`/`Take`), `OrderRepository.GetOrdersAsync` (`Skip`/`Take`) |
| Duży zestaw danych | `../database/seed-bulk.sql` (dziesiątki tysięcy rekordów, opis w [DATABASE.md](DATABASE.md)) |
| Walidacja danych | `Core/Guard.cs`, `Core/Domain/*`, walidacja na początku każdego serwisu |
| Parametryzowane zapytania | LINQ w EF Core, `ExecuteSqlAsync` z interpolacją zamienianą na parametry |
| Czytelne błędy CHECK, UNIQUE, FK | `Data/Persistence/Repository.cs` (rozpoznanie), `Core/DataErrors.cs` (komunikat) |
| Ochrona przed podwójną rezerwacją | transakcja + `SELECT ... FOR UPDATE` w `OrderRepository.CreateOrderAsync` i `AddItemAsync` |

## PO2: mechanizmy obiektowe

| # | Mechanizm | Gdzie w projekcie |
|---|---|---|
| 1 | Hermetyzacja | `Core/Domain/RentalDraft.cs`: prywatna lista pozycji, zmiany tylko przez `AddLine` / `RemoveLine` / `Confirm`, na zewnątrz kolekcja tylko do odczytu; serwisy `internal` za interfejsami |
| 2 | Konstruktory | `Core/Domain/Money.cs`, `RentalPeriod.cs`, `RentalDraft.cs`: konstruktory z kontrolą poprawności |
| 3 | Dziedziczenie pojedyncze | `Data/Persistence/Repository.cs` (baza 6 repozytoriów); `RentalFeeRule` i `DamageFeeRule` dziedziczą po `ChargeRule` |
| 5 | Interfejsy | `IPaymentGateway` / `FakePaymentGateway`, interfejsy serwisów Core i repozytoriów Data |
| 6 | Klasy i metody abstrakcyjne | `Core/Domain/ChargeRule.cs` (abstrakcyjne `Name` i `Calculate`), abstrakcyjna klasa `Repository` |
| 7 | Polimorfizm i przesłanianie | `Core/Orders/OrderCharges.cs`: lista `ChargeRule[]` liczona przez wspólny typ; `override` w obu regułach |
| 8 | Kompozycja i agregacja | `RentalDraft` składa się z `RentalDraftLine` (kompozycja); pozycje wskazują istniejące modele (agregacja) |
| 9 | Funkcje anonimowe | lambdy w `Where`, `Select`, `GroupBy` w repozytoriach i serwisach |
| 10 | Wyjątki | `Core/BusinessRuleException.cs` (domenowy), `Data/Persistence/DataConstraintException.cs` (trwałość) |
| 11 | Refleksja | `Core/Reports/CsvExporter.cs` czyta właściwości i atrybut `ReportColumnAttribute` |
| 12 | Przeciążanie operatorów | `Core/Domain/Money.cs`: `operator +` (suma kwot) i `operator *` (kwota × liczba dni) |
| 13 | Elementy statyczne | `Money.Zero`, `Money.Sum`, statyczne klasy `Guard`, `BusinessDate`, `OrderCharges`, `CsvExporter<T>` |
| 14 | Typy generyczne | `CsvExporter<T>` dla `RentalsByModelRow` i `MonthlyRevenueRow`; `Repository.UseDbAsync<T>`; `DataErrors.TranslateAsync<T>` |

Każdy mechanizm ma testy w `Tests/` (np. `Tests/Domain`, `Tests/Reports/CsvExporterTests.cs`).

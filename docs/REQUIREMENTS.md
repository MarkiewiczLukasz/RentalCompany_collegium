# Realizacja wymagań BD i PO2

Macierz projektu KAN-40. Kliknij nazwę pliku, aby przejść do implementacji na bieżącej gałęzi. [Uruchomienie](../README.md) · [Dane testowe](DATABASE.md) · [Architektura](DEVELOPMENT.md)

## Bazy danych

| Wymaganie | Gdzie w projekcie |
|---|---|
| Min. 4 tabele, relacje 1:N i N:M | [Entities](../RentalCompany/Data/Entities), tabela łącząca [RentalOrderItem.cs](../RentalCompany/Data/Entities/RentalOrderItem.cs), [ERD](ERD.md) |
| Schemat w 3NF | [Uzasadnienie 3NF](ERD.md#trzecia-postać-normalna-3nf) |
| PK, FK, NOT NULL, CHECK, UNIQUE | atrybuty w [Entities](../RentalCompany/Data/Entities), CHECK w [RentalDbContext.cs](../RentalCompany/Data/Persistence/RentalDbContext.cs) |
| PostgreSQL w Dockerze, połączenie w konfiguracji | [compose.yaml](../compose.yaml), [appsettings.json](../RentalCompany/RentalCompany/appsettings.json), [inicjalizacja bazy](../RentalCompany/Data/Persistence/DatabaseInitializer.cs) |
| Schemat i dane demonstracyjne | [schema.sql](../database/schema.sql), [seed.sql](../database/seed.sql) |
| Min. 20 wierszy w głównych tabelach | [seed.sql](../database/seed.sql) (na końcu zapytanie COUNT) |
| Pełny CRUD dwóch tabel z FK | [CatalogService.cs](../RentalCompany/Core/Catalog/CatalogService.cs): modele i egzemplarze (dodaj, odczytaj, zmień, usuń nieużywane, archiwizuj używane) |
| Wybór wartości FK z listy | [ICatalogService.cs](../RentalCompany/Core/Catalog/ICatalogService.cs) i [EquipmentAdmin.razor](../RentalCompany/RentalCompany/Components/Pages/EquipmentAdmin.razor) (kategoria modelu i egzemplarze wybranego modelu) |
| Lista z JOIN | [CatalogRepository.cs](../RentalCompany/Data/Catalog/CatalogRepository.cs) (`Include(model => model.Category)`), [OrderRepository.cs](../RentalCompany/Data/Orders/OrderRepository.cs) |
| Dodawanie i usuwanie powiązań N:M | [IOrderService.cs](../RentalCompany/Core/Orders/IOrderService.cs) (metody `AddItemAsync` i `RemoveItemAsync`), [OrderRepository.cs](../RentalCompany/Data/Orders/OrderRepository.cs) |
| Raport GROUP BY | [ReportRepository.cs](../RentalCompany/Data/Reports/ReportRepository.cs), [ReportService.cs](../RentalCompany/Core/Reports/ReportService.cs) |
| Filtrowanie i stronicowanie po stronie bazy | [BrowseService.cs](../RentalCompany/Core/BrowseService.cs) sprawdza uprawnienia. [CatalogRepository.cs](../RentalCompany/Data/Catalog/CatalogRepository.cs) filtruje przez ILIKE. [BrowseRepository.cs](../RentalCompany/Data/Browse/BrowseRepository.cs) sortuje i pobiera zakres przez `Skip` i `Take`. |
| Lista modeli i dostępność | [Catalog.razor](../RentalCompany/RentalCompany/Components/Pages/Catalog.razor), [ModelCard.cs](../RentalCompany/RentalCompany/Components/Pages/ModelCard.cs), [kontrola WebP](../scripts/check-categories.py) |
| Przewijanie listy sprzętu | [EquipmentAdmin.razor](../RentalCompany/RentalCompany/Components/Pages/EquipmentAdmin.razor) (Virtualize i ProvideModels), [BrowseTests.cs](../RentalCompany/Tests/BrowseTests.cs) |
| Zamówienia, statusy i raporty | [OrderList.razor](../RentalCompany/RentalCompany/Components/Pages/OrderList.razor), [Pager.razor](../RentalCompany/RentalCompany/Components/Pages/Pager.razor), [RentalReports.razor](../RentalCompany/RentalCompany/Components/Pages/RentalReports.razor) |
| Logowanie i sesje | [Login.cshtml.cs](../RentalCompany/RentalCompany/Pages/Account/Login.cshtml.cs), [UserSession.cs](../RentalCompany/Data/Authentication/UserSession.cs), [sesje i role](DEVELOPMENT.md#logowanie-i-sesje) |
| Duży zestaw danych | [seed-bulk.sql](../database/seed-bulk.sql) (dziesiątki tysięcy rekordów, opis w [DATABASE.md](DATABASE.md)) |
| Walidacja danych | [Guard.cs](../RentalCompany/Core/Guard.cs), [Domain](../RentalCompany/Core/Domain), walidacja na początku każdego serwisu |
| Parametryzowane zapytania | LINQ w EF Core, [OrderRepository.cs](../RentalCompany/Data/Orders/OrderRepository.cs) i `ExecuteSqlAsync` z interpolacją zamienianą na parametry |
| Czytelne błędy CHECK, UNIQUE, FK | [Repository.cs](../RentalCompany/Data/Persistence/Repository.cs) (rozpoznanie), [DataErrors.cs](../RentalCompany/Core/DataErrors.cs) (komunikat) |
| Ochrona przed podwójną rezerwacją | transakcja + `SELECT ... FOR UPDATE` w [OrderRepository.cs](../RentalCompany/Data/Orders/OrderRepository.cs) (metody `CreateOrderAsync` i `AddItemAsync`) |

## PO2: mechanizmy obiektowe

| # | Mechanizm | Gdzie w projekcie |
|---|---|---|
| 1 | Hermetyzacja | [RentalDraft.cs](../RentalCompany/Core/Domain/RentalDraft.cs): prywatna lista pozycji, zmiany tylko przez `AddLine` / `RemoveLine` / `Confirm`, na zewnątrz kolekcja tylko do odczytu; serwisy `internal` za interfejsami |
| 2 | Konstruktory | [Money.cs](../RentalCompany/Core/Domain/Money.cs), [RentalPeriod.cs](../RentalCompany/Core/Domain/RentalPeriod.cs), [RentalDraft.cs](../RentalCompany/Core/Domain/RentalDraft.cs): konstruktory z kontrolą poprawności |
| 3 | Dziedziczenie pojedyncze | [Repository.cs](../RentalCompany/Data/Persistence/Repository.cs) (klasa bazowa repozytoriów). [RentalFeeRule.cs](../RentalCompany/Core/Domain/RentalFeeRule.cs) i [DamageFeeRule.cs](../RentalCompany/Core/Domain/DamageFeeRule.cs) dziedziczą po [ChargeRule.cs](../RentalCompany/Core/Domain/ChargeRule.cs) |
| 5 | Interfejsy | [IPaymentGateway.cs](../RentalCompany/Core/Payments/IPaymentGateway.cs) / [FakePaymentGateway.cs](../RentalCompany/Core/Payments/FakePaymentGateway.cs), interfejsy serwisów Core i repozytoriów Data |
| 6 | Klasy i metody abstrakcyjne | [ChargeRule.cs](../RentalCompany/Core/Domain/ChargeRule.cs) (abstrakcyjne `Name` i `Calculate`), abstrakcyjna klasa [Repository.cs](../RentalCompany/Data/Persistence/Repository.cs) |
| 7 | Polimorfizm i przesłanianie | [OrderCharges.cs](../RentalCompany/Core/Orders/OrderCharges.cs): lista `ChargeRule[]` liczona przez wspólny typ; `override` w obu regułach |
| 8 | Kompozycja i agregacja | [RentalDraft.cs](../RentalCompany/Core/Domain/RentalDraft.cs) tworzy pozycje [RentalDraftLine.cs](../RentalCompany/Core/Domain/RentalDraftLine.cs) (kompozycja). Pozycje wskazują istniejące modele (agregacja) |
| 9 | Funkcje anonimowe | lambdy w `Where`, `Select`, `GroupBy` w [ReportRepository.cs](../RentalCompany/Data/Reports/ReportRepository.cs) |
| 10 | Wyjątki | [BusinessRuleException.cs](../RentalCompany/Core/BusinessRuleException.cs) (domenowy), [DataConstraintException.cs](../RentalCompany/Data/Persistence/DataConstraintException.cs) (trwałość) |
| 11 | Refleksja | [CsvExporter.cs](../RentalCompany/Core/Reports/CsvExporter.cs) czyta właściwości i atrybut [ReportColumnAttribute.cs](../RentalCompany/Core/Reports/ReportColumnAttribute.cs) |
| 12 | Przeciążanie operatorów | [Money.cs](../RentalCompany/Core/Domain/Money.cs): `operator +` (suma kwot) i `operator *` (kwota × liczba dni) |
| 13 | Elementy statyczne | [Money.cs](../RentalCompany/Core/Domain/Money.cs) (Zero i Sum), [Guard.cs](../RentalCompany/Core/Guard.cs), [BusinessDate.cs](../RentalCompany/Core/BusinessDate.cs), [OrderCharges.cs](../RentalCompany/Core/Orders/OrderCharges.cs), [CsvExporter.cs](../RentalCompany/Core/Reports/CsvExporter.cs) |
| 14 | Typy generyczne | [CsvExporter.cs](../RentalCompany/Core/Reports/CsvExporter.cs) dla [RentalsByModelRow.cs](../RentalCompany/Core/Reports/RentalsByModelRow.cs) i [MonthlyRevenueRow.cs](../RentalCompany/Core/Reports/MonthlyRevenueRow.cs), [Repository.cs](../RentalCompany/Data/Persistence/Repository.cs) (UseDbAsync), [DataErrors.cs](../RentalCompany/Core/DataErrors.cs) (TranslateAsync) |

Testy znajdują się w [Tests](../RentalCompany/Tests) (np. [Domain](../RentalCompany/Tests/Domain), [CsvExporterTests.cs](../RentalCompany/Tests/Reports/CsvExporterTests.cs)).

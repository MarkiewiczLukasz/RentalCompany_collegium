# Model danych (ERD)

Diagram odpowiada migracjom w [EF Core](../RentalCompany/Data/Persistence/Migrations) i plikowi [schema.sql](../database/schema.sql).
Tabele ASP.NET Identity (role, tokeny, loginy) są pominięte poza `AspNetUsers`, z którą łączy się profil klienta.

```mermaid
erDiagram
    EquipmentCategories ||--o{ EquipmentModels : "zawiera"
    EquipmentModels ||--o{ EquipmentUnits : "ma egzemplarze"
    AspNetUsers ||--o{ UserSessions : "ma sesje"
    AspNetUsers ||--o| CustomerProfiles : "ma profil"
    CustomerProfiles ||--o{ RentalOrders : "składa"
    RentalOrders ||--|{ RentalOrderItems : "zawiera"
    EquipmentUnits ||--o{ RentalOrderItems : "jest wypożyczany"
    RentalOrderItems ||--o| ReturnInspections : "ma protokół zwrotu"
    EquipmentUnits ||--o{ MaintenanceRecords : "trafia do naprawy"
    RentalOrders ||--o{ Payments : "jest opłacane"

    EquipmentCategories {
        int Id PK
        varchar Name UK "max 100"
    }
    EquipmentModels {
        int Id PK
        varchar Name "max 150"
        varchar Manufacturer "max 100"
        numeric DailyRate "CHECK > 0"
        text Description "NULL"
        bool IsArchived
        int CategoryId FK
    }
    EquipmentUnits {
        int Id PK "numer na naklejce"
        date PurchaseDate
        bool IsArchived
        int ModelId FK
    }
    AspNetUsers {
        text Id PK
        varchar Email
        varchar NormalizedUserName UK
    }
    UserSessions {
        varchar Id PK "max 32"
        text UserId FK
        timestamptz CreatedAt
        timestamptz ExpiresAt "CHECK > CreatedAt"
    }
    CustomerProfiles {
        int Id PK
        varchar FirstName "max 100"
        varchar LastName "max 100"
        text UserId FK,UK
    }
    RentalOrders {
        int Id PK
        date StartDate
        date EndDate "CHECK >= StartDate"
        int Status "0 Pending, 1 Active, 2 Returned, 3 Cancelled"
        timestamptz CreatedAt
        int CustomerId FK
    }
    RentalOrderItems {
        int Id PK
        numeric DailyRate "kopia ceny, CHECK > 0"
        int OrderId FK
        int UnitId FK
    }
    ReturnInspections {
        int Id PK
        timestamptz InspectedAt
        bool IsDamaged
        numeric DamageCharge "CHECK >= 0"
        varchar Notes "NULL, max 500"
        int OrderItemId FK,UK
    }
    MaintenanceRecords {
        int Id PK
        date StartDate
        date EndDate "NULL = w naprawie, CHECK >= StartDate"
        varchar Description "max 500"
        int UnitId FK
    }
    Payments {
        int Id PK
        numeric Amount "CHECK > 0"
        int Status "0 Succeeded, 1 Declined"
        timestamptz CreatedAt
        int OrderId FK
    }
```

## Relacje

| Relacja | Typ | Jak zrealizowana |
|---|---|---|
| kategoria → modele | 1:N | `EquipmentModels.CategoryId` (FK, RESTRICT) |
| model → egzemplarze | 1:N | `EquipmentUnits.ModelId` (FK, RESTRICT) |
| konto → sesje | 1:N | [UserSessions.UserId](../RentalCompany/Data/Authentication/UserSession.cs) (FK, CASCADE) |
| konto → profil klienta | 1:0..1 | `CustomerProfiles.UserId` (FK + UNIQUE) |
| klient → zamówienia | 1:N | `RentalOrders.CustomerId` (FK, RESTRICT) |
| zamówienie ↔ egzemplarz | **N:M** | tabela łącząca `RentalOrderItems`, UNIQUE (`OrderId`, `UnitId`) |
| pozycja → protokół zwrotu | 1:0..1 | `ReturnInspections.OrderItemId` (FK + UNIQUE) |
| egzemplarz → naprawy | 1:N | `MaintenanceRecords.UnitId` (FK, RESTRICT) |
| zamówienie → płatności | 1:N | `Payments.OrderId` (FK, RESTRICT), w tym próby odrzucone |

Usunięcie zamówienia usuwa jego pozycje i protokoły (CASCADE). Usunięcie konta usuwa także jego sesje. Pozostałe klucze obce na diagramie mają RESTRICT,
więc nie da się usunąć sprzętu, klienta ani zamówienia z płatnościami, jeśli ma historię. Używany sprzęt
się archiwizuje (`IsArchived`).

## Trzecia postać normalna (3NF)

- Każda tabela ma klucz główny `Id`, a każda kolumna przechowuje jedną wartość (1NF).
- Klucze główne są pojedynczymi kolumnami, więc nie ma zależności od części klucza (2NF).
- Kolumny zależą tylko od klucza swojej tabeli (3NF): nazwa kategorii jest w `EquipmentCategories`,
  a nie w modelu; cena dzienna i producent są w modelu, a nie w każdym egzemplarzu; dane klienta są
  w profilu, a nie w zamówieniu.
- `RentalOrderItems.DailyRate` nie łamie 3NF: to cena **z chwili zamówienia**, a nie kopia bieżącej ceny
  modelu. Zmiana cennika nie może zmieniać starych zamówień, więc ta wartość zależy od pozycji, nie od modelu.
- Kwoty zamówienia (suma za wypożyczenie i szkody) nie są zapisywane, tylko liczone z pozycji i protokołów.

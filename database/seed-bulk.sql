-- Duży zestaw danych do testów wydajności. Uruchamiać po seed.sql.
-- Dodaje ok. 100 kategorii, 2 000 modeli, 20 000 egzemplarzy, 10 000 klientów, 60 000 zamówień i pozycji,
-- ok. 51 000 płatności i protokołów zwrotu oraz ok. 2 500 napraw.
-- Wszystkie masowe zamówienia są historyczne (zwrócone albo anulowane), więc nie blokują sprzętu.
-- Tylko baza demonstracyjna. Rodziny z seed.sql + pięć zastosowań każdej rodziny.
-- Nazwy serii i producent OBIEG Demo są fikcyjne. Warianty nie są kartami producentów.
BEGIN;

CREATE TEMP TABLE families (
    family text PRIMARY KEY, code text UNIQUE, variants text[], purpose text
) ON COMMIT DROP;
INSERT INTO families VALUES
('Kosiarki','KO',ARRAY['do małych ogrodów','do parków','do wysokiej trawy','z mulczowaniem','z napędem'],'Koszenie trawników'),
('Wiertarki','WI',ARRAY['udarowe','akumulatorowe','kątowe','do metalu','do drewna'],'Wiercenie otworów'),
('Szlifierki','SZ',ARRAY['mimośrodowe','oscylacyjne','taśmowe','kątowe','do gipsu'],'Obróbka powierzchni'),
('Piły','PI',ARRAY['łańcuchowe','do gałęzi','do drewna opałowego','do prac leśnych','do pielęgnacji drzew'],'Cięcie drewna'),
('Rusztowania','RU',ARRAY['elewacyjne','przejezdne','modułowe','do wnętrz','schodowe'],'Prace na wysokości'),
('Drabiny','DR',ARRAY['przystawne','rozstawne','wielofunkcyjne','wysuwane','magazynowe'],'Dostęp do wyższych stanowisk'),
('Myjki ciśnieniowe','MY',ARRAY['do tarasów','do pojazdów','do elewacji','do kostki brukowej','do maszyn'],'Czyszczenie strumieniem wody'),
('Odkurzacze przemysłowe','OD',ARRAY['do pyłu','do pracy na mokro','do wiórów','do warsztatu','do elektronarzędzi'],'Porządkowanie stanowiska pracy'),
('Agregaty prądotwórcze','AG',ARRAY['inwerterowe','jednofazowe','trójfazowe','wyciszone','do zasilania awaryjnego'],'Zasilanie urządzeń poza siecią'),
('Betoniarki','BE',ARRAY['przenośne','wolnospadowe','do prac ogrodowych','na budowę','do remontów'],'Przygotowanie mieszanek budowlanych'),
('Zagęszczarki','ZA',ARRAY['jednokierunkowe','rewersyjne','do podsypki','do nawierzchni brukowych','do wykopów'],'Zagęszczanie podłoża'),
('Nagrzewnice','NA',ARRAY['olejowe','gazowe','elektryczne','do warsztatów','do hal'],'Czasowe ogrzewanie pomieszczeń'),
('Osuszacze','OS',ARRAY['kondensacyjne','adsorpcyjne','do piwnic','do tynków','po zalaniu'],'Usuwanie nadmiaru wilgoci'),
('Kompresory','KOA',ARRAY['olejowe','bezolejowe','do lakierowania','do narzędzi pneumatycznych','warsztatowe'],'Zasilanie sprężonym powietrzem'),
('Spawarki','SP',ARRAY['MIG/MAG','TIG','MMA','inwerterowe','wieloprocesowe'],'Łączenie elementów metalowych'),
('Glebogryzarki','GL',ARRAY['spalinowe','elektryczne','do grządek','do sadów','do szklarni'],'Spulchnianie gleby'),
('Nożyce do żywopłotu','NO',ARRAY['akumulatorowe','elektryczne','spalinowe','na wysięgniku','do formowania krzewów'],'Pielęgnacja zieleni'),
('Dmuchawy do liści','DM',ARRAY['akumulatorowe','plecakowe','elektryczne','spalinowe','z funkcją odkurzania'],'Usuwanie liści ze ścieżek'),
('Przyczepy','PR',ARRAY['jednoosiowe','dwuosiowe','z plandeką','do maszyn','do przewozu materiałów'],'Transport ładunków'),
('Lasery budowlane','LA',ARRAY['krzyżowe','liniowe','rotacyjne','punktowe','do prac wykończeniowych'],'Wyznaczanie poziomów i pionów');

CREATE TEMP TABLE subcategories ON COMMIT DROP AS
SELECT f.family || ' – ' || v.label AS name, f.code || v.n AS code, f.purpose, m."DailyRate" AS rate
FROM families f
JOIN "EquipmentCategories" base ON base."Name" = f.family
JOIN "EquipmentModels" m ON m."CategoryId" = base."Id" AND m."Id" BETWEEN 1 AND 20
CROSS JOIN LATERAL unnest(f.variants) WITH ORDINALITY AS v(label,n);

DO $$
BEGIN
    IF (SELECT count(*) FROM subcategories) <> 100 OR EXISTS (
        SELECT 1 FROM "EquipmentCategories" WHERE "Name" ~ '^Kategoria [0-9]{3}$'
    ) THEN
        RAISE EXCEPTION 'Zacznij od seed.sql w pustej bazie demonstracyjnej.';
    END IF;
    IF EXISTS (
        SELECT 1 FROM "EquipmentCategories" c JOIN subcategories s ON s.name = c."Name"
        LEFT JOIN "EquipmentModels" m ON m."CategoryId" = c."Id"
        WHERE m."Manufacturer" IS DISTINCT FROM 'OBIEG Demo'
    ) THEN
        RAISE EXCEPTION 'Konflikt z kategorią użytkownika. Import przerwany.';
    END IF;
END $$;

DELETE FROM "Payments" WHERE "OrderId" IN (
    SELECT o."Id" FROM "RentalOrders" o JOIN "CustomerProfiles" c ON c."Id" = o."CustomerId" WHERE c."UserId" IN (SELECT "Id" FROM "AspNetUsers" WHERE "NormalizedEmail" ~ '^MASOWY[0-9]{5}@RENTAL[.]LOCAL$'));
DELETE FROM "RentalOrders" WHERE "CustomerId" IN (SELECT "Id" FROM "CustomerProfiles" WHERE "UserId" IN (SELECT "Id" FROM "AspNetUsers" WHERE "NormalizedEmail" ~ '^MASOWY[0-9]{5}@RENTAL[.]LOCAL$'));
DELETE FROM "MaintenanceRecords" WHERE "UnitId" IN (
    SELECT u."Id" FROM "EquipmentUnits" u
    JOIN "EquipmentModels" m ON m."Id" = u."ModelId"
    JOIN "EquipmentCategories" c ON c."Id" = m."CategoryId"
    WHERE c."Name" IN (SELECT name FROM subcategories));
DELETE FROM "EquipmentUnits" WHERE "ModelId" IN (
    SELECT m."Id" FROM "EquipmentModels" m JOIN "EquipmentCategories" c ON c."Id" = m."CategoryId" WHERE c."Name" IN (SELECT name FROM subcategories));
DELETE FROM "EquipmentModels" WHERE "CategoryId" IN (SELECT "Id" FROM "EquipmentCategories" WHERE "Name" IN (SELECT name FROM subcategories));
DELETE FROM "EquipmentCategories" WHERE "Name" IN (SELECT name FROM subcategories);
DELETE FROM "CustomerProfiles" WHERE "UserId" IN (SELECT "Id" FROM "AspNetUsers" WHERE "NormalizedEmail" ~ '^MASOWY[0-9]{5}@RENTAL[.]LOCAL$');
DELETE FROM "AspNetUsers" WHERE "NormalizedEmail" ~ '^MASOWY[0-9]{5}@RENTAL[.]LOCAL$';

SELECT setval(pg_get_serial_sequence('"EquipmentCategories"', 'Id'), COALESCE(MAX("Id"), 0) + 1, false) FROM "EquipmentCategories";
SELECT setval(pg_get_serial_sequence('"EquipmentModels"', 'Id'), COALESCE(MAX("Id"), 0) + 1, false) FROM "EquipmentModels";
SELECT setval(pg_get_serial_sequence('"EquipmentUnits"', 'Id'), COALESCE(MAX("Id"), 0) + 1, false) FROM "EquipmentUnits";
SELECT setval(pg_get_serial_sequence('"CustomerProfiles"', 'Id'), COALESCE(MAX("Id"), 0) + 1, false) FROM "CustomerProfiles";
SELECT setval(pg_get_serial_sequence('"RentalOrders"', 'Id'), COALESCE(MAX("Id"), 0) + 1, false) FROM "RentalOrders";
SELECT setval(pg_get_serial_sequence('"RentalOrderItems"', 'Id'), COALESCE(MAX("Id"), 0) + 1, false) FROM "RentalOrderItems";
SELECT setval(pg_get_serial_sequence('"Payments"', 'Id'), COALESCE(MAX("Id"), 0) + 1, false) FROM "Payments";
SELECT setval(pg_get_serial_sequence('"ReturnInspections"', 'Id'), COALESCE(MAX("Id"), 0) + 1, false) FROM "ReturnInspections";
SELECT setval(pg_get_serial_sequence('"MaintenanceRecords"', 'Id'), COALESCE(MAX("Id"), 0) + 1, false) FROM "MaintenanceRecords";

INSERT INTO "EquipmentCategories" ("Name")
SELECT name FROM subcategories ORDER BY code;

INSERT INTO "EquipmentModels" ("Name", "Manufacturer", "DailyRate", "Description", "IsArchived", "CategoryId")
SELECT s.name || ' ' || s.code || '-' || lpad(g::text, 2, '0'), 'OBIEG Demo',
       round(s.rate * (0.65 + 0.04 * g), 2),
       s.purpose || '. ' || (ARRAY['Wariant podstawowy','Zestaw z akcesoriami','Zestaw rozszerzony','Zestaw serwisowy'])[1 + (g-1)/5] || '.',
       g = 20 AND right(s.code,1) IN ('2','4'), c."Id"
FROM subcategories s
JOIN "EquipmentCategories" c ON c."Name" = s.name
CROSS JOIN generate_series(1,20) g
ORDER BY s.code, g;

INSERT INTO "EquipmentUnits" ("PurchaseDate", "IsArchived", "ModelId")
SELECT DATE '2023-01-01' + ((m."Id" * 7 + g * 51) % 700), g = 10 AND m."Id" % 10 = 0, m."Id"
FROM "EquipmentModels" m
JOIN "EquipmentCategories" c ON c."Id" = m."CategoryId"
JOIN subcategories s ON s.name = c."Name"
CROSS JOIN generate_series(1,10) g
ORDER BY m."Id", g;

INSERT INTO "AspNetUsers" ("Id", "UserName", "NormalizedUserName", "Email", "NormalizedEmail", "EmailConfirmed",
    "PasswordHash", "SecurityStamp", "ConcurrencyStamp", "PhoneNumber", "PhoneNumberConfirmed", "TwoFactorEnabled",
    "LockoutEnd", "LockoutEnabled", "AccessFailedCount")
SELECT gen_random_uuid()::text,
       'masowy' || lpad(g::text, 5, '0') || '@rental.local',
       upper('masowy' || lpad(g::text, 5, '0') || '@rental.local'),
       'masowy' || lpad(g::text, 5, '0') || '@rental.local',
       upper('masowy' || lpad(g::text, 5, '0') || '@rental.local'),
       true, NULL, upper(gen_random_uuid()::text), gen_random_uuid()::text, NULL, false, false, NULL, true, 0
FROM generate_series(1, 10000) g;

INSERT INTO "AspNetUserRoles" ("UserId", "RoleId")
SELECT u."Id", r."Id" FROM "AspNetUsers" u CROSS JOIN "AspNetRoles" r
WHERE u."NormalizedEmail" ~ '^MASOWY[0-9]{5}@RENTAL[.]LOCAL$' AND r."NormalizedName" = 'USER';

INSERT INTO "CustomerProfiles" ("FirstName", "LastName", "UserId")
SELECT (ARRAY['Anna', 'Piotr', 'Katarzyna', 'Tomasz', 'Magdalena', 'Paweł', 'Agnieszka', 'Michał', 'Joanna', 'Krzysztof'])[1 + g % 10],
       (ARRAY['Nowak', 'Kowalczyk', 'Wiśniewska', 'Wójcik', 'Kamiński', 'Lewandowska', 'Zieliński', 'Szymańska', 'Woźniak', 'Mazur'])[1 + (g / 10) % 10],
       u."Id"
FROM generate_series(1, 10000) g
JOIN "AspNetUsers" u ON u."NormalizedEmail" = upper('masowy' || lpad(g::text, 5, '0') || '@rental.local');

CREATE TEMP TABLE bulk_plan ON COMMIT DROP AS
WITH customers AS (
    SELECT array_agg("Id" ORDER BY "Id") AS ids FROM "CustomerProfiles" WHERE "UserId" IN (SELECT "Id" FROM "AspNetUsers" WHERE "NormalizedEmail" ~ '^MASOWY[0-9]{5}@RENTAL[.]LOCAL$')
), units AS (
    SELECT u."Id" AS unit_id, m."DailyRate" AS rate
    FROM "EquipmentUnits" u
    JOIN "EquipmentModels" m ON m."Id" = u."ModelId"
    JOIN "EquipmentCategories" c ON c."Id" = m."CategoryId"
    WHERE c."Name" IN (SELECT name FROM subcategories)
)
SELECT (SELECT COALESCE(MAX("Id"), 0) FROM "RentalOrders") + row_number() OVER (ORDER BY units.unit_id, k) AS order_id,
       units.unit_id,
       units.rate,
       DATE '2025-01-06' + (units.unit_id % 280) + k * 21 AS start_date,
       (SELECT ids FROM customers)[1 + (units.unit_id + k) % 10000] AS customer_id,
       CASE WHEN (units.unit_id + k) % 7 = 0 THEN 3 ELSE 2 END AS status
FROM units CROSS JOIN generate_series(0, 2) k;

INSERT INTO "RentalOrders" ("Id", "StartDate", "EndDate", "Status", "CreatedAt", "CustomerId")
SELECT order_id, start_date, start_date + 2, status, (start_date - 5)::timestamp AT TIME ZONE 'UTC', customer_id
FROM bulk_plan;

INSERT INTO "RentalOrderItems" ("DailyRate", "OrderId", "UnitId")
SELECT rate, order_id, unit_id FROM bulk_plan;

INSERT INTO "Payments" ("Amount", "Status", "CreatedAt", "OrderId")
SELECT rate * 3, 0, (start_date - 4)::timestamp AT TIME ZONE 'UTC' + INTERVAL '10 hours', order_id
FROM bulk_plan WHERE status = 2;

INSERT INTO "ReturnInspections" ("InspectedAt", "IsDamaged", "DamageCharge", "Notes", "OrderItemId")
SELECT (p.start_date + 2)::timestamp AT TIME ZONE 'UTC' + INTERVAL '17 hours',
       p.order_id % 20 = 0,
       CASE WHEN p.order_id % 20 = 0 THEN 50 + ((p.order_id / 20) % 5) * 25 ELSE 0 END,
       CASE WHEN p.order_id % 20 = 0 THEN (ARRAY['Uszkodzenie mocowania','Pęknięcie elementu','Uszkodzenie powłoki ochronnej'])[1 + (p.order_id / 20) % 3] END,
       i."Id"
FROM bulk_plan p JOIN "RentalOrderItems" i ON i."OrderId" = p.order_id
WHERE p.status = 2;

INSERT INTO "MaintenanceRecords" ("StartDate", "EndDate", "Description", "UnitId")
SELECT start_date + 2, start_date + 5, (ARRAY['Wymiana mocowania','Wymiana pękniętego elementu','Odtworzenie powłoki ochronnej'])[1 + (order_id / 20) % 3], unit_id
FROM bulk_plan WHERE status = 2 AND order_id % 20 = 0;

SELECT setval(pg_get_serial_sequence('"RentalOrders"', 'Id'), (SELECT MAX("Id") FROM "RentalOrders"));

COMMIT;

ANALYZE;

SELECT 'EquipmentCategories' AS tabela, COUNT(*) AS wiersze FROM "EquipmentCategories"
UNION ALL SELECT 'EquipmentModels', COUNT(*) FROM "EquipmentModels"
UNION ALL SELECT 'EquipmentUnits', COUNT(*) FROM "EquipmentUnits"
UNION ALL SELECT 'CustomerProfiles', COUNT(*) FROM "CustomerProfiles"
UNION ALL SELECT 'RentalOrders', COUNT(*) FROM "RentalOrders"
UNION ALL SELECT 'RentalOrderItems', COUNT(*) FROM "RentalOrderItems"
UNION ALL SELECT 'Payments', COUNT(*) FROM "Payments"
UNION ALL SELECT 'ReturnInspections', COUNT(*) FROM "ReturnInspections"
UNION ALL SELECT 'MaintenanceRecords', COUNT(*) FROM "MaintenanceRecords";

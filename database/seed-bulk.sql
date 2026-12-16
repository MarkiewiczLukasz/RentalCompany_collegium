-- Duży zestaw danych do testów wydajności. Uruchamiać po seed.sql.
-- Dodaje ok. 100 kategorii, 2 000 modeli, 20 000 egzemplarzy, 10 000 klientów, 60 000 zamówień i pozycji,
-- ok. 51 000 płatności i protokołów zwrotu oraz ok. 2 500 napraw.
-- Wszystkie masowe zamówienia są historyczne (zwrócone albo anulowane), więc nie blokują sprzętu.
-- Skrypt można uruchamiać wielokrotnie: najpierw usuwa dane z poprzedniego uruchomienia
-- (kategorie "Kategoria NNN" i klientów masowyNNNNN@rental.local) i cofa liczniki Id.
BEGIN;

DELETE FROM "Payments" WHERE "OrderId" IN (
    SELECT o."Id" FROM "RentalOrders" o JOIN "CustomerProfiles" c ON c."Id" = o."CustomerId" WHERE c."UserId" IN (SELECT "Id" FROM "AspNetUsers" WHERE "NormalizedEmail" LIKE 'MASOWY_____@RENTAL.LOCAL'));
DELETE FROM "RentalOrders" WHERE "CustomerId" IN (SELECT "Id" FROM "CustomerProfiles" WHERE "UserId" IN (SELECT "Id" FROM "AspNetUsers" WHERE "NormalizedEmail" LIKE 'MASOWY_____@RENTAL.LOCAL'));
DELETE FROM "MaintenanceRecords" WHERE "UnitId" IN (
    SELECT u."Id" FROM "EquipmentUnits" u
    JOIN "EquipmentModels" m ON m."Id" = u."ModelId"
    JOIN "EquipmentCategories" c ON c."Id" = m."CategoryId"
    WHERE c."Name" LIKE 'Kategoria ___');
DELETE FROM "EquipmentUnits" WHERE "ModelId" IN (
    SELECT m."Id" FROM "EquipmentModels" m JOIN "EquipmentCategories" c ON c."Id" = m."CategoryId" WHERE c."Name" LIKE 'Kategoria ___');
DELETE FROM "EquipmentModels" WHERE "CategoryId" IN (SELECT "Id" FROM "EquipmentCategories" WHERE "Name" LIKE 'Kategoria ___');
DELETE FROM "EquipmentCategories" WHERE "Name" LIKE 'Kategoria ___';
DELETE FROM "CustomerProfiles" WHERE "UserId" IN (SELECT "Id" FROM "AspNetUsers" WHERE "NormalizedEmail" LIKE 'MASOWY_____@RENTAL.LOCAL');
DELETE FROM "AspNetUsers" WHERE "NormalizedEmail" LIKE 'MASOWY_____@RENTAL.LOCAL';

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
SELECT 'Kategoria ' || lpad(g::text, 3, '0') FROM generate_series(1, 100) g;

INSERT INTO "EquipmentModels" ("Name", "Manufacturer", "DailyRate", "Description", "IsArchived", "CategoryId")
SELECT 'Model ' || lpad(g::text, 4, '0'),
       (ARRAY['Bosch', 'Makita', 'Stihl', 'Kärcher', 'Honda', 'DeWalt', 'Metabo', 'Husqvarna'])[1 + g % 8],
       (20 + (g * 37) % 380)::numeric(10, 2),
       CASE WHEN g % 3 = 0 THEN NULL ELSE 'Model testowy numer ' || g END,
       g % 50 = 0,
       c."Id"
FROM generate_series(1, 2000) g
JOIN "EquipmentCategories" c ON c."Name" = 'Kategoria ' || lpad((1 + g % 100)::text, 3, '0');

INSERT INTO "EquipmentUnits" ("PurchaseDate", "IsArchived", "ModelId")
SELECT DATE '2024-01-01' + (g % 700), g % 97 = 0, m."Id"
FROM generate_series(1, 20000) g
JOIN "EquipmentModels" m ON m."Name" = 'Model ' || lpad((1 + g % 2000)::text, 4, '0');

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
WHERE u."NormalizedEmail" LIKE 'MASOWY_____@RENTAL.LOCAL' AND r."NormalizedName" = 'USER';

INSERT INTO "CustomerProfiles" ("FirstName", "LastName", "UserId")
SELECT (ARRAY['Anna', 'Piotr', 'Katarzyna', 'Tomasz', 'Magdalena', 'Paweł', 'Agnieszka', 'Michał', 'Joanna', 'Krzysztof'])[1 + g % 10],
       (ARRAY['Nowak', 'Kowalczyk', 'Wiśniewska', 'Wójcik', 'Kamiński', 'Lewandowska', 'Zieliński', 'Szymańska', 'Woźniak', 'Mazur'])[1 + (g / 10) % 10],
       u."Id"
FROM generate_series(1, 10000) g
JOIN "AspNetUsers" u ON u."NormalizedEmail" = upper('masowy' || lpad(g::text, 5, '0') || '@rental.local');

CREATE TEMP TABLE bulk_plan ON COMMIT DROP AS
WITH customers AS (
    SELECT array_agg("Id" ORDER BY "Id") AS ids FROM "CustomerProfiles" WHERE "UserId" IN (SELECT "Id" FROM "AspNetUsers" WHERE "NormalizedEmail" LIKE 'MASOWY_____@RENTAL.LOCAL')
), units AS (
    SELECT u."Id" AS unit_id, m."DailyRate" AS rate
    FROM "EquipmentUnits" u
    JOIN "EquipmentModels" m ON m."Id" = u."ModelId"
    JOIN "EquipmentCategories" c ON c."Id" = m."CategoryId"
    WHERE c."Name" LIKE 'Kategoria ___'
)
SELECT (SELECT COALESCE(MAX("Id"), 0) FROM "RentalOrders") + row_number() OVER (ORDER BY units.unit_id, k) AS order_id,
       units.unit_id,
       units.rate,
       DATE '2025-01-06' + (units.unit_id % 280) + k * 21 AS start_date,
       customers.ids[1 + (units.unit_id + k) % 10000] AS customer_id,
       CASE WHEN (units.unit_id + k) % 7 = 0 THEN 3 ELSE 2 END AS status
FROM units CROSS JOIN generate_series(0, 2) k CROSS JOIN customers;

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
       CASE WHEN p.order_id % 20 = 0 THEN 50 + (p.order_id % 5) * 25 ELSE 0 END,
       CASE WHEN p.order_id % 20 = 0 THEN 'Uszkodzenie przy zwrocie' END,
       i."Id"
FROM bulk_plan p JOIN "RentalOrderItems" i ON i."OrderId" = p.order_id
WHERE p.status = 2;

INSERT INTO "MaintenanceRecords" ("StartDate", "EndDate", "Description", "UnitId")
SELECT start_date + 2, start_date + 5, 'Naprawa po uszkodzeniu', unit_id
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

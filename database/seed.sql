-- Dane demonstracyjne wypożyczalni. Uruchamiać po starcie aplikacji (migracje, role i konta demo).
-- Skrypt można uruchamiać wielokrotnie: najpierw czyści dane domenowe i klientów klientNN@rental.local.
BEGIN;

TRUNCATE "Payments", "ReturnInspections", "MaintenanceRecords", "RentalOrderItems", "RentalOrders",
    "EquipmentUnits", "EquipmentModels", "EquipmentCategories" RESTART IDENTITY CASCADE;
DELETE FROM "CustomerProfiles" WHERE "UserId" IN (SELECT "Id" FROM "AspNetUsers" WHERE "NormalizedEmail" LIKE 'KLIENT__@RENTAL.LOCAL');
DELETE FROM "AspNetUsers" WHERE "NormalizedEmail" LIKE 'KLIENT__@RENTAL.LOCAL';

INSERT INTO "EquipmentCategories" ("Id", "Name") VALUES
    (1, 'Kosiarki'),
    (2, 'Wiertarki'),
    (3, 'Szlifierki'),
    (4, 'Piły'),
    (5, 'Rusztowania'),
    (6, 'Drabiny'),
    (7, 'Myjki ciśnieniowe'),
    (8, 'Odkurzacze przemysłowe'),
    (9, 'Agregaty prądotwórcze'),
    (10, 'Betoniarki'),
    (11, 'Zagęszczarki'),
    (12, 'Nagrzewnice'),
    (13, 'Osuszacze'),
    (14, 'Kompresory'),
    (15, 'Spawarki'),
    (16, 'Glebogryzarki'),
    (17, 'Nożyce do żywopłotu'),
    (18, 'Dmuchawy do liści'),
    (19, 'Przyczepy'),
    (20, 'Lasery budowlane');

INSERT INTO "EquipmentModels" ("Id", "Name", "Manufacturer", "DailyRate", "Description", "IsArchived", "CategoryId") VALUES
    (1, 'HRX 476', 'Honda', 80.00, 'Kosiarka spalinowa z napędem, kosz 70 l.', false, 1),
    (2, 'GSB 18V-55', 'Bosch', 35.00, 'Wiertarko-wkrętarka udarowa z dwoma akumulatorami.', false, 2),
    (3, 'GEX 125-1 AE', 'Bosch', 30.00, 'Szlifierka mimośrodowa 125 mm.', false, 3),
    (4, 'MS 251', 'Stihl', 90.00, 'Pilarka spalinowa, prowadnica 40 cm.', false, 4),
    (5, 'Plus 8 m', 'Altrad', 120.00, 'Rusztowanie warszawskie, wysokość robocza do 8 m.', false, 5),
    (6, 'Krause Corda 3x9', 'Krause', 25.00, 'Drabina wielofunkcyjna trzyczęściowa.', false, 6),
    (7, 'K 5 Premium', 'Kärcher', 70.00, 'Myjka ciśnieniowa 145 bar.', false, 7),
    (8, 'NT 30/1', 'Kärcher', 60.00, 'Odkurzacz przemysłowy do pracy na mokro i sucho.', false, 8),
    (9, 'EU22i', 'Honda', 300.00, 'Agregat inwerterowy 2,2 kW.', false, 9),
    (10, 'BWE 160', 'Atika', 150.00, 'Betoniarka 160 l.', false, 10),
    (11, 'BPU 2540', 'Wacker Neuson', 220.00, 'Zagęszczarka rewersyjna do podbudowy nawierzchni.', false, 11),
    (12, 'Master B 35', 'Master', 95.00, 'Nagrzewnica do czasowego dogrzewania.', false, 12),
    (13, 'DH 32', 'Trotec', 65.00, 'Osuszacz do prac remontowych.', false, 13),
    (14, 'Airpress 50', 'Airpress', 55.00, 'Kompresor olejowy 50 l.', false, 14),
    (15, 'Mastermig 222', 'Kemppi', 110.00, 'Spawarka do łączenia elementów metalowych.', false, 15),
    (16, 'MTD T/205', 'MTD', 130.00, 'Glebogryzarka spalinowa, szerokość 55 cm.', false, 16),
    (17, 'HSA 56', 'Stihl', 40.00, 'Nożyce akumulatorowe 45 cm.', false, 17),
    (18, 'BGA 57', 'Stihl', 30.00, 'Dmuchawa akumulatorowa.', false, 18),
    (19, 'Neptun 2,6 m', 'Neptun', 250.00, 'Przyczepa lekka DMC 750 kg.', false, 19),
    (20, 'GLL 3-80', 'Bosch', 75.00, 'Laser liniowy 360 stopni.', false, 20);

INSERT INTO "EquipmentUnits" ("Id", "PurchaseDate", "IsArchived", "ModelId") VALUES
    (1, '2024-01-15', false, 1),
    (2, '2024-02-01', false, 1),
    (3, '2024-02-18', false, 2),
    (4, '2024-03-07', false, 2),
    (5, '2024-03-24', false, 3),
    (6, '2024-04-10', false, 3),
    (7, '2024-04-27', false, 4),
    (8, '2024-05-14', false, 4),
    (9, '2024-05-31', false, 5),
    (10, '2024-06-17', false, 5),
    (11, '2024-07-04', false, 6),
    (12, '2024-07-21', false, 6),
    (13, '2024-08-07', false, 7),
    (14, '2024-08-24', false, 7),
    (15, '2024-09-10', false, 8),
    (16, '2024-09-27', false, 8),
    (17, '2024-10-14', false, 9),
    (18, '2024-10-31', false, 9),
    (19, '2024-11-17', false, 10),
    (20, '2024-12-04', false, 10),
    (21, '2024-12-21', false, 11),
    (22, '2025-01-07', false, 11),
    (23, '2025-01-24', false, 12),
    (24, '2025-02-10', false, 12),
    (25, '2025-02-27', false, 13),
    (26, '2025-03-16', false, 13),
    (27, '2025-04-02', false, 14),
    (28, '2025-04-19', false, 14),
    (29, '2025-05-06', false, 15),
    (30, '2025-05-23', false, 15),
    (31, '2025-06-09', false, 16),
    (32, '2025-06-26', false, 16),
    (33, '2025-07-13', false, 17),
    (34, '2025-07-30', false, 17),
    (35, '2025-08-16', false, 18),
    (36, '2025-09-02', false, 18),
    (37, '2025-09-19', false, 19),
    (38, '2025-10-06', false, 19),
    (39, '2025-10-23', false, 20),
    (40, '2025-11-09', true, 20);

INSERT INTO "AspNetUsers" ("Id", "UserName", "NormalizedUserName", "Email", "NormalizedEmail", "EmailConfirmed",
    "PasswordHash", "SecurityStamp", "ConcurrencyStamp", "PhoneNumber", "PhoneNumberConfirmed", "TwoFactorEnabled",
    "LockoutEnd", "LockoutEnabled", "AccessFailedCount") VALUES
    (gen_random_uuid()::text, 'klient01@rental.local', 'KLIENT01@RENTAL.LOCAL', 'klient01@rental.local', 'KLIENT01@RENTAL.LOCAL', true, NULL, upper(gen_random_uuid()::text), gen_random_uuid()::text, NULL, false, false, NULL, true, 0),
    (gen_random_uuid()::text, 'klient02@rental.local', 'KLIENT02@RENTAL.LOCAL', 'klient02@rental.local', 'KLIENT02@RENTAL.LOCAL', true, NULL, upper(gen_random_uuid()::text), gen_random_uuid()::text, NULL, false, false, NULL, true, 0),
    (gen_random_uuid()::text, 'klient03@rental.local', 'KLIENT03@RENTAL.LOCAL', 'klient03@rental.local', 'KLIENT03@RENTAL.LOCAL', true, NULL, upper(gen_random_uuid()::text), gen_random_uuid()::text, NULL, false, false, NULL, true, 0),
    (gen_random_uuid()::text, 'klient04@rental.local', 'KLIENT04@RENTAL.LOCAL', 'klient04@rental.local', 'KLIENT04@RENTAL.LOCAL', true, NULL, upper(gen_random_uuid()::text), gen_random_uuid()::text, NULL, false, false, NULL, true, 0),
    (gen_random_uuid()::text, 'klient05@rental.local', 'KLIENT05@RENTAL.LOCAL', 'klient05@rental.local', 'KLIENT05@RENTAL.LOCAL', true, NULL, upper(gen_random_uuid()::text), gen_random_uuid()::text, NULL, false, false, NULL, true, 0),
    (gen_random_uuid()::text, 'klient06@rental.local', 'KLIENT06@RENTAL.LOCAL', 'klient06@rental.local', 'KLIENT06@RENTAL.LOCAL', true, NULL, upper(gen_random_uuid()::text), gen_random_uuid()::text, NULL, false, false, NULL, true, 0),
    (gen_random_uuid()::text, 'klient07@rental.local', 'KLIENT07@RENTAL.LOCAL', 'klient07@rental.local', 'KLIENT07@RENTAL.LOCAL', true, NULL, upper(gen_random_uuid()::text), gen_random_uuid()::text, NULL, false, false, NULL, true, 0),
    (gen_random_uuid()::text, 'klient08@rental.local', 'KLIENT08@RENTAL.LOCAL', 'klient08@rental.local', 'KLIENT08@RENTAL.LOCAL', true, NULL, upper(gen_random_uuid()::text), gen_random_uuid()::text, NULL, false, false, NULL, true, 0),
    (gen_random_uuid()::text, 'klient09@rental.local', 'KLIENT09@RENTAL.LOCAL', 'klient09@rental.local', 'KLIENT09@RENTAL.LOCAL', true, NULL, upper(gen_random_uuid()::text), gen_random_uuid()::text, NULL, false, false, NULL, true, 0),
    (gen_random_uuid()::text, 'klient10@rental.local', 'KLIENT10@RENTAL.LOCAL', 'klient10@rental.local', 'KLIENT10@RENTAL.LOCAL', true, NULL, upper(gen_random_uuid()::text), gen_random_uuid()::text, NULL, false, false, NULL, true, 0),
    (gen_random_uuid()::text, 'klient11@rental.local', 'KLIENT11@RENTAL.LOCAL', 'klient11@rental.local', 'KLIENT11@RENTAL.LOCAL', true, NULL, upper(gen_random_uuid()::text), gen_random_uuid()::text, NULL, false, false, NULL, true, 0),
    (gen_random_uuid()::text, 'klient12@rental.local', 'KLIENT12@RENTAL.LOCAL', 'klient12@rental.local', 'KLIENT12@RENTAL.LOCAL', true, NULL, upper(gen_random_uuid()::text), gen_random_uuid()::text, NULL, false, false, NULL, true, 0),
    (gen_random_uuid()::text, 'klient13@rental.local', 'KLIENT13@RENTAL.LOCAL', 'klient13@rental.local', 'KLIENT13@RENTAL.LOCAL', true, NULL, upper(gen_random_uuid()::text), gen_random_uuid()::text, NULL, false, false, NULL, true, 0),
    (gen_random_uuid()::text, 'klient14@rental.local', 'KLIENT14@RENTAL.LOCAL', 'klient14@rental.local', 'KLIENT14@RENTAL.LOCAL', true, NULL, upper(gen_random_uuid()::text), gen_random_uuid()::text, NULL, false, false, NULL, true, 0),
    (gen_random_uuid()::text, 'klient15@rental.local', 'KLIENT15@RENTAL.LOCAL', 'klient15@rental.local', 'KLIENT15@RENTAL.LOCAL', true, NULL, upper(gen_random_uuid()::text), gen_random_uuid()::text, NULL, false, false, NULL, true, 0),
    (gen_random_uuid()::text, 'klient16@rental.local', 'KLIENT16@RENTAL.LOCAL', 'klient16@rental.local', 'KLIENT16@RENTAL.LOCAL', true, NULL, upper(gen_random_uuid()::text), gen_random_uuid()::text, NULL, false, false, NULL, true, 0),
    (gen_random_uuid()::text, 'klient17@rental.local', 'KLIENT17@RENTAL.LOCAL', 'klient17@rental.local', 'KLIENT17@RENTAL.LOCAL', true, NULL, upper(gen_random_uuid()::text), gen_random_uuid()::text, NULL, false, false, NULL, true, 0),
    (gen_random_uuid()::text, 'klient18@rental.local', 'KLIENT18@RENTAL.LOCAL', 'klient18@rental.local', 'KLIENT18@RENTAL.LOCAL', true, NULL, upper(gen_random_uuid()::text), gen_random_uuid()::text, NULL, false, false, NULL, true, 0),
    (gen_random_uuid()::text, 'klient19@rental.local', 'KLIENT19@RENTAL.LOCAL', 'klient19@rental.local', 'KLIENT19@RENTAL.LOCAL', true, NULL, upper(gen_random_uuid()::text), gen_random_uuid()::text, NULL, false, false, NULL, true, 0),
    (gen_random_uuid()::text, 'klient20@rental.local', 'KLIENT20@RENTAL.LOCAL', 'klient20@rental.local', 'KLIENT20@RENTAL.LOCAL', true, NULL, upper(gen_random_uuid()::text), gen_random_uuid()::text, NULL, false, false, NULL, true, 0);

INSERT INTO "AspNetUserRoles" ("UserId", "RoleId")
SELECT u."Id", r."Id" FROM "AspNetUsers" u CROSS JOIN "AspNetRoles" r
WHERE u."NormalizedEmail" LIKE 'KLIENT__@RENTAL.LOCAL' AND r."NormalizedName" = 'USER';

INSERT INTO "CustomerProfiles" ("FirstName", "LastName", "UserId")
SELECT v.first_name, v.last_name, u."Id" FROM (VALUES
    ('Anna', 'Nowak', 'KLIENT01@RENTAL.LOCAL'),
    ('Piotr', 'Wiśniewski', 'KLIENT02@RENTAL.LOCAL'),
    ('Katarzyna', 'Wójcik', 'KLIENT03@RENTAL.LOCAL'),
    ('Tomasz', 'Kowalczyk', 'KLIENT04@RENTAL.LOCAL'),
    ('Magdalena', 'Kamińska', 'KLIENT05@RENTAL.LOCAL'),
    ('Paweł', 'Lewandowski', 'KLIENT06@RENTAL.LOCAL'),
    ('Agnieszka', 'Zielińska', 'KLIENT07@RENTAL.LOCAL'),
    ('Michał', 'Szymański', 'KLIENT08@RENTAL.LOCAL'),
    ('Joanna', 'Woźniak', 'KLIENT09@RENTAL.LOCAL'),
    ('Krzysztof', 'Dąbrowski', 'KLIENT10@RENTAL.LOCAL'),
    ('Ewa', 'Kozłowska', 'KLIENT11@RENTAL.LOCAL'),
    ('Marcin', 'Jankowski', 'KLIENT12@RENTAL.LOCAL'),
    ('Monika', 'Mazur', 'KLIENT13@RENTAL.LOCAL'),
    ('Łukasz', 'Kwiatkowski', 'KLIENT14@RENTAL.LOCAL'),
    ('Aleksandra', 'Krawczyk', 'KLIENT15@RENTAL.LOCAL'),
    ('Grzegorz', 'Piotrowski', 'KLIENT16@RENTAL.LOCAL'),
    ('Natalia', 'Grabowska', 'KLIENT17@RENTAL.LOCAL'),
    ('Jakub', 'Nowakowski', 'KLIENT18@RENTAL.LOCAL'),
    ('Zofia', 'Pawłowska', 'KLIENT19@RENTAL.LOCAL'),
    ('Wojciech', 'Michalski', 'KLIENT20@RENTAL.LOCAL')
) AS v(first_name, last_name, email) JOIN "AspNetUsers" u ON u."NormalizedEmail" = v.email;

INSERT INTO "CustomerProfiles" ("FirstName", "LastName", "UserId")
SELECT 'Jan', 'Kowalski', "Id" FROM "AspNetUsers" WHERE "NormalizedEmail" = 'USER@RENTAL.LOCAL'
ON CONFLICT ("UserId") DO NOTHING;

INSERT INTO "RentalOrders" ("Id", "StartDate", "EndDate", "Status", "CreatedAt", "CustomerId") VALUES
    (1, '2026-10-03', '2026-10-05', 2, '2026-09-28 09:00:00+00', (SELECT cp."Id" FROM "CustomerProfiles" cp JOIN "AspNetUsers" u ON u."Id" = cp."UserId" WHERE u."NormalizedEmail" = 'USER@RENTAL.LOCAL')),
    (2, '2026-10-07', '2026-10-09', 2, '2026-10-02 09:00:00+00', (SELECT cp."Id" FROM "CustomerProfiles" cp JOIN "AspNetUsers" u ON u."Id" = cp."UserId" WHERE u."NormalizedEmail" = 'KLIENT02@RENTAL.LOCAL')),
    (3, '2026-10-11', '2026-10-13', 2, '2026-10-06 09:00:00+00', (SELECT cp."Id" FROM "CustomerProfiles" cp JOIN "AspNetUsers" u ON u."Id" = cp."UserId" WHERE u."NormalizedEmail" = 'KLIENT03@RENTAL.LOCAL')),
    (4, '2026-10-15', '2026-10-17', 2, '2026-10-10 09:00:00+00', (SELECT cp."Id" FROM "CustomerProfiles" cp JOIN "AspNetUsers" u ON u."Id" = cp."UserId" WHERE u."NormalizedEmail" = 'KLIENT04@RENTAL.LOCAL')),
    (5, '2026-10-19', '2026-10-21', 2, '2026-10-14 09:00:00+00', (SELECT cp."Id" FROM "CustomerProfiles" cp JOIN "AspNetUsers" u ON u."Id" = cp."UserId" WHERE u."NormalizedEmail" = 'KLIENT05@RENTAL.LOCAL')),
    (6, '2026-10-23', '2026-10-25', 2, '2026-10-18 09:00:00+00', (SELECT cp."Id" FROM "CustomerProfiles" cp JOIN "AspNetUsers" u ON u."Id" = cp."UserId" WHERE u."NormalizedEmail" = 'KLIENT06@RENTAL.LOCAL')),
    (7, '2026-10-27', '2026-10-29', 2, '2026-10-22 09:00:00+00', (SELECT cp."Id" FROM "CustomerProfiles" cp JOIN "AspNetUsers" u ON u."Id" = cp."UserId" WHERE u."NormalizedEmail" = 'KLIENT07@RENTAL.LOCAL')),
    (8, '2026-10-31', '2026-11-02', 2, '2026-10-26 09:00:00+00', (SELECT cp."Id" FROM "CustomerProfiles" cp JOIN "AspNetUsers" u ON u."Id" = cp."UserId" WHERE u."NormalizedEmail" = 'KLIENT08@RENTAL.LOCAL')),
    (9, '2026-11-04', '2026-11-06', 2, '2026-10-30 09:00:00+00', (SELECT cp."Id" FROM "CustomerProfiles" cp JOIN "AspNetUsers" u ON u."Id" = cp."UserId" WHERE u."NormalizedEmail" = 'KLIENT09@RENTAL.LOCAL')),
    (10, '2026-11-08', '2026-11-10', 2, '2026-11-03 09:00:00+00', (SELECT cp."Id" FROM "CustomerProfiles" cp JOIN "AspNetUsers" u ON u."Id" = cp."UserId" WHERE u."NormalizedEmail" = 'KLIENT10@RENTAL.LOCAL')),
    (11, '2026-11-12', '2026-11-14', 2, '2026-11-07 09:00:00+00', (SELECT cp."Id" FROM "CustomerProfiles" cp JOIN "AspNetUsers" u ON u."Id" = cp."UserId" WHERE u."NormalizedEmail" = 'KLIENT11@RENTAL.LOCAL')),
    (12, '2026-11-16', '2026-11-18', 2, '2026-11-11 09:00:00+00', (SELECT cp."Id" FROM "CustomerProfiles" cp JOIN "AspNetUsers" u ON u."Id" = cp."UserId" WHERE u."NormalizedEmail" = 'KLIENT12@RENTAL.LOCAL')),
    (13, '2026-11-20', '2026-11-22', 2, '2026-11-15 09:00:00+00', (SELECT cp."Id" FROM "CustomerProfiles" cp JOIN "AspNetUsers" u ON u."Id" = cp."UserId" WHERE u."NormalizedEmail" = 'KLIENT13@RENTAL.LOCAL')),
    (14, '2026-11-24', '2026-11-26', 2, '2026-11-19 09:00:00+00', (SELECT cp."Id" FROM "CustomerProfiles" cp JOIN "AspNetUsers" u ON u."Id" = cp."UserId" WHERE u."NormalizedEmail" = 'KLIENT14@RENTAL.LOCAL')),
    (15, '2026-12-14', '2026-12-18', 1, '2026-12-11 09:00:00+00', (SELECT cp."Id" FROM "CustomerProfiles" cp JOIN "AspNetUsers" u ON u."Id" = cp."UserId" WHERE u."NormalizedEmail" = 'USER@RENTAL.LOCAL')),
    (16, '2026-12-15', '2026-12-19', 1, '2026-12-12 09:00:00+00', (SELECT cp."Id" FROM "CustomerProfiles" cp JOIN "AspNetUsers" u ON u."Id" = cp."UserId" WHERE u."NormalizedEmail" = 'KLIENT16@RENTAL.LOCAL')),
    (17, '2026-12-14', '2026-12-18', 1, '2026-12-11 09:00:00+00', (SELECT cp."Id" FROM "CustomerProfiles" cp JOIN "AspNetUsers" u ON u."Id" = cp."UserId" WHERE u."NormalizedEmail" = 'KLIENT17@RENTAL.LOCAL')),
    (18, '2026-12-15', '2026-12-19', 1, '2026-12-12 09:00:00+00', (SELECT cp."Id" FROM "CustomerProfiles" cp JOIN "AspNetUsers" u ON u."Id" = cp."UserId" WHERE u."NormalizedEmail" = 'KLIENT18@RENTAL.LOCAL')),
    (19, '2027-01-08', '2027-01-11', 0, '2026-12-10 09:00:00+00', (SELECT cp."Id" FROM "CustomerProfiles" cp JOIN "AspNetUsers" u ON u."Id" = cp."UserId" WHERE u."NormalizedEmail" = 'USER@RENTAL.LOCAL')),
    (20, '2027-01-11', '2027-01-14', 0, '2026-12-11 09:00:00+00', (SELECT cp."Id" FROM "CustomerProfiles" cp JOIN "AspNetUsers" u ON u."Id" = cp."UserId" WHERE u."NormalizedEmail" = 'KLIENT05@RENTAL.LOCAL')),
    (21, '2027-01-14', '2027-01-17', 0, '2026-12-12 09:00:00+00', (SELECT cp."Id" FROM "CustomerProfiles" cp JOIN "AspNetUsers" u ON u."Id" = cp."UserId" WHERE u."NormalizedEmail" = 'KLIENT06@RENTAL.LOCAL')),
    (22, '2027-01-17', '2027-01-20', 0, '2026-12-13 09:00:00+00', (SELECT cp."Id" FROM "CustomerProfiles" cp JOIN "AspNetUsers" u ON u."Id" = cp."UserId" WHERE u."NormalizedEmail" = 'KLIENT07@RENTAL.LOCAL')),
    (23, '2027-01-20', '2027-01-23', 0, '2026-12-14 09:00:00+00', (SELECT cp."Id" FROM "CustomerProfiles" cp JOIN "AspNetUsers" u ON u."Id" = cp."UserId" WHERE u."NormalizedEmail" = 'KLIENT08@RENTAL.LOCAL')),
    (24, '2027-01-23', '2027-02-21', 0, '2026-12-10 09:00:00+00', (SELECT cp."Id" FROM "CustomerProfiles" cp JOIN "AspNetUsers" u ON u."Id" = cp."UserId" WHERE u."NormalizedEmail" = 'KLIENT09@RENTAL.LOCAL')),
    (25, '2027-01-26', '2027-02-24', 0, '2026-12-11 09:00:00+00', (SELECT cp."Id" FROM "CustomerProfiles" cp JOIN "AspNetUsers" u ON u."Id" = cp."UserId" WHERE u."NormalizedEmail" = 'KLIENT10@RENTAL.LOCAL')),
    (26, '2027-01-29', '2027-02-27', 0, '2026-12-12 09:00:00+00', (SELECT cp."Id" FROM "CustomerProfiles" cp JOIN "AspNetUsers" u ON u."Id" = cp."UserId" WHERE u."NormalizedEmail" = 'KLIENT11@RENTAL.LOCAL')),
    (27, '2026-11-20', '2026-11-21', 3, '2026-11-14 09:00:00+00', (SELECT cp."Id" FROM "CustomerProfiles" cp JOIN "AspNetUsers" u ON u."Id" = cp."UserId" WHERE u."NormalizedEmail" = 'KLIENT08@RENTAL.LOCAL')),
    (28, '2026-11-22', '2026-11-23', 3, '2026-11-16 09:00:00+00', (SELECT cp."Id" FROM "CustomerProfiles" cp JOIN "AspNetUsers" u ON u."Id" = cp."UserId" WHERE u."NormalizedEmail" = 'KLIENT09@RENTAL.LOCAL')),
    (29, '2026-11-24', '2026-11-25', 3, '2026-11-18 09:00:00+00', (SELECT cp."Id" FROM "CustomerProfiles" cp JOIN "AspNetUsers" u ON u."Id" = cp."UserId" WHERE u."NormalizedEmail" = 'KLIENT10@RENTAL.LOCAL')),
    (30, '2026-11-26', '2026-11-27', 3, '2026-11-20 09:00:00+00', (SELECT cp."Id" FROM "CustomerProfiles" cp JOIN "AspNetUsers" u ON u."Id" = cp."UserId" WHERE u."NormalizedEmail" = 'KLIENT11@RENTAL.LOCAL'));

INSERT INTO "RentalOrderItems" ("Id", "DailyRate", "OrderId", "UnitId") VALUES
    (1, 80.00, 1, 1),
    (2, 220.00, 1, 21),
    (3, 80.00, 2, 2),
    (4, 35.00, 3, 3),
    (5, 95.00, 3, 23),
    (6, 35.00, 4, 4),
    (7, 30.00, 5, 5),
    (8, 65.00, 5, 25),
    (9, 30.00, 6, 6),
    (10, 90.00, 7, 7),
    (11, 55.00, 7, 27),
    (12, 90.00, 8, 8),
    (13, 120.00, 9, 9),
    (14, 110.00, 9, 29),
    (15, 120.00, 10, 10),
    (16, 25.00, 11, 11),
    (17, 130.00, 11, 31),
    (18, 25.00, 12, 12),
    (19, 70.00, 13, 13),
    (20, 40.00, 13, 33),
    (21, 70.00, 14, 14),
    (22, 80.00, 15, 2),
    (23, 35.00, 16, 4),
    (24, 30.00, 17, 6),
    (25, 90.00, 18, 8),
    (26, 120.00, 19, 10),
    (27, 25.00, 20, 12),
    (28, 70.00, 20, 14),
    (29, 60.00, 21, 16),
    (30, 300.00, 22, 18),
    (31, 150.00, 22, 20),
    (32, 220.00, 23, 22),
    (33, 300.00, 24, 17),
    (34, 150.00, 24, 19),
    (35, 40.00, 24, 33),
    (36, 250.00, 25, 38),
    (37, 95.00, 25, 24),
    (38, 65.00, 25, 26),
    (39, 220.00, 26, 21),
    (40, 110.00, 26, 30),
    (41, 130.00, 26, 32),
    (42, 25.00, 27, 11),
    (43, 25.00, 28, 12),
    (44, 70.00, 29, 13),
    (45, 70.00, 30, 14);

INSERT INTO "Payments" ("Id", "Amount", "Status", "CreatedAt", "OrderId") VALUES
    (1, 900.00, 0, '2026-09-29 10:00:00+00', 1),
    (2, 240.00, 0, '2026-10-03 10:00:00+00', 2),
    (3, 390.00, 0, '2026-10-07 10:00:00+00', 3),
    (4, 105.00, 0, '2026-10-11 10:00:00+00', 4),
    (5, 285.00, 0, '2026-10-15 10:00:00+00', 5),
    (6, 90.00, 0, '2026-10-19 10:00:00+00', 6),
    (7, 435.00, 0, '2026-10-23 10:00:00+00', 7),
    (8, 270.00, 0, '2026-10-27 10:00:00+00', 8),
    (9, 690.00, 0, '2026-10-31 10:00:00+00', 9),
    (10, 360.00, 0, '2026-11-04 10:00:00+00', 10),
    (11, 465.00, 0, '2026-11-08 10:00:00+00', 11),
    (12, 75.00, 0, '2026-11-12 10:00:00+00', 12),
    (13, 330.00, 0, '2026-11-16 10:00:00+00', 13),
    (14, 210.00, 0, '2026-11-20 10:00:00+00', 14),
    (15, 400.00, 0, '2026-12-12 10:00:00+00', 15),
    (16, 175.00, 0, '2026-12-13 10:00:00+00', 16),
    (17, 150.00, 0, '2026-12-12 10:00:00+00', 17),
    (18, 450.00, 0, '2026-12-13 10:00:00+00', 18),
    (19, 14700.00, 1, '2026-12-11 12:00:00+00', 24),
    (20, 12300.00, 1, '2026-12-12 12:00:00+00', 25),
    (21, 13800.00, 1, '2026-12-13 12:00:00+00', 26);

INSERT INTO "ReturnInspections" ("Id", "InspectedAt", "IsDamaged", "DamageCharge", "Notes", "OrderItemId") VALUES
    (1, '2026-10-05 17:00:00+00', false, 0.00, NULL, 1),
    (2, '2026-10-05 17:00:00+00', false, 0.00, NULL, 2),
    (3, '2026-10-09 17:00:00+00', false, 0.00, NULL, 3),
    (4, '2026-10-13 17:00:00+00', true, 150.00, 'Pęknięta obudowa', 4),
    (5, '2026-10-13 17:00:00+00', false, 0.00, NULL, 5),
    (6, '2026-10-17 17:00:00+00', false, 0.00, NULL, 6),
    (7, '2026-10-21 17:00:00+00', false, 0.00, NULL, 7),
    (8, '2026-10-21 17:00:00+00', true, 80.00, 'Urwany przewód zasilający', 8),
    (9, '2026-10-25 17:00:00+00', false, 0.00, 'Drobne ślady użytkowania', 9),
    (10, '2026-10-29 17:00:00+00', false, 0.00, NULL, 10),
    (11, '2026-10-29 17:00:00+00', false, 0.00, NULL, 11),
    (12, '2026-11-02 17:00:00+00', true, 220.00, 'Wygięta prowadnica', 12),
    (13, '2026-11-06 17:00:00+00', false, 0.00, 'Drobne ślady użytkowania', 13),
    (14, '2026-11-06 17:00:00+00', false, 0.00, NULL, 14),
    (15, '2026-11-10 17:00:00+00', false, 0.00, NULL, 15),
    (16, '2026-11-14 17:00:00+00', true, 60.00, 'Uszkodzona stopka drabiny', 16),
    (17, '2026-11-14 17:00:00+00', false, 0.00, NULL, 17),
    (18, '2026-11-18 17:00:00+00', false, 0.00, 'Drobne ślady użytkowania', 18),
    (19, '2026-11-22 17:00:00+00', false, 0.00, NULL, 19),
    (20, '2026-11-22 17:00:00+00', true, 120.00, 'Porysowany korpus', 20),
    (21, '2026-11-26 17:00:00+00', false, 0.00, NULL, 21);

INSERT INTO "MaintenanceRecords" ("Id", "StartDate", "EndDate", "Description", "UnitId") VALUES
    (1, '2026-10-13', '2026-10-17', 'Pęknięta obudowa', 3),
    (2, '2026-10-21', '2026-10-25', 'Urwany przewód zasilający', 25),
    (3, '2026-11-02', '2026-11-06', 'Wygięta prowadnica', 8),
    (4, '2026-11-14', '2026-11-18', 'Uszkodzona stopka drabiny', 11),
    (5, '2026-11-22', '2026-11-26', 'Porysowany korpus', 14),
    (6, '2026-03-02', '2026-03-05', 'Przegląd okresowy', 3),
    (7, '2026-03-14', '2026-03-17', 'Wymiana talerza szlifierskiego', 5),
    (8, '2026-03-26', '2026-03-29', 'Ostrzenie łańcucha', 7),
    (9, '2026-04-07', '2026-04-10', 'Kontrola połączeń ramy', 9),
    (10, '2026-04-19', '2026-04-22', 'Kontrola ciśnienia', 13),
    (11, '2026-05-01', '2026-05-04', 'Wymiana filtra powietrza', 15),
    (12, '2026-05-13', '2026-05-16', 'Naprawa włącznika', 23),
    (13, '2026-05-25', '2026-05-28', 'Wymiana węża', 25),
    (14, '2026-06-06', '2026-06-09', 'Przegląd elektryczny', 27),
    (15, '2026-06-18', '2026-06-21', 'Kontrola przewodów spawalniczych', 29),
    (16, '2026-06-30', '2026-07-03', 'Przegląd okresowy', 31),
    (17, '2026-07-12', '2026-07-15', 'Kontrola obudowy wentylatora', 35),
    (18, '2026-07-24', '2026-07-27', 'Czyszczenie kanału wylotowego', 36),
    (19, '2026-12-10', NULL, 'Wymiana łożyska koła', 37),
    (20, '2026-12-12', NULL, 'Przegląd po awarii', 39);

SELECT setval(pg_get_serial_sequence('"EquipmentCategories"', 'Id'), (SELECT MAX("Id") FROM "EquipmentCategories"));
SELECT setval(pg_get_serial_sequence('"EquipmentModels"', 'Id'), (SELECT MAX("Id") FROM "EquipmentModels"));
SELECT setval(pg_get_serial_sequence('"EquipmentUnits"', 'Id'), (SELECT MAX("Id") FROM "EquipmentUnits"));
SELECT setval(pg_get_serial_sequence('"RentalOrders"', 'Id'), (SELECT MAX("Id") FROM "RentalOrders"));
SELECT setval(pg_get_serial_sequence('"RentalOrderItems"', 'Id'), (SELECT MAX("Id") FROM "RentalOrderItems"));
SELECT setval(pg_get_serial_sequence('"Payments"', 'Id'), (SELECT MAX("Id") FROM "Payments"));
SELECT setval(pg_get_serial_sequence('"ReturnInspections"', 'Id'), (SELECT MAX("Id") FROM "ReturnInspections"));
SELECT setval(pg_get_serial_sequence('"MaintenanceRecords"', 'Id'), (SELECT MAX("Id") FROM "MaintenanceRecords"));

COMMIT;

SELECT 'EquipmentCategories' AS tabela, COUNT(*) AS wiersze FROM "EquipmentCategories"
UNION ALL SELECT 'EquipmentModels', COUNT(*) FROM "EquipmentModels"
UNION ALL SELECT 'EquipmentUnits', COUNT(*) FROM "EquipmentUnits"
UNION ALL SELECT 'CustomerProfiles', COUNT(*) FROM "CustomerProfiles"
UNION ALL SELECT 'RentalOrders', COUNT(*) FROM "RentalOrders"
UNION ALL SELECT 'RentalOrderItems', COUNT(*) FROM "RentalOrderItems"
UNION ALL SELECT 'Payments', COUNT(*) FROM "Payments"
UNION ALL SELECT 'ReturnInspections', COUNT(*) FROM "ReturnInspections"
UNION ALL SELECT 'MaintenanceRecords', COUNT(*) FROM "MaintenanceRecords"
;

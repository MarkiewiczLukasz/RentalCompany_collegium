# OBIEG · wypożyczalnia sprzętu

## 1. Uruchom aplikację

Wystarczy Docker z obsługą kontenerów Linux i Compose v2 (np. Docker Desktop). Polecenia wykonaj w katalogu z [compose.yaml](compose.yaml). Porty 8080 i 54329 muszą być wolne.

```sh
docker compose up -d --build
```

Otwórz [http://localhost:8080](http://localhost:8080). Poczekaj na ekran logowania. Przy pierwszym starcie aplikacja tworzy tabele, role i konta. Adresy e-mail i hasła klienta oraz administratora znajdziesz w sekcji `DemoAccounts` w [appsettings.json](RentalCompany/RentalCompany/appsettings.json). Używaj ich wyłącznie lokalnie.

**Wariant dla programisty.** Zamiast kontenera aplikacji możesz użyć .NET 8 SDK i skryptu [Start-Local.ps1](scripts/Start-Local.ps1) w PowerShellu. Skrypt uruchamia bazę w Dockerze i aplikację pod [http://localhost:5008](http://localhost:5008). W Visual Studio 2022 z obsługą ASP.NET i .NET 8 uruchom najpierw `docker compose up -d --wait db`, otwórz [RentalCompany.sln](RentalCompany/RentalCompany.sln) i wybierz projekt RentalCompany, profil `http`.

## 2. Wgraj dane demonstracyjne

**Tylko w testowej bazie.** [seed.sql](database/seed.sql) usuwa dotychczasowe dane sprzętu, wypożyczeń, serwisu i płatności. Po pierwszym starcie aplikacji otwórz drugi terminal i wykonaj poniższe polecenia.

```sh
docker compose cp ./database/seed.sql db:/tmp/seed.sql
docker compose exec -T db psql -X -v ON_ERROR_STOP=1 -U rental -d rental_company -f /tmp/seed.sql
```

Odśwież katalog. Powinno pojawić się 20 modeli. Do testów dużych list możesz następnie dołożyć [seed-bulk.sql](database/seed-bulk.sql).

```sh
docker compose cp ./database/seed-bulk.sql db:/tmp/seed-bulk.sql
docker compose exec -T db psql -X -v ON_ERROR_STOP=1 -U rental -d rental_company -f /tmp/seed-bulk.sql
```

## 3. Zatrzymaj środowisko

Lokalną aplikację zatrzymaj w Visual Studio lub przez `Ctrl+C`. Kontenery zatrzymaj poleceniem `docker compose stop`. Dane pozostaną w wolumenie. Przy kolejnym uruchomieniu pomiń import.

[Baza i dane testowe](docs/DATABASE.md) · [Praca z kodem](docs/DEVELOPMENT.md) · [Wymagania i implementacja](docs/REQUIREMENTS.md)

-commit readme_update

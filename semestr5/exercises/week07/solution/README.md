# Semestr 5 — Tydzień 7: JWT i autoryzacja

.NET 10 Minimal API. Pięć [ćwiczeń](../README.md), 100 pkt. Wersja pakietu JwtBearer pochodzi z głównego Directory.Packages.props. Przykład używa magazynu w pamięci, aby skupić się na uwierzytelnianiu; restart usuwa użytkowników. Nie jest to produkcyjny system tożsamości.

## Uruchomienie (PowerShell)

```powershell
cd semestr5/exercises/week07/solution
dotnet restore Week07.Solutions.slnx
dotnet build Week07.Solutions.slnx
$key = [Convert]::ToBase64String([System.Security.Cryptography.RandomNumberGenerator]::GetBytes(32))
dotnet user-secrets set "Jwt:Key" $key --project Week07.Api
$adminPassword = [Convert]::ToBase64String([System.Security.Cryptography.RandomNumberGenerator]::GetBytes(24))
dotnet user-secrets set "Lab:AdminPassword" $adminPassword --project Week07.Api
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run --project Week07.Api --no-launch-profile --urls http://localhost:5107
```

User Secrets są lokalnym magazynem deweloperskim, nie szyfrowanym sejfem. HTTP tylko na localhost w laboratorium; poza nim wymagaj HTTPS.

| Zadanie | Punkty | Realizacja |
|---|---:|---|
| 1 | 10 | POST /register, PasswordHasher, walidacja, 409 |
| 2 | 15 | POST /login, JWT HS256, sub/role/jti, 401 |
| 3 | 20 | GET /me, RequireAuthorization, publiczny /health |
| 4 | 25 | AdminOnly, DELETE /users/{email}, 403 |
| 5 | 30 | User Secrets, issuer/audience/signature/lifetime, 15 min |

## Sprawdzenie (drugi terminal)

```powershell
$b = "http://localhost:5107"
$p = [Convert]::ToBase64String([System.Security.Cryptography.RandomNumberGenerator]::GetBytes(24))
$body = @{email="student@example.test"; password=$p} | ConvertTo-Json
Invoke-RestMethod "$b/health"
Invoke-RestMethod -Method Post "$b/register" -ContentType application/json -Body $body
$t = Invoke-RestMethod -Method Post "$b/login" -ContentType application/json -Body $body
$h = @{Authorization="Bearer $($t.accessToken)"}
(Invoke-WebRequest -SkipHttpErrorCheck "$b/me").StatusCode
Invoke-RestMethod "$b/me" -Headers $h
(Invoke-WebRequest -SkipHttpErrorCheck -Method Delete "$b/users/student@example.test" -Headers $h).StatusCode
$adminPassword = Read-Host "Haslo administratora ustawione w pierwszym terminalu" -MaskInput
$a = Invoke-RestMethod -Method Post "$b/login" -ContentType application/json -Body (@{email="admin@example.test";password=$adminPassword}|ConvertTo-Json)
(Invoke-WebRequest -SkipHttpErrorCheck -Method Delete "$b/users/student@example.test" -Headers @{Authorization="Bearer $($a.accessToken)"}).StatusCode
```

Oczekiwane: health 200, register 201, login 200, me bez tokena 401, me z tokenem 200, usunięcie przez User 403, przez Admin 204. Ponowne usunięcie 404. Błędne hasło, zmieniony podpis, zły issuer/audience lub wygasły token: 401. Nie wklejaj prawdziwych tokenów do zewnętrznych dekoderów.

## Bezpieczeństwo

401 oznacza brak poprawnego uwierzytelnienia, 403 — poprawne uwierzytelnienie bez wymaganego uprawnienia. JWT jest podpisany, a nie zaszyfrowany; nie zawiera haseł. Rejestracja zawsze tworzy rolę User. Klucz generujemy losowo i trzymamy poza Git. Zmiana klucza i restart unieważnią poprzednie tokeny; produkcyjna rotacja wymaga kontrolowanego okresu nakładania kluczy i identyfikatora kid. Usunięcie użytkownika nie unieważnia wydanego JWT — będzie ważny do expiry. Produkcja wymaga trwałego magazynu, ochrony przed brute force, audytu, zarządzania sekretami i mechanizmu unieważniania; preferuj sprawdzonego dostawcę tożsamości.

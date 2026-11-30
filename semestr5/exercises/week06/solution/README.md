# Semestr 5 — Tydzień 6: Relacje i Include

.NET 10 Minimal API, EF Core 10, SQLite. Pięć [ćwiczeń](../README.md), 100 pkt. Baza odrębna od tygodnia 5.

## Uruchomienie (PowerShell)

```powershell
cd semestr5/exercises/week06/solution
dotnet restore Week06.Solutions.slnx
dotnet build Week06.Solutions.slnx
dotnet tool install --global dotnet-ef --version 10.0.10
dotnet ef migrations add InitialRelations --project Week06.Api --startup-project Week06.Api
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run --project Week06.Api --urls http://localhost:5106
```

Wersje pakietów EF Core pochodzą z głównego Directory.Packages.props (obecnie 10.0.10). Jeżeli dotnet-ef jest już zainstalowany w zgodnej wersji 10.0.x, pomiń instalację. Migrację wygeneruj tylko raz. Aplikacja w Development stosuje MigrateAsync i dodaje dane demonstracyjne. Nie używa EnsureCreated. Poza Development migracje wykonaj osobno. 

| Zadanie | Punkty | Realizacja |
|---|---:|---|
| 1 | 10 | User → Tasks, FK, nawigacje, migracja InitialRelations |
| 2 | 15 | GET /users/1/tasks, Include i DTO |
| 3 | 20 | GET /users/1/comments, ThenInclude |
| 4 | 25 | PUT /tasks/1/tags/1, klucz złożony i idempotencja |
| 5 | 30 | GET /users/1/graph oraz /users/1/summary |

## Sprawdzenie

```powershell
$b = "http://localhost:5106"
Invoke-RestMethod "$b/users/1/tasks"
Invoke-RestMethod "$b/users/1/comments"
Invoke-WebRequest -Method Put "$b/tasks/1/tags/1"
Invoke-WebRequest -Method Put "$b/tasks/1/tags/1"
Invoke-RestMethod "$b/users/1/graph"
Invoke-RestMethod "$b/users/1/summary"
(Invoke-WebRequest -SkipHttpErrorCheck "$b/users/999/tasks").StatusCode
```

Na świeżej bazie: dwa zadania, jeden komentarz, po dwóch PUT tylko jeden tag na pierwszym zadaniu, 404 dla brakującego użytkownika. Klucz złożony w tabeli TaskTags zabezpiecza przed powtórzeniami; polecenie INSERT z ON CONFLICT jest specyficzne dla SQLite i parametryzowane.

## Analiza SQL

Porównaj log wykonanych poleceń i ToQueryString. Graph materializuje użytkownika, zadania, komentarze i tagi; JOIN kolekcji może pomnożyć liczbę wierszy. AsSingleQuery służy demonstracji tego efektu. Przy dużych grafach rozważ AsSplitQuery i sprawdź liczbę zapytań oraz spójność odczytu. Summary wybiera tylko Id, Name i COUNT zadań, nie materializuje całego grafu. AsNoTracking jest właściwe dla odczytu. Projekcja ma mniejszy zakres danych, nie jest jednak funkcjonalnie równoważna pełnemu grafowi. Nie zakładaj przewagi czasowej bez pomiarów. SQL SQLite różni się od SQL Server.

Przykład dydaktyczny, nie aplikacja produkcyjna; brak uwierzytelniania i obsługi wyścigu usunięcia encji podczas przypisania tagu.

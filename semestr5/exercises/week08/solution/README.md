# Semestr 5 — Tydzień 8: middleware i logowanie

.NET 10 Minimal API. Pięć [ćwiczeń](../README.md), 100 pkt. Bez zewnętrznych pakietów; używamy ILogger i JSON Console.

```powershell
cd semestr5/exercises/week08/solution
dotnet restore Week08.Solutions.slnx
dotnet build Week08.Solutions.slnx
dotnet run --project Week08.Api --no-launch-profile --urls http://localhost:5108
```

| Zadanie | Punkty | Realizacja |
|---|---:|---|
| 1 | 10 | RequestTimingMiddleware, Stopwatch, jeden wpis podsumowujący |
| 2 | 15 | X-Correlation-ID, GUID, scope, nagłówek odpowiedzi |
| 3 | 20 | IExceptionHandler, ProblemDetails 500, bez stack trace |
| 4 | 25 | JSON Console, właściwości, poziomy, opcjonalny UserId |
| 5 | 30 | Health check, timing, correlation, centralne błędy |

## Sprawdzenie (drugi terminal, PowerShell 7)

```powershell
$b = "http://localhost:5108"
$id = [guid]::NewGuid().ToString()
$r = Invoke-WebRequest "$b/ping" -Headers @{"X-Correlation-ID"=$id}
$r.StatusCode
$r.Headers["X-Correlation-ID"]
$e = Invoke-WebRequest "$b/error" -Headers @{"X-Correlation-ID"=$id} -SkipHttpErrorCheck
$e.StatusCode
$e.Content
$e.Headers["X-Correlation-ID"]
(Invoke-WebRequest "$b/ping").Headers["X-Correlation-ID"]
(Invoke-WebRequest "$b/ping" -Headers @{"X-Correlation-ID"="invalid"}).Headers["X-Correlation-ID"]
(Invoke-WebRequest "$b/health").StatusCode
(Invoke-WebRequest "$b/missing" -SkipHttpErrorCheck).StatusCode
```

Oczekiwane: ping 200 i ten sam GUID, error 500 z ProblemDetails i tym samym correlationId, brak stack trace i treści wyjątku. Brak lub nieprawidłowy nagłówek powoduje wygenerowanie GUID. Health 200, missing 404.

## Symulacja niedostępności zależności

Zatrzymaj API i uruchom ponownie:

```powershell
$env:Lab__DependencyAvailable = "false"
dotnet run --project Week08.Api --no-launch-profile --urls http://localhost:5108
```

W drugim terminalu health powinien zwrócić 503 (użyj -SkipHttpErrorCheck). Po teście zatrzymaj API i usuń zmienną: Remove-Item Env:Lab__DependencyAvailable. Zależność jest celowo symulowana, nie jest to test połączenia z SQL Server.

## Diagnostyka żądania

1. Odczytaj X-Correlation-ID z odpowiedzi 500.
2. Znajdź w JSON logach wpis GlobalExceptionHandler o tym identyfikatorze i typ wyjątku.
3. Znajdź wpis RequestTimingMiddleware z tym samym identyfikatorem, statusem 500 i ElapsedMs.
4. Sprawdź /health, aby odróżnić błąd pojedynczego endpointu od niedostępnej zależności.

Correlation → Timing → ExceptionHandler → Routing → Endpoint. Timing widzi końcowy status po obsłużeniu wyjątku. Identyfikator nie stanowi dowodu tożsamości; klient może podać ten sam GUID wielokrotnie. UserId jest opcjonalny, pozostaje null w tym anonimowym laboratorium; po integracji JWT z Week07 należy umieścić uwierzytelnianie przed endpointami i użyć pseudonimowego GUID w claimie NameIdentifier. Nie logujemy surowych URL, query string, treści żądań, tokenów ani wiadomości wyjątków. Ścieżka w logu jest szablonem routingu, a nie surowym URL. Identyfikatory pseudonimowe nadal mogą podlegać ochronie danych. W produkcji konieczne są kontrola dostępu do logów, retencja, HTTPS i rzeczywiste health checks z timeoutem. Nie wystawiaj demonstracyjnego /error publicznie.

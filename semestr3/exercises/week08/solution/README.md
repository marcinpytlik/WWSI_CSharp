# Semestr 3 — Tydzień 8: kolekcje złożone

.NET 10, pięć [ćwiczeń](../README.md), 100 pkt. Logika kolekcji jest oddzielona od demonstracji konsolowej.

```powershell
cd semestr3/exercises/week08/solution
dotnet restore Week08.Solutions.slnx
dotnet build Week08.Solutions.slnx
dotnet run --project Week08.Solutions
```

| Opcja | Punkty | Realizacja |
|---|---:|---|
| 1 | 10 | Dictionary, normalizacja Unicode i wielkości liter, tokenizacja |
| 2 | 15 | Queue<Customer>, FIFO, pusta kolejka, raport |
| 3 | 20 | Stack<string>, LIFO, Push/Peek/Pop, bezpieczne Undo |
| 4 | 25 | Dictionary<string,List<double>>, dodawanie, średnia |
| 5 | 30 | Queue<int>, Dictionary<int,Ticket>, List<int>, statusy i archiwum |

Oczekiwane wyniki: 1 — c, i, sql po dwa wystąpienia (znaki interpunkcyjne są separatorami); 2 — Anna przed Janem, 0 oczekujących i 2 obsłużonych; 3 — Peek B, Undo B, Undo A, brak historii; 4 — S001 4,50, S002 3,00, brak ocen S999; 5 — odrzucenie przedwczesnego zamknięcia i ponownego zamknięcia, 2 zgłoszenia w archiwum, 0 oczekujących i w toku. Opcja 0 kończy program. Dane są resetowane przy każdym wyborze.

## Omówienie

Dictionary zapewnia wyszukiwanie po kluczu; Queue realizuje FIFO, Stack realizuje LIFO. Undo w tym przykładzie usuwa ostatnie polecenie z historii, nie odwraca zewnętrznych efektów. Indeks ocen przyjmuje skończone wartości od 2 do 5; brak ocen zwraca null, nie zero. W helpdesku słownik jest źródłem prawdy o statusie, kolejka i archiwum przechowują identyfikatory. Przejście Queued → InProgress → Archived jest jednokierunkowe. Dane są lokalne, bez współbieżności i trwałości.

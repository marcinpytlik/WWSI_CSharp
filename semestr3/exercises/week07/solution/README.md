# Semestr 3 — Tydzień 7: rozwiązania przykładowe

.NET 10, pięć [ćwiczeń](../README.md), 100 pkt.

```powershell
cd semestr3/exercises/week07/solution
dotnet restore Week07.Solutions.slnx
dotnet build Week07.Solutions.slnx
dotnet run --project Week07.Solutions
```

| Opcja | Punkty | Realizacja |
|---|---:|---|
| 1 | 10 | ILogger, ConsoleLogger, MemoryLogger |
| 2 | 15 | Box<T> dla int, string i Person |
| 3 | 20 | IRepository<T>, Add, Remove, GetAll |
| 4 | 25 | List<Student>, CRUD, sortowanie |
| 5 | 30 | Inventory<T>, constraint, Dictionary i duplikaty |

Oczekiwane wyniki: 1 — Hello i zapis w pamięci; 2 — trzy różne typy; 3 — B; 4 — Adamska przed Kowalskim, usunięta Zielinska; 5 — True, False, produkt, True (brak Id 99), student. Opcja 0 kończy program. Dane są resetowane przy każdym wyborze.

Interfejs definiuje kontrakt; typ generyczny zachowuje kontrolę typów podczas kompilacji. List<T> nadaje się do uporządkowanych kolekcji, Dictionary do wyszukiwania po kluczu. Constraint pozwala użyć Id bez rzutowania. GetAll zwraca kopię kolekcji, nie głęboką kopię elementów.

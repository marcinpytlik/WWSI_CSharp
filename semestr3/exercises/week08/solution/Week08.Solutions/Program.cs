while (true)
{
    Console.WriteLine("\n1 Slowa | 2 Kolejka | 3 Undo | 4 Oceny | 5 Helpdesk | 0 Exit");
    switch (Console.ReadLine())
    {
        case null: case "0": return;
        case "1":
            foreach (var pair in WordCounter.Count("C# i SQL, SQL i C#!"))
                Console.WriteLine($"{pair.Key}: {pair.Value}");
            break;
        case "2":
            var service = new CustomerService();
            service.Add(new(1, "Anna")); service.Add(new(2, "Jan"));
            Console.WriteLine(service.Serve()); Console.WriteLine(service.Serve());
            Console.WriteLine(service.Serve()?.Name ?? "Kolejka pusta");
            Console.WriteLine($"Oczekuje: {service.Waiting}; obsluzono: {service.Served.Count}");
            break;
        case "3":
            var history = new CommandHistory();
            history.Execute("A"); history.Execute("B");
            Console.WriteLine($"Peek: {history.Peek()}");
            Console.WriteLine($"Undo: {history.Undo()}");
            Console.WriteLine($"Undo: {history.Undo()}");
            Console.WriteLine(history.Undo() ?? "Brak historii");
            break;
        case "4":
            var index = new GradeIndex();
            index.Add("S001", 4); index.Add("S001", 5); index.Add("S002", 3);
            foreach (var student in index.Students)
                Console.WriteLine($"{student}: {index.Average(student):F2}");
            Console.WriteLine(index.Average("S999")?.ToString() ?? "Brak ocen");
            break;
        case "5":
            var desk = new Helpdesk();
            var first = desk.Register("Drukarka");
            var second = desk.Register("Siec");
            Console.WriteLine(desk.Complete(second.Id)); // False: jeszcze w kolejce
            Console.WriteLine(desk.Start());
            Console.WriteLine(desk.Complete(first.Id));
            Console.WriteLine(desk.Start());
            Console.WriteLine(desk.Complete(second.Id));
            Console.WriteLine(desk.Complete(second.Id)); // False: juz zarchiwizowane
            Console.WriteLine(desk.Start()?.Subject ?? "Kolejka pusta");
            Console.WriteLine($"Oczekuje: {desk.Waiting}; w toku: {desk.InProgress}; archiwum: {desk.Archive.Count}");
            foreach (var ticket in desk.Archive) Console.WriteLine(ticket);
            break;
        default: Console.WriteLine("Nieznana opcja"); break;
    }
}

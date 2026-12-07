while (true)
{
    Console.WriteLine("\n1 ILogger | 2 Box<T> | 3 Repository | 4 Students | 5 Inventory | 0 Exit");
    switch (Console.ReadLine())
    {
        case null: case "0": return;
        case "1":
            var memory = new MemoryLogger();
            foreach (ILogger logger in new ILogger[] { new ConsoleLogger(), memory })
                logger.Log("Hello");
            Console.WriteLine($"Memory: {string.Join(", ", memory.Messages)}");
            break;
        case "2":
            Console.WriteLine(new Box<int>(42).Describe());
            Console.WriteLine(new Box<string>("C#").Describe());
            Console.WriteLine(new Box<Person>(new("Anna")).Describe());
            break;
        case "3":
            IRepository<string> repo = new InMemoryRepository<string>();
            repo.Add("A"); repo.Add("B"); repo.Remove("A");
            Console.WriteLine(string.Join(", ",repo.GetAll()));
            break;
        case "4":
            var catalog = new StudentCatalog();
            catalog.Add(new(1,"Anna","Nowak")); catalog.Add(new(2,"Jan","Kowalski"));
            catalog.Add(new(3,"Ewa","Zielinska"));
            catalog.Update(new(1,"Anna","Adamska"));
            Console.WriteLine(catalog.Find(1));
            catalog.Remove(3);
            foreach (var student in catalog.Sorted()) Console.WriteLine(student);
            break;
        case "5":
            var inventory = new Inventory<Product>();
            Console.WriteLine(inventory.Add(new(1,"Keyboard")));
            Console.WriteLine(inventory.Add(new(1,"Duplicate")));
            Console.WriteLine(inventory.Find(1));
            Console.WriteLine(inventory.Find(99) is null);
            var people = new Inventory<Student>();
            people.Add(new(2,"Jan","Kowalski"));
            Console.WriteLine(people.Find(2));
            break;
        default: Console.WriteLine("Nieznana opcja."); break;
    }
}

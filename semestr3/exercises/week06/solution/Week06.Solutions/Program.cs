while (true)
{
    Console.Write("Ćwiczenie 1–5 (0 = koniec): ");
    switch (Console.ReadLine())
    {
        case "1":
            var car = new Car("Toyota", 5);
            var bike = new Bicycle("Kross", 21);
            Console.WriteLine($"{car.Name}: {car.Seats} miejsc; {bike.Name}: {bike.Gears} biegów");
            break;
        case "2":
            foreach (Vehicle vehicle in new Vehicle[] { new Car("Toyota", 5), new Bicycle("Kross", 21) })
                Console.WriteLine(vehicle.Describe());
            break;
        case "3":
            Console.WriteLine(new Circle(2).CalculateArea());
            Console.WriteLine(new Rectangle(3, 4).CalculateArea());
            Console.WriteLine(new Triangle(3, 4).CalculateArea());
            break;
        case "4":
            List<Shape> shapes = [new Circle(2), new Rectangle(3, 4), new Triangle(3, 4)];
            foreach (Shape shape in shapes)
                Console.WriteLine($"Pole: {shape.CalculateArea():F2}");
            Console.WriteLine($"Suma: {shapes.Sum(s => s.CalculateArea()):F2}");
            break;
        case "5":
            var history = new List<PaymentResult>();
            foreach (Payment payment in new Payment[] { new CardPayment(), new TransferPayment(), new CashPayment() })
                history.Add(payment.Process(100m));
            history.Add(new CashPayment().Process(-1m));
            foreach (var result in history)
                Console.WriteLine($"{result.Method}: {result.Amount:F2}, {result.Success}, {result.Message}");
            Console.WriteLine($"Suma udanych płatności: {history.Where(x => x.Success).Sum(x => x.Amount):F2}");
            break;
        case "0": case null: return;
        default: Console.WriteLine("Nieznana opcja."); break;
    }
}

public class Vehicle(string name)
{
    public string Name { get; } = name;
    public virtual string Describe() => Name;
}
public sealed class Car(string name, int seats) : Vehicle(name)
{
    public int Seats { get; } = seats;
    public override string Describe() => $"Samochód {Name}, miejsc: {Seats}";
}
public sealed class Bicycle(string name, int gears) : Vehicle(name)
{
    public int Gears { get; } = gears;
    public override string Describe() => $"Rower {Name}, biegów: {Gears}";
}
public abstract class Shape
{
    protected static double Positive(double value) => double.IsFinite(value) && value > 0
        ? value : throw new ArgumentOutOfRangeException(nameof(value));
    public abstract double CalculateArea();
}
public sealed class Circle(double radius) : Shape
{
    public double Radius { get; } = Positive(radius);
    public override double CalculateArea() => Math.PI * Radius * Radius;
}
public sealed class Rectangle(double width, double height) : Shape
{
    public double Width { get; } = Positive(width);
    public double Height { get; } = Positive(height);
    public override double CalculateArea() => Width * Height;
}
public sealed class Triangle(double width, double height) : Shape
{
    public double Width { get; } = Positive(width);
    public double Height { get; } = Positive(height);
    public override double CalculateArea() => Width * Height / 2;
}
public sealed record PaymentResult(string Method, decimal Amount, bool Success, string Message);
public abstract class Payment
{
    public abstract PaymentResult Process(decimal amount);
    protected static PaymentResult Simulate(string method, decimal amount, string message) =>
        amount > 0 ? new(method, amount, true, message) : new(method, amount, false, "Kwota musi być dodatnia");
}
public sealed class CardPayment : Payment
{
    public override PaymentResult Process(decimal amount) => Simulate("Karta", amount, "Symulacja autoryzacji karty");
}
public sealed class TransferPayment : Payment
{
    public override PaymentResult Process(decimal amount) => Simulate("Przelew", amount, "Symulacja przelewu");
}
public sealed class CashPayment : Payment
{
    public override PaymentResult Process(decimal amount) => Simulate("Gotówka", amount, "Symulacja przyjęcia gotówki");
}

using System.Text;
using System.Text.RegularExpressions;

public static class WordCounter
{
    public static Dictionary<string, int> Count(string text)
    {
        var result = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (Match match in Regex.Matches(text.Normalize(NormalizationForm.FormC).ToLowerInvariant(), @"[\p{L}\p{M}\p{Nd}]+"))
            result[match.Value] = result.GetValueOrDefault(match.Value) + 1;
        return result;
    }
}

public sealed record Customer(int Id, string Name);
public sealed class CustomerService
{
    private readonly Queue<Customer> waiting = new();
    private readonly List<Customer> served = new();
    public void Add(Customer customer) => waiting.Enqueue(customer);
    public Customer? Serve()
    {
        if (waiting.Count == 0) return null;
        var customer = waiting.Dequeue();
        served.Add(customer);
        return customer;
    }
    public int Waiting => waiting.Count;
    public IReadOnlyList<Customer> Served => served.ToArray();
}

public sealed class CommandHistory
{
    private readonly Stack<string> commands = new();
    public void Execute(string command) => commands.Push(command);
    public string? Peek() => commands.Count == 0 ? null : commands.Peek();
    public string? Undo() => commands.Count == 0 ? null : commands.Pop();
}

public sealed class GradeIndex
{
    private readonly Dictionary<string, List<double>> grades = new(StringComparer.OrdinalIgnoreCase);
    public void Add(string student, double grade)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(student);
        if (!double.IsFinite(grade) || grade < 2 || grade > 5)
            throw new ArgumentOutOfRangeException(nameof(grade));
        if (!grades.TryGetValue(student, out var list))
            grades[student] = list = new List<double>();
        list.Add(grade);
    }
    public double? Average(string student)
    {
        if (!grades.TryGetValue(student, out var list)) return null;
        double sum = 0;
        foreach (double grade in list) sum += grade;
        return sum / list.Count;
    }
    public IEnumerable<string> Students => grades.Keys.ToArray();
}

public enum TicketStatus { Queued, InProgress, Archived }
public sealed record Ticket(int Id, string Subject, TicketStatus Status);
public sealed class Helpdesk
{
    private readonly Dictionary<int, Ticket> tickets = new();
    private readonly Queue<int> waiting = new();
    private readonly List<int> archive = new();
    private int nextId = 1;
    public Ticket Register(string subject)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(subject);
        var ticket = new Ticket(nextId++, subject, TicketStatus.Queued);
        tickets.Add(ticket.Id, ticket);
        waiting.Enqueue(ticket.Id);
        return ticket;
    }
    public Ticket? Start()
    {
        if (waiting.Count == 0) return null;
        int id = waiting.Dequeue();
        return tickets[id] = tickets[id] with { Status = TicketStatus.InProgress };
    }
    public bool Complete(int id)
    {
        if (!tickets.TryGetValue(id, out var ticket) || ticket.Status != TicketStatus.InProgress)
            return false;
        tickets[id] = ticket with { Status = TicketStatus.Archived };
        archive.Add(id);
        return true;
    }
    public Ticket? Find(int id) => tickets.GetValueOrDefault(id);
    public int Waiting => waiting.Count;
    public int InProgress => tickets.Values.Count(t => t.Status == TicketStatus.InProgress);
    public IReadOnlyList<Ticket> Archive => archive.Select(id => tickets[id]).ToArray();
}

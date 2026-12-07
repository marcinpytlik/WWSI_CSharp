public interface ILogger { void Log(string message); }
public sealed class ConsoleLogger : ILogger { public void Log(string message) => Console.WriteLine(message); }
public sealed class MemoryLogger : ILogger
{
    private readonly List<string> messages = [];
    public IReadOnlyList<string> Messages => messages.AsReadOnly();
    public void Log(string message) => messages.Add(message);
}
public sealed record Box<T>(T Value)
{
    public string Describe() => $"Box<{typeof(T).Name}>: {Value}";
}
public sealed record Person(string Name);
public interface IRepository<T>
{
    void Add(T item);
    bool Remove(T item);
    IReadOnlyList<T> GetAll();
}
public sealed class InMemoryRepository<T> : IRepository<T>
{
    private readonly List<T> items = [];
    public void Add(T item) => items.Add(item);
    public bool Remove(T item) => items.Remove(item);
    public IReadOnlyList<T> GetAll() => items.ToArray();
}
public interface IIdentifiable { int Id { get; } }
public sealed record Student(int Id, string FirstName, string LastName) : IIdentifiable;
public sealed class StudentCatalog
{
    private readonly List<Student> students = [];
    public bool Add(Student student)
    {
        if (students.Exists(s => s.Id == student.Id)) return false;
        students.Add(student);
        return true;
    }
    public bool Remove(int id) => students.RemoveAll(s => s.Id == id) != 0;
    public Student? Find(int id) => students.Find(s => s.Id == id);
    public bool Update(Student student)
    {
        int index = students.FindIndex(s => s.Id == student.Id);
        if (index < 0) return false;
        students[index] = student;
        return true;
    }
    public IReadOnlyList<Student> Sorted()
    {
        var copy = new List<Student>(students);
        copy.Sort((a,b) => {
            int order = StringComparer.CurrentCultureIgnoreCase.Compare(a.LastName,b.LastName);
            return order != 0 ? order : a.Id.CompareTo(b.Id);
        });
        return copy;
    }
}
public sealed record Product(int Id, string Name) : IIdentifiable;
public sealed class Inventory<T> where T : class, IIdentifiable
{
    private readonly Dictionary<int,T> items = [];
    public bool Add(T item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (item.Id <= 0) throw new ArgumentOutOfRangeException(nameof(item));
        return items.TryAdd(item.Id,item);
    }
    public T? Find(int id) => items.GetValueOrDefault(id);
    public bool Remove(int id) => items.Remove(id);
}

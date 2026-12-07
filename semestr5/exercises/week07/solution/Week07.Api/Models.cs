using System.Collections.Concurrent;
public sealed record RegisterRequest(string Email, string Password);
public sealed record LoginRequest(string Email, string Password);
public sealed class LabUser(string email, string role)
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Email { get; } = email;
    public string Role { get; } = role;
    public string PasswordHash { get; set; } = "";
}
public sealed class UserStore
{
    private readonly ConcurrentDictionary<string, LabUser> users = new(StringComparer.OrdinalIgnoreCase);
    public bool Add(LabUser user) => users.TryAdd(user.Email, user);
    public LabUser? Find(string email) => users.GetValueOrDefault(email);
    public bool Remove(string email) => users.TryRemove(email, out _);
}

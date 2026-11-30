using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDb>(o => o.UseSqlite(
    builder.Configuration.GetConnectionString("Default") ?? "Data Source=week06.db;Foreign Keys=True")
    .LogTo(Console.WriteLine, [DbLoggerCategory.Database.Command.Name], LogLevel.Information));
var app = builder.Build();

// Demonstracja lokalna: migracje zamiast EnsureCreated.
if (app.Environment.IsDevelopment())
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDb>();
    await db.Database.MigrateAsync();
    if (!await db.Users.AnyAsync())
    {
        db.Users.Add(new User { Name = "Anna", Tasks =
        [
            new TaskItem { Title = "Nauka EF Core", Comments = [new Comment { Text = "Sprawdź SQL" }] },
            new TaskItem { Title = "Test relacji" }
        ] });
        db.Tags.AddRange(new Tag { Name = "SQL" }, new Tag { Name = "CSharp" });
        await db.SaveChangesAsync();
    }
}

app.MapGet("/users/{id:int}/tasks", async (int id, AppDb db, CancellationToken ct) =>
{
    var user = await db.Users.AsNoTracking().Include(x => x.Tasks).SingleOrDefaultAsync(x => x.Id == id, ct);
    return user is null ? Results.NotFound() : Results.Ok(new UserDto(user.Id, user.Name,
        user.Tasks.Select(t => new TaskDto(t.Id, t.Title)).ToArray()));
});
app.MapGet("/users/{id:int}/comments", async (int id, AppDb db, CancellationToken ct) =>
{
    var user = await db.Users.AsNoTracking().Include(x => x.Tasks).ThenInclude(t => t.Comments)
        .SingleOrDefaultAsync(x => x.Id == id, ct);
    return user is null ? Results.NotFound() : Results.Ok(new
    {
        user.Id, user.Name, Tasks = user.Tasks.Select(t => new { t.Id, t.Title, Comments = t.Comments.Select(c => c.Text) })
    });
});
app.MapPut("/tasks/{taskId:int}/tags/{tagId:int}", async (int taskId, int tagId, AppDb db, CancellationToken ct) =>
{
    if (!await db.Tasks.AnyAsync(x => x.Id == taskId, ct) || !await db.Tags.AnyAsync(x => x.Id == tagId, ct))
        return Results.NotFound();
    // Atomowy INSERT z ograniczeniem PK: również współbieżne powtórzenia nie tworzą duplikatów.
    await db.Database.ExecuteSqlInterpolatedAsync(
        $"INSERT INTO TaskTags (TaskItemId, TagId) VALUES ({taskId}, {tagId}) ON CONFLICT(TaskItemId, TagId) DO NOTHING", ct);
    return Results.NoContent();
});
app.MapGet("/users/{id:int}/graph", async (int id, AppDb db, CancellationToken ct) =>
{
    var query = db.Users.AsNoTracking().Where(x => x.Id == id)
        .Include(x => x.Tasks).ThenInclude(t => t.Comments)
        .Include(x => x.Tasks).ThenInclude(t => t.Tags).AsSingleQuery();
    app.Logger.LogInformation("Graph SQL: {Sql}", query.ToQueryString());
    var user = await query.SingleOrDefaultAsync(ct);
    return user is null ? Results.NotFound() : Results.Ok(new FullUserDto(user.Id, user.Name,
        user.Tasks.Select(t => new FullTaskDto(t.Id, t.Title, t.Comments.Select(c => c.Text).ToArray(),
            t.Tags.Select(tag => tag.Name).ToArray())).ToArray()));
});
app.MapGet("/users/{id:int}/summary", async (int id, AppDb db, CancellationToken ct) =>
{
    var query = db.Users.AsNoTracking().Where(x => x.Id == id)
        .Select(x => new UserSummaryDto(x.Id, x.Name, x.Tasks.Count));
    app.Logger.LogInformation("Projection SQL: {Sql}", query.ToQueryString());
    var result = await query.SingleOrDefaultAsync(ct);
    return result is null ? Results.NotFound() : Results.Ok(result);
});
app.Run();

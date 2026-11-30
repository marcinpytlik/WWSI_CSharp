using Microsoft.EntityFrameworkCore;

public sealed class User
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<TaskItem> Tasks { get; set; } = [];
}
public sealed class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public List<Comment> Comments { get; set; } = [];
    public List<Tag> Tags { get; set; } = [];
}
public sealed class Comment
{
    public int Id { get; set; }
    public string Text { get; set; } = "";
    public int TaskItemId { get; set; }
    public TaskItem TaskItem { get; set; } = null!;
}
public sealed class Tag
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<TaskItem> Tasks { get; set; } = [];
}
public sealed class TaskTag
{
    public int TaskItemId { get; set; }
    public int TagId { get; set; }
}
public sealed class AppDb(DbContextOptions<AppDb> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<TaskTag> TaskTags => Set<TaskTag>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>().ToTable("Users").HasMany(x => x.Tasks).WithOne(x => x.User).HasForeignKey(x => x.UserId);
        b.Entity<TaskItem>().ToTable("Tasks").HasMany(x => x.Comments).WithOne(x => x.TaskItem).HasForeignKey(x => x.TaskItemId);
        b.Entity<Comment>().ToTable("Comments");
        b.Entity<Tag>().ToTable("Tags");
        b.Entity<TaskItem>().HasMany(x => x.Tags).WithMany(x => x.Tasks)
            .UsingEntity<TaskTag>(
                x => x.HasOne<Tag>().WithMany().HasForeignKey(t => t.TagId),
                x => x.HasOne<TaskItem>().WithMany().HasForeignKey(t => t.TaskItemId),
                x => { x.ToTable("TaskTags"); x.HasKey(t => new { t.TaskItemId, t.TagId }); });
    }
}
public sealed record TaskDto(int Id, string Title);
public sealed record UserDto(int Id, string Name, TaskDto[] Tasks);
public sealed record FullTaskDto(int Id, string Title, string[] Comments, string[] Tags);
public sealed record FullUserDto(int Id, string Name, FullTaskDto[] Tasks);
public sealed record UserSummaryDto(int Id, string Name, int TaskCount);

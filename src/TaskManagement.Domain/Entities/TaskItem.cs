using TaskManagement.Domain.Enums;

namespace TaskManagement.Domain.Entities;

public sealed class TaskItem
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public TaskItemStatus Status { get; private set; }
    public DateTimeOffset DueDate { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public Guid UserId { get; private set; }
    public bool IsDeleted { get; private set; }

    public User? User { get; private set; }

    private TaskItem() { }

    public static TaskItem Create(
        string title,
        string? description,
        DateTimeOffset dueDate,
        Guid userId)
    {
        var now = DateTimeOffset.UtcNow;
        return new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = title,
            Description = description,
            Status = TaskItemStatus.Pending,
            DueDate = dueDate,
            CreatedAt = now,
            UpdatedAt = now,
            UserId = userId,
            IsDeleted = false
        };
    }

    public void Update(string title, string? description, DateTimeOffset dueDate, TaskItemStatus status)
    {
        Title = title;
        Description = description;
        DueDate = dueDate;
        Status = status;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}

using FluentAssertions;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Domain.Tests.Entities;

public sealed class TaskItemTests
{
    [Fact]
    public void Create_SetsAllPropertiesCorrectly()
    {
        var userId = Guid.NewGuid();
        var dueDate = DateTimeOffset.UtcNow.AddDays(7);
        var before = DateTimeOffset.UtcNow;

        var task = TaskItem.Create("My Task", "A description", dueDate, userId);

        task.Id.Should().NotBeEmpty();
        task.Title.Should().Be("My Task");
        task.Description.Should().Be("A description");
        task.DueDate.Should().Be(dueDate);
        task.UserId.Should().Be(userId);
        task.Status.Should().Be(TaskItemStatus.Pending);
        task.IsDeleted.Should().BeFalse();
        task.CreatedAt.Should().BeOnOrAfter(before);
        task.UpdatedAt.Should().BeOnOrAfter(before);
    }

    [Fact]
    public void Create_WithNullDescription_SetsDescriptionToNull()
    {
        var task = TaskItem.Create("Title", null, DateTimeOffset.UtcNow.AddDays(1), Guid.NewGuid());
        task.Description.Should().BeNull();
    }

    [Fact]
    public void Create_GeneratesUniqueIds()
    {
        var userId = Guid.NewGuid();
        var task1 = TaskItem.Create("T1", null, DateTimeOffset.UtcNow.AddDays(1), userId);
        var task2 = TaskItem.Create("T2", null, DateTimeOffset.UtcNow.AddDays(1), userId);

        task1.Id.Should().NotBe(task2.Id);
    }

    [Fact]
    public void Update_ChangesPropertiesAndBumpsUpdatedAt()
    {
        var task = TaskItem.Create("Original", null, DateTimeOffset.UtcNow.AddDays(1), Guid.NewGuid());
        var beforeUpdate = task.UpdatedAt;

        task.Update("Updated", "desc", DateTimeOffset.UtcNow.AddDays(10), TaskItemStatus.InProgress);

        task.Title.Should().Be("Updated");
        task.Description.Should().Be("desc");
        task.Status.Should().Be(TaskItemStatus.InProgress);
        task.UpdatedAt.Should().BeOnOrAfter(beforeUpdate);
    }

    [Fact]
    public void Update_DoesNotChangeCreatedAt()
    {
        var task = TaskItem.Create("Title", null, DateTimeOffset.UtcNow.AddDays(1), Guid.NewGuid());
        var createdAt = task.CreatedAt;

        task.Update("New", null, DateTimeOffset.UtcNow.AddDays(2), TaskItemStatus.Done);

        task.CreatedAt.Should().Be(createdAt);
    }

    [Fact]
    public void SoftDelete_SetsIsDeletedAndBumpsUpdatedAt()
    {
        var task = TaskItem.Create("Title", null, DateTimeOffset.UtcNow.AddDays(1), Guid.NewGuid());
        var beforeDelete = task.UpdatedAt;

        task.SoftDelete();

        task.IsDeleted.Should().BeTrue();
        task.UpdatedAt.Should().BeOnOrAfter(beforeDelete);
    }

    [Fact]
    public void SoftDelete_DoesNotChangeOtherProperties()
    {
        var task = TaskItem.Create("Title", "Desc", DateTimeOffset.UtcNow.AddDays(1), Guid.NewGuid());
        var originalTitle = task.Title;
        var originalStatus = task.Status;

        task.SoftDelete();

        task.Title.Should().Be(originalTitle);
        task.Status.Should().Be(originalStatus);
    }
}

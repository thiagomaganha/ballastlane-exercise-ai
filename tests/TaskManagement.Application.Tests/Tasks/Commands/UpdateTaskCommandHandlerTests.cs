using Moq;
using FluentAssertions;
using TaskManagement.Application.Common.Interfaces;
using TaskManagement.Application.Tasks.Commands.UpdateTask;
using TaskManagement.Domain.Common;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Tests.Tasks.Commands;

public sealed class UpdateTaskCommandHandlerTests
{
    private readonly Mock<ITaskRepository> _repositoryMock = new();
    private readonly Mock<ICurrentUserService> _currentUserMock = new();
    private readonly UpdateTaskCommandHandler _handler;

    public UpdateTaskCommandHandlerTests()
    {
        _handler = new UpdateTaskCommandHandler(_repositoryMock.Object, _currentUserMock.Object);
    }

    [Fact]
    public async Task Handle_WhenTaskExists_UpdatesAndReturnsDto()
    {
        var userId = Guid.NewGuid();
        var task = TaskItem.Create("Original", null, DateTimeOffset.UtcNow.AddDays(1), userId);
        var command = new UpdateTaskCommand(task.Id, "Updated Title", "New desc", DateTimeOffset.UtcNow.AddDays(5), TaskItemStatus.InProgress);

        _currentUserMock.Setup(x => x.IsAuthenticated).Returns(true);
        _currentUserMock.Setup(x => x.UserId).Returns(userId);

        _repositoryMock
            .Setup(x => x.GetByIdAsync(task.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<TaskItem>.Success(task));

        _repositoryMock
            .Setup(x => x.UpdateAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((TaskItem t, CancellationToken _) => Result<TaskItem>.Success(t));

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Title.Should().Be("Updated Title");
        result.Value.Status.Should().Be(TaskItemStatus.InProgress);
    }

    [Fact]
    public async Task Handle_WhenTaskNotFound_ReturnsNotFoundFailure()
    {
        var userId = Guid.NewGuid();
        var taskId = Guid.NewGuid();

        _currentUserMock.Setup(x => x.IsAuthenticated).Returns(true);
        _currentUserMock.Setup(x => x.UserId).Returns(userId);

        _repositoryMock
            .Setup(x => x.GetByIdAsync(taskId, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<TaskItem>.Failure("Task not found.", ResultErrorType.NotFound));

        var command = new UpdateTaskCommand(taskId, "Title", null, DateTimeOffset.UtcNow.AddDays(1), TaskItemStatus.Pending);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ResultErrorType.NotFound);
        _repositoryMock.Verify(x => x.UpdateAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenUserNotAuthenticated_ReturnsUnauthorized()
    {
        _currentUserMock.Setup(x => x.IsAuthenticated).Returns(false);

        var command = new UpdateTaskCommand(Guid.NewGuid(), "Title", null, DateTimeOffset.UtcNow.AddDays(1), TaskItemStatus.Pending);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ResultErrorType.Unauthorized);
    }
}

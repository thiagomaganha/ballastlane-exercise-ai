using FluentAssertions;
using Moq;
using TaskManagement.Application.Common.Interfaces;
using TaskManagement.Application.Tasks.Commands.DeleteTask;
using TaskManagement.Domain.Common;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Tests.Tasks.Commands;

public sealed class DeleteTaskCommandHandlerTests
{
    private readonly Mock<ITaskRepository> _repositoryMock = new();
    private readonly Mock<ICurrentUserService> _currentUserMock = new();
    private readonly DeleteTaskCommandHandler _handler;

    public DeleteTaskCommandHandlerTests()
    {
        _handler = new DeleteTaskCommandHandler(_repositoryMock.Object, _currentUserMock.Object);
    }

    [Fact]
    public async Task Handle_WhenTaskExists_SoftDeletesAndReturnsTrue()
    {
        var userId = Guid.NewGuid();
        var task = TaskItem.Create("Task to delete", null, DateTimeOffset.UtcNow.AddDays(1), userId);

        _currentUserMock.Setup(x => x.IsAuthenticated).Returns(true);
        _currentUserMock.Setup(x => x.UserId).Returns(userId);

        _repositoryMock
            .Setup(x => x.GetByIdAsync(task.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<TaskItem>.Success(task));

        _repositoryMock
            .Setup(x => x.UpdateAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((TaskItem t, CancellationToken _) => Result<TaskItem>.Success(t));

        var result = await _handler.Handle(new DeleteTaskCommand(task.Id), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeTrue();

        _repositoryMock.Verify(
            x => x.UpdateAsync(It.Is<TaskItem>(t => t.IsDeleted), It.IsAny<CancellationToken>()),
            Times.Once);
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
            .ReturnsAsync(Result<TaskItem>.Failure("Not found.", ResultErrorType.NotFound));

        var result = await _handler.Handle(new DeleteTaskCommand(taskId), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ResultErrorType.NotFound);
        _repositoryMock.Verify(x => x.UpdateAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenUserNotAuthenticated_ReturnsUnauthorized()
    {
        _currentUserMock.Setup(x => x.IsAuthenticated).Returns(false);

        var result = await _handler.Handle(new DeleteTaskCommand(Guid.NewGuid()), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ResultErrorType.Unauthorized);
    }
}

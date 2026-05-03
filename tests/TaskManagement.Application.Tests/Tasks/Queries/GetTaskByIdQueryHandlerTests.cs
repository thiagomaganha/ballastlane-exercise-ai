using FluentAssertions;
using Moq;
using TaskManagement.Application.Common.Interfaces;
using TaskManagement.Application.Tasks.Queries.GetTaskById;
using TaskManagement.Domain.Common;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Tests.Tasks.Queries;

public sealed class GetTaskByIdQueryHandlerTests
{
    private readonly Mock<ITaskRepository> _repositoryMock = new();
    private readonly Mock<ICurrentUserService> _currentUserMock = new();
    private readonly GetTaskByIdQueryHandler _handler;

    public GetTaskByIdQueryHandlerTests()
    {
        _handler = new GetTaskByIdQueryHandler(_repositoryMock.Object, _currentUserMock.Object);
    }

    [Fact]
    public async Task Handle_WhenTaskExists_ReturnsMappedDto()
    {
        var userId = Guid.NewGuid();
        var task = TaskItem.Create("My Task", "desc", DateTimeOffset.UtcNow.AddDays(2), userId);

        _currentUserMock.Setup(x => x.IsAuthenticated).Returns(true);
        _currentUserMock.Setup(x => x.UserId).Returns(userId);

        _repositoryMock
            .Setup(x => x.GetByIdAsync(task.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<TaskItem>.Success(task));

        var result = await _handler.Handle(new GetTaskByIdQuery(task.Id), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Id.Should().Be(task.Id);
        result.Value.Title.Should().Be("My Task");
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

        var result = await _handler.Handle(new GetTaskByIdQuery(taskId), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ResultErrorType.NotFound);
    }

    [Fact]
    public async Task Handle_WhenUserNotAuthenticated_ReturnsUnauthorized()
    {
        _currentUserMock.Setup(x => x.IsAuthenticated).Returns(false);

        var result = await _handler.Handle(new GetTaskByIdQuery(Guid.NewGuid()), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ResultErrorType.Unauthorized);
        _repositoryMock.Verify(
            x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}

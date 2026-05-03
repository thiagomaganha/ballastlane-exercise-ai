using Bogus;
using FluentAssertions;
using Moq;
using TaskManagement.Application.Common.Interfaces;
using TaskManagement.Application.Tasks.Commands.CreateTask;
using TaskManagement.Domain.Common;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Tests.Tasks.Commands;

public sealed class CreateTaskCommandHandlerTests
{
    private readonly Mock<ITaskRepository> _repositoryMock = new();
    private readonly Mock<ICurrentUserService> _currentUserMock = new();
    private readonly CreateTaskCommandHandler _handler;
    private readonly Faker _faker = new();

    public CreateTaskCommandHandlerTests()
    {
        _handler = new CreateTaskCommandHandler(_repositoryMock.Object, _currentUserMock.Object);
    }

    [Fact]
    public async Task Handle_WhenUserAuthenticated_CreatesAndReturnsTaskDto()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var title = _faker.Lorem.Sentence(3);
        var command = new CreateTaskCommand(
            title[..Math.Min(50, title.Length)],
            _faker.Lorem.Paragraph(),
            DateTimeOffset.UtcNow.AddDays(7));

        _currentUserMock.Setup(x => x.IsAuthenticated).Returns(true);
        _currentUserMock.Setup(x => x.UserId).Returns(userId);

        _repositoryMock
            .Setup(x => x.AddAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((TaskItem task, CancellationToken _) => Result<TaskItem>.Success(task));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Title.Should().Be(command.Title);
        result.Value.UserId.Should().Be(userId);

        _repositoryMock.Verify(
            x => x.AddAsync(It.Is<TaskItem>(t => t.Title == command.Title && t.UserId == userId),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenUserNotAuthenticated_ReturnsUnauthorizedFailure()
    {
        // Arrange
        _currentUserMock.Setup(x => x.IsAuthenticated).Returns(false);

        var command = new CreateTaskCommand("Title", null, DateTimeOffset.UtcNow.AddDays(1));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ResultErrorType.Unauthorized);

        _repositoryMock.Verify(
            x => x.AddAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WhenRepositoryFails_PropagatesFailure()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _currentUserMock.Setup(x => x.IsAuthenticated).Returns(true);
        _currentUserMock.Setup(x => x.UserId).Returns(userId);

        _repositoryMock
            .Setup(x => x.AddAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<TaskItem>.Failure("Database error", ResultErrorType.General));

        var command = new CreateTaskCommand("Title", null, DateTimeOffset.UtcNow.AddDays(1));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Database error");
        result.ErrorType.Should().Be(ResultErrorType.General);
    }
}

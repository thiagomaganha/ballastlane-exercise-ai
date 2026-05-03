using Bogus;
using FluentAssertions;
using Moq;
using TaskManagement.Application.Common.Interfaces;
using TaskManagement.Application.Tasks.Queries.GetTasks;
using TaskManagement.Domain.Common;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Tests.Tasks.Queries;

public sealed class GetTasksQueryHandlerTests
{
    private readonly Mock<ITaskRepository> _repositoryMock = new();
    private readonly Mock<ICurrentUserService> _currentUserMock = new();
    private readonly GetTasksQueryHandler _handler;
    private readonly Faker _faker = new();

    public GetTasksQueryHandlerTests()
    {
        _handler = new GetTasksQueryHandler(_repositoryMock.Object, _currentUserMock.Object);
    }

    [Fact]
    public async Task Handle_WhenUserAuthenticated_ReturnsMappedPagedResult()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _currentUserMock.Setup(x => x.IsAuthenticated).Returns(true);
        _currentUserMock.Setup(x => x.UserId).Returns(userId);

        var tasks = Enumerable.Range(0, 3)
            .Select(_ =>
            {
                var title = _faker.Lorem.Sentence(2);
                return TaskItem.Create(
                    title[..Math.Min(30, title.Length)],
                    _faker.Lorem.Sentence(),
                    DateTimeOffset.UtcNow.AddDays(_faker.Random.Int(1, 30)),
                    userId);
            })
            .ToList();

        var pagedResult = new PagedResult<TaskItem>(tasks, tasks.Count, 1, 20);

        _repositoryMock
            .Setup(x => x.GetPagedAsync(
                userId,
                It.IsAny<TaskItemStatus?>(),
                It.IsAny<DateTimeOffset?>(),
                It.IsAny<DateTimeOffset?>(),
                1, 20,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<PagedResult<TaskItem>>.Success(pagedResult));

        var query = new GetTasksQuery(null, null, null, 1, 20);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.Items.Should().HaveCount(3);
        result.Value.TotalCount.Should().Be(3);
        result.Value.Page.Should().Be(1);
        result.Value.PageSize.Should().Be(20);
    }

    [Fact]
    public async Task Handle_WhenUserNotAuthenticated_ReturnsUnauthorizedFailure()
    {
        // Arrange
        _currentUserMock.Setup(x => x.IsAuthenticated).Returns(false);

        var query = new GetTasksQuery(null, null, null, 1, 20);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ResultErrorType.Unauthorized);

        _repositoryMock.Verify(
            x => x.GetPagedAsync(
                It.IsAny<Guid>(), It.IsAny<TaskItemStatus?>(),
                It.IsAny<DateTimeOffset?>(), It.IsAny<DateTimeOffset?>(),
                It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_PassesFiltersToRepository()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _currentUserMock.Setup(x => x.IsAuthenticated).Returns(true);
        _currentUserMock.Setup(x => x.UserId).Returns(userId);

        var status = TaskItemStatus.InProgress;
        var from = DateTimeOffset.UtcNow;
        var to = DateTimeOffset.UtcNow.AddDays(7);

        var pagedResult = new PagedResult<TaskItem>([], 0, 1, 10);
        _repositoryMock
            .Setup(x => x.GetPagedAsync(userId, status, from, to, 1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<PagedResult<TaskItem>>.Success(pagedResult));

        var query = new GetTasksQuery(status, from, to, 1, 10);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();

        _repositoryMock.Verify(
            x => x.GetPagedAsync(userId, status, from, to, 1, 10, It.IsAny<CancellationToken>()),
            Times.Once);
    }
}

using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using TaskManagement.API.Controllers;
using TaskManagement.Application.Common.DTOs;
using TaskManagement.Application.Tasks.Commands.CreateTask;
using TaskManagement.Application.Tasks.Commands.DeleteTask;
using TaskManagement.Application.Tasks.Commands.UpdateTask;
using TaskManagement.Application.Tasks.Queries.GetTaskById;
using TaskManagement.Application.Tasks.Queries.GetTasks;
using TaskManagement.Domain.Common;
using TaskManagement.Domain.Enums;

namespace TaskManagement.API.Tests.Controllers;

public sealed class TasksControllerTests
{
    private readonly Mock<IMediator> _mediatorMock = new();
    private readonly TasksController _controller;

    private static TaskDto SampleDto() => new(
        Guid.NewGuid(), "Title", null, TaskItemStatus.Pending,
        DateTimeOffset.UtcNow.AddDays(1), DateTimeOffset.UtcNow, DateTimeOffset.UtcNow, Guid.NewGuid());

    public TasksControllerTests()
    {
        _controller = new TasksController(_mediatorMock.Object);
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
    }

    // ── GetTasks ────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetTasks_WhenSuccess_Returns200WithPagedResult()
    {
        var dto = new PagedResultDto<TaskDto>([SampleDto()], 1, 1, 20, 1, false, false);
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetTasksQuery>(), default))
            .ReturnsAsync(Result<PagedResultDto<TaskDto>>.Success(dto));

        var result = await _controller.GetTasks(null, null, null, 1, 20);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.StatusCode.Should().Be(200);
        ok.Value.Should().Be(dto);
    }

    [Fact]
    public async Task GetTasks_WhenUnauthorized_ReturnsForbid()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetTasksQuery>(), default))
            .ReturnsAsync(Result<PagedResultDto<TaskDto>>.Failure("Not auth.", ResultErrorType.Unauthorized));

        var result = await _controller.GetTasks(null, null, null);

        result.Should().BeOfType<ForbidResult>();
    }

    // ── GetTaskById ─────────────────────────────────────────────────────────

    [Fact]
    public async Task GetTaskById_WhenFound_Returns200()
    {
        var dto = SampleDto();
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetTaskByIdQuery>(), default))
            .ReturnsAsync(Result<TaskDto>.Success(dto));

        var result = await _controller.GetTaskById(dto.Id);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(dto);
    }

    [Fact]
    public async Task GetTaskById_WhenNotFound_Returns404()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetTaskByIdQuery>(), default))
            .ReturnsAsync(Result<TaskDto>.Failure("Not found.", ResultErrorType.NotFound));

        var result = await _controller.GetTaskById(Guid.NewGuid());

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    // ── CreateTask ──────────────────────────────────────────────────────────

    [Fact]
    public async Task CreateTask_WhenSuccess_Returns201WithLocationHeader()
    {
        var dto = SampleDto();
        _mediatorMock.Setup(m => m.Send(It.IsAny<CreateTaskCommand>(), default))
            .ReturnsAsync(Result<TaskDto>.Success(dto));

        var command = new CreateTaskCommand("Title", null, DateTimeOffset.UtcNow.AddDays(1));
        var result = await _controller.CreateTask(command);

        var created = result.Should().BeOfType<CreatedAtActionResult>().Subject;
        created.StatusCode.Should().Be(201);
        created.Value.Should().Be(dto);
        created.ActionName.Should().Be(nameof(TasksController.GetTaskById));
    }

    [Fact]
    public async Task CreateTask_WhenValidationFails_Returns400()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<CreateTaskCommand>(), default))
            .ReturnsAsync(Result<TaskDto>.Failure("Title is required.", ResultErrorType.Validation));

        var command = new CreateTaskCommand("", null, DateTimeOffset.UtcNow.AddDays(1));
        var result = await _controller.CreateTask(command);

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task CreateTask_WhenUnauthorized_ReturnsForbid()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<CreateTaskCommand>(), default))
            .ReturnsAsync(Result<TaskDto>.Failure("Not auth.", ResultErrorType.Unauthorized));

        var result = await _controller.CreateTask(new CreateTaskCommand("T", null, DateTimeOffset.UtcNow.AddDays(1)));

        result.Should().BeOfType<ForbidResult>();
    }

    // ── UpdateTask ──────────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateTask_WhenIdMismatch_Returns400()
    {
        var command = new UpdateTaskCommand(Guid.NewGuid(), "Title", null, DateTimeOffset.UtcNow.AddDays(1), TaskItemStatus.Pending);
        var result = await _controller.UpdateTask(Guid.NewGuid(), command);

        result.Should().BeOfType<BadRequestObjectResult>();
        _mediatorMock.Verify(m => m.Send(It.IsAny<UpdateTaskCommand>(), default), Times.Never);
    }

    [Fact]
    public async Task UpdateTask_WhenSuccess_Returns200()
    {
        var dto = SampleDto();
        _mediatorMock.Setup(m => m.Send(It.IsAny<UpdateTaskCommand>(), default))
            .ReturnsAsync(Result<TaskDto>.Success(dto));

        var command = new UpdateTaskCommand(dto.Id, "Updated", null, DateTimeOffset.UtcNow.AddDays(1), TaskItemStatus.InProgress);
        var result = await _controller.UpdateTask(dto.Id, command);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(dto);
    }

    [Fact]
    public async Task UpdateTask_WhenNotFound_Returns404()
    {
        var id = Guid.NewGuid();
        _mediatorMock.Setup(m => m.Send(It.IsAny<UpdateTaskCommand>(), default))
            .ReturnsAsync(Result<TaskDto>.Failure("Not found.", ResultErrorType.NotFound));

        var command = new UpdateTaskCommand(id, "Title", null, DateTimeOffset.UtcNow.AddDays(1), TaskItemStatus.Pending);
        var result = await _controller.UpdateTask(id, command);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    // ── DeleteTask ──────────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteTask_WhenSuccess_Returns204()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<DeleteTaskCommand>(), default))
            .ReturnsAsync(Result<bool>.Success(true));

        var result = await _controller.DeleteTask(Guid.NewGuid());

        result.Should().BeOfType<NoContentResult>();
    }

    [Fact]
    public async Task DeleteTask_WhenNotFound_Returns404()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<DeleteTaskCommand>(), default))
            .ReturnsAsync(Result<bool>.Failure("Not found.", ResultErrorType.NotFound));

        var result = await _controller.DeleteTask(Guid.NewGuid());

        result.Should().BeOfType<NotFoundObjectResult>();
    }
}

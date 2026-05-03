using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.Tasks.Commands.CreateTask;
using TaskManagement.Application.Tasks.Commands.DeleteTask;
using TaskManagement.Application.Tasks.Commands.UpdateTask;
using TaskManagement.Application.Tasks.Queries.GetTaskById;
using TaskManagement.Application.Tasks.Queries.GetTasks;
using TaskManagement.Domain.Common;
using TaskManagement.Domain.Enums;

namespace TaskManagement.API.Controllers;

/// <summary>Manages task resources for the authenticated user.</summary>
[ApiController]
[Route("api/tasks")]
[Authorize]
[Produces("application/json")]
public sealed class TasksController(IMediator mediator) : ControllerBase
{
    /// <summary>Returns a paginated list of tasks for the current user.</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetTasks(
        [FromQuery] TaskItemStatus? status,
        [FromQuery] DateTimeOffset? dueDateFrom,
        [FromQuery] DateTimeOffset? dueDateTo,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new GetTasksQuery(status, dueDateFrom, dueDateTo, page, pageSize);
        var result = await mediator.Send(query, cancellationToken);
        return ToActionResult(result);
    }

    /// <summary>Returns a single task by id.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTaskById(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var result = await mediator.Send(new GetTaskByIdQuery(id), cancellationToken);
        return ToActionResult(result);
    }

    /// <summary>Creates a new task for the current user.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateTask(
        [FromBody] CreateTaskCommand command,
        CancellationToken cancellationToken = default)
    {
        var result = await mediator.Send(command, cancellationToken);

        if (!result.IsSuccess)
            return ToActionResult(result);

        return CreatedAtAction(nameof(GetTaskById), new { id = result.Value!.Id }, result.Value);
    }

    /// <summary>Updates an existing task.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateTask(
        Guid id,
        [FromBody] UpdateTaskCommand command,
        CancellationToken cancellationToken = default)
    {
        if (id != command.Id)
            return BadRequest(ProblemDetailsFor("Route id does not match body id."));

        var result = await mediator.Send(command, cancellationToken);
        return ToActionResult(result);
    }

    /// <summary>Soft-deletes a task.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTask(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var result = await mediator.Send(new DeleteTaskCommand(id), cancellationToken);

        if (!result.IsSuccess)
            return ToActionResult(result);

        return NoContent();
    }

    private IActionResult ToActionResult<T>(Result<T> result)
    {
        if (result.IsSuccess)
            return Ok(result.Value);

        return result.ErrorType switch
        {
            ResultErrorType.NotFound => NotFound(ProblemDetailsFor(result.Error!)),
            ResultErrorType.Unauthorized => Forbid(),
            ResultErrorType.Validation => BadRequest(ProblemDetailsFor(result.Error!)),
            ResultErrorType.Conflict => Conflict(ProblemDetailsFor(result.Error!)),
            _ => StatusCode(StatusCodes.Status500InternalServerError, ProblemDetailsFor(result.Error!))
        };
    }

    private ProblemDetails ProblemDetailsFor(string detail) => new()
    {
        Status = StatusCodes.Status400BadRequest,
        Title = "Request error",
        Detail = detail,
        Instance = HttpContext.Request.Path
    };
}

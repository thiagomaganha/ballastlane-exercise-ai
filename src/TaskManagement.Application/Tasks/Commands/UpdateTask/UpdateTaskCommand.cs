using MediatR;
using TaskManagement.Application.Common.DTOs;
using TaskManagement.Domain.Common;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.Tasks.Commands.UpdateTask;

public sealed record UpdateTaskCommand(
    Guid Id,
    string Title,
    string? Description,
    DateTimeOffset DueDate,
    TaskItemStatus Status
) : IRequest<Result<TaskDto>>;

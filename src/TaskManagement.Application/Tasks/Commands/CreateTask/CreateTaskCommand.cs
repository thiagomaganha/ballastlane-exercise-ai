using MediatR;
using TaskManagement.Application.Common.DTOs;
using TaskManagement.Domain.Common;

namespace TaskManagement.Application.Tasks.Commands.CreateTask;

public sealed record CreateTaskCommand(
    string Title,
    string? Description,
    DateTimeOffset DueDate
) : IRequest<Result<TaskDto>>;

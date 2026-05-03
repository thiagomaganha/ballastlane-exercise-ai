using MediatR;
using TaskManagement.Application.Common.DTOs;
using TaskManagement.Domain.Common;

namespace TaskManagement.Application.Tasks.Queries.GetTaskById;

public sealed record GetTaskByIdQuery(Guid Id) : IRequest<Result<TaskDto>>;

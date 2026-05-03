using MediatR;
using TaskManagement.Application.Common.DTOs;
using TaskManagement.Domain.Common;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.Tasks.Queries.GetTasks;

public sealed record GetTasksQuery(
    TaskItemStatus? Status,
    DateTimeOffset? DueDateFrom,
    DateTimeOffset? DueDateTo,
    int Page = 1,
    int PageSize = 20
) : IRequest<Result<PagedResultDto<TaskDto>>>;

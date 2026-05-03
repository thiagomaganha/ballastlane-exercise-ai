using Mapster;
using MediatR;
using TaskManagement.Application.Common.DTOs;
using TaskManagement.Application.Common.Interfaces;
using TaskManagement.Domain.Common;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Tasks.Queries.GetTasks;

public sealed class GetTasksQueryHandler(
    ITaskRepository repository,
    ICurrentUserService currentUser)
    : IRequestHandler<GetTasksQuery, Result<PagedResultDto<TaskDto>>>
{
    public async Task<Result<PagedResultDto<TaskDto>>> Handle(
        GetTasksQuery request,
        CancellationToken cancellationToken)
    {
        if (!currentUser.IsAuthenticated)
            return Result<PagedResultDto<TaskDto>>.Failure("User is not authenticated.", ResultErrorType.Unauthorized);

        var result = await repository.GetPagedAsync(
            currentUser.UserId,
            request.Status,
            request.DueDateFrom,
            request.DueDateTo,
            request.Page,
            request.PageSize,
            cancellationToken);

        if (!result.IsSuccess)
            return Result<PagedResultDto<TaskDto>>.Failure(result.Error!, result.ErrorType);

        var paged = result.Value!;
        var dto = new PagedResultDto<TaskDto>(
            paged.Items.Adapt<IReadOnlyList<TaskDto>>(),
            paged.TotalCount,
            paged.Page,
            paged.PageSize,
            paged.TotalPages,
            paged.HasNextPage,
            paged.HasPreviousPage);

        return Result<PagedResultDto<TaskDto>>.Success(dto);
    }
}

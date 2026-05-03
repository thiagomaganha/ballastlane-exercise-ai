using Mapster;
using MediatR;
using TaskManagement.Application.Common.DTOs;
using TaskManagement.Application.Common.Interfaces;
using TaskManagement.Domain.Common;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Tasks.Queries.GetTaskById;

public sealed class GetTaskByIdQueryHandler(
    ITaskRepository repository,
    ICurrentUserService currentUser)
    : IRequestHandler<GetTaskByIdQuery, Result<TaskDto>>
{
    public async Task<Result<TaskDto>> Handle(
        GetTaskByIdQuery request,
        CancellationToken cancellationToken)
    {
        if (!currentUser.IsAuthenticated)
            return Result<TaskDto>.Failure("User is not authenticated.", ResultErrorType.Unauthorized);

        var result = await repository.GetByIdAsync(request.Id, currentUser.UserId, cancellationToken);

        if (!result.IsSuccess)
            return Result<TaskDto>.Failure(result.Error!, result.ErrorType);

        return Result<TaskDto>.Success(result.Value!.Adapt<TaskDto>());
    }
}

using Mapster;
using MediatR;
using TaskManagement.Application.Common.DTOs;
using TaskManagement.Application.Common.Interfaces;
using TaskManagement.Domain.Common;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Tasks.Commands.UpdateTask;

public sealed class UpdateTaskCommandHandler(
    ITaskRepository repository,
    ICurrentUserService currentUser)
    : IRequestHandler<UpdateTaskCommand, Result<TaskDto>>
{
    public async Task<Result<TaskDto>> Handle(
        UpdateTaskCommand request,
        CancellationToken cancellationToken)
    {
        if (!currentUser.IsAuthenticated)
            return Result<TaskDto>.Failure("User is not authenticated.", ResultErrorType.Unauthorized);

        var getResult = await repository.GetByIdAsync(request.Id, currentUser.UserId, cancellationToken);
        if (!getResult.IsSuccess)
            return Result<TaskDto>.Failure(getResult.Error!, getResult.ErrorType);

        var task = getResult.Value!;
        task.Update(request.Title, request.Description, request.DueDate, request.Status);

        var updateResult = await repository.UpdateAsync(task, cancellationToken);
        if (!updateResult.IsSuccess)
            return Result<TaskDto>.Failure(updateResult.Error!, updateResult.ErrorType);

        return Result<TaskDto>.Success(updateResult.Value!.Adapt<TaskDto>());
    }
}

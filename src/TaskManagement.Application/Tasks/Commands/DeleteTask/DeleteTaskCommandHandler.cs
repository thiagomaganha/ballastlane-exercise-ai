using MediatR;
using TaskManagement.Application.Common.Interfaces;
using TaskManagement.Domain.Common;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Tasks.Commands.DeleteTask;

public sealed class DeleteTaskCommandHandler(
    ITaskRepository repository,
    ICurrentUserService currentUser)
    : IRequestHandler<DeleteTaskCommand, Result<bool>>
{
    public async Task<Result<bool>> Handle(
        DeleteTaskCommand request,
        CancellationToken cancellationToken)
    {
        if (!currentUser.IsAuthenticated)
            return Result<bool>.Failure("User is not authenticated.", ResultErrorType.Unauthorized);

        var getResult = await repository.GetByIdAsync(request.Id, currentUser.UserId, cancellationToken);
        if (!getResult.IsSuccess)
            return Result<bool>.Failure(getResult.Error!, getResult.ErrorType);

        var task = getResult.Value!;
        task.SoftDelete();

        var updateResult = await repository.UpdateAsync(task, cancellationToken);
        if (!updateResult.IsSuccess)
            return Result<bool>.Failure(updateResult.Error!, updateResult.ErrorType);

        return Result<bool>.Success(true);
    }
}

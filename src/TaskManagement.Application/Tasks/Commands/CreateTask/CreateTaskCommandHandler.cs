using Mapster;
using MediatR;
using TaskManagement.Application.Common.DTOs;
using TaskManagement.Application.Common.Interfaces;
using TaskManagement.Domain.Common;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Tasks.Commands.CreateTask;

public sealed class CreateTaskCommandHandler(
    ITaskRepository repository,
    ICurrentUserService currentUser)
    : IRequestHandler<CreateTaskCommand, Result<TaskDto>>
{
    public async Task<Result<TaskDto>> Handle(
        CreateTaskCommand request,
        CancellationToken cancellationToken)
    {
        if (!currentUser.IsAuthenticated)
            return Result<TaskDto>.Failure("User is not authenticated.", ResultErrorType.Unauthorized);

        var task = TaskItem.Create(
            request.Title,
            request.Description,
            request.DueDate,
            currentUser.UserId);

        var result = await repository.AddAsync(task, cancellationToken);

        if (!result.IsSuccess)
            return Result<TaskDto>.Failure(result.Error!, result.ErrorType);

        return Result<TaskDto>.Success(result.Value!.Adapt<TaskDto>());
    }
}

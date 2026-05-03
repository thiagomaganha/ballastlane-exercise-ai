using MediatR;
using TaskManagement.Domain.Common;

namespace TaskManagement.Application.Tasks.Commands.DeleteTask;

public sealed record DeleteTaskCommand(Guid Id) : IRequest<Result<bool>>;

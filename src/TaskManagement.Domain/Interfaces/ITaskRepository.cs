using TaskManagement.Domain.Common;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Domain.Interfaces;

/// <summary>Persistence contract for <see cref="TaskItem"/> aggregate.</summary>
public interface ITaskRepository
{
    /// <summary>Returns a task by id, scoped to <paramref name="userId"/>.</summary>
    Task<Result<TaskItem>> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Returns a paginated, filtered list of tasks scoped to <paramref name="userId"/>.</summary>
    Task<Result<PagedResult<TaskItem>>> GetPagedAsync(
        Guid userId,
        TaskItemStatus? status,
        DateTimeOffset? dueDateFrom,
        DateTimeOffset? dueDateTo,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    /// <summary>Persists a new <see cref="TaskItem"/>.</summary>
    Task<Result<TaskItem>> AddAsync(TaskItem task, CancellationToken cancellationToken = default);

    /// <summary>Persists changes to an existing <see cref="TaskItem"/>.</summary>
    Task<Result<TaskItem>> UpdateAsync(TaskItem task, CancellationToken cancellationToken = default);
}

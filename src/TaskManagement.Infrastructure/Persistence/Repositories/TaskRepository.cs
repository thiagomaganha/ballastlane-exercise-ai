using Microsoft.EntityFrameworkCore;
using TaskManagement.Domain.Common;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Infrastructure.Persistence.Repositories;

internal sealed class TaskRepository(ApplicationDbContext dbContext) : ITaskRepository
{
    public async Task<Result<TaskItem>> GetByIdAsync(
        Guid id,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var task = await dbContext.Tasks
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId, cancellationToken);

        return task is null
            ? Result<TaskItem>.Failure($"Task {id} not found.", ResultErrorType.NotFound)
            : Result<TaskItem>.Success(task);
    }

    public async Task<Result<PagedResult<TaskItem>>> GetPagedAsync(
        Guid userId,
        TaskItemStatus? status,
        DateTimeOffset? dueDateFrom,
        DateTimeOffset? dueDateTo,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Tasks
            .Where(t => t.UserId == userId);

        if (status.HasValue)
            query = query.Where(t => t.Status == status.Value);

        if (dueDateFrom.HasValue)
            query = query.Where(t => t.DueDate >= dueDateFrom.Value);

        if (dueDateTo.HasValue)
            query = query.Where(t => t.DueDate <= dueDateTo.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(t => t.DueDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var result = new PagedResult<TaskItem>(items, totalCount, page, pageSize);
        return Result<PagedResult<TaskItem>>.Success(result);
    }

    public async Task<Result<TaskItem>> AddAsync(
        TaskItem task,
        CancellationToken cancellationToken = default)
    {
        await dbContext.Tasks.AddAsync(task, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        return Result<TaskItem>.Success(task);
    }

    public async Task<Result<TaskItem>> UpdateAsync(
        TaskItem task,
        CancellationToken cancellationToken = default)
    {
        dbContext.Tasks.Update(task);
        await dbContext.SaveChangesAsync(cancellationToken);
        return Result<TaskItem>.Success(task);
    }
}

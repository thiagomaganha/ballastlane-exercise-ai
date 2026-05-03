using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.Common.DTOs;

public sealed record TaskDto(
    Guid Id,
    string Title,
    string? Description,
    TaskItemStatus Status,
    DateTimeOffset DueDate,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    Guid UserId
);

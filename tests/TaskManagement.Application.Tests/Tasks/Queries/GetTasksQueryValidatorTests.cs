using FluentAssertions;
using TaskManagement.Application.Tasks.Queries.GetTasks;

namespace TaskManagement.Application.Tests.Tasks.Queries;

public sealed class GetTasksQueryValidatorTests
{
    private readonly GetTasksQueryValidator _validator = new();

    [Fact]
    public void Validate_DefaultQuery_PassesValidation()
    {
        var result = _validator.Validate(new GetTasksQuery(null, null, null, 1, 20));
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_PageLessThanOne_FailsValidation()
    {
        var result = _validator.Validate(new GetTasksQuery(null, null, null, 0, 20));
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(GetTasksQuery.Page));
    }

    [Fact]
    public void Validate_PageSizeZero_FailsValidation()
    {
        var result = _validator.Validate(new GetTasksQuery(null, null, null, 1, 0));
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(GetTasksQuery.PageSize));
    }

    [Fact]
    public void Validate_PageSizeExceeds100_FailsValidation()
    {
        var result = _validator.Validate(new GetTasksQuery(null, null, null, 1, 101));
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(GetTasksQuery.PageSize));
    }

    [Fact]
    public void Validate_DueDateFromAfterDueDateTo_FailsValidation()
    {
        var from = DateTimeOffset.UtcNow.AddDays(5);
        var to = DateTimeOffset.UtcNow.AddDays(1);

        var result = _validator.Validate(new GetTasksQuery(null, from, to, 1, 20));

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(GetTasksQuery.DueDateFrom));
    }

    [Fact]
    public void Validate_DueDateFromBeforeDueDateTo_PassesValidation()
    {
        var from = DateTimeOffset.UtcNow.AddDays(1);
        var to = DateTimeOffset.UtcNow.AddDays(5);

        var result = _validator.Validate(new GetTasksQuery(null, from, to, 1, 20));

        result.IsValid.Should().BeTrue();
    }
}

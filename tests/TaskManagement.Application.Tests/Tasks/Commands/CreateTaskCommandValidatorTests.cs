using FluentAssertions;
using TaskManagement.Application.Tasks.Commands.CreateTask;

namespace TaskManagement.Application.Tests.Tasks.Commands;

public sealed class CreateTaskCommandValidatorTests
{
    private readonly CreateTaskCommandValidator _validator = new();

    [Fact]
    public void Validate_ValidCommand_PassesValidation()
    {
        var command = new CreateTaskCommand("Valid title", "Some description", DateTimeOffset.UtcNow.AddDays(1));
        var result = _validator.Validate(command);
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_EmptyTitle_FailsWithTitleRequiredError()
    {
        var command = new CreateTaskCommand("", null, DateTimeOffset.UtcNow.AddDays(1));
        var result = _validator.Validate(command);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateTaskCommand.Title));
    }

    [Fact]
    public void Validate_TitleExceeds200Chars_FailsWithLengthError()
    {
        var command = new CreateTaskCommand(new string('x', 201), null, DateTimeOffset.UtcNow.AddDays(1));
        var result = _validator.Validate(command);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateTaskCommand.Title));
    }

    [Fact]
    public void Validate_DescriptionExceeds2000Chars_FailsWithLengthError()
    {
        var command = new CreateTaskCommand("Title", new string('x', 2001), DateTimeOffset.UtcNow.AddDays(1));
        var result = _validator.Validate(command);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateTaskCommand.Description));
    }

    [Fact]
    public void Validate_NullDescription_PassesValidation()
    {
        var command = new CreateTaskCommand("Title", null, DateTimeOffset.UtcNow.AddDays(1));
        var result = _validator.Validate(command);
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_DueDateInPast_FailsWithDueDateError()
    {
        var command = new CreateTaskCommand("Title", null, DateTimeOffset.UtcNow.AddDays(-1));
        var result = _validator.Validate(command);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateTaskCommand.DueDate));
    }
}

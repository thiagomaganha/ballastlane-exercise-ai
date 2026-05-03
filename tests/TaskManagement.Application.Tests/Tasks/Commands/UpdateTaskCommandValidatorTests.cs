using FluentAssertions;
using TaskManagement.Application.Tasks.Commands.UpdateTask;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.Tests.Tasks.Commands;

public sealed class UpdateTaskCommandValidatorTests
{
    private readonly UpdateTaskCommandValidator _validator = new();

    private static UpdateTaskCommand ValidCommand() =>
        new(Guid.NewGuid(), "Valid title", null, DateTimeOffset.UtcNow.AddDays(1), TaskItemStatus.Pending);

    [Fact]
    public void Validate_ValidCommand_PassesValidation()
    {
        var result = _validator.Validate(ValidCommand());
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_EmptyId_FailsValidation()
    {
        var command = ValidCommand() with { Id = Guid.Empty };
        var result = _validator.Validate(command);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateTaskCommand.Id));
    }

    [Fact]
    public void Validate_EmptyTitle_FailsValidation()
    {
        var command = ValidCommand() with { Title = "" };
        var result = _validator.Validate(command);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateTaskCommand.Title));
    }

    [Fact]
    public void Validate_TitleExceeds200Chars_FailsValidation()
    {
        var command = ValidCommand() with { Title = new string('x', 201) };
        var result = _validator.Validate(command);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateTaskCommand.Title));
    }

    [Fact]
    public void Validate_DescriptionExceeds2000Chars_FailsValidation()
    {
        var command = ValidCommand() with { Description = new string('x', 2001) };
        var result = _validator.Validate(command);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateTaskCommand.Description));
    }
}

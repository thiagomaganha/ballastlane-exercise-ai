using FluentAssertions;
using TaskManagement.Domain.Common;

namespace TaskManagement.Domain.Tests.Common;

public sealed class ResultTests
{
    [Fact]
    public void Success_NonGeneric_IsSuccessTrue()
    {
        var result = Result.Success();
        result.IsSuccess.Should().BeTrue();
        result.Error.Should().BeNull();
    }

    [Fact]
    public void Failure_NonGeneric_IsSuccessFalse_WithError()
    {
        var result = Result.Failure("Something went wrong", ResultErrorType.General);
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Something went wrong");
        result.ErrorType.Should().Be(ResultErrorType.General);
    }

    [Fact]
    public void GenericSuccess_IsSuccessTrue_WithValue()
    {
        var result = Result<string>.Success("hello");
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("hello");
        result.Error.Should().BeNull();
    }

    [Fact]
    public void GenericFailure_IsSuccessFalse_ValueIsDefault()
    {
        var result = Result<string>.Failure("not found", ResultErrorType.NotFound);
        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be("not found");
        result.ErrorType.Should().Be(ResultErrorType.NotFound);
    }

    [Fact]
    public void GenericFailure_DefaultErrorType_IsGeneral()
    {
        var result = Result<int>.Failure("error");
        result.ErrorType.Should().Be(ResultErrorType.General);
    }
}

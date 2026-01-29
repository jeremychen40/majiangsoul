using FluentAssertions;
using MajiangCheckin.Core.Models;
using Xunit;

namespace MajiangCheckin.Tests;

public class OperationResultTests
{
    [Fact]
    public void Success_ShouldCreateSuccessResult()
    {
        // Arrange & Act
        var result = OperationResult.Success("Check-in complete");

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Message.Should().Be("Check-in complete");
        result.ErrorDetail.Should().BeNull();
        result.Timestamp.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Failure_ShouldCreateFailureResult()
    {
        // Arrange & Act
        var result = OperationResult.Failure("Login failed", "Invalid credentials");

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Be("Login failed");
        result.ErrorDetail.Should().Be("Invalid credentials");
    }

    [Fact]
    public void Failure_WithoutDetail_ShouldHaveNullErrorDetail()
    {
        // Arrange & Act
        var result = OperationResult.Failure("Network error");

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Be("Network error");
        result.ErrorDetail.Should().BeNull();
    }
}

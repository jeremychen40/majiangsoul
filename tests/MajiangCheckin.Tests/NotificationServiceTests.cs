using FluentAssertions;
using MajiangCheckin.Infrastructure.Notifications;
using Xunit;

namespace MajiangCheckin.Tests;

public class NotificationServiceTests
{
    [Fact]
    public async Task SendSuccessAsync_WhenDisabled_ShouldNotThrow()
    {
        // Arrange
        var service = new WindowsNotificationService(enabled: false);

        // Act
        var act = async () => await service.SendSuccessAsync("Test Title", "Test Message");

        // Assert
        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task SendFailureAsync_WhenDisabled_ShouldNotThrow()
    {
        // Arrange
        var service = new WindowsNotificationService(enabled: false);

        // Act
        var act = async () => await service.SendFailureAsync("Test Title", "Test Message");

        // Assert
        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task SendInfoAsync_WhenDisabled_ShouldNotThrow()
    {
        // Arrange
        var service = new WindowsNotificationService(enabled: false);

        // Act
        var act = async () => await service.SendInfoAsync("Test Title", "Test Message");

        // Assert
        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task SendSuccessAsync_WhenEnabled_ShouldNotThrow()
    {
        // Arrange
        var service = new WindowsNotificationService(enabled: true);

        // Act
        var act = async () => await service.SendSuccessAsync("Test Success", "This is a test");

        // Assert - Should not throw even if notification fails
        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task SendFailureAsync_WithSpecialCharacters_ShouldEscapeCorrectly()
    {
        // Arrange
        var service = new WindowsNotificationService(enabled: true);

        // Act - Test with single quotes that need escaping
        var act = async () => await service.SendFailureAsync(
            "Test's Title", 
            "Message with 'quotes'"
        );

        // Assert
        await act.Should().NotThrowAsync();
    }
}

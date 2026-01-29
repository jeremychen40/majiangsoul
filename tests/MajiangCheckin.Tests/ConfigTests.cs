using FluentAssertions;
using MajiangCheckin.Core.Models;
using Xunit;

namespace MajiangCheckin.Tests;

public class ConfigTests
{
    [Fact]
    public void AppConfig_ShouldHaveDefaultValues()
    {
        // Arrange & Act
        var config = new AppConfig();

        // Assert
        config.Auth.Should().NotBeNull();
        config.Browser.Should().NotBeNull();
        config.Notification.Should().NotBeNull();
    }

    [Fact]
    public void BrowserConfig_ShouldHaveCorrectDefaults()
    {
        // Arrange & Act
        var config = new BrowserConfig();

        // Assert
        config.Headless.Should().BeTrue();
        config.TargetUrl.Should().Be("https://game.maj-soul.com/1/");
        config.ImplicitWaitSeconds.Should().Be(10);
    }

    [Fact]
    public void AuthConfig_ShouldHaveEmptyDefaults()
    {
        // Arrange & Act
        var config = new AuthConfig();

        // Assert
        config.Username.Should().BeEmpty();
        config.Password.Should().BeEmpty();
    }

    [Fact]
    public void NotificationConfig_ShouldBeEnabledByDefault()
    {
        // Arrange & Act
        var config = new NotificationConfig();

        // Assert
        config.Enabled.Should().BeTrue();
    }
}

using FluentAssertions;
using Moq;
using MajiangCheckin.Core.Interfaces;
using MajiangCheckin.Core.Models;
using MajiangCheckin.Infrastructure.Automation;
using OpenQA.Selenium;
using Xunit;

namespace MajiangCheckin.Tests;

public class MajiangClientTests
{
    [Fact]
    public async Task LoginAsync_WhenCredentialsValid_ShouldReturnSuccess()
    {
        // Arrange
        var mockBrowser = new Mock<IBrowserDriver>();
        var mockElement = new Mock<IWebElement>();
        var config = new BrowserConfig();

        mockBrowser.Setup(b => b.NavigateAsync(It.IsAny<string>())).Returns(Task.CompletedTask);
        mockBrowser.Setup(b => b.FindElementAsync(It.IsAny<string>(), It.IsAny<int>()))
            .ReturnsAsync(mockElement.Object);
        mockBrowser.Setup(b => b.SendKeysAsync(It.IsAny<IWebElement>(), It.IsAny<string>()))
            .Returns(Task.CompletedTask);
        mockBrowser.Setup(b => b.ClickAsync(It.IsAny<IWebElement>()))
            .Returns(Task.CompletedTask);
        mockBrowser.Setup(b => b.WaitForElementVisibleAsync(It.IsAny<string>(), It.IsAny<int>()))
            .ReturnsAsync(true);

        var client = new MajiangClient(mockBrowser.Object, config);

        // Act
        var result = await client.LoginAsync("testuser", "testpass");

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Message.Should().Contain("Login successful");
    }

    [Fact]
    public async Task LoginAsync_WhenUsernameFieldNotFound_ShouldReturnFailure()
    {
        // Arrange
        var mockBrowser = new Mock<IBrowserDriver>();
        var config = new BrowserConfig();

        mockBrowser.Setup(b => b.NavigateAsync(It.IsAny<string>())).Returns(Task.CompletedTask);
        mockBrowser.Setup(b => b.FindElementAsync(It.IsAny<string>(), It.IsAny<int>()))
            .ReturnsAsync((IWebElement?)null); // Username field not found

        var client = new MajiangClient(mockBrowser.Object, config);

        // Act
        var result = await client.LoginAsync("testuser", "testpass");

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Contain("Username field not found");
    }

    [Fact]
    public async Task LoginAsync_WhenLoginTimeout_ShouldReturnFailure()
    {
        // Arrange
        var mockBrowser = new Mock<IBrowserDriver>();
        var mockElement = new Mock<IWebElement>();
        var config = new BrowserConfig();

        mockBrowser.Setup(b => b.NavigateAsync(It.IsAny<string>())).Returns(Task.CompletedTask);
        mockBrowser.Setup(b => b.FindElementAsync(It.IsAny<string>(), It.IsAny<int>()))
            .ReturnsAsync(mockElement.Object);
        mockBrowser.Setup(b => b.SendKeysAsync(It.IsAny<IWebElement>(), It.IsAny<string>()))
            .Returns(Task.CompletedTask);
        mockBrowser.Setup(b => b.ClickAsync(It.IsAny<IWebElement>()))
            .Returns(Task.CompletedTask);
        mockBrowser.Setup(b => b.WaitForElementVisibleAsync(It.IsAny<string>(), It.IsAny<int>()))
            .ReturnsAsync(false); // Timeout - no main menu found
        mockBrowser.Setup(b => b.ElementExistsAsync(It.IsAny<string>()))
            .ReturnsAsync(false);

        var client = new MajiangClient(mockBrowser.Object, config);

        // Act
        var result = await client.LoginAsync("testuser", "testpass");

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Contain("timeout");
    }
}

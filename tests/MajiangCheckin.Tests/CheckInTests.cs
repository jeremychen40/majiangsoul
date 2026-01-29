using FluentAssertions;
using Moq;
using MajiangCheckin.Core.Interfaces;
using MajiangCheckin.Core.Models;
using MajiangCheckin.Infrastructure.Automation;
using OpenQA.Selenium;
using Xunit;

namespace MajiangCheckin.Tests;

public class CheckInTests
{
    [Fact]
    public async Task CheckInAsync_WhenAlreadyCheckedIn_ShouldReturnSuccessWithMessage()
    {
        // Arrange
        var mockBrowser = new Mock<IBrowserDriver>();
        var config = new BrowserConfig();

        mockBrowser.Setup(b => b.ElementExistsAsync(It.IsAny<string>()))
            .ReturnsAsync(true); // Already checked in

        var client = new MajiangClient(mockBrowser.Object, config);

        // Act
        var result = await client.CheckInAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Message.Should().Contain("Already checked in");
    }

    [Fact]
    public async Task CheckInAsync_WhenCheckInButtonFound_ShouldClickAndReturnSuccess()
    {
        // Arrange
        var mockBrowser = new Mock<IBrowserDriver>();
        var mockElement = new Mock<IWebElement>();
        var config = new BrowserConfig();

        mockBrowser.Setup(b => b.ElementExistsAsync(It.IsAny<string>()))
            .ReturnsAsync(false); // Not already checked in
        mockBrowser.Setup(b => b.FindElementAsync(It.IsAny<string>(), It.IsAny<int>()))
            .ReturnsAsync(mockElement.Object); // Check-in button found
        mockBrowser.Setup(b => b.ClickAsync(It.IsAny<IWebElement>()))
            .Returns(Task.CompletedTask);
        mockBrowser.Setup(b => b.WaitForElementVisibleAsync(It.IsAny<string>(), It.IsAny<int>()))
            .ReturnsAsync(true); // Success popup appears

        var client = new MajiangClient(mockBrowser.Object, config);

        // Act
        var result = await client.CheckInAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Message.Should().Contain("Check-in successful");
        mockBrowser.Verify(b => b.ClickAsync(It.IsAny<IWebElement>()), Times.Once);
    }

    [Fact]
    public async Task CheckInAsync_WhenCheckInButtonNotFound_ShouldReturnFailure()
    {
        // Arrange
        var mockBrowser = new Mock<IBrowserDriver>();
        var config = new BrowserConfig();

        mockBrowser.Setup(b => b.ElementExistsAsync(It.IsAny<string>()))
            .ReturnsAsync(false); // Not already checked in
        mockBrowser.Setup(b => b.FindElementAsync(It.IsAny<string>(), It.IsAny<int>()))
            .ReturnsAsync((IWebElement?)null); // Button not found

        var client = new MajiangClient(mockBrowser.Object, config);

        // Act
        var result = await client.CheckInAsync();

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Contain("Check-in button not found");
    }

    [Fact]
    public async Task CheckInAsync_WhenSuccessNotVerified_ShouldCheckForAlreadyCheckedInState()
    {
        // Arrange
        var mockBrowser = new Mock<IBrowserDriver>();
        var mockElement = new Mock<IWebElement>();
        var config = new BrowserConfig();

        var alreadyCheckedInCallCount = 0;
        mockBrowser.Setup(b => b.ElementExistsAsync(It.IsAny<string>()))
            .ReturnsAsync(() =>
            {
                // First call: not already checked in
                // Second call (after click): now shows as checked in
                return ++alreadyCheckedInCallCount > 1;
            });
        mockBrowser.Setup(b => b.FindElementAsync(It.IsAny<string>(), It.IsAny<int>()))
            .ReturnsAsync(mockElement.Object);
        mockBrowser.Setup(b => b.ClickAsync(It.IsAny<IWebElement>()))
            .Returns(Task.CompletedTask);
        mockBrowser.Setup(b => b.WaitForElementVisibleAsync(It.IsAny<string>(), It.IsAny<int>()))
            .ReturnsAsync(false); // No success popup

        var client = new MajiangClient(mockBrowser.Object, config);

        // Act
        var result = await client.CheckInAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Message.Should().Contain("Check-in successful");
    }
}

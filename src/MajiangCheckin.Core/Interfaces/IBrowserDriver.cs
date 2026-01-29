namespace MajiangCheckin.Core.Interfaces;

/// <summary>
/// Abstraction for browser automation operations.
/// Uses object for element references to avoid coupling Core to Selenium.
/// </summary>
public interface IBrowserDriver : IDisposable
{
    /// <summary>
    /// Navigate to a URL.
    /// </summary>
    Task NavigateAsync(string url);

    /// <summary>
    /// Find an element by CSS selector.
    /// </summary>
    /// <param name="selector">CSS selector</param>
    /// <param name="timeoutSeconds">Timeout in seconds</param>
    /// <returns>Element reference if found, null otherwise</returns>
    Task<object?> FindElementAsync(string selector, int timeoutSeconds = 10);

    /// <summary>
    /// Send keys to an element.
    /// </summary>
    Task SendKeysAsync(object element, string text);

    /// <summary>
    /// Click an element.
    /// </summary>
    Task ClickAsync(object element);

    /// <summary>
    /// Wait for an element to be visible.
    /// </summary>
    Task<bool> WaitForElementVisibleAsync(string selector, int timeoutSeconds = 10);

    /// <summary>
    /// Check if element exists.
    /// </summary>
    Task<bool> ElementExistsAsync(string selector);

    /// <summary>
    /// Take a screenshot for debugging (returns file path).
    /// </summary>
    Task<string> TakeScreenshotAsync(string fileName);

    /// <summary>
    /// Click at specific coordinates (relative to viewport).
    /// </summary>
    Task ClickAtAsync(int x, int y);

    /// <summary>
    /// Send keys without focusing a specific element (blind typing).
    /// </summary>
    Task SendKeysBlindAsync(string text);
}


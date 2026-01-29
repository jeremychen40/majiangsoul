using MajiangCheckin.Core.Interfaces;
using MajiangCheckin.Core.Models;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Serilog;

namespace MajiangCheckin.Infrastructure.Browser;

/// <summary>
/// Selenium WebDriver implementation of IBrowserDriver.
/// Supports Chrome browser (can be extended for Edge).
/// </summary>
public class SeleniumBrowserDriver : IBrowserDriver
{
    private IWebDriver? _driver;
    private readonly BrowserConfig _config;
    private bool _disposed = false;

    public SeleniumBrowserDriver(BrowserConfig config)
    {
        _config = config;
        InitializeDriver();
    }

    private void InitializeDriver()
    {
        var options = new ChromeOptions();
        
        if (_config.Headless)
        {
            options.AddArgument("--headless=new");
        }
        
        options.AddArgument("--disable-blink-features=AutomationControlled");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");
        options.AddArgument("--window-size=1920,1080");
        
        try
        {
            _driver = new ChromeDriver(options);
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(_config.ImplicitWaitSeconds);
            Log.Information("Chrome WebDriver initialized (Headless={Headless})", _config.Headless);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Failed to initialize Chrome WebDriver. Ensure ChromeDriver is installed.");
            throw new AutomationException("WebDriver initialization failed", ex);
        }
    }

    public async Task NavigateAsync(string url)
    {
        if (_driver == null) throw new AutomationException("WebDriver not initialized");
        
        await Task.Run(() =>
        {
            try
            {
                _driver.Navigate().GoToUrl(url);
                Log.Debug("Navigated to {Url}", url);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Navigation failed to {Url}", url);
                throw new AutomationException($"Navigation failed: {url}", ex);
            }
        });
    }

    public async Task<object?> FindElementAsync(string selector, int timeoutSeconds = 10)
    {
        if (_driver == null) throw new AutomationException("WebDriver not initialized");

        return await Task.Run(() =>
        {
            try
            {
                var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(timeoutSeconds));
                var element = wait.Until(d => d.FindElement(By.CssSelector(selector)));
                return (object?)element;
            }
            catch (WebDriverTimeoutException)
            {
                Log.Warning("Element not found: {Selector} (timeout: {Timeout}s)", selector, timeoutSeconds);
                return null;
            }
            catch (NoSuchElementException)
            {
                return null;
            }
        });
    }

    public async Task SendKeysAsync(object element, string text)
    {
        var webElement = (IWebElement)element;
        await Task.Run(() =>
        {
            webElement.Clear();
            webElement.SendKeys(text);
        });
    }

    public async Task ClickAsync(object element)
    {
        var webElement = (IWebElement)element;
        await Task.Run(() => webElement.Click());
    }

    public async Task<bool> WaitForElementVisibleAsync(string selector, int timeoutSeconds = 10)
    {
        if (_driver == null) return false;

        return await Task.Run(() =>
        {
            try
            {
                var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(timeoutSeconds));
                wait.Until(d =>
                {
                    var element = d.FindElement(By.CssSelector(selector));
                    return element.Displayed;
                });
                return true;
            }
            catch
            {
                return false;
            }
        });
    }

    public async Task<bool> ElementExistsAsync(string selector)
    {
        if (_driver == null) return false;

        return await Task.Run(() =>
        {
            try
            {
                _driver.FindElement(By.CssSelector(selector));
                return true;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        });
    }

    public async Task<string> TakeScreenshotAsync(string fileName)
    {
        if (_driver == null) throw new AutomationException("WebDriver not initialized");

        return await Task.Run(() =>
        {
            var screenshot = ((ITakesScreenshot)_driver).GetScreenshot();
            var filePath = Path.Combine("logs", "screenshots", $"{fileName}_{DateTime.UtcNow:yyyyMMdd_HHmmss}.png");
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
            screenshot.SaveAsFile(filePath);
            Log.Debug("Screenshot saved: {FilePath}", filePath);
            return filePath;
        });
    }



    public async Task ClickAtAsync(int x, int y)
    {
        if (_driver == null) throw new AutomationException("WebDriver not initialized");

        await Task.Run(() =>
        {
            try
            {
                new OpenQA.Selenium.Interactions.Actions(_driver)
                    .MoveToLocation(x, y)
                    .Click()
                    .Perform();
                Log.Debug("Clicked at coordinates: ({X}, {Y})", x, y);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to click at coordinates ({X}, {Y})", x, y);
                throw new AutomationException($"ClickAt failed: {x},{y}", ex);
            }
        });
    }

    public async Task SendKeysBlindAsync(string text)
    {
        if (_driver == null) throw new AutomationException("WebDriver not initialized");

        await Task.Run(() =>
        {
            try
            {
                new OpenQA.Selenium.Interactions.Actions(_driver)
                    .SendKeys(text)
                    .Perform();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to send keys blindly");
                throw new AutomationException("SendKeysBlind failed", ex);
            }
        });
    }

    public void Dispose()
    {
        if (_disposed) return;

        try
        {
            _driver?.Quit();
            _driver?.Dispose();
            Log.Debug("WebDriver disposed");
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "Error disposing WebDriver");
        }
        finally
        {
            _disposed = true;
        }
    }
}

/// <summary>
/// Custom exception for browser automation errors.
/// </summary>
public class AutomationException : Exception
{
    public AutomationException(string message) : base(message) { }
    public AutomationException(string message, Exception inner) : base(message, inner) { }
}

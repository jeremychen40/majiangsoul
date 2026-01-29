using MajiangCheckin.Core.Constants;
using MajiangCheckin.Core.Interfaces;
using MajiangCheckin.Core.Models;
using Serilog;

namespace MajiangCheckin.Infrastructure.Automation;

/// <summary>
/// Implementation of Majiang Soul game automation.
/// Handles login and check-in workflows.
/// </summary>
public class MajiangClient : IMajiangClient
{
    private readonly IBrowserDriver _browser;
    private readonly BrowserConfig _config;
    private bool _disposed = false;
    private bool _initialized = false;

    public MajiangClient(IBrowserDriver browser, BrowserConfig config)
    {
        _browser = browser;
        _config = config;
    }

    public async Task<OperationResult> InitializeAsync()
    {
        try
        {
            Log.Information("Initializing browser and navigating to Majiang Soul...");
            
            await _browser.NavigateAsync(_config.TargetUrl);
            
            // Give the page time to load
            await Task.Delay(3000);
            
            _initialized = true;
            return OperationResult.Success("Browser initialized successfully");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Failed to initialize browser");
            return OperationResult.Failure("Initialization failed", ex.Message);
        }
    }

    public async Task<OperationResult> LoginAsync(string username, string password)
    {
        if (!_initialized)
        {
            var initResult = await InitializeAsync();
            if (!initResult.IsSuccess)
            {
                return initResult;
            }
        }

        try
        {
            Log.Information("Attempting login via Canvas coordinates...");

            // Wait for canvas to be present (indicates game engine loaded)
            var canvasExists = await _browser.WaitForElementVisibleAsync("#layaCanvas", 20);
            if (!canvasExists)
            {
                await _browser.TakeScreenshotAsync("login-canvas-not-found");
                return OperationResult.Failure("Login failed: Canvas not found", "Game engine failed to load.");
            }

            // Wait extra time for assets to load (title screen animation)
            Log.Debug("Waiting for assets to load...");
            await Task.Delay(10000); 

            // Step 1: Click center to focus/skip intro
            // Assuming 1920x1080 resolution
            await _browser.ClickAtAsync(960, 800);
            await Task.Delay(2000);

            // Step 2: Click "Login" button area (if initial click didn't bring up form)
            // Based on user screenshot, login is on the right side.
            // Try clicking the general "Login" area or simply the first field if already visible.
            Log.Debug("Clicking Login area...");
            await _browser.ClickAtAsync(1350, 300); // Click somewhere on the right panel
            await Task.Delay(2000);

            // Step 3: Enter Username
            // Screenshot shows Username field at approx (1350, 300-350)
            Log.Debug("Entering username...");
            await _browser.ClickAtAsync(1350, 316); // Adjusted Y for Username
            await Task.Delay(500);
            await _browser.SendKeysBlindAsync(username);
            await Task.Delay(1000);

            // Step 4: Enter Password
            // Screenshot shows Password field below Username, approx (1350, 420)
            Log.Debug("Entering password...");
            await _browser.ClickAtAsync(1350, 420); // Adjusted Y for Password
            await Task.Delay(500);
            await _browser.SendKeysBlindAsync(password);
            await Task.Delay(1000);

            // Step 5: Click Login Submit
            // Screenshot shows large gold button "Enter Game" at approx (1350, 600-650)
            Log.Debug("Clicking Submit (Attempt 1)...");
            await _browser.ClickAtAsync(1350, 600); 
            await Task.Delay(1000);
            
            Log.Debug("Clicking Submit (Attempt 2 - Lower)...");
            await _browser.ClickAtAsync(1350, 650); 
            await Task.Delay(1000);

            Log.Debug("Clicking Submit (Attempt 3 - Lower)...");
            await _browser.ClickAtAsync(1350, 680); 

            await Task.Delay(15000); // Wait for login to process

            // Verification (Hard to do without DOM, assume success if no crash)
            // Ideally we'd look for an element that only appears after login, 
            // but for now we'll assume valid flow if no exceptions.
            // Future improvement: OCR check or inspecting network logs.
            
            Log.Information("Login sequence completed. Assuming success.");
            await _browser.TakeScreenshotAsync("login-sequence-complete");
            return OperationResult.Success("Login sequence completed");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Exception during login");
            await _browser.TakeScreenshotAsync("login-exception");
            return OperationResult.Failure("Login failed with exception", ex.Message);
        }
    }

    public async Task<OperationResult> CheckInAsync()
    {
        try
        {
            Log.Information("Attempting daily check-in via Canvas coordinates...");

            // Wait for page to settle after login
            await Task.Delay(5000);

            // Blind attempt layout:
            // 1. Click "Event" or "Activity" button (Usually top right content row)
            // 2. Click "Daily Check-in" tab (Usually default or first tab)
            // 3. Click "Claim" or "Stamp" button

            // Step 1: Click Event/Activity Button (Top Right)
            Log.Debug("Clicking Event/Activity button location...");
            await _browser.ClickAtAsync(1650, 180); // Approx Top Right 
            await Task.Delay(3000);

            // Step 2: Click Check-in Tab (Left side of event window)
            // Often it's the default, but let's click the first tab position
            Log.Debug("Clicking Event Tab...");
            await _browser.ClickAtAsync(300, 300); // Approx Left list
            await Task.Delay(2000);

            // Step 3: Click Claim/Sign Button (Bottom Right of event window)
            Log.Debug("Clicking Claim/Sign button...");
            await _browser.ClickAtAsync(1600, 850); // Approx Bottom Right
            await Task.Delay(2000);
            
            // Assume success if no crash
            Log.Information("Check-in sequence completed.");
            await _browser.TakeScreenshotAsync("checkin-sequence-complete");
            return OperationResult.Success("Check-in sequence completed (Blind)");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Exception during check-in");
            await _browser.TakeScreenshotAsync("checkin-exception");
            return OperationResult.Failure("Check-in failed with exception", ex.Message);
        }
    }

    public void Dispose()
    {
        if (_disposed) return;

        try
        {
            _browser?.Dispose();
        }
        finally
        {
            _disposed = true;
        }
    }
}

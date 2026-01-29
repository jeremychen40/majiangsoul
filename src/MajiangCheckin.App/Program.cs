using Microsoft.Extensions.Configuration;
using MajiangCheckin.Core.Models;
using Serilog;

// ============================================================================
// Majiang Soul Daily Check-in - Entry Point
// ============================================================================
// WARNING: This application stores credentials in appsettings.json in PLAIN TEXT.
// Do NOT commit appsettings.json to version control.
// Keep this file secure and restrict file system permissions as needed.
// Future versions should implement Windows DPAPI encryption for sensitive fields.
// ============================================================================

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("logs/checkin-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

try
{
    Log.Information("Majiang Soul Check-in starting...");

    // Load configuration
    var config = LoadConfiguration();
    if (config == null)
    {
        Log.Error("Failed to load configuration. Exiting.");
        Environment.Exit(1);
    }

    Log.Information("Configuration Loaded");
    Log.Debug("Target URL: {TargetUrl}", config.Browser.TargetUrl);
    Log.Debug("Headless Mode: {Headless}", config.Browser.Headless);
    // Note: Username and Password are intentionally NOT logged for security

    // Validate configuration
    if (string.IsNullOrWhiteSpace(config.Auth.Username) || 
        config.Auth.Username == "YOUR_USERNAME_HERE")
    {
        Log.Error("Username is not configured. Please edit appsettings.json with your credentials.");
        Environment.Exit(1);
    }

    if (string.IsNullOrWhiteSpace(config.Auth.Password) ||
        config.Auth.Password == "YOUR_PASSWORD_HERE")
    {
        Log.Error("Password is not configured. Please edit appsettings.json with your credentials.");
        Environment.Exit(1);
    }

    Log.Information("Configuration validated successfully. Ready to run automation.");

    // Initialize notification service
    var notificationService = new MajiangCheckin.Infrastructure.Notifications.WindowsNotificationService(config.Notification.Enabled);

    // Initialize browser and client
    using var browserDriver = new MajiangCheckin.Infrastructure.Browser.SeleniumBrowserDriver(config.Browser);
    using var majiangClient = new MajiangCheckin.Infrastructure.Automation.MajiangClient(browserDriver, config.Browser);

    try
    {
        // Execute login
        var loginResult = await majiangClient.LoginAsync(config.Auth.Username, config.Auth.Password);
        
        if (!loginResult.IsSuccess)
        {
            Log.Error("Login failed: {Message}", loginResult.Message);
            if (loginResult.ErrorDetail != null)
            {
                Log.Error("Details: {ErrorDetail}", loginResult.ErrorDetail);
            }
            
            // Send failure notification
            await notificationService.SendFailureAsync(
                "Majiang Soul Check-in Failed",
                $"Login failed: {loginResult.Message}"
            );
            
            Environment.Exit(1);
        }

        Log.Information("✓ {Message}", loginResult.Message);

        // Execute check-in
        var checkInResult = await majiangClient.CheckInAsync();
        
        if (!checkInResult.IsSuccess)
        {
            Log.Error("Check-in failed: {Message}", checkInResult.Message);
            if (checkInResult.ErrorDetail != null)
            {
                Log.Error("Details: {ErrorDetail}", checkInResult.ErrorDetail);
            }
            
            // Send failure notification
            await notificationService.SendFailureAsync(
                "Majiang Soul Check-in Failed",
                $"Check-in failed: {checkInResult.Message}"
            );
            
            Environment.Exit(1);
        }

        Log.Information("✓ {Message}", checkInResult.Message);

        // Send success notification
        await notificationService.SendSuccessAsync(
            "Majiang Soul Check-in Complete",
            checkInResult.Message
        );

        Log.Information("Check-in process completed successfully.");
        Environment.Exit(0);
    }
    catch (Exception ex)
    {
        Log.Fatal(ex, "Unexpected error during automation");
        
        // Send failure notification for unexpected errors
        await notificationService.SendFailureAsync(
            "Majiang Soul Check-in Failed",
            $"Unexpected error: {ex.Message}"
        );
        
        throw;
    }
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
    Environment.Exit(1);
}
finally
{
    Log.CloseAndFlush();
}

/// <summary>
/// Loads and binds configuration from appsettings.json.
/// Returns null if the file is missing or invalid.
/// </summary>
static AppConfig? LoadConfiguration()
{
    try
    {
        var configPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        
        if (!File.Exists(configPath))
        {
            Log.Error("Configuration file not found: {ConfigPath}", configPath);
            Log.Error("Please create appsettings.json with your settings. See README for format.");
            return null;
        }

        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

        var appConfig = new AppConfig();
        configuration.Bind(appConfig);

        return appConfig;
    }
    catch (Exception ex)
    {
        Log.Error(ex, "Failed to parse configuration file. Ensure appsettings.json is valid JSON.");
        return null;
    }
}

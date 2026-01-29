namespace MajiangCheckin.Core.Models;

/// <summary>
/// Root configuration model that maps to appsettings.json structure.
/// </summary>
public class AppConfig
{
    public AuthConfig Auth { get; set; } = new();
    public BrowserConfig Browser { get; set; } = new();
    public NotificationConfig Notification { get; set; } = new();
}

/// <summary>
/// Authentication credentials for Majiang Soul login.
/// WARNING: In MVP, credentials are stored in plain text. 
/// Keep appsettings.json secure and do not commit to version control.
/// Future versions should implement DPAPI encryption.
/// </summary>
public class AuthConfig
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

/// <summary>
/// Browser automation settings.
/// </summary>
public class BrowserConfig
{
    /// <summary>
    /// Run browser without visible UI. Set to false for debugging.
    /// </summary>
    public bool Headless { get; set; } = true;

    /// <summary>
    /// Target URL for Majiang Soul web client.
    /// </summary>
    public string TargetUrl { get; set; } = "https://game.maj-soul.com/1/";

    /// <summary>
    /// Implicit wait timeout in seconds for Selenium operations.
    /// </summary>
    public int ImplicitWaitSeconds { get; set; } = 10;
}

/// <summary>
/// Notification settings (for future use).
/// </summary>
public class NotificationConfig
{
    /// <summary>
    /// Enable Windows Toast notifications.
    /// </summary>
    public bool Enabled { get; set; } = true;
}

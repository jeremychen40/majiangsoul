namespace MajiangCheckin.Core.Constants;

/// <summary>
/// CSS Selectors and XPaths for Majiang Soul web client.
/// Centralized to make maintenance easier when UI changes.
/// </summary>
public static class MajiangSelectors
{
    // Login Page Selectors
    public const string UsernameInput = "input[type='text'][placeholder*='username'], input[name='username'], input#username";
    public const string PasswordInput = "input[type='password'], input[name='password'], input#password";
    public const string LoginButton = "button[type='submit'], button:contains('Login'), button:contains('Log in')";

    // Post-Login Verification
    public const string MainMenu = ".main-menu, #main-menu, [class*='main'], [class*='lobby']";
    public const string UserProfile = ".user-profile, .player-info, [class*='user']";

    // Check-in
    public const string CheckInButton = "button:contains('签到'), button:contains('Check'), button:contains('Daily'), [class*='checkin'], [class*='daily'], [class*='sign-in'], button[title*='签到'], a[href*='checkin']";
    public const string CheckInSuccess = ".success, [class*='reward'], [class*='claimed'], [class*='complete'], div:contains('成功'), div:contains('Success'), div:contains('已签到'), div:contains('Checked')";
    public const string AlreadyCheckedIn = "button[disabled]:contains('签到'), button[disabled]:contains('Check'), [class*='already'], [class*='checked'], div:contains('已签到'), div:contains('Already')";
    
    // Event/Menu navigation
    public const string EventMenuButton = "button:contains('活动'), button:contains('Event'), [class*='event'], a[href*='event']";
    public const string DailyRewardPanel = "[class*='daily'], [class*='reward'], [class*='signin'], div[title*='签到']";

    // Error/Timeout indicators
    public const string ErrorMessage = ".error, [class*='error'], [class*='invalid']";
}

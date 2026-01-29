using MajiangCheckin.Core.Interfaces;
using Serilog;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace MajiangCheckin.Infrastructure.Notifications;

/// <summary>
/// Windows Toast Notification implementation.
/// Uses Windows 10/11 native toast notifications via PowerShell.
/// </summary>
public class WindowsNotificationService : INotificationService
{
    private readonly bool _enabled;

    public WindowsNotificationService(bool enabled = true)
    {
        _enabled = enabled;
    }

    public async Task SendSuccessAsync(string title, string message)
    {
        if (!_enabled)
        {
            Log.Debug("Notifications disabled, skipping success notification");
            return;
        }

        await SendNotificationAsync(title, message, "success");
    }

    public async Task SendFailureAsync(string title, string message)
    {
        if (!_enabled)
        {
            Log.Debug("Notifications disabled, skipping failure notification");
            return;
        }

        await SendNotificationAsync(title, message, "failure");
    }

    public async Task SendInfoAsync(string title, string message)
    {
        if (!_enabled)
        {
            Log.Debug("Notifications disabled, skipping info notification");
            return;
        }

        await SendNotificationAsync(title, message, "info");
    }

    private async Task SendNotificationAsync(string title, string message, string type)
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            Log.Warning("Toast notifications are only supported on Windows");
            return;
        }

        try
        {
            // Escape single quotes in title and message for PowerShell
            var escapedTitle = title.Replace("'", "''");
            var escapedMessage = message.Replace("'", "''");

            var psScript = $@"
$xmlString = @'
<toast>
    <visual>
        <binding template='ToastGeneric'>
            <text>{escapedTitle}</text>
            <text>{escapedMessage}</text>
        </binding>
    </visual>
</toast>
'@

$xml = New-Object Windows.Data.Xml.Dom.XmlDocument
$xml.LoadXml($xmlString)
$toast = [Windows.UI.Notifications.ToastNotification]::new($xml)
$notifier = [Windows.UI.Notifications.ToastNotificationManager]::CreateToastNotifier('Majiang Soul Check-in')
$notifier.Show($toast)
";

            var startInfo = new ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = $"-NoProfile -ExecutionPolicy Bypass -Command \"{psScript}\"",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };

            using var process = new Process { StartInfo = startInfo };
            process.Start();
            
            var output = await process.StandardOutput.ReadToEndAsync();
            var error = await process.StandardError.ReadToEndAsync();
            
            await process.WaitForExitAsync();

            if (process.ExitCode != 0 && !string.IsNullOrEmpty(error))
            {
                Log.Warning("PowerShell notification script failed: {Error}", error);
            }
            else
            {
                Log.Debug("Notification sent: {Title} - {Message}", title, message);
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Failed to send Windows notification");
        }
    }
}

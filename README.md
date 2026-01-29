# Majiang Soul Daily Check-in

Automated daily reward check-in for Majiang Soul (雀魂).

## Features
- Automated login and daily reward claim
- Windows Task Scheduler integration for scheduled runs
- System tray notifications for success/failure

## Prerequisites
- Windows 10/11
- .NET 8.0 Runtime (or SDK for development)
- Chrome or Edge browser (for Selenium WebDriver)

## Configuration

⚠️ **SECURITY WARNING**: Credentials are stored in plain text in `appsettings.json`. 
- Do NOT commit this file to version control
- Keep the file permissions restricted
- Future versions will support encrypted credential storage

{
  "Auth": {
    "Username": "YOUR_USERNAME_HERE",
    "Password": "YOUR_PASSWORD_HERE"
  },
  "Browser": {
    "Headless": true,
    "TargetUrl": "https://game.maj-soul.com/1/",
    "ImplicitWaitSeconds": 10
  },
  "Notification": {
    "Enabled": true
  }
}
```

## Building

```bash
dotnet build
```

## Running

```bash
dotnet run --project src/MajiangCheckin.App
```

## Running Tests

```bash
dotnet test
```

## Scheduling with Windows Task Scheduler

### Option 1: Using Task Scheduler GUI (Recommended for Beginners)

1. **Build and Publish the Application**
   ```bash
   dotnet publish src/MajiangCheckin.App -c Release -o publish
   ```

2. **Configure Credentials**
   - Copy `appsettings.template.json` to `publish/appsettings.json`
   - Edit `publish/appsettings.json` with your Majiang Soul credentials

3. **Open Task Scheduler**
   - Press `Win + R`, type `taskschd.msc`, press Enter

4. **Create Basic Task**
   - Click "Create Basic Task..." in the Actions panel
   - Name: `Majiang Soul Daily Check-in`
   - Description: `Automated daily reward claim`

5. **Set Trigger**
   - Choose "Daily"
   - Set start time (e.g., 9:00 AM)
   - Recur every: `1` days

6. **Set Action**
   - Choose "Start a program"
   - Program/script: Browse to `publish/MajiangCheckin.App.exe`
   - Start in: Enter the `publish` folder path (e.g., `C:\Users\YourName\Desktop\雀魂签到\publish`)

7. **Finish**
   - Check "Open the Properties dialog" before clicking Finish

8. **Optional: Advanced Settings** (in Properties dialog)
   - General tab: Check "Run whether user is logged on or not" (requires password)
   - Settings tab: Uncheck "Stop the task if it runs longer than" OR set to 30 minutes

### Option 2: Using XML Template (Advanced)

1. Edit `TaskScheduler-Template.xml`:
   - Replace `C:\Path\To\MajiangCheckin.App.exe` with your actual path
   - Replace `C:\Path\To\` with your publish folder path
   - Adjust `StartBoundary` time (format: `YYYY-MM-DDTHH:MM:SS`)

2. Import the task:
   ```cmd
   schtasks /create /tn "Majiang Soul Daily Check-in" /xml TaskScheduler-Template.xml /ru %USERNAME%
   ```

### Testing the Scheduled Task

Run manually to verify:
```cmd
schtasks /run /tn "Majiang Soul Daily Check-in"
```

Check logs in `publish/logs/` folder for results.

### Troubleshooting

- **Task runs but nothing happens**: Ensure "Start in" directory is set correctly
- **Login fails**: Verify credentials in `appsettings.json`
- **No notification**: Check `Notification.Enabled` is `true` in config
- **ChromeDriver error**: Ensure Chrome is installed and up to date


## Project Structure

```
├── src/
│   ├── MajiangCheckin.App/        # Console application entry point
│   ├── MajiangCheckin.Core/       # Domain models and interfaces
│   └── MajiangCheckin.Infrastructure/  # Selenium and notification implementations
├── tests/
│   └── MajiangCheckin.Tests/      # Unit tests
└── docs/                          # Documentation
```

## License

MIT

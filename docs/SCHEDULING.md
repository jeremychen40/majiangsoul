# Windows Task Scheduler Setup Guide

This guide provides detailed instructions for scheduling the Majiang Soul check-in automation to run daily.

## Quick Start (5 Minutes)

### Step 1: Build the Application

```bash
cd "C:\Users\11739\OneDrive\Desktop\雀魂签到"
dotnet publish src/MajiangCheckin.App -c Release -o publish
```

### Step 2: Configure Your Credentials

1. Navigate to the `publish` folder
2. Copy `appsettings.template.json` to `appsettings.json`
3. Edit `appsettings.json` and replace:
   - `YOUR_USERNAME_HERE` with your Majiang Soul username
   - `YOUR_PASSWORD_HERE` with your Majiang Soul password

### Step 3: Test Manual Execution

```bash
cd publish
MajiangCheckin.App.exe
```

You should see the browser automation and receive a notification.

### Step 4: Create Scheduled Task

#### GUI Method

1. Press `Win + R`, type `taskschd.msc`, hit Enter
2. Click **"Create Basic Task..."**
3. Fill in:
   - **Name**: `Majiang Soul Daily Check-in`
   - **Description**: `Automated daily reward`
4. Click **Next**
5. Select **"Daily"**, click **Next**
6. Set start time (e.g., `09:00:00 AM`), click **Next**
7. Select **"Start a program"**, click **Next**
8. Fill in:
   - **Program/script**: `C:\Users\11739\OneDrive\Desktop\雀魂签到\publish\MajiangCheckin.App.exe`
   - **Start in**: `C:\Users\11739\OneDrive\Desktop\雀魂签到\publish`
9. Click **Next**, then **Finish**

#### Command Line Method

```cmd
schtasks /create /tn "Majiang Soul Daily Check-in" /tr "C:\Users\11739\OneDrive\Desktop\雀魂签到\publish\MajiangCheckin.App.exe" /sc daily /st 09:00 /sd 01/23/2026 /rl limited
```

## Verification

### Test the Task

```cmd
schtasks /run /tn "Majiang Soul Daily Check-in"
```

### Check Task Status

```cmd
schtasks /query /tn "Majiang Soul Daily Check-in" /v
```

### View Logs

Check `publish\logs\` for execution logs.

## Advanced Configuration

### Run When Logged Off

By default, tasks only run when you're logged in. To run even when logged off:

1. Open Task Scheduler
2. Find your task, right-click → **Properties**
3. General tab:
   - Select **"Run whether user is logged on or not"**
   - Enter your Windows password when prompted
4. Settings tab:
   - Uncheck **"Stop the task if it runs longer than"**
   - Check **"Run task as soon as possible after a scheduled start is missed"**

### Headless Mode

For silent execution (no browser window):

Edit `publish/appsettings.json`:
```json
{
  "Browser": {
    "Headless": true
  }
}
```

### Disable Notifications

If you don't want toast notifications:

Edit `publish/appsettings.json`:
```json
{
  "Notification": {
    "Enabled": false
  }
}
```

## Troubleshooting

### Common Issues

| Problem | Solution |
|---------|----------|
| Task shows "Running" but nothing happens | Set "Start in" directory correctly |
| Login fails | Verify credentials in `appsettings.json` |
| ChromeDriver not found | Install Chrome browser or update to latest |
| No notification | Check `Notification.Enabled` is `true` |
| Task runs only when logged in | Configure "Run whether user is logged on or not" |

### View Task History

1. Open Task Scheduler
2. Find your task
3. Click **History** tab (enable if disabled)
4. Look for errors or completion status

### Delete Task

```cmd
schtasks /delete /tn "Majiang Soul Daily Check-in" /f
```

## Security Notes

⚠️ **Important**: Your credentials are stored in **plain text** in `appsettings.json`.

**Best Practices**:
- Set file permissions: Right-click `appsettings.json` → Properties → Security → Edit
- Allow only your user account to read the file
- Never commit `appsettings.json` to version control
- Store the file in a secure location

**Future Enhancement**: Encrypted credential storage using Windows DPAPI will be added in a future version.

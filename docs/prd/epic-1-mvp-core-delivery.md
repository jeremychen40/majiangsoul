# Epic 1: MVP Core Delivery
**Goal:** Deliver a fully functional command-line utility that can read credentials, log in to Majiang Soul, claim rewards, and notify the user of the result.

## Story 1.1: Project Setup & Configuration
As a **Developer/User**,
I want **to verify the application can read my settings from a file**,
so that **I don't have to hardcode my credentials and can change them easily.**

**Acceptance Criteria:**
1.  Application is a C# Console App (.NET 8).
2.  `appsettings.json` (or similar) exists and contains keys for `Username`, `Password`, `TargetUrl`.
3.  Application startup reads these values and logs "Configuration Loaded" (without printing sensitive data).
4.  If the file is missing or invalid, the app exits with a helpful error message.
5.  NFR3: Documentation or comments warn user about plain-text storage if encryption is not yet implemented.

## Story 1.2: Automation Service - Login Implementation
As a **User**,
I want **the tool to successfully log in to Majiang Soul**,
so that **I can access the daily check-in screen.**

**Acceptance Criteria:**
1.  Selenium WebDriver launches a browser instance (Headless or Headed based on config).
2.  Navigates to the Game URL.
3.  Identifies login input fields (Username/Password) and Submit button.
4.  Successfully inputs credentials and submits.
5.  Verifies "Logged In" state (e.g., presence of Main Menu element) within a timeout period.
6.  Handles basic login failures (wrong password, timeout) by logging an error.

## Story 1.3: Automation Service - Check-in Logic
As a **User**,
I want **the tool to automatically claim my daily reward**,
so that **I don't lose my streak.**

**Acceptance Criteria:**
1.  Navigates to or identifies the "Event/Check-in" button from the main menu.
2.  Clicks the check-in/claim button.
3.  Verifies the "Claimed" state (e.g., success popup, button disabled, or resource count increase).
4.  Logs the outcome: "Check-in Successful" or "Already Checked In" or "Failed".

## Story 1.4: Notification Integration
As a **User**,
I want **to be notified when the script runs**,
so that **I know if it worked or failed without checking logs.**

**Acceptance Criteria:**
1.  Implements a notification mechanism (Windows Toast Notification or System Tray balloon).
2.  Sends a notification on SUCCESS: "Majiang Soul Check-in Complete".
3.  Sends a notification on FAILURE: "Check-in Failed: [Reason]".

## Story 1.5: Main Execution Loop & Scheduling Helper
As a **User**,
I want **the application to execute the full flow sequentially**,
so that **I can just run the executable and it does everything.**

**Acceptance Criteria:**
1.  `Program.cs` orchestrates the flow: Load Config -> Init Driver -> Login -> Check-in -> Notify -> Exit.
2.  Application works when triggered manually via command line.
3.  Includes a README instruction on how to add this executable to Windows Task Scheduler (e.g., "Create Basic Task...").

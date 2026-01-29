# Majiang Soul Daily Check-in Product Requirements Document (PRD)

## Goals and Background Context

### Goals
*   100% daily attendance for rewards without manual intervention.
*   Reliable automated login and check-in at a user-specified time.
*   Immediate result alerting for every attempt (success or fail).

### Background Context
Majiang Soul players face manual repetition and risk forgetting daily logins. This project creates a lightweight automation tool (Windows/C#) to solve this by handling the login/check-in process and notifying the user.

### Change Log
| Date       | Version | Description     | Author |
| :---       | :---    | :---            | :---   |
| 2026-01-22 | 1.0     | Initial MVP     | PM     |

## Requirements

### Functional
*   **FR1:** The system must allow users to configure login credentials and schedule time via a local file.
*   **FR2:** The system must wake/run at the scheduled time using Windows Task Scheduler (or internal timer).
*   **FR3:** The system must launch a headless browser (or visible if debug) to log in to Majiang Soul.
*   **FR4:** The system must navigate to the check-in area and click the claim button.
*   **FR5:** The system must detect success or failure of the claim action.
*   **FR6:** The system must send a notification (System Tray/Toast) with the result.

### Non Functional
*   **NFR1:** The application must run on Windows 10/11.
*   **NFR2:** The application must account for network latency and basic error handling (retries).
*   **NFR3:** Credentials must be stored securely (not plain text) if possible, or user warned.

## User Interface Design Goals
*   **UX Vision:** "Set and Forget". The user acts primarily with the config file, and the application acts in the background, only notifying on completion.
*   **Core Interactions:**
    *   Edit Config File (Text Editor).
    *   Monitor System Tray (Notification).

## Technical Assumptions
*   **Repository Structure:** Monorepo (Single C# Solution).
*   **Service Architecture:** Monolith (Console Application).
*   **Testing Requirements:** Unit Tests for config/logic; Manual verification for Selenium.
*   **Language/Framework:** C# .NET 8 (or latest LTS).
*   **Automation:** Selenium WebDriver.
*   **Scheduling:** Windows Task Scheduler integration.

## Epic List

### Epic 1: MVP Core Delivery
Establish project foundation, implement configuration parsing, build the Selenium automation logic for Login/Check-in, and integrate system notifications.

## Epic 1: MVP Core Delivery
**Goal:** Deliver a fully functional command-line utility that can read credentials, log in to Majiang Soul, claim rewards, and notify the user of the result.

### Story 1.1: Project Setup & Configuration
As a **Developer/User**,
I want **to verify the application can read my settings from a file**,
so that **I don't have to hardcode my credentials and can change them easily.**

**Acceptance Criteria:**
1.  Application is a C# Console App (.NET 8).
2.  `appsettings.json` (or similar) exists and contains keys for `Username`, `Password`, `TargetUrl`.
3.  Application startup reads these values and logs "Configuration Loaded" (without printing sensitive data).
4.  If the file is missing or invalid, the app exits with a helpful error message.
5.  NFR3: Documentation or comments warn user about plain-text storage if encryption is not yet implemented.

### Story 1.2: Automation Service - Login Implementation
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

### Story 1.3: Automation Service - Check-in Logic
As a **User**,
I want **the tool to automatically claim my daily reward**,
so that **I don't lose my streak.**

**Acceptance Criteria:**
1.  Navigates to or identifies the "Event/Check-in" button from the main menu.
2.  Clicks the check-in/claim button.
3.  Verifies the "Claimed" state (e.g., success popup, button disabled, or resource count increase).
4.  Logs the outcome: "Check-in Successful" or "Already Checked In" or "Failed".

### Story 1.4: Notification Integration
As a **User**,
I want **to be notified when the script runs**,
so that **I know if it worked or failed without checking logs.**

**Acceptance Criteria:**
1.  Implements a notification mechanism (Windows Toast Notification or System Tray balloon).
2.  Sends a notification on SUCCESS: "Majiang Soul Check-in Complete".
3.  Sends a notification on FAILURE: "Check-in Failed: [Reason]".

### Story 1.5: Main Execution Loop & Scheduling Helper
As a **User**,
I want **the application to execute the full flow sequentially**,
so that **I can just run the executable and it does everything.**

**Acceptance Criteria:**
1.  `Program.cs` orchestrates the flow: Load Config -> Init Driver -> Login -> Check-in -> Notify -> Exit.
2.  Application works when triggered manually via command line.
3.  Includes a README instruction on how to add this executable to Windows Task Scheduler (e.g., "Create Basic Task...").

## Checklist Results Report
*(Checklist verification is typically performed after initial drafting. This section serves as a placeholder for quality assurance verification.)*

## Next Steps

### UX Expert Prompt
N/A - This is a backend automation tool with minimal UI (Console/Taskbar).

### Architect Prompt
"Create architecture for a C# .NET 8 Console Application that uses Selenium WebDriver to automate Majiang Soul daily check-in. Key components: Configuration Manager (appsettings.json), Automation Service (Selenium interactions), Notification Service (Windows Toast), and Main Coordinator. Ensure simple error handling and secure credential practices."

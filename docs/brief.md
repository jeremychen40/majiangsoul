# Project Brief: Majiang Soul Daily Check-in

## Executive Summary

The **Majiang Soul Daily Check-in** is an automation utility designed for players of the game Majiang Soul (Mahjong Soul). The primary problem it solves is the manual effort and potential inconsistency of logging in daily to claim rewards. This tool will automate the login and check-in process at a user-specified time and provide a reliable alert upon completion (or failure), ensuring users never miss their daily rewards.

## Problem Statement

Players of Majiang Soul need to log in daily to claim rewards. This manual process is repetitive and prone to human error—it is easy to forget, especially on busy days. Missing a check-in results in lost in-game currency or items, hindering progress. Existing solutions (if any) may lack user-friendly scheduling or reliable notification systems, leaving users unsure if their automated tasks actually succeeded.

## Proposed Solution

We propose a lightweight automation tool that logs into Majiang Soul and performs the daily check-in action.

**Core Approach:**
*   **Scheduled Execution:** The tool allows users to set a specific time for the check-in to run daily.
*   **Automated Interaction:** It will simulate the necessary network requests or UI interactions to claim the reward.
*   **Result Alerting:** The system will send a notification with the result (Success/Failure) immediately after the attempt.

## Target Users

### Primary User Segment: Active Majiang Soul Players
*   **Profile:** Gamers who play Majiang Soul regularly but may have busy schedules or simply find the daily login chore tedious.
*   **Needs:** They want to maximize their in-game resources (copper, gifts, summon scrolls) without dedicating mental energy to the daily login task.
*   **Goals:** 100% daily attendance for rewards without manual intervention.

## Goals & Success Metrics

*   **User Success Metrics:**
    *   **Reliability:** 100% success rate on scheduled check-in attempts.
    *   **Timeliness:** Tool executes within ±1 minute of scheduled time.
    *   **Visibility:** User receives a notification for every attempt (success or fail).
*   **KPIs:**
    *   **Uptime:** Days successfully checked in / Total days tool is active.

## MVP Scope

### Core Features (Must Have)
*   **Configuration:** Simple file-based config to store login credentials and schedule time.
*   **Check-in Automation:** Script to log in to Majiang Soul and execute the "Check-in" action.
*   **Scheduler:** Mechanism to trigger the automation daily at the user-defined time.
*   **Result Alert:** Basic notification (System Tray or Webhook/Email) confirming "Success" or "Failure".

### Out of Scope for MVP
*   **Graphical User Interface (GUI):** Configuration will be via text file for MVP.
*   **Multi-Account Support:** Single account only for initial version.
*   **CAPTCHA Solving:** Assumes standard login flow without complex CAPTCHA challenges.
*   **Inventory/Game Management:** Strictly for check-in; no auto-playing or item usage.

## Post-MVP Vision

*   **Phase 2 Features:**
    *   User-friendly GUI for settings.
    *   Support for multiple accounts.
    *   History log of rewards claimed.
*   **Long-term Vision:** A "set and forget" personal assistant for game dailies, potentially expanding to other similar browser games.

## Technical Considerations

### Platform Requirements
*   **Target Platforms:** Windows.
*   **Browser/OS Support:** Chrome/Edge (via Selenium WebDriver).
*   **Performance Requirements:** Low resource footprint.

### Technology Preferences
*   **Language:** C# (.NET Core / latest .NET).
*   **Automation Driver:** Selenium WebDriver.
*   **Reference Implementation:** Usage of `https://github.com/liqwang/majsoul-login` for login logic insights.
*   **Scheduling:** Windows Task Scheduler integration (or internal timer service).

### Architecture Considerations
*   **Repository Structure:** C# Solution (`.sln`). Console Application capability.
*   **Security:** Credentials stored securely (encrypted local file or DPAPI if possible on Windows).

## Constraints & Assumptions

### Constraints
*   **Technical:** Must handle login sessions correctly.
*   **Dependencies:** Relies on Majiang Soul web client staying accessible and structually stable.

### Key Assumptions
*   **No IP Ban:** Game server does not aggressively block automated login attempts from standard user IPs.
*   **Stable UI:** The CSS selectors/XPaths for the "Check-in" button do not change efficiently daily.

## Risks & Open Questions

### Key Risks
*   **Game Updates:** Majiang Soul updates might break the selectors or login flow. *Mitigation: Auto-update capability or easy config for selectors.*
*   **Account Safety:** Risk of account suspension for botting. *Mitigation: Randomized delays and human-like interactions.*

### Open Questions
*   **Login Method:** Will we use username/password or QR code scanning? (MVP assumes username/password or cookie reuse).
*   **Notification Channel:** How should the user be notified? (Toast notification, Discord Webhook, Email?).

## Appendices

### C. References
*   **Reference Repository:** [liqwang/majsoul-login](https://github.com/liqwang/majsoul-login) - Logic for Majiang Soul login.

## Next Steps

### Immediate Actions
1.  **Architecture Setup:** Initialize C# Console project and install Selenium NuGet packages.
2.  **Prototype Login:** Create a quick prototype using the reference repo logic to verify login works.
3.  **PM Handoff:** Finalize this brief and move to PRD generation.

### PM Handoff
This Project Brief provides the full context for Majiang Soul Daily Check-in. Please start in 'PRD Generation Mode', review the brief thoroughly to work with the user to create the PRD section by section as the template indicates.

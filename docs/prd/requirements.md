# Requirements

## Functional
*   **FR1:** The system must allow users to configure login credentials and schedule time via a local file.
*   **FR2:** The system must wake/run at the scheduled time using Windows Task Scheduler (or internal timer).
*   **FR3:** The system must launch a headless browser (or visible if debug) to log in to Majiang Soul.
*   **FR4:** The system must navigate to the check-in area and click the claim button.
*   **FR5:** The system must detect success or failure of the claim action.
*   **FR6:** The system must send a notification (System Tray/Toast) with the result.

## Non Functional
*   **NFR1:** The application must run on Windows 10/11.
*   **NFR2:** The application must account for network latency and basic error handling (retries).
*   **NFR3:** Credentials must be stored securely (not plain text) if possible, or user warned.

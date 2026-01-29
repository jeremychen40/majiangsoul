# Majiang Soul Daily Check-in Fullstack Architecture

## Introduction
This document outlines the complete technical architecture for the **Majiang Soul Daily Check-in** utility. It serves as the single source of truth for the implementation of the automation tool.

### Change Log
| Date       | Version | Description     | Author    |
| :---       | :---    | :---            | :---      |
| 2026-01-22 | 1.0     | Initial Release | Architect |

## High Level Architecture

### Technical Summary
This project is a **Windows Console Application** built with **C# .NET 8**. It utilizes **Selenium WebDriver** for headless browser automation to interact with the Majiang Soul web client. The application is designed to be stateless and ephemeral—it launches, executes the check-in workflow, notifies the user via **System Tray/Toast APIs**, and exits. Scheduling is handled externally by the **Windows Task Scheduler**.

### Platform and Infrastructure Choice
*   **Platform:** Windows 10/11 Desktop
*   **Runtime:** .NET 8.0 Runtime
*   **Infrastructure:** Local Machine (User's PC). No cloud infrastructure required.
*   **Deployment:** Local Execution (Portable Executable)

### Repository Structure
**Structure:** Monorepo (Single Solution)
*   `src/MajiangCheckin.App`: Main Console Application (Entry Point). Bootstraps DI, Configuration, and Logging.
*   `src/MajiangCheckin.Core`: Domain Models, Interfaces, Business Logic (The "What").
*   `src/MajiangCheckin.Infrastructure`: Implementation details (Selenium, File I/O, Notifications) (The "How").
*   `tests/MajiangCheckin.Tests`: Unit and Integration Tests.

### Architectural Patterns
*   **Dependency Injection (DI):** Uses `Microsoft.Extensions.DependencyInjection` to decouple business logic from infrastructure capability.
*   **Service Layer Pattern:** Encapsulates business rules (e.g., "Login Flow") into Services, keeping the Main loop clean.
*   **Adapter Pattern:** Wraps external dependencies (Selenium, System Notifications) in interfaces (`IBrowserDriver`, `INotificationService`) to allow for easier testing or swapping.

## Tech Stack

| Category | Technology | Version | Purpose | Rationale |
| :--- | :--- | :--- | :--- | :--- |
| **Language** | C# | 12.0 (.NET 8) | Core Logic | Strong typing, rich ecosystem, easy Windows integration. |
| **Framework** | .NET | 8.0 (LTS) | Runtime | LTS version, performance, cross-platform capable (future proof). |
| **Automation** | Selenium WebDriver | 4.x | Browser Control | Industry standard, robust, supports specific element interactions required for game UI. |
| **DI Container** | MS Extensions DI | 8.0.0 | IoC | Standard .NET DI, lightweight and familiar. |
| **Configuration** | MS Extensions Config | 8.0.0 | Settings Management | Native JSON support, environment variable support. |
| **Logging** | Serilog | Latest | Observability | Structured logging, easy output to Console/File. |
| **Testing** | xUnit | Latest | Unit Testing | Modern, widely used testing framework for .NET. |
| **Assertion** | FluentAssertions | Latest | Test Readability | Makes tests more readable and expressive. |

## Data Models

### Configuration Model (`AppConfig`)
**Purpose:** Represents the structure of the `appsettings.json` file.
```csharp
public class AppConfig {
    public AuthConfig Auth { get; set; }
    public BrowserConfig Browser { get; set; }
    public NotificationConfig Notification { get; set; }
}

public class AuthConfig {
    public string Username { get; set; }
    public string Password { get; set; } // Warning: Plain text in MVP
}

public class BrowserConfig {
    public bool Headless { get; set; } = true;
    public string TargetUrl { get; set; } = "https://game.maj-soul.com/1/";
    public int ImplicitWaitSeconds { get; set; } = 10;
}
```

### Operation Result (`CheckInResult`)
**Purpose:** Standardized return type for the check-in operation.
```csharp
public class OperationResult {
    public bool IsSuccess { get; set; }
    public string Message { get; set; }
    public string? ErrorDetail { get; set; }
    public DateTime Timestamp { get; set; }
}
```

## Components

### 1. `Main Host` (Presentation/Entry)
**Responsibility:** Bootstrap the application, configure DI, handle global exceptions, and trigger the main workflow.
*   **Tech:** `Program.cs`, Top-level statements.

### 2. `AutomationCoordinator` (Application Service)
**Responsibility:** Orchestrate the high-level flow: Login -> Check-in -> Notify. It holds the business logic of *what* to do, but not *how* to click the buttons.
*   **Interfaces:** `IAutomationCoordinator`
*   **Dependencies:** `IMajiangClient`, `INotificationService`, `ILogger`.

### 3. `MajiangClient` (Domain Service)
**Responsibility:** The "Bot". Knows specifically about Majiang Soul pages, CSS selectors, and workflows.
*   **Interfaces:** `IMajiangClient`
*   **Dependencies:** `IBrowserDriver`.

### 4. `SeleniumBrowserDriver` (Infrastructure Adapter)
**Responsibility:** Low-level wrapper around Selenium WebDriver. Handles driver instantiation (Chrome/Edge), cleanup/disposal, and raw element finding.
*   **Interfaces:** `IBrowserDriver`
*   **Tech:** Selenium.WebDriver, Selenium.Support.

### 5. `WindowsNotificationService` (Infrastructure Adapter)
**Responsibility:** Display system notifications to the user.
*   **Interfaces:** `INotificationService`
*   **Tech:** `Microsoft.Toolkit.Uwp.Notifications` (or WinForms NotifyIcon).

## Deployment Architecture

### Deployment Strategy
**Local Deployment:**
*   **Build Command:** `dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true`
*   **Output:** A single `.exe` file and an `appsettings.json` file.
*   **Installation:** User places files in a folder and configures Windows Task Scheduler to run the `.exe` daily.

## Security and Performance

### Security Requirements
*   **Credentials:** In MVP, credentials are stored in `appsettings.json`.
    *   *Warning:* Provide clear documentation to user that this file contains sensitive data.
    *   *Future:* Implement DPAPI encryption for the sensitive fields.
*   **Browser:** Run in scoped session (Incognito/Private) to ensure clean state, or persist user profile if "Remember Me" is needed (Assumed Clean State for MVP login flow).

### Performance Optimization
*   **Headless Mode:** Browser runs without rendering UI to save resources.
*   **Resource Cleanup:** `IBrowserDriver` MUST implement `IDisposable` to ensure `chromedriver.exe` processes do not become zombies.

## Testing Strategy

### Testing Pyramid
*   **Manual E2E:** Running the bot against the actual game (Primary verification method due to UI complexity).
*   **Unit Tests:** Testing Config parsing, Coordinator flow logic (with mocked dependencies).

### Test Organization
*   `tests/MajiangCheckin.Tests`:
    *   `ConfigTests.cs`: Verifies defaults and parsing.
    *   `CoordinatorTests.cs`: Verifies it calls Login then Checkin then Notify (Mocks).

## Coding Standards

### Critical Rules
*   **Async/Await:** All I/O bound operations (Selenium, File, Network) must be async.
*   **Interface-First:** Always define `I[Name]` before implementation to enable mocking.
*   **Structured Logging:** Use `Log.Information("User {Username} logged in")`, not string interpolation.
*   **Selectors:** Keep CSS selectors/XPaths in a dedicated `Selectors` constant class/file, do not scatter magic strings in logic.

## Error Handling Strategy

### Error Flow
1.  **Browser Level:** `SeleniumBrowserDriver` catches WebDriver exceptions, logs raw error, wraps in `AutomationException`.
2.  **Client Level:** `MajiangClient` catches `AutomationException`, logs context (e.g., "Failed at Login Screen"), returns `OperationResult.Failure`.
3.  **Coordinator Level:** Receives Failure result, triggers `INotificationService.NotifyFailure()`.
4.  **Global Level:** `Program.cs` has a try/catch block to ensure the process exits gracefully with a non-zero code if it crashes hard.


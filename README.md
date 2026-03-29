# SeleniumReqnrollCSharp

A BDD test automation framework built with **Selenium WebDriver**, **Reqnroll** (SpecFlow successor), and **MSTest** targeting .NET 9.0. Tests are written in Gherkin and executed against the [Sauce Demo](https://www.saucedemo.com) web application.

## Tech Stack

| Component         | Technology                          |
| ----------------- | ----------------------------------- |
| Language          | C# / .NET 9.0                      |
| BDD Framework     | Reqnroll 3.0.0 (SpecFlow successor)|
| Test Runner       | MSTest 3.1.1                       |
| Browser Automation| Selenium WebDriver 4.41.0          |
| Browsers          | Chrome, Edge                       |
| Assertions        | Shouldly 4.3.0                     |
| Logging           | NLog 6.1.1                         |
| Configuration     | MSTest .runsettings                |

## Project Structure

```
SeleniumReqnrollCSharp/
├── Environments/              # .runsettings files per environment
│   ├── dev.runsettings
│   ├── prod.runsettings
│   └── sequential.runsettings
├── Features/                  # Gherkin feature files
│   ├── LoginLogout.feature
│   └── SauceDemo.feature
├── Hooks/                     # Reqnroll hooks (setup/teardown)
│   └── Hooks.cs
├── PageObjects/               # Page Object Model classes
│   ├── CartPage.cs
│   ├── CheckoutPage.cs
│   ├── InventoryPage.cs
│   └── LoginPage.cs
├── Steps/                     # Step definitions
│   ├── LoginLogoutSteps.cs
│   └── SauceDemoSteps.cs
├── Support/                   # Utilities and helpers
│   ├── Enums.cs
│   └── Functions.cs
├── nlog.config                # Logging configuration
└── SeleniumReqnrollCSharp.csproj
```

## Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Google Chrome or Microsoft Edge browser installed
- ChromeDriver / EdgeDriver (included via NuGet packages)

## Getting Started

### 1. Clone the repository

```bash
git clone <repository-url>
cd SeleniumReqnrollCSharp
```

### 2. Restore dependencies

```bash
dotnet restore
```

### 3. Run tests

```bash
dotnet test --settings Environments/dev.runsettings
```

## Configuration

All configuration is managed through `.runsettings` files in the `Environments/` folder. Each file defines `TestRunParameters` that are read by the test hooks at runtime.

### Parameters

| Parameter    | Description                         | Default                       |
| ------------ | ----------------------------------- | ----------------------------- |
| BaseUrl      | Application URL under test          | `https://www.saucedemo.com`   |
| Environment  | Target environment name             | `Dev`                         |
| Browser      | Browser to use (`Chrome` or `Edge`) | `Chrome`                      |
| HeadlessMode | Run browser without UI              | `true`                        |
| Username     | Login username                      | `standard_user`               |
| Password     | Login password                      | `secret_sauce`                |

### Run Settings (Environments/)

```bash
# Dev environment (parallel execution)
dotnet test --settings Environments/dev.runsettings

# Prod environment
dotnet test --settings Environments/prod.runsettings

# Sequential execution (single thread)
dotnet test --settings Environments/sequential.runsettings
```

## Parallel Execution

Tests run in parallel **by feature file** using MSTest's class-level parallelism. Each feature file generates a separate test class, so scenarios within the same feature run sequentially while different features run concurrently.

| Run Settings File       | Workers | Scope      | Behavior                        |
| ----------------------- | ------- | ---------- | ------------------------------- |
| `dev.runsettings`       | 0 (auto)| ClassLevel | Parallel by feature (CPU cores) |
| `sequential.runsettings`| 1       | -          | All tests run sequentially      |

## Test Scenarios

### LoginLogout.feature
| Scenario         | Description                                  |
| ---------------- | -------------------------------------------- |
| Login and Logout | Verifies user can log in and log out         |

### SauceDemo.feature
| Scenario                 | Description                                              |
| ------------------------ | -------------------------------------------------------- |
| Check all products exist | Validates all 6 products are displayed on inventory page |
| Buy products             | End-to-end purchase flow: add to cart, checkout, confirm |
| Remove products          | Adds products, removes one from cart, verifies at checkout|

## Design Patterns

### Page Object Model
Each page in the application has a corresponding class in `PageObjects/` that encapsulates element locators and page interactions. This keeps tests readable and locators maintainable.

### Fluent Builder (Login)
`LoginPage` uses a fluent builder pattern for login actions:
```csharp
LoginPage.LoginAs(driver, username).WithPassword(password).Login();
```

### Hooks Lifecycle
The `Hooks.cs` file manages the full test lifecycle:

| Hook             | Scope    | Responsibility                                         |
| ---------------- | -------- | ------------------------------------------------------ |
| BeforeTestRun    | Run      | Load config, initialize logger, set environment values |
| BeforeFeature    | Feature  | Log feature start                                      |
| BeforeScenario   | Scenario | Launch browser, navigate to base URL                   |
| BeforeStep       | Step     | Log step execution                                     |
| AfterStep        | Step     | Log step failures                                      |
| AfterScenario    | Scenario | Capture screenshot, quit browser                       |
| AfterFeature     | Feature  | Log feature end                                        |
| AfterTestRun     | Run      | Shutdown logger                                        |

## Logging

NLog writes to both **console** and **file** (`logs/test-{date}.log`). Log format:

```
2026-03-28 10:30:00.0000 | INFO  | Scenario Started: Login and Logout
```

## Test Results

- **Screenshots**: Captured after every scenario (pass or fail) and saved to `TestResults/{ScenarioName}.png`
- **Logs**: Written to `logs/` directory with daily rolling files

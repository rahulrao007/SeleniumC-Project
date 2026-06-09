# Amazon Selenium Automation Framework (C# + NUnit)

A Page Object Model (POM) based test automation framework built with **C#**, **Selenium WebDriver**, and **NUnit**, with **ExtentReports** HTML reporting.

---

## Tech Stack

| Tool | Purpose |
|---|---|
| C# (.NET 10) | Programming language |
| Selenium WebDriver 4.27 | Browser automation |
| NUnit 4.2 | Test framework |
| ExtentReports 5.0 | HTML test reporting |
| ChromeDriver | Chrome browser driver |

---

## Project Structure

```
Selenium_C#/
├── AmazonSeleniumFramework.csproj   # Project config & NuGet packages
├── GlobalUsings.cs                  # Global NUnit imports
├── Base/
│   ├── BaseTest.cs                  # Browser setup, teardown & reporting hooks
│   └── CommonPage.cs                # Reusable actions (click, sendKeys, assert, log)
├── Locators/
│   └── AmazonLoginLocators.cs       # XPath & URL constants
├── Pages/
│   └── AmazonLoginPage.cs           # Page Object — business flow methods
├── Tests/
│   └── AmazonLoginTests.cs          # NUnit test cases
└── Reports/
    ├── ExtentReportManager.cs       # HTML report setup & screenshot handling
    ├── extent-report.html           # Generated HTML report (after test run)
    └── Screenshots/                 # Failure screenshots (auto-cleared each run)
```

---

## Framework Design (POM)

```
Test  →  Page Object  →  CommonPage (actions)  +  Locators (selectors)
                              ↓
                       ExtentReportManager (logging & screenshots)
```

| Layer | File | Responsibility |
|---|---|---|
| **Base** | `BaseTest.cs` | Launch Chrome, quit browser, init/flush report |
| **Base** | `CommonPage.cs` | Shared methods: `Click`, `ClearAndSendKeys`, `NavigateToUrl`, `AssertTextContains`, `LogStep` |
| **Locators** | `AmazonLoginLocators.cs` | All XPath selectors and URLs in one place |
| **Pages** | `AmazonLoginPage.cs` | Scenario methods that combine locators + common actions |
| **Tests** | `AmazonLoginTests.cs` | Test cases — calls page methods only |
| **Reports** | `ExtentReportManager.cs` | HTML report, step logs, failure screenshots |

---

## What Was Built

### 1. Base Test Setup (`Base/BaseTest.cs`)

- **`[OneTimeSetUp]`** — Initializes ExtentReports, clears old report & screenshots
- **`[SetUp]`** — Launches Chrome (maximized), creates a new report entry per test
- **`[TearDown]`** — Captures screenshot on failure, marks pass/fail, quits browser, flushes HTML report

### 2. Common Page Actions (`Base/CommonPage.cs`)

Reusable wrapper methods used by all page objects:

| Method | Description |
|---|---|
| `NavigateToUrl(url)` | Opens a URL |
| `Click(xpath)` | Waits for element and clicks |
| `ClearAndSendKeys(xpath, text)` | Clears field and types text |
| `GetText(xpath)` | Returns element text |
| `LogStep(message)` | Logs to HTML report + console |
| `AssertTextContains(xpath, expectedText)` | Asserts element text contains expected value |

### 3. Locators (`Locators/AmazonLoginLocators.cs`)

All selectors stored separately from page logic:

| Locator | XPath / Value |
|---|---|
| `AmazonUrl` | `https://www.amazon.in/` |
| `SignInLink` | `//span[text()='Hello, sign in']` |
| `EmailInput` | `//input[@type='email']` |
| `ContinueButton` | `//input[@type='submit']` |
| `NewUserHeading` | `//h1[contains(text(), 'It looks like you are new to Amazon')]` |

### 4. Page Object (`Pages/AmazonLoginPage.cs`)

Single scenario method `LoginWithEmail(email)` that covers the full flow:

1. Open Amazon URL
2. Click Sign in link
3. Enter email
4. Click Continue
5. Assert new user heading is displayed

Each step is logged via `LogStep()` to the HTML report.

### 5. Test Case (`Tests/AmazonLoginTests.cs`)

```csharp
[Test]
public void AmazonLogin_WithValidEmail_ShouldNavigateToPasswordStep()
{
    var loginPage = new AmazonLoginPage(Driver);
    loginPage.LoginWithEmail("rahul010rao@gmail.com");
}
```

### 6. ExtentReports HTML Reporting (`Reports/ExtentReportManager.cs`)

- Generates visual HTML report at `Reports/extent-report.html`
- Logs every test step with timestamps
- Embeds failure screenshots as **base64** (no broken images)
- Saves screenshot PNG files to `Reports/Screenshots/`
- Clears old report and screenshots before each test run
- Adds system info: OS, Browser, Framework

---

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) — install via Homebrew:
  ```bash
  brew install dotnet
  ```
- **Google Chrome** browser installed

Verify installation:

```bash
dotnet --version    # Should show 10.x.x
```

---

## How to Run Tests

### Run all tests

```bash
cd "/Users/admin/Desktop/RahulR/Selenium_C#"
dotnet restore
dotnet test
```

### Run Amazon login test only

```bash
dotnet test --filter "FullyQualifiedName~AmazonLoginTests"
```

### Run with detailed console logs

```bash
dotnet test --filter "FullyQualifiedName~AmazonLoginTests" --logger "console;verbosity=detailed"
```

### Run and generate TRX report (for CI / Visual Studio)

```bash
dotnet test --logger "trx;LogFileName=TestResults/results.trx"
```

---

## Viewing Reports

### HTML Report (ExtentReports)

After each test run, open:

```
Reports/extent-report.html
```

From terminal:

```bash
open Reports/extent-report.html
```

The terminal also prints the full path after each run:

```
HTML Report: /Users/admin/Desktop/RahulR/Selenium_C#/Reports/extent-report.html
```

### Failure Screenshots

Saved to:

```
Reports/Screenshots/
```

Screenshots are automatically **cleared before each new test run** to avoid duplicates.

---

## NuGet Packages

Defined in `AmazonSeleniumFramework.csproj` (equivalent to Maven `pom.xml` in Java):

| Package | Version | Purpose |
|---|---|---|
| `Selenium.WebDriver` | 4.27.0 | WebDriver core |
| `Selenium.WebDriver.ChromeDriver` | 131.x | Chrome driver |
| `Selenium.Support` | 4.27.0 | WebDriverWait support |
| `NUnit` | 4.2.2 | Test framework |
| `NUnit3TestAdapter` | 4.6.0 | Run tests in IDE/CLI |
| `Microsoft.NET.Test.Sdk` | 17.11.1 | Test SDK |
| `ExtentReports` | 5.0.4 | HTML reporting |

---

## Java vs C# Comparison

| Java | C# (this project) |
|---|---|
| `pom.xml` / `build.gradle` | `AmazonSeleniumFramework.csproj` |
| Maven Central | NuGet |
| `mvn test` | `dotnet test` |
| TestNG / JUnit | NUnit |
| `driver.quit()` | `Driver?.Quit()` + `Driver?.Dispose()` |
| ExtentReports (Java) | ExtentReports (C#) |
| `@BeforeMethod` | `[SetUp]` |
| `@AfterMethod` | `[TearDown]` |
| Page Object Model | Page Object Model (same pattern) |

---

## Adding a New Test Page

1. **Create locators** — `Locators/YourPageLocators.cs`
2. **Create page object** — `Pages/YourPage.cs` extending `CommonPage`
3. **Write scenario method** — combine locators + common actions + `LogStep()`
4. **Write test** — `Tests/YourTests.cs` extending `BaseTest`

Example:

```csharp
// Locators/YourPageLocators.cs
public static class YourPageLocators
{
    public const string SomeButton = "//button[@id='submit']";
}

// Pages/YourPage.cs
public class YourPage : CommonPage
{
    public YourPage(IWebDriver driver) : base(driver) { }

    public void DoSomething()
    {
        LogStep("Step 1: Click submit button");
        Click(YourPageLocators.SomeButton);
    }
}

// Tests/YourTests.cs
[TestFixture]
public class YourTests : BaseTest
{
    [Test]
    public void YourTest()
    {
        var page = new YourPage(Driver);
        page.DoSomething();
    }
}
```

---

## Troubleshooting

| Issue | Solution |
|---|---|
| `zsh: command not found: dotnet` | Install .NET SDK: `brew install dotnet` |
| `You must install or update .NET` | Project targets `net10.0` — install .NET 10 SDK |
| Broken screenshot in report | Fixed — screenshots embedded as base64 in HTML |
| Amazon captcha / bot check | Manual intervention may be needed on first visit |
| ChromeDriver version mismatch | Update `Selenium.WebDriver.ChromeDriver` package in `.csproj` |

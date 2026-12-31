A C#/.NET 8.0 Selenium UI automation framework built around the Page Object Model pattern. Designed to be maintainable, parallel-safe, and easy to extend.

**Quick start**

You need Git, Make, and Docker with Docker Compose. You don't need .NET or a browser: both run in Docker, and so does the website being tested.

    git clone https://github.com/tenthousandrpm/automation-ui-selenium-dotnet.git
    cd automation-ui-selenium-dotnet
    make test

This runs all the tests in Chrome. The first run takes a few minutes longer, because it downloads the browser and builds the website. Open `reports/chrome/index.html` afterwards to see the report.

**What you get out of the box**

- Page Object Model with an optional workflow layer for multi-step flows
- Per-test isolation via a DI container — no shared state between parallel tests
- Parallel execution (4 workers) backed by Selenium Grid with matching session capacity
- Layered configuration: defaults → local overrides → environment variables
- HTML reports with automatic screenshot capture on failure (ExtentReports)
- Structured logging on every page and workflow action — visible in the ExtentReports timeline and CI console
- Automatic retry on failure — tests re-attempt up to 2 times before being marked as failed
- Test categories — `[Smoke]` for fast health checks, everything else is regression
- Centralised test data — named profiles in `TestData` so credentials and fixtures are never hardcoded in tests
- Multi-browser support: Chrome, Firefox, Edge — locally or via Docker
- VNC access to watch tests run live in Docker
- Dev container for zero-setup onboarding
- GitHub Actions CI — smoke on every push, full regression on pull requests

**Architecture**

```
Core/
├── BasePage.cs                    # Base for all page objects: driver, wait, navigation, logger
├── BaseWorkflow.cs                # Base for workflows: logger
├── BaseTest.cs                    # MSTest lifecycle: driver setup, teardown
├── TestExecutionContext.cs        # Per-test DI container: pages, workflows, data store
├── TestExecutionContextTests.cs   # Checks that parallel tests don't share a logger (no browser)
├── AppLoggerFactory.cs            # Gives pages and workflows the logger of their own test
├── ExtentReportsLoggerProvider.cs # Routes ILogger output to ExtentReports
├── RetryTestMethodAttribute.cs    # [RetryTestMethod] and [RetryDataTestMethod] attributes
├── SmokeAttribute.cs              # [Smoke] test category marker
├── TestData.cs                    # Centralised test data: named user profiles and fixtures
├── ReportManager.cs               # Thread-safe ExtentReports wrapper
└── AssemblySetup.cs               # Report init/flush + parallel execution config

Features/
├── Authentication/          # Pages, workflows, and tests grouped by capability
├── FormControls/
├── MouseInteractions/
├── DynamicContent/
├── WindowManagement/
├── Dialogs/
├── DataDisplay/
├── MediaValidation/
├── FileHandling/
└── HttpNavigation/
```

Each feature folder contains only what it needs — a page object, a workflow (only when the flow has multiple steps), and a test class.

**Writing a test**

For simple single-page features, navigate directly from the test:

```csharp
[TestClass]
public class DropdownTests : AppBaseTest
{
    [RetryDataTestMethod]
    [DataRow("Option 1")]
    [DataRow("Option 2")]
    public void SelectingOptionUpdatesSelectedValue(string option)
    {
        var page = NavigateHome().ClickDropdownLink();

        page.SelectOption(option);

        Assert.AreEqual(option, page.GetSelectedOption());
    }
}
```

For multi-step flows, create a workflow:

```csharp
[TestClass]
public class LoginTests : AppBaseTest
{
    [RetryTestMethod]
    public void LoginViaFormAuthentication()
    {
        var page = Context.GetWorkflow<AuthWorkflow>().Login("tomsmith", "SuperSecretPassword!");

        Assert.IsTrue(page.IsLogoutButtonVisible());
    }
}
```

**Logging**

Every public action on every page and workflow emits a structured log entry via `ILogger`. Log entries appear in two places:

- **ExtentReports HTML** — as a timestamped step in the test timeline
- **CI console output** — via the standard .NET console logger

The logger category is the class name (e.g. `[HomePage]`, `[AuthWorkflow]`). No test code changes are needed — logging is wired into `BasePage` and `BaseWorkflow` automatically.

**Retry**

Tests use `[RetryTestMethod]` and `[RetryDataTestMethod]` instead of the standard MSTest attributes. On failure, the test is re-attempted up to 2 times before being marked as failed. Each failed attempt logs a warning in the ExtentReports timeline so retries are visible in the report.

To change the retry count for a specific test:

```csharp
[RetryTestMethod(3)]
public void MyFlakyTest() { ... }
```

**Test data**

All test data lives in `Core/TestData.cs` behind named profiles. Tests never contain hardcoded strings:

```csharp
var user = TestData.Users.Standard;
workflow.Login(user.Username, user.Password);
```

New user roles or data types are added in one place and referenced by name across the entire suite.

**Test categories**

Apply `[Smoke]` to any test class or method that should run on every push:

```csharp
[TestClass, Smoke]
public class LoginTests : AppBaseTest { ... }
```

Unmarked tests are regression-only and run on pull requests. Smoke tests also run during regression — the category is additive, not exclusive.

**Running tests**

In Docker (recommended):

    make test                                        # Chrome, all tests
    make test BROWSERS="chrome firefox edge"         # All browsers
    make test CATEGORY=Smoke                         # Smoke tests only
    make test FILTER="Name=MyTest"                   # Single test
    make test FILTER="ClassName~MyTests"             # All tests in a class

Without Docker, use `make test-local`. It needs the .NET 8 SDK and the browser you are testing with (Chrome by default) installed on your machine. It takes the same options:

    make test-local                                  # Chrome, all tests
    make test-local BROWSERS=firefox                 # Firefox, all tests

Each browser has its own report, for example `reports/chrome/index.html`. If a test fails or a browser doesn't start, the other browsers still run, and the command ends with an error that names the ones that failed. If the test site doesn't start, no tests run.

VNC ports for watching a Docker run live (no password):

    Chrome:  localhost:5901
    Firefox: localhost:5902
    Edge:    localhost:5903

**The test site**

The tests use [the-internet](https://github.com/saucelabs/the-internet), an open source website made for practising test automation. `make test` starts a copy of it on your machine and waits until it is ready, so the tests don't depend on the public website.

To test another address, set `BASEURL` (in capitals), and the copy won't start. It must be an address that the browser can reach from inside Docker, so `localhost` won't work:

    make test BASEURL=https://the-internet.herokuapp.com/

`make test-local` doesn't start the copy. It uses the public website, unless you change `BaseUrl` (see Configuration below).

The site has a fixed version, so it doesn't change on its own. To update it:

1. Find the highest version number in the [list of tags](https://github.com/saucelabs/the-internet/tags), and copy the full 40-character commit ID that it links to.
2. In `docker-compose.yml`, under `site:`, replace the ID after the `#`, and the version number in the comment above it.
3. Run `make test BROWSERS="chrome firefox edge"`, which builds the new version. If it ends without an error, all the tests pass on it.

**Updating the browsers**

The Chrome, Firefox and Edge images have a fixed version in `docker-compose.yml`, so every machine and CI use the same browsers. They don't update on their own. To update them:

1. Find the newest version in the [Selenium releases](https://github.com/SeleniumHQ/docker-selenium/releases). It looks like `4.55.0-20261212`: the Selenium version, then the release date.
2. In `docker-compose.yml`, put that version in the three `image:` lines. Use the same one for all three.
3. Run `make test BROWSERS="chrome firefox edge"`, which downloads the new images. If it ends without an error, all the tests pass in each browser.

**Configuration**

Settings resolve in priority order: environment variables → `appsettings.local.json` → `appsettings.json`.

To override settings for `make test-local`, create `appsettings.local.json` in `src/AutomationUISelenium/` (gitignored, and not copied into Docker):

```json
{
  "BaseUrl": "https://your-app.com",
  "TimeoutSeconds": 20
}
```

To choose the browser, use `BROWSERS`, for example `make test-local BROWSERS=firefox`. The `make` commands always set the browser and the reports folder, so `Browser` and `ReportsDir` in this file have no effect on them.

Available settings: `BaseUrl`, `Browser`, `Headless`, `TimeoutSeconds`, `SeleniumHub`, `ReportsDir`.

Headless defaults to `false`. Docker Compose sets it via the `HEADLESS` environment variable — `false` locally (browser visible via VNC), `true` in CI.

**Example suite**

The `Features/` folder contains 52 example tests covering authentication, form controls, dynamic content, window management, dialogs, data display, file handling, and more. These serve as reference implementations for the patterns described above.

**Dev environment**

`.devcontainer/` provides a VS Code dev container with Chrome, Make, and Docker-in-Docker pre-installed — clone and open in a container to get started immediately.

**CI**

GitHub Actions runs on every push and pull request:

- **Push** — smoke tests only (`TestCategory=Smoke`) against Chrome. Fast feedback on every commit.
- **Pull request** — full regression suite against Chrome, Firefox, and Edge. Required to pass before merging.

Both jobs upload an ExtentReports HTML artifact and publish results to the GitHub checks panel via `dorny/test-reporter`.

A C#/.NET 8.0 Selenium UI automation framework built around the Page Object Model pattern. Designed to be maintainable, parallel-safe, and easy to extend.

**What you get out of the box**

- Page Object Model with an optional workflow layer for multi-step flows
- Per-test isolation via a DI container — no shared state between parallel tests
- Parallel execution (4 workers) backed by Selenium Grid with matching session capacity
- Layered configuration: defaults → local overrides → environment variables
- HTML reports with automatic screenshot capture on failure (ExtentReports)
- Multi-browser support: Chrome, Firefox, Edge — locally or via Docker
- VNC access to watch tests run live in Docker
- Dev container for zero-setup onboarding
- GitHub Actions CI with report upload

**Architecture**

```
Core/
├── BasePage.cs              # Base for all page objects: driver, wait, navigation
├── BaseWorkflow.cs          # Base for workflows: NavigateHome() helper
├── BaseTest.cs              # MSTest lifecycle: driver setup, teardown, NavigateHome()
├── TestExecutionContext.cs  # Per-test DI container: pages, workflows, data store
├── ReportManager.cs         # Thread-safe ExtentReports wrapper
├── AssemblySetup.cs         # Report init/flush + parallel execution config
└── HomePage.cs              # Shared navigation hub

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
public class DropdownTests : BaseTest
{
    [TestMethod]
    public void SelectingOptionUpdatesSelectedValue()
    {
        var page = NavigateHome().ClickDropdownLink();

        page.SelectByText("Option 1");

        Assert.AreEqual("Option 1", page.GetSelectedOption());
    }
}
```

For multi-step flows, create a workflow:

```csharp
[TestClass]
public class LoginTests : BaseTest
{
    [TestMethod]
    public void LoginViaFormAuthentication()
    {
        var page = Context.GetWorkflow<AuthWorkflow>().Login("tomsmith", "SuperSecretPassword!");

        Assert.IsTrue(page.IsLogoutButtonVisible());
    }
}
```

**Running tests**

Local (requires local browser drivers):

    make test                                        # Chrome
    make test BROWSERS="chrome firefox edge"         # All browsers
    make test FILTER="Name=MyTest"                   # Single test
    make test FILTER="ClassName~MyTests"             # All tests in a class

Docker:

    make test-docker                                 # Chrome
    make test-docker BROWSERS="chrome firefox edge"  # All browsers
    make test-docker FILTER="Name=MyTest"            # Single test

Report available at `reports/index.html` after the run. VNC ports for live observation (no password):

    Chrome:  localhost:5901
    Firefox: localhost:5902
    Edge:    localhost:5903

**Configuration**

Settings resolve in priority order: environment variables → `appsettings.local.json` → `appsettings.json`.

To override locally, create `appsettings.local.json` (gitignored):

```json
{
  "Browser": "firefox",
  "BaseUrl": "https://your-app.com"
}
```

Available settings: `BaseUrl`, `Browser`, `Headless`, `TimeoutSeconds`, `SeleniumHub`, `ReportsDir`.

Headless defaults to `false`. Docker Compose sets it via the `HEADLESS` environment variable — `false` locally (browser visible via VNC), `true` in CI.

**Example suite**

The `Features/` folder contains 52 example tests covering authentication, form controls, dynamic content, window management, dialogs, data display, file handling, and more. These serve as reference implementations for the patterns described above.

**Dev environment**

`.devcontainer/` provides a VS Code dev container with Chrome, Make, and Docker-in-Docker pre-installed — clone and open in a container to get started immediately.

**CI**

GitHub Actions runs `make test-docker BROWSERS="chrome firefox edge"` on every push and uploads the ExtentReports HTML as a build artifact.

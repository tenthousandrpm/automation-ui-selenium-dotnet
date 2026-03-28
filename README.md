A C#/.NET 8.0 Selenium UI automation framework using the Page Object Model pattern with MSTest. Supports Chrome, Firefox, and Edge — locally or via Docker.

**Features**

- Page Object Model pattern with workflow layer
- Multi-browser support: Chrome, Firefox, Edge
- Local and Docker execution via `make`
- Layered config: `appsettings.json` → `appsettings.local.json` → env vars
- HTML test reports with automatic screenshot capture on failure (ExtentReports)
- Selenium Grid via Docker Compose with parallel session support
- Parallel test execution via MSTest (4 workers, method-level)
- VNC support for live browser observation
- Dev container for zero-setup onboarding
- GitHub Actions CI
- Per-test context with dependency injection (TestExecutionContext)

**Structure**

```
src/AutomationUISelenium/
├── Config/
│   ├── Settings.cs           # Static config accessor (appsettings.json → appsettings.local.json → env vars)
│   └── TestSettings.cs       # Typed config POCO (BaseUrl, Browser, Headless, TimeoutSeconds, SeleniumHub, ReportsDir)
├── Pages/
│   ├── BasePage.cs           # Abstract base: IWebDriver, WebDriverWait, NavigateTo, Title
│   ├── HomePage.cs           # the-internet.herokuapp.com homepage
│   ├── LoginPage.cs           # Form Authentication page (login form interactions)
│   ├── StatusCodesPage.cs     # Status codes listing page (links to individual codes)
│   ├── StatusCodePage.cs      # Individual status code result page
│   ├── DropdownPage.cs        # Dropdown page (select element interactions)
│   ├── CheckboxesPage.cs      # Checkboxes page (toggle and state verification)
│   ├── KeyPressesPage.cs      # Key Presses page (keyboard input and result detection)
│   ├── BrokenImagesPage.cs    # Broken Images page (naturalWidth JS check per image)
│   ├── HoversPage.cs               # Hovers page (Actions-based hover, caption reveal)
│   ├── ChallengingDomPage.cs       # Challenging DOM page (class-based locators, table assertions)
│   ├── HorizontalSliderPage.cs     # Horizontal Slider page (keyboard-based slider control)
│   ├── ContextMenuPage.cs          # Context Menu page (right-click, alert handling)
│   ├── SortableDataTablesPage.cs   # Sortable Data Tables page (header/row lookup by column)
│   ├── NotificationMessagesPage.cs # Notification Messages page (flash message text)
│   ├── AddRemoveElementsPage.cs    # Add/Remove Elements page (dynamic element count)
│   ├── FileUploadPage.cs           # File Upload page (input type=file via SendKeys)
│   ├── NestedFramesPage.cs         # Nested Frames page (frame chain switching, body text)
│   ├── MultipleWindowsPage.cs      # Multiple Windows page (window handle switching)
│   ├── JavaScriptAlertsPage.cs     # JavaScript Alerts page (alert, confirm accept/dismiss, prompt)
│   ├── DynamicLoadingPage.cs       # Dynamic Loading page (Start button, finish text visibility wait)
│   └── DynamicControlsPage.cs     # Dynamic Controls page (checkbox remove/add, input enable/disable)
├── Workflows/
│   ├── BaseWorkflow.cs            # Abstract base: holds IWebDriver, inherited by all workflows
│   ├── AuthWorkflow.cs            # Login flow: home → form authentication → secure area
│   ├── StatusCodeWorkflow.cs      # Status code flow: home → status codes → specific code
│   ├── DropdownWorkflow.cs        # Dropdown flow: home → dropdown page
│   ├── CheckboxesWorkflow.cs      # Checkboxes flow: home → checkboxes page
│   ├── KeyPressesWorkflow.cs      # Key Presses flow: home → key presses page
│   ├── BrokenImagesWorkflow.cs    # Broken Images flow: home → broken images page
│   ├── HoversWorkflow.cs               # Hovers flow: home → hovers page
│   ├── ChallengingDomWorkflow.cs       # Challenging DOM flow: home → challenging dom page
│   ├── HorizontalSliderWorkflow.cs     # Horizontal Slider flow: home → slider page
│   ├── ContextMenuWorkflow.cs          # Context Menu flow: home → context menu page
│   ├── SortableDataTablesWorkflow.cs   # Sortable Data Tables flow: home → tables page
│   ├── NotificationMessagesWorkflow.cs # Notification Messages flow: home → notifications page
│   ├── AddRemoveElementsWorkflow.cs    # Add/Remove Elements flow: home → add/remove page
│   ├── FileUploadWorkflow.cs           # File Upload flow: home → file upload page
│   ├── NestedFramesWorkflow.cs         # Nested Frames flow: home → nested frames page
│   ├── MultipleWindowsWorkflow.cs      # Multiple Windows flow: home → multiple windows page
│   ├── JavaScriptAlertsWorkflow.cs     # JavaScript Alerts flow: home → JS alerts page
│   ├── DynamicLoadingWorkflow.cs       # Dynamic Loading flow: direct navigation to example 1 or 2
│   └── DynamicControlsWorkflow.cs     # Dynamic Controls flow: home → dynamic controls page
├── Tests/
│   ├── AssemblySetup.cs          # Initializes and flushes the ExtentReports instance once per run
│   ├── BaseTest.cs               # Setup/teardown: creates WebDriver, logs pass/fail, captures screenshot on failure
│   ├── BrokenImagesTests.cs      # Validates broken and valid image detection via JS naturalWidth
│   ├── ChallengingDomTests.cs    # Buttons by class, table headers, row action links
│   ├── CheckboxesTests.cs        # Data-driven toggle and state verification (checkboxes 1 and 2)
│   ├── DropdownTests.cs          # Data-driven dropdown selection tests (Option 1, 2, 3)
│   ├── HoversTests.cs            # Data-driven hover reveal tests (users 1, 2, 3)
│   ├── KeyPressesTests.cs        # Data-driven keyboard input and result detection (a, b, c)
│   ├── HorizontalSliderTests.cs  # Data-driven slider value tests (0.5, 2.0, 5.0)
│   ├── ContextMenuTests.cs       # Right-click context menu and alert text verification
│   ├── SortableDataTablesTests.cs # Table row lookup and column value verification
│   ├── NotificationMessagesTests.cs # Flash message content verification
│   ├── AddRemoveElementsTests.cs    # Data-driven add/remove element count tests (1, 3, 5)
│   ├── FileUploadTests.cs           # Uploads a temp file and verifies filename in confirmation
│   ├── NestedFramesTests.cs         # Data-driven frame switching and body text assertions
│   ├── MultipleWindowsTests.cs      # Opens new window, validates content, closes and switches back
│   ├── JavaScriptAlertsTests.cs     # Alert accept, confirm accept/dismiss, prompt input and result messages
│   ├── DynamicLoadingTests.cs       # Hidden element visibility (example 1) and rendered content (example 2)
│   ├── DynamicControlsTests.cs      # Checkbox remove/re-add and input enable/disable state transitions
│   ├── LoginTests.cs                # Login via Form Authentication test
│   ├── ReportManager.cs          # Static holder for ExtentReports instance and ThreadLocal test nodes
│   ├── StatusCodeTests.cs        # Data-driven status code navigation tests (200, 301, 404, 500)
│   └── TestExecutionContext.cs   # Per-test context: driver, page/workflow factories, data store
├── appsettings.json          # Default config values (committed)
└── appsettings.local.json    # Personal overrides (gitignored)
```

**Key Patterns**

1. Page Object Model — Each page is a class. BasePage.cs holds the IWebDriver instance, WebDriverWait, and NavigateTo. Page classes encapsulate interactions so tests stay clean. Page methods that cause navigation return the next page object.

2. Workflow layer — Workflows sit above pages and encapsulate multi-step user flows (e.g. navigating to the login page, entering credentials, submitting the form). Tests call a single workflow method instead of orchestrating page objects directly, keeping test methods short and readable. Instantiate via Context.GetWorkflow<T>().

3. Configuration management — Settings are loaded in priority order:

    · appsettings.json (defaults, committed to repo)

    · appsettings.local.json (personal overrides, gitignored)

    · Environment variables (highest priority, used by CI/Docker)

4. BaseTest handles driver lifecycle — BaseTest.cs reads Browser and SeleniumHub from config:

    · Browser selects chrome, firefox, or edge

    · If SeleniumHub is set → uses RemoteWebDriver (Docker/Selenium Grid)

    · If not set → uses local driver

    · Headless mode is controlled by the Headless config value (default: false)

5. TestExecutionContext — Created per test by BaseTest, giving each test its own isolated context. Provides:

    · Context.GetPage<T>()         # Instantiate a page object
    · Context.GetWorkflow<T>()     # Instantiate a workflow
    · Context.Data["key"]          # Pass data between steps within a test
    · Context.Report               # Log to the ExtentReports test node

    Pages and workflows are resolved via a DI container (Microsoft.Extensions.DependencyInjection) scoped to the test. Adding a new shared dependency (e.g. a logger) means registering it once in TestExecutionContext — all pages and workflows that declare it in their constructor receive it automatically.

6. ExtentReports — After each test, BaseTest logs the outcome to an HTML report via ReportManager. On failure, a base64 screenshot is automatically embedded. The report path is controlled by the ReportsDir config value.

7. Parallel execution — MSTest runs 4 test workers simultaneously (configured in AssemblySetup.cs). Each test gets its own isolated driver via TestExecutionContext so there is no shared state between parallel tests. Browser containers are configured with SE_NODE_MAX_SESSIONS=4 to accept 4 concurrent sessions. To scale further, increase both values together.

8. Docker Compose orchestration — docker-compose.yml runs browser containers (Chrome, Firefox, Edge) and a tests container that connects via SELENIUMHUB.

**Execution**

Local (requires local browser drivers)

    · make test                                          # Chrome only
    · make test BROWSERS="chrome firefox edge"           # All browsers
    · make test FILTER="Name=MyTest"                     # Single test
    · make test FILTER="ClassName~MyTests"               # All tests in a class

Docker

    · make test-docker                                   # Chrome only
    · make test-docker BROWSERS="chrome firefox edge"    # All browsers
    · make test-docker FILTER="Name=MyTest"              # Single test
    · make test-docker FILTER="ClassName~MyTests"        # All tests in a class

Spins up the browser container, runs the tests, then tears it down. Report available at reports/index.html after the run.

VNC ports to watch the browser live (no password required):

    · Chrome:  localhost:5901
    · Firefox: localhost:5902
    · Edge:    localhost:5903

**Configuration**

Settings are applied in priority order — environment variables win over appsettings.local.json, which wins over appsettings.json.

appsettings.json holds the defaults for all runs. To override locally, create appsettings.local.json (gitignored):

    {
      "Browser": "firefox"
    }

Individual settings can also be overridden via environment variables (e.g. BROWSER=edge).

Headless mode defaults to false (browser visible). Docker Compose overrides this via the HEADLESS environment variable — false locally so the browser is visible via VNC, and true in CI.

**Dev Environment**

.devcontainer/ provides a VS Code dev container with Chrome, Make, and Docker-in-Docker pre-installed.

**CI**

GitHub Actions runs `make test-docker BROWSERS="chrome firefox edge"` on every push and uploads the ExtentReports HTML as a build artifact.

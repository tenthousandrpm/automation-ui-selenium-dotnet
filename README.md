A C#/.NET 8.0 Selenium UI automation framework using the Page Object Model pattern with MSTest.

**Structure**

```
src/AutomationUISelenium/
├── Config/
│   ├── Settings.cs           # Static config accessor (appsettings.json → appsettings.local.json → env vars)
│   └── TestSettings.cs       # Typed config POCO (BaseUrl, Headless, TimeoutSeconds, SeleniumHub, ReportsDir)
├── Pages/
│   ├── BasePage.cs           # Abstract base: IWebDriver, WebDriverWait, NavigateTo, Title
│   ├── HomePage.cs           # the-internet.herokuapp.com homepage
│   └── LoginPage.cs          # Form Authentication page (login form interactions)
├── Tests/
│   ├── AssemblySetup.cs      # Initializes and flushes the ExtentReports instance once per run
│   ├── BaseTest.cs           # Setup/teardown: creates WebDriver, logs pass/fail, captures screenshot on failure
│   ├── LoginTests.cs         # Login via Form Authentication test
│   └── ReportManager.cs      # Static holder for ExtentReports instance and ThreadLocal test nodes
├── appsettings.json          # Default config values (committed)
└── appsettings.local.json    # Personal overrides (gitignored)
```

**Key Patterns**

1. Page Object Model — Each page is a class. BasePage.cs holds the IWebDriver instance, WebDriverWait, and NavigateTo. Page classes encapsulate interactions so tests stay clean. Page methods that cause navigation return the next page object.

2. Configuration management — Settings are loaded in priority order:

    · appsettings.json (defaults, committed to repo)

    · appsettings.local.json (personal overrides, gitignored)

    · Environment variables (highest priority, used by CI/Docker)

4. BaseTest handles driver lifecycle — BaseTest.cs reads SeleniumHub from config:

    · If set → uses RemoteWebDriver (Docker/Selenium Grid)

    · If not set → uses local ChromeDriver

    · Headless mode is controlled by the Headless config value (default: true)

   Chrome options --no-sandbox and --disable-dev-shm-usage are applied for container compatibility.

5. ExtentReports — After each test, BaseTest logs the outcome to an HTML report via ReportManager. On failure, a base64 screenshot is automatically embedded. The report path is controlled by the ReportsDir config value.

6. Docker Compose orchestration — docker-compose.yml runs two services:

    · chrome: selenium/standalone-chrome on port 4445 (+ VNC on 5901 for visual debugging)

    · tests: builds from Dockerfile, sets SELENIUMHUB=http://chrome:4444/wd/hub, runs dotnet test

**Execution**

Docker (full run)

    · docker compose up --build

Report available at reports/index.html after the run.

VS Code (two terminals)

    · Terminal 1:  docker compose up chrome

    · Terminal 2:  dotnet test src/AutomationUISelenium/AutomationUISelenium.csproj

VNC on port 5901 lets you watch the Chrome browser during runs.

**Configuration**

To override settings locally, create appsettings.local.json (gitignored):

    {
      "Headless": false,
      "SeleniumHub": "http://localhost:4445/wd/hub"
    }

Individual settings can also be overridden via environment variables (e.g. HEADLESS=false).

**Dev Environment**

.devcontainer/ provides a VS Code dev container with Chrome and Docker-in-Docker pre-installed.

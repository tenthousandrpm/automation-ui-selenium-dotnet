automation-ui-selenium-dotnet
A C#/.NET 8.0 Selenium UI automation framework using the Page Object Model pattern with MSTest.

**Structure**

src/AutomationUISelenium/
├── Pages/
│   ├── BasePage.cs       # Abstract base with IWebDriver + WebDriverWait (10s timeout)
│   └── ExamplePage.cs    # Concrete page object (NavigateTo, etc.)
└── Tests/
    ├── AssemblySetup.cs # Initializes and flushes the ExtentReports instance once per run
    ├── BaseTest.cs        # Setup/teardown: Setup/teardown: creates WebDriver, logs pass/fail, captures screenshot on failure
    ├── ExampleTests.cs    # Concrete tests extending BaseTest
    └── ReportManager.cs # Static holder for ExtentReports instance and ThreadLocal test nodes

**Key Patterns**

1. Page Object Model — Each page is a class. BasePage.cs holds the IWebDriver instance and WebDriverWait. Page classes encapsulate interactions so tests stay clean.

2. BaseTest handles driver lifecycle — BaseTest.cs reads the SELENIUM_HUB env var:

    · If set → uses RemoteWebDriver (Docker/Selenium Grid)
    · If not set → uses local ChromeDriver
Chrome options --no-sandbox and --disable-dev-shm-usage are applied for container compatibility.

3. ExtentReports — After each test, BaseTest logs the outcome to an HTML report via ReportManager. On failure, a base64 screenshot is automatically embedded. The report path is controlled by the REPORTS_DIR env var, defaulting to the binary folder when running locally.

4. Docker Compose orchestration — docker-compose.yml runs two services:

    · chrome: selenium/standalone-chrome-debug on port 4445 (+ VNC on 5901 for visual debugging)
    · tests: builds from Dockerfile, sets SELENIUM_HUB=http://chrome:4444/wd/hub, runs dotnet test

**Execution**

Local
    dotnet test src/AutomationUISelenium/

Docker
    docker-compose up

Report available at reports/index.html after the run.
VNC on port 5901 lets you watch the Chrome browser during Docker runs.

**Dev Environment**

.devcontainer/ provides a VS Code dev container with Chrome pre-installed, so you can run tests locally inside the container too — no local Chrome needed.

VNC on port 5901 lets you watch the Chrome browser during Docker runs.

**Dev Environment**

.devcontainer/ provides a VS Code dev container with Chrome pre-installed, so you can run tests locally inside the container too — no local Chrome needed.

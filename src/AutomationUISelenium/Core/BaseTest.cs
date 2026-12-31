using System;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Model;
using AutomationUISelenium.Config;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Remote;

namespace AutomationUISelenium.Core;

public abstract class BaseTest
{
    protected TestExecutionContext Context = null!;

    public TestContext TestContext { get; set; } = null!;

    [TestInitialize]
    public void SetUp()
    {
        ReportManager.CreateTest(TestContext.TestName);
        Context = new TestExecutionContext(TestContext.TestName, CreateDriver(), ReportManager.CurrentTest);
    }

    private IWebDriver CreateDriver()
    {
        var browser = Settings.Current.Browser.ToLowerInvariant();
        var hub = Settings.Current.SeleniumHub;

        if (hub is null)
        {
            return browser switch
            {
                "firefox" => new FirefoxDriver(BuildFirefoxOptions()),
                "edge"    => new EdgeDriver(BuildEdgeOptions()),
                _         => new ChromeDriver(BuildChromeOptions()),
            };
        }

        var remoteDriver = browser switch
        {
            "firefox" => new RemoteWebDriver(new Uri(hub), BuildFirefoxOptions()),
            "edge"    => new RemoteWebDriver(new Uri(hub), BuildEdgeOptions()),
            _         => new RemoteWebDriver(new Uri(hub), BuildChromeOptions()),
        };
        remoteDriver.FileDetector = new LocalFileDetector();
        return remoteDriver;
    }

    private ChromeOptions BuildChromeOptions()
    {
        var options = new ChromeOptions();
        if (Settings.Current.Headless)
            options.AddArgument("--headless");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");
        return options;
    }

    private FirefoxOptions BuildFirefoxOptions()
    {
        var options = new FirefoxOptions();
        if (Settings.Current.Headless)
            options.AddArgument("--headless");
        return options;
    }

    private EdgeOptions BuildEdgeOptions()
    {
        var options = new EdgeOptions();
        if (Settings.Current.Headless)
            options.AddArgument("--headless");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");
        return options;
    }

    [TestCleanup]
    public void TearDown()
    {
        var test = ReportManager.CurrentTest;

        if (TestContext.CurrentTestOutcome == UnitTestOutcome.Failed)
        {
            if (Context.Driver is ITakesScreenshot screenshotter)
            {
                var base64 = screenshotter.GetScreenshot().AsBase64EncodedString;
                test.Fail("Test failed",
                    MediaEntityBuilder.CreateScreenCaptureFromBase64String(base64).Build());
            }
            else
            {
                test.Fail(TestContext.TestName);
            }
        }
        else
        {
            test.Pass(TestContext.TestName);
        }

        Context.Dispose();
    }
}

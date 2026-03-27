using System;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Model;
using AutomationUISelenium.Config;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;

namespace AutomationUISelenium.Tests;

public abstract class BaseTest
{
    protected TestExecutionContext Context = null!;

    public TestContext TestContext { get; set; } = null!;

    [TestInitialize]
    public void SetUp()
    {
        ReportManager.CreateTest(TestContext.TestName);
        Context = new TestExecutionContext(TestContext.TestName, CreateDriver());
    }

    private IWebDriver CreateDriver()
    {
        var browser = Settings.Current.Browser.ToLowerInvariant();
        var hub = Settings.Current.SeleniumHub;

        return browser switch
        {
            "firefox" => hub is not null
                ? new OpenQA.Selenium.Remote.RemoteWebDriver(new Uri(hub), BuildFirefoxOptions())
                : new FirefoxDriver(BuildFirefoxOptions()),
            "edge" => hub is not null
                ? new OpenQA.Selenium.Remote.RemoteWebDriver(new Uri(hub), BuildEdgeOptions())
                : new EdgeDriver(BuildEdgeOptions()),
            _ => hub is not null
                ? new OpenQA.Selenium.Remote.RemoteWebDriver(new Uri(hub), BuildChromeOptions())
                : new ChromeDriver(BuildChromeOptions()),
        };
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

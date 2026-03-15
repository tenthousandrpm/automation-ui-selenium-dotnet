using System;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace AutomationUISelenium.Tests;

public abstract class BaseTest
{
    protected IWebDriver Driver = null!;

    public TestContext TestContext { get; set; } = null!;

    [TestInitialize]
    public void SetUp()
    {
        ReportManager.CreateTest(TestContext.TestName);

        var options = new ChromeOptions();
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");

        var seleniumHub = Environment.GetEnvironmentVariable("SELENIUM_HUB");
        Driver = seleniumHub is not null
            ? new OpenQA.Selenium.Remote.RemoteWebDriver(new Uri(seleniumHub), options)
            : new ChromeDriver(options);
    }

    [TestCleanup]
    public void TearDown()
    {
        var test = ReportManager.CurrentTest;

        if (TestContext.CurrentTestOutcome == UnitTestOutcome.Failed)
        {
            if (Driver is ITakesScreenshot screenshotter)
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

        Driver.Quit();
    }
}

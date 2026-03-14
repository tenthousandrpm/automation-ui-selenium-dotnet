using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace AutomationUISelenium.Tests;

public abstract class BaseTest
{
    protected IWebDriver Driver = null!;

    [TestInitialize]
    public void SetUp()
    {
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
        Driver.Quit();
    }
}

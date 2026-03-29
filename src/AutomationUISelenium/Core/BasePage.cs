using System;
using AutomationUISelenium.Config;
using Microsoft.Extensions.Logging;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AutomationUISelenium.Core;

public abstract class BasePage
{
    protected readonly IWebDriver Driver;
    protected readonly WebDriverWait Wait;
    protected readonly ILogger Logger;

    protected BasePage(IWebDriver driver)
    {
        Driver = driver;
        Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(Settings.Current.TimeoutSeconds));
        Logger = AppLoggerFactory.CreateLogger(GetType().Name);
    }

    public void NavigateTo(string url) => Driver.Navigate().GoToUrl(url);

    public string Title => Driver.Title;
}

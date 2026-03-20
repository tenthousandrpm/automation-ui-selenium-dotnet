using System;
using AutomationUISelenium.Config;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AutomationUISelenium.Pages;

public abstract class BasePage
{
    protected readonly IWebDriver Driver;
    protected readonly WebDriverWait Wait;

    protected BasePage(IWebDriver driver)
    {
        Driver = driver;
        Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(Settings.Current.TimeoutSeconds));
    }

    public void NavigateTo(string url) => Driver.Navigate().GoToUrl(url);

    public string Title => Driver.Title;
}

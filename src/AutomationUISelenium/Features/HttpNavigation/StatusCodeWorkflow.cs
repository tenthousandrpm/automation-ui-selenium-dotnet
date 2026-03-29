using AutomationUISelenium.Config;
using AutomationUISelenium.Core;
using AutomationUISelenium.Features;
using OpenQA.Selenium;

namespace AutomationUISelenium.Features.HttpNavigation;

public class StatusCodeWorkflow : BaseWorkflow
{
    public StatusCodeWorkflow(IWebDriver driver) : base(driver) { }

    public StatusCodePage NavigateTo(int code)
    {
        Logger.LogInformation("Navigating to status code page {Code}", code);
        var homePage = new HomePage(Driver);
        homePage.NavigateTo(Settings.Current.BaseUrl);
        return homePage.ClickStatusCodesLink().ClickStatusCode(code);
    }
}

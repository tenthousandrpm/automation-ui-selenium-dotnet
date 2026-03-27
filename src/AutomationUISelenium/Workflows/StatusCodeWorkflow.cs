using AutomationUISelenium.Config;
using AutomationUISelenium.Pages;
using OpenQA.Selenium;

namespace AutomationUISelenium.Workflows;

public class StatusCodeWorkflow : BaseWorkflow
{
    public StatusCodeWorkflow(IWebDriver driver) : base(driver) { }

    public StatusCodePage NavigateTo(int code)
    {
        var homePage = new HomePage(Driver);
        homePage.NavigateTo(Settings.Current.BaseUrl);
        return homePage.ClickStatusCodesLink().ClickStatusCode(code);
    }
}

using AutomationUISelenium.Config;
using AutomationUISelenium.Pages;
using OpenQA.Selenium;

namespace AutomationUISelenium.Workflows;

public class JavaScriptAlertsWorkflow : BaseWorkflow
{
    public JavaScriptAlertsWorkflow(IWebDriver driver) : base(driver) { }

    public JavaScriptAlertsPage NavigateTo()
    {
        var homePage = new HomePage(Driver);
        homePage.NavigateTo(Settings.Current.BaseUrl);
        return homePage.ClickJavaScriptAlertsLink();
    }
}

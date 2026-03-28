using AutomationUISelenium.Config;
using AutomationUISelenium.Pages;
using OpenQA.Selenium;

namespace AutomationUISelenium.Workflows;

public class NestedFramesWorkflow : BaseWorkflow
{
    public NestedFramesWorkflow(IWebDriver driver) : base(driver) { }

    public NestedFramesPage NavigateTo()
    {
        var homePage = new HomePage(Driver);
        homePage.NavigateTo(Settings.Current.BaseUrl);
        return homePage.ClickNestedFramesLink();
    }
}

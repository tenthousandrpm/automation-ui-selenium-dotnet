using AutomationUISelenium.Config;
using AutomationUISelenium.Pages;
using OpenQA.Selenium;

namespace AutomationUISelenium.Workflows;

public class DynamicControlsWorkflow : BaseWorkflow
{
    public DynamicControlsWorkflow(IWebDriver driver) : base(driver) { }

    public DynamicControlsPage NavigateTo()
    {
        var homePage = new HomePage(Driver);
        homePage.NavigateTo(Settings.Current.BaseUrl);
        return homePage.ClickDynamicControlsLink();
    }
}

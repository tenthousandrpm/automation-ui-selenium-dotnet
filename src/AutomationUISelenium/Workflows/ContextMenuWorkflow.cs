using AutomationUISelenium.Config;
using AutomationUISelenium.Pages;
using OpenQA.Selenium;

namespace AutomationUISelenium.Workflows;

public class ContextMenuWorkflow : BaseWorkflow
{
    public ContextMenuWorkflow(IWebDriver driver) : base(driver) { }

    public ContextMenuPage NavigateTo()
    {
        var homePage = new HomePage(Driver);
        homePage.NavigateTo(Settings.Current.BaseUrl);
        return homePage.ClickContextMenuLink();
    }
}

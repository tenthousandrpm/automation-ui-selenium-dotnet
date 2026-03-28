using AutomationUISelenium.Config;
using AutomationUISelenium.Pages;
using OpenQA.Selenium;

namespace AutomationUISelenium.Workflows;

public class MultipleWindowsWorkflow : BaseWorkflow
{
    public MultipleWindowsWorkflow(IWebDriver driver) : base(driver) { }

    public MultipleWindowsPage NavigateTo()
    {
        var homePage = new HomePage(Driver);
        homePage.NavigateTo(Settings.Current.BaseUrl);
        return homePage.ClickMultipleWindowsLink();
    }
}

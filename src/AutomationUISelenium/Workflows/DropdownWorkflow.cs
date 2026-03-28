using AutomationUISelenium.Config;
using AutomationUISelenium.Pages;
using OpenQA.Selenium;

namespace AutomationUISelenium.Workflows;

public class DropdownWorkflow : BaseWorkflow
{
    public DropdownWorkflow(IWebDriver driver) : base(driver) { }

    public DropdownPage NavigateTo()
    {
        var homePage = new HomePage(Driver);
        homePage.NavigateTo(Settings.Current.BaseUrl);
        return homePage.ClickDropdownLink();
    }
}

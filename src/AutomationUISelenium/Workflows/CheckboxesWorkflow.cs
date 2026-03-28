using AutomationUISelenium.Config;
using AutomationUISelenium.Pages;
using OpenQA.Selenium;

namespace AutomationUISelenium.Workflows;

public class CheckboxesWorkflow : BaseWorkflow
{
    public CheckboxesWorkflow(IWebDriver driver) : base(driver) { }

    public CheckboxesPage NavigateTo()
    {
        var homePage = new HomePage(Driver);
        homePage.NavigateTo(Settings.Current.BaseUrl);
        return homePage.ClickCheckboxesLink();
    }
}

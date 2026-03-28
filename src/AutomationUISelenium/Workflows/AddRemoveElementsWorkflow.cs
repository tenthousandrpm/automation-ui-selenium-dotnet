using AutomationUISelenium.Config;
using AutomationUISelenium.Pages;
using OpenQA.Selenium;

namespace AutomationUISelenium.Workflows;

public class AddRemoveElementsWorkflow : BaseWorkflow
{
    public AddRemoveElementsWorkflow(IWebDriver driver) : base(driver) { }

    public AddRemoveElementsPage NavigateTo()
    {
        var homePage = new HomePage(Driver);
        homePage.NavigateTo(Settings.Current.BaseUrl);
        return homePage.ClickAddRemoveElementsLink();
    }
}

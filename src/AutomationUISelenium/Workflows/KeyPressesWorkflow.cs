using AutomationUISelenium.Config;
using AutomationUISelenium.Pages;
using OpenQA.Selenium;

namespace AutomationUISelenium.Workflows;

public class KeyPressesWorkflow : BaseWorkflow
{
    public KeyPressesWorkflow(IWebDriver driver) : base(driver) { }

    public KeyPressesPage NavigateTo()
    {
        var homePage = new HomePage(Driver);
        homePage.NavigateTo(Settings.Current.BaseUrl);
        return homePage.ClickKeyPressesLink();
    }
}

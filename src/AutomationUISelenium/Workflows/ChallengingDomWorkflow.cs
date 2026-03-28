using AutomationUISelenium.Config;
using AutomationUISelenium.Pages;
using OpenQA.Selenium;

namespace AutomationUISelenium.Workflows;

public class ChallengingDomWorkflow : BaseWorkflow
{
    public ChallengingDomWorkflow(IWebDriver driver) : base(driver) { }

    public ChallengingDomPage NavigateTo()
    {
        var homePage = new HomePage(Driver);
        homePage.NavigateTo(Settings.Current.BaseUrl);
        return homePage.ClickChallengingDomLink();
    }
}

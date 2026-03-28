using AutomationUISelenium.Config;
using AutomationUISelenium.Pages;
using OpenQA.Selenium;

namespace AutomationUISelenium.Workflows;

public class BrokenImagesWorkflow : BaseWorkflow
{
    public BrokenImagesWorkflow(IWebDriver driver) : base(driver) { }

    public BrokenImagesPage NavigateTo()
    {
        var homePage = new HomePage(Driver);
        homePage.NavigateTo(Settings.Current.BaseUrl);
        return homePage.ClickBrokenImagesLink();
    }
}

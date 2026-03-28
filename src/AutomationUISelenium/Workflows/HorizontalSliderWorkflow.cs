using AutomationUISelenium.Config;
using AutomationUISelenium.Pages;
using OpenQA.Selenium;

namespace AutomationUISelenium.Workflows;

public class HorizontalSliderWorkflow : BaseWorkflow
{
    public HorizontalSliderWorkflow(IWebDriver driver) : base(driver) { }

    public HorizontalSliderPage NavigateTo()
    {
        var homePage = new HomePage(Driver);
        homePage.NavigateTo(Settings.Current.BaseUrl);
        return homePage.ClickHorizontalSliderLink();
    }
}

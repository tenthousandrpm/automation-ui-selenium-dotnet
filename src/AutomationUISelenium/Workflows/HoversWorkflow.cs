using AutomationUISelenium.Config;
using AutomationUISelenium.Pages;
using OpenQA.Selenium;

namespace AutomationUISelenium.Workflows;

public class HoversWorkflow : BaseWorkflow
{
    public HoversWorkflow(IWebDriver driver) : base(driver) { }

    public HoversPage NavigateTo()
    {
        var homePage = new HomePage(Driver);
        homePage.NavigateTo(Settings.Current.BaseUrl);
        return homePage.ClickHoversLink();
    }
}

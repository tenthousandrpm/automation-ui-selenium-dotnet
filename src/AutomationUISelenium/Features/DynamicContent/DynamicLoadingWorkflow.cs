using AutomationUISelenium.Config;
using AutomationUISelenium.Core;
using OpenQA.Selenium;

namespace AutomationUISelenium.Features.DynamicContent;

public class DynamicLoadingWorkflow : BaseWorkflow
{
    public DynamicLoadingWorkflow(IWebDriver driver) : base(driver) { }

    public DynamicLoadingPage NavigateTo(int example)
    {
        Logger.LogInformation("Navigating to dynamic loading example {Example}", example);
        Driver.Navigate().GoToUrl($"{Settings.Current.BaseUrl}/dynamic_loading/{example}");
        return new DynamicLoadingPage(Driver);
    }
}

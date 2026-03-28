using AutomationUISelenium.Config;
using AutomationUISelenium.Pages;
using OpenQA.Selenium;

namespace AutomationUISelenium.Workflows;

public class DynamicLoadingWorkflow : BaseWorkflow
{
    public DynamicLoadingWorkflow(IWebDriver driver) : base(driver) { }

    public DynamicLoadingPage NavigateToExample1()
    {
        Driver.Navigate().GoToUrl($"{Settings.Current.BaseUrl}/dynamic_loading/1");
        return new DynamicLoadingPage(Driver);
    }

    public DynamicLoadingPage NavigateToExample2()
    {
        Driver.Navigate().GoToUrl($"{Settings.Current.BaseUrl}/dynamic_loading/2");
        return new DynamicLoadingPage(Driver);
    }
}

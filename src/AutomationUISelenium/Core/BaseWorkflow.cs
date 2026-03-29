using OpenQA.Selenium;

namespace AutomationUISelenium.Core;

public abstract class BaseWorkflow
{
    protected IWebDriver Driver { get; }

    protected BaseWorkflow(IWebDriver driver)
    {
        Driver = driver;
    }
}

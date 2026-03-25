using OpenQA.Selenium;

namespace AutomationUISelenium.Workflows;

public abstract class BaseWorkflow
{
    protected IWebDriver Driver { get; }

    protected BaseWorkflow(IWebDriver driver)
    {
        Driver = driver;
    }
}

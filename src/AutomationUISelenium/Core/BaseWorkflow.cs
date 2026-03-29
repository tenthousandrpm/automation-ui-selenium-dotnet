using Microsoft.Extensions.Logging;
using OpenQA.Selenium;

namespace AutomationUISelenium.Core;

public abstract class BaseWorkflow
{
    protected IWebDriver Driver { get; }
    protected readonly ILogger Logger;

    protected BaseWorkflow(IWebDriver driver)
    {
        Driver = driver;
        Logger = AppLoggerFactory.CreateLogger(GetType().Name);
    }
}

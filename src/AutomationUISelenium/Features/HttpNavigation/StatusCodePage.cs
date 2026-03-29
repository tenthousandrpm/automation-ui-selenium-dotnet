using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;
using AutomationUISelenium.Core;

namespace AutomationUISelenium.Features.HttpNavigation;

public class StatusCodePage : BasePage
{
    private readonly By _message = By.CssSelector(".example p");

    public StatusCodePage(IWebDriver driver) : base(driver)
    {
        Wait.Until(ExpectedConditions.ElementIsVisible(_message));
    }

    public string GetMessage()
    {
        Logger.LogInformation("Getting status code page message");
        return Wait.Until(ExpectedConditions.ElementIsVisible(_message)).Text;
    }
}

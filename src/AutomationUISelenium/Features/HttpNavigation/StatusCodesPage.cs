using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;
using AutomationUISelenium.Core;

namespace AutomationUISelenium.Features.HttpNavigation;

public class StatusCodesPage : BasePage
{
    private readonly By _firstStatusCode = By.LinkText("200");

    public StatusCodesPage(IWebDriver driver) : base(driver)
    {
        Wait.Until(ExpectedConditions.ElementIsVisible(_firstStatusCode));
    }

    public StatusCodePage ClickStatusCode(int code)
    {
        Logger.LogInformation("Clicking status code link: {Code}", code);
        Wait.Until(ExpectedConditions.ElementToBeClickable(By.LinkText(code.ToString()))).Click();
        return new StatusCodePage(Driver);
    }
}

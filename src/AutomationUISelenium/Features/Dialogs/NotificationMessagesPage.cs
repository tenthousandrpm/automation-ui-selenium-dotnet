using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;
using AutomationUISelenium.Core;

namespace AutomationUISelenium.Features.Dialogs;

public class NotificationMessagesPage : BasePage
{
    private readonly By _clickHereLink = By.LinkText("Click here");
    private readonly By _flashMessage = By.Id("flash");

    public NotificationMessagesPage(IWebDriver driver) : base(driver)
    {
        Wait.Until(ExpectedConditions.ElementIsVisible(_clickHereLink));
    }

    public NotificationMessagesPage ClickHere()
    {
        Logger.LogInformation("Clicking 'Click here' link");
        Driver.FindElement(_clickHereLink).Click();
        return new NotificationMessagesPage(Driver);
    }

    public string GetFlashMessage()
    {
        Logger.LogInformation("Getting flash message");
        return Wait.Until(ExpectedConditions.ElementIsVisible(_flashMessage)).Text;
    }
}

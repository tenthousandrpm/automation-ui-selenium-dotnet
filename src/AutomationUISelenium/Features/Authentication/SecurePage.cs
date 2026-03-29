using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;
using AutomationUISelenium.Core;

namespace AutomationUISelenium.Features.Authentication;

public class SecurePage : BasePage
{
    private readonly By _flashMessage = By.Id("flash");
    private readonly By _logoutButton = By.LinkText("Logout");

    public SecurePage(IWebDriver driver) : base(driver)
    {
        Wait.Until(ExpectedConditions.ElementIsVisible(_logoutButton));
    }

    public string GetFlashMessage()
    {
        Logger.LogInformation("Getting flash message");
        return Wait.Until(ExpectedConditions.ElementIsVisible(_flashMessage)).Text;
    }

    public bool IsLogoutButtonVisible()
    {
        Logger.LogInformation("Checking logout button is visible");
        return Wait.Until(ExpectedConditions.ElementIsVisible(_logoutButton)) != null;
    }

    public string CurrentUrl => Driver.Url;
}

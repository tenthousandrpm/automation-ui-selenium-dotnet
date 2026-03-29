using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;
using AutomationUISelenium.Core;

namespace AutomationUISelenium.Features.Authentication;

public class LoginPage : BasePage
{
    private readonly By _usernameField = By.Id("username");
    private readonly By _passwordField = By.Id("password");
    private readonly By _loginButton = By.CssSelector("button[type='submit']");

    public LoginPage(IWebDriver driver) : base(driver) { }

    public bool IsLoginFormVisible()
    {
        Logger.LogInformation("Checking login form is visible");
        return Wait.Until(ExpectedConditions.ElementIsVisible(_usernameField)) != null;
    }

    public void EnterUsername(string username)
    {
        Logger.LogInformation("Entering username: {Username}", username);
        Wait.Until(ExpectedConditions.ElementIsVisible(_usernameField)).SendKeys(username);
    }

    public void EnterPassword(string password)
    {
        Logger.LogInformation("Entering password");
        Driver.FindElement(_passwordField).SendKeys(password);
    }

    public SecurePage ClickLogin()
    {
        Logger.LogInformation("Clicking login button");
        Driver.FindElement(_loginButton).Click();
        return new SecurePage(Driver);
    }

    public string CurrentUrl => Driver.Url;
}

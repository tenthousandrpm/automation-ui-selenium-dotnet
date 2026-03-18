using AutomationUISelenium.Config;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace AutomationUISelenium.Pages;

public class LoginPage : BasePage
{
    private readonly By _emailInput   = By.CssSelector("[data-test='email']");
    private readonly By _passwordInput = By.CssSelector("[data-test='password']");
    private readonly By _submitButton  = By.CssSelector("[data-test='login-submit']");

    public LoginPage(IWebDriver driver) : base(driver) { }

    public void NavigateTo() =>
        Driver.Navigate().GoToUrl($"{Settings.Current.BaseUrl}/auth/login");

    public void Login(string email, string password)
    {
        Wait.Until(ExpectedConditions.ElementIsVisible(_emailInput)).SendKeys(email);
        Wait.Until(ExpectedConditions.ElementIsVisible(_passwordInput)).SendKeys(password);
        Wait.Until(ExpectedConditions.ElementToBeClickable(_submitButton)).Click();
        Wait.Until(ExpectedConditions.UrlContains("/account"));
    }
}
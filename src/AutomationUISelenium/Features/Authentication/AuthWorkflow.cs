using AutomationUISelenium.Config;
using AutomationUISelenium.Core;
using AutomationUISelenium.Features;
using OpenQA.Selenium;

namespace AutomationUISelenium.Features.Authentication;

public class AuthWorkflow : BaseWorkflow
{
    public AuthWorkflow(IWebDriver driver) : base(driver) { }

    /// <summary>
    /// Navigates from the home page through to the secure area as an authenticated user.
    /// </summary>
    public SecurePage Login(string username, string password)
    {
        var homePage = new HomePage(Driver);
        homePage.NavigateTo(Settings.Current.BaseUrl);
        var loginPage = homePage.ClickFormAuthenticationLink();
        loginPage.EnterUsername(username);
        loginPage.EnterPassword(password);
        return loginPage.ClickLogin();
    }
}

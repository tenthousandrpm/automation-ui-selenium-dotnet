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
        Logger.LogInformation("Navigating to home page");
        var homePage = new HomePage(Driver);
        homePage.NavigateTo(Settings.Current.BaseUrl);

        Logger.LogInformation("Clicking Form Authentication link");
        var loginPage = homePage.ClickFormAuthenticationLink();

        Logger.LogInformation("Entering credentials for {Username}", username);
        loginPage.EnterUsername(username);
        loginPage.EnterPassword(password);

        Logger.LogInformation("Submitting login form");
        return loginPage.ClickLogin();
    }
}

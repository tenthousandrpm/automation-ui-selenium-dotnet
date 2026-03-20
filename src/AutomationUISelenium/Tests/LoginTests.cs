using AutomationUISelenium.Pages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Tests;

[TestClass]
public class LoginTests : BaseTest
{
    private const string BaseUrl = "https://the-internet.herokuapp.com/";

    [TestMethod]
    public void LoginViaFormAuthentication()
    {
        // Navigate to homepage and go to login page
        var homePage = new HomePage(Driver);
        homePage.NavigateTo(BaseUrl);
        var loginPage = homePage.ClickFormAuthenticationLink();

        // Verify login page
        StringAssert.Contains(loginPage.CurrentUrl, "/login");
        Assert.IsTrue(loginPage.IsLoginFormVisible(), "Login form should be visible");

        // Enter credentials and submit
        loginPage.EnterUsername("tomsmith");
        loginPage.EnterPassword("SuperSecretPassword!");
        var securePage = loginPage.ClickLogin();

        // Verify successful login
        StringAssert.Contains(securePage.CurrentUrl, "/secure");
        StringAssert.Contains(securePage.GetFlashMessage(), "You logged into a secure area!");
        Assert.IsTrue(securePage.IsLogoutButtonVisible(), "Logout button should be visible");
    }
}

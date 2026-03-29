using AutomationUISelenium.Core;
using AutomationUISelenium.Features;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Features.Authentication;

[TestClass, Smoke]
public class LoginTests : AppBaseTest
{
    [RetryTestMethod]
    public void LoginViaFormAuthentication()
    {
        var user = TestData.Users.Standard;
        var securePage = Context.GetWorkflow<AuthWorkflow>().Login(user.Username, user.Password);

        StringAssert.Contains(securePage.CurrentUrl, "/secure");
        StringAssert.Contains(securePage.GetFlashMessage(), "You logged into a secure area!");
        Assert.IsTrue(securePage.IsLogoutButtonVisible(), "Logout button should be visible");
    }
}

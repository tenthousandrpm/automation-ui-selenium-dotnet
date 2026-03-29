using AutomationUISelenium.Core;
using AutomationUISelenium.Features;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Features.Dialogs;

[TestClass]
public class JavaScriptAlertsTests : AppBaseTest
{
    [RetryTestMethod]
    public void AcceptingAlertShowsSuccessMessage()
    {
        var page = NavigateHome().ClickJavaScriptAlertsLink();

        page.AcceptAlert();

        Assert.AreEqual("You successfully clicked an alert", page.GetResult());
    }

    [RetryTestMethod]
    public void AcceptingConfirmShowsOkMessage()
    {
        var page = NavigateHome().ClickJavaScriptAlertsLink();

        page.AcceptConfirm();

        Assert.AreEqual("You clicked: Ok", page.GetResult());
    }

    [RetryTestMethod]
    public void DismissingConfirmShowsCancelMessage()
    {
        var page = NavigateHome().ClickJavaScriptAlertsLink();

        page.DismissConfirm();

        Assert.AreEqual("You clicked: Cancel", page.GetResult());
    }

    [RetryDataTestMethod]
    [DataRow("Hello, World!")]
    [DataRow("selenium")]
    [DataRow("")]
    public void PromptInputIsDisplayedInResult(string input)
    {
        var page = NavigateHome().ClickJavaScriptAlertsLink();

        page.SubmitPrompt(input);

        StringAssert.Contains(page.GetResult(), input);
    }
}

using AutomationUISelenium.Workflows;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Tests;

[TestClass]
public class JavaScriptAlertsTests : BaseTest
{
    [TestMethod]
    public void AcceptingAlertShowsSuccessMessage()
    {
        var page = Context.GetWorkflow<JavaScriptAlertsWorkflow>().NavigateTo();

        page.AcceptAlert();

        Assert.AreEqual("You successfully clicked an alert", page.GetResult());
    }

    [TestMethod]
    public void AcceptingConfirmShowsOkMessage()
    {
        var page = Context.GetWorkflow<JavaScriptAlertsWorkflow>().NavigateTo();

        page.AcceptConfirm();

        Assert.AreEqual("You clicked: Ok", page.GetResult());
    }

    [TestMethod]
    public void DismissingConfirmShowsCancelMessage()
    {
        var page = Context.GetWorkflow<JavaScriptAlertsWorkflow>().NavigateTo();

        page.DismissConfirm();

        Assert.AreEqual("You clicked: Cancel", page.GetResult());
    }

    [DataTestMethod]
    [DataRow("Hello, World!")]
    [DataRow("selenium")]
    [DataRow("")]
    public void PromptInputIsDisplayedInResult(string input)
    {
        var page = Context.GetWorkflow<JavaScriptAlertsWorkflow>().NavigateTo();

        page.SubmitPrompt(input);

        StringAssert.Contains(page.GetResult(), input);
    }
}

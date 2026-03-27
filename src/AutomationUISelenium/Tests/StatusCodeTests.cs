using AutomationUISelenium.Workflows;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Tests;

[TestClass]
public class StatusCodeTests : BaseTest
{
    [DataTestMethod]
    [DataRow(200)]
    [DataRow(301)]
    [DataRow(404)]
    [DataRow(500)]
    public void NavigatingToStatusCodeShowsCorrectMessage(int code)
    {
        var page = Context.GetWorkflow<StatusCodeWorkflow>().NavigateTo(code);

        StringAssert.Contains(page.GetMessage(), $"{code}");
    }
}

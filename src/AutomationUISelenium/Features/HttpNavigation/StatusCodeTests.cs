using AutomationUISelenium.Core;
using AutomationUISelenium.Features;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Features.HttpNavigation;

[TestClass]
public class StatusCodeTests : AppBaseTest
{
    [RetryDataTestMethod]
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

using System.Linq;
using AutomationUISelenium.Workflows;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Tests;

[TestClass]
public class NotificationMessagesTests : BaseTest
{
    private static readonly string[] ValidMessages =
    [
        "Action successful",
        "Action unsuccesful, please try again"
    ];

    [TestMethod]
    public void ClickingLinkShowsKnownNotificationMessage()
    {
        var page = Context.GetWorkflow<NotificationMessagesWorkflow>().NavigateTo();

        page = page.ClickHere();

        var message = page.GetFlashMessage();
        Assert.IsTrue(
            ValidMessages.Any(m => message.Contains(m)),
            $"Unexpected notification message: '{message}'"
        );
    }
}

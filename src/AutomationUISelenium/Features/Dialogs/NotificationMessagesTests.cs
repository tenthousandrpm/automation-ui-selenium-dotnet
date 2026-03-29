using System.Linq;
using AutomationUISelenium.Core;
using AutomationUISelenium.Features;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Features.Dialogs;

[TestClass]
public class NotificationMessagesTests : AppBaseTest
{
    private static readonly string[] ValidMessages =
    [
        "Action successful",
        "Action unsuccesful, please try again"
    ];

    [RetryTestMethod]
    public void ClickingLinkShowsKnownNotificationMessage()
    {
        var page = NavigateHome().ClickNotificationMessagesLink();

        page = page.ClickHere();

        var message = page.GetFlashMessage();
        Assert.IsTrue(
            ValidMessages.Any(m => message.Contains(m)),
            $"Unexpected notification message: '{message}'"
        );
    }
}

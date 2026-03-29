using AutomationUISelenium.Core;
using AutomationUISelenium.Features;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Features.MouseInteractions;

[TestClass]
public class ContextMenuTests : AppBaseTest
{
    [RetryTestMethod]
    public void RightClickingHotSpotShowsAlertWithCorrectMessage()
    {
        var page = NavigateHome().ClickContextMenuLink();

        page.RightClick();

        StringAssert.Contains(page.GetAlertText(), "You selected a context menu");

        page.DismissAlert();
    }
}

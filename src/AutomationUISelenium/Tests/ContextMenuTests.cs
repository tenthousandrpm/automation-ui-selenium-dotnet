using AutomationUISelenium.Workflows;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Tests;

[TestClass]
public class ContextMenuTests : BaseTest
{
    [TestMethod]
    public void RightClickingHotSpotShowsAlertWithCorrectMessage()
    {
        var page = Context.GetWorkflow<ContextMenuWorkflow>().NavigateTo();

        page.RightClick();

        StringAssert.Contains(page.GetAlertText(), "You selected a context menu");

        page.DismissAlert();
    }
}

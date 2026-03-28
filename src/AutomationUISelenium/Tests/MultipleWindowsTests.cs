using AutomationUISelenium.Workflows;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Tests;

[TestClass]
public class MultipleWindowsTests : BaseTest
{
    [TestMethod]
    public void NewWindowOpensAndContainsExpectedContent()
    {
        var page = Context.GetWorkflow<MultipleWindowsWorkflow>().NavigateTo();
        var originalHandle = page.CurrentHandle;

        page.OpenNewWindow();
        page.SwitchToNewWindow(originalHandle);

        Assert.AreEqual("New Window", page.GetHeading());

        page.CloseWindowAndSwitchTo(originalHandle);

        Assert.AreEqual("Opening a new window", page.GetHeading());
    }
}

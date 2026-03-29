using AutomationUISelenium.Core;
using AutomationUISelenium.Features;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Features.WindowManagement;

[TestClass]
public class MultipleWindowsTests : AppBaseTest
{
    [RetryTestMethod]
    public void NewWindowOpensAndContainsExpectedContent()
    {
        var page = NavigateHome().ClickMultipleWindowsLink();
        var originalHandle = page.CurrentHandle;

        page.OpenNewWindow();
        page.SwitchToNewWindow(originalHandle);

        Assert.AreEqual("New Window", page.GetHeading());

        page.CloseWindowAndSwitchTo(originalHandle);

        Assert.AreEqual("Opening a new window", page.GetHeading());
    }
}

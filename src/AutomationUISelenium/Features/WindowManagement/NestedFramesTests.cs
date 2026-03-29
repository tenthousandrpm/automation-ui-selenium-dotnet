using AutomationUISelenium.Core;
using AutomationUISelenium.Features;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Features.WindowManagement;

[TestClass]
public class NestedFramesTests : AppBaseTest
{
    [RetryTestMethod]
    public void BottomFrameContainsExpectedText()
    {
        var page = NavigateHome().ClickNestedFramesLink();

        Assert.AreEqual("BOTTOM", page.GetFrameText(NestedFramesPage.BottomFrame));
    }

    [RetryDataTestMethod]
    [DataRow(NestedFramesPage.LeftFrame, "LEFT")]
    [DataRow(NestedFramesPage.MiddleFrame, "MIDDLE")]
    [DataRow(NestedFramesPage.RightFrame, "RIGHT")]
    public void TopNestedFrameContainsExpectedText(string frameName, string expectedText)
    {
        var page = NavigateHome().ClickNestedFramesLink();

        Assert.AreEqual(expectedText, page.GetFrameText(NestedFramesPage.TopFrame, frameName));
    }
}

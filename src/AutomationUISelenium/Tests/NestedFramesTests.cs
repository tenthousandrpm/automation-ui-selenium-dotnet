using AutomationUISelenium.Pages;
using AutomationUISelenium.Workflows;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Tests;

[TestClass]
public class NestedFramesTests : BaseTest
{
    [TestMethod]
    public void BottomFrameContainsExpectedText()
    {
        var page = Context.GetWorkflow<NestedFramesWorkflow>().NavigateTo();

        Assert.AreEqual("BOTTOM", page.GetFrameText(NestedFramesPage.BottomFrame));
    }

    [DataTestMethod]
    [DataRow(NestedFramesPage.LeftFrame, "LEFT")]
    [DataRow(NestedFramesPage.MiddleFrame, "MIDDLE")]
    [DataRow(NestedFramesPage.RightFrame, "RIGHT")]
    public void TopNestedFrameContainsExpectedText(string frameName, string expectedText)
    {
        var page = Context.GetWorkflow<NestedFramesWorkflow>().NavigateTo();

        Assert.AreEqual(expectedText, page.GetFrameText(NestedFramesPage.TopFrame, frameName));
    }
}

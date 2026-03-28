using AutomationUISelenium.Workflows;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Tests;

[TestClass]
public class HoversTests : BaseTest
{
    [DataTestMethod]
    [DataRow(1, "user1")]
    [DataRow(2, "user2")]
    [DataRow(3, "user3")]
    public void HoveringOverFigureRevealsUserInfo(int figureIndex, string expectedUser)
    {
        var page = Context.GetWorkflow<HoversWorkflow>().NavigateTo();

        page.HoverOver(figureIndex);

        StringAssert.Contains(page.GetCaptionText(figureIndex), expectedUser);
    }
}

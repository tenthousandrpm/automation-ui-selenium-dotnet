using AutomationUISelenium.Core;
using AutomationUISelenium.Features;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Features.MouseInteractions;

[TestClass]
public class HoversTests : AppBaseTest
{
    [RetryDataTestMethod]
    [DataRow(1, "user1")]
    [DataRow(2, "user2")]
    [DataRow(3, "user3")]
    public void HoveringOverFigureRevealsUserInfo(int figureIndex, string expectedUser)
    {
        var page = NavigateHome().ClickHoversLink();

        page.HoverOver(figureIndex);

        StringAssert.Contains(page.GetCaptionText(figureIndex), expectedUser);
    }
}

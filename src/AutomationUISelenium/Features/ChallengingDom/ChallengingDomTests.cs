using System.Collections.Generic;
using AutomationUISelenium.Core;
using AutomationUISelenium.Features;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Features.ChallengingDom;

[TestClass]
public class ChallengingDomTests : AppBaseTest
{
    [RetryTestMethod]
    public void ButtonsAreLocatableByClass()
    {
        var page = NavigateHome().ClickChallengingDomLink();

        Assert.IsTrue(page.IsAlertButtonVisible(), "Alert button should be visible");
        Assert.IsTrue(page.IsSuccessButtonVisible(), "Success button should be visible");
        Assert.IsTrue(page.IsBlueButtonVisible(), "Blue button should be visible");
    }

    [RetryTestMethod]
    public void TableHasExpectedHeaders()
    {
        var page = NavigateHome().ClickChallengingDomLink();

        var expected = new List<string> { "Lorem", "Ipsum", "Dolor", "Sit", "Amet", "Diceret", "Action" };

        CollectionAssert.AreEqual(expected, page.GetTableHeaders());
    }

    [RetryTestMethod]
    public void EachRowHasEditAndDeleteLinks()
    {
        var page = NavigateHome().ClickChallengingDomLink();

        for (var i = 0; i < page.GetRowCount(); i++)
            Assert.IsTrue(page.RowHasActionLinks(i), $"Row {i + 1} should have edit and delete links");
    }
}

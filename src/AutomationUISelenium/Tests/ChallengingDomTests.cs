using System.Collections.Generic;
using AutomationUISelenium.Workflows;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Tests;

[TestClass]
public class ChallengingDomTests : BaseTest
{
    [TestMethod]
    public void ButtonsAreLocatableByClass()
    {
        var page = Context.GetWorkflow<ChallengingDomWorkflow>().NavigateTo();

        Assert.IsTrue(page.IsAlertButtonVisible(), "Alert button should be visible");
        Assert.IsTrue(page.IsSuccessButtonVisible(), "Success button should be visible");
        Assert.IsTrue(page.IsBlueButtonVisible(), "Blue button should be visible");
    }

    [TestMethod]
    public void TableHasExpectedHeaders()
    {
        var page = Context.GetWorkflow<ChallengingDomWorkflow>().NavigateTo();

        var expected = new List<string> { "Lorem", "Ipsum", "Dolor", "Sit", "Amet", "Diceret", "Action" };

        CollectionAssert.AreEqual(expected, page.GetTableHeaders());
    }

    [TestMethod]
    public void EachRowHasEditAndDeleteLinks()
    {
        var page = Context.GetWorkflow<ChallengingDomWorkflow>().NavigateTo();

        for (var i = 0; i < page.GetRowCount(); i++)
            Assert.IsTrue(page.RowHasActionLinks(i), $"Row {i + 1} should have edit and delete links");
    }
}

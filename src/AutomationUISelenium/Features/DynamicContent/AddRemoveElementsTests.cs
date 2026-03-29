using AutomationUISelenium.Core;
using AutomationUISelenium.Features;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Features.DynamicContent;

[TestClass]
public class AddRemoveElementsTests : AppBaseTest
{
    [RetryDataTestMethod]
    [DataRow(1)]
    [DataRow(3)]
    [DataRow(5)]
    public void AddedElementsCanBeRemoved(int count)
    {
        var page = NavigateHome().ClickAddRemoveElementsLink();

        for (var i = 0; i < count; i++)
            page.AddElement();

        Assert.AreEqual(count, page.GetDeleteButtonCount());

        page.RemoveAll();

        Assert.AreEqual(0, page.GetDeleteButtonCount());
    }
}

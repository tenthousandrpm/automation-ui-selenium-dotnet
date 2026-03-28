using AutomationUISelenium.Workflows;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Tests;

[TestClass]
public class AddRemoveElementsTests : BaseTest
{
    [DataTestMethod]
    [DataRow(1)]
    [DataRow(3)]
    [DataRow(5)]
    public void AddedElementsCanBeRemoved(int count)
    {
        var page = Context.GetWorkflow<AddRemoveElementsWorkflow>().NavigateTo();

        for (var i = 0; i < count; i++)
            page.AddElement();

        Assert.AreEqual(count, page.GetDeleteButtonCount());

        page.RemoveAll();

        Assert.AreEqual(0, page.GetDeleteButtonCount());
    }
}

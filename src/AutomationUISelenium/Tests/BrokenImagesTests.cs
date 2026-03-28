using AutomationUISelenium.Workflows;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Tests;

[TestClass]
public class BrokenImagesTests : BaseTest
{
    [TestMethod]
    public void PageContainsBrokenImages()
    {
        var page = Context.GetWorkflow<BrokenImagesWorkflow>().NavigateTo();

        Assert.IsTrue(page.GetBrokenImageCount() > 0, "Expected at least one broken image");
    }

    [TestMethod]
    public void PageContainsValidImages()
    {
        var page = Context.GetWorkflow<BrokenImagesWorkflow>().NavigateTo();

        Assert.IsTrue(page.GetValidImageCount() > 0, "Expected at least one valid image");
    }
}

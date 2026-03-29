using AutomationUISelenium.Core;
using AutomationUISelenium.Features;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Features.MediaValidation;

[TestClass]
public class BrokenImagesTests : AppBaseTest
{
    [RetryTestMethod]
    public void PageContainsBrokenImages()
    {
        var page = NavigateHome().ClickBrokenImagesLink();

        Assert.IsTrue(page.GetBrokenImageCount() > 0, "Expected at least one broken image");
    }

    [RetryTestMethod]
    public void PageContainsValidImages()
    {
        var page = NavigateHome().ClickBrokenImagesLink();

        Assert.IsTrue(page.GetValidImageCount() > 0, "Expected at least one valid image");
    }
}

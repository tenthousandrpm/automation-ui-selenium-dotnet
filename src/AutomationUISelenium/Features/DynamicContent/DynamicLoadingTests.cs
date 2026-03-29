using AutomationUISelenium.Core;
using AutomationUISelenium.Features;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Features.DynamicContent;

[TestClass]
public class DynamicLoadingTests : AppBaseTest
{
    [RetryTestMethod]
    public void HiddenElementBecomesVisibleAfterLoading()
    {
        var page = Context.GetWorkflow<DynamicLoadingWorkflow>().NavigateTo(1);

        page.ClickStart();

        Assert.AreEqual("Hello World!", page.GetFinishText());
    }

    [RetryTestMethod]
    public void DynamicallyRenderedContentAppearsAfterLoading()
    {
        var page = Context.GetWorkflow<DynamicLoadingWorkflow>().NavigateTo(2);

        page.ClickStart();

        Assert.AreEqual("Hello World!", page.GetFinishText());
    }
}

using AutomationUISelenium.Workflows;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Tests;

[TestClass]
public class DynamicLoadingTests : BaseTest
{
    [TestMethod]
    public void HiddenElementBecomesVisibleAfterLoading()
    {
        var page = Context.GetWorkflow<DynamicLoadingWorkflow>().NavigateToExample1();

        page.ClickStart();

        Assert.AreEqual("Hello World!", page.GetFinishText());
    }

    [TestMethod]
    public void DynamicallyRenderedContentAppearsAfterLoading()
    {
        var page = Context.GetWorkflow<DynamicLoadingWorkflow>().NavigateToExample2();

        page.ClickStart();

        Assert.AreEqual("Hello World!", page.GetFinishText());
    }
}

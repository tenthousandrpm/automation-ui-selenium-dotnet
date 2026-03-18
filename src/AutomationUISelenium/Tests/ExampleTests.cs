using AutomationUISelenium.Pages;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading;

namespace AutomationUISelenium.Tests;

[TestClass]
public class ExampleTests : BaseTest
{
    [TestMethod]
    [TestCategory("Smoke")]
    public void HomepageLoads()
    {
        var page = new ExamplePage(Driver);
        page.NavigateTo("https://example.com");
        StringAssert.Contains(page.Title, "Example");
        Thread.Sleep(5000);
    }
}

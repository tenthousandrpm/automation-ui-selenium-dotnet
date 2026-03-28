using AutomationUISelenium.Workflows;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Tests;

[TestClass]
public class KeyPressesTests : BaseTest
{
    [DataTestMethod]
    [DataRow("a", "A")]
    [DataRow("b", "B")]
    [DataRow("c", "C")]
    public void SendingKeyShowsDetectedKey(string key, string expectedKey)
    {
        var page = Context.GetWorkflow<KeyPressesWorkflow>().NavigateTo();

        page.SendKey(key);

        StringAssert.Contains(page.GetResult(), expectedKey);
    }
}

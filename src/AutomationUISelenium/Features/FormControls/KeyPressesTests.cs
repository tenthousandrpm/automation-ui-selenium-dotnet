using AutomationUISelenium.Core;
using AutomationUISelenium.Features;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Features.FormControls;

[TestClass]
public class KeyPressesTests : AppBaseTest
{
    [RetryDataTestMethod]
    [DataRow("a", "A")]
    [DataRow("b", "B")]
    [DataRow("c", "C")]
    public void SendingKeyShowsDetectedKey(string key, string expectedKey)
    {
        var page = NavigateHome().ClickKeyPressesLink();

        page.SendKey(key);

        StringAssert.Contains(page.GetResult(), expectedKey);
    }
}

using AutomationUISelenium.Core;
using AutomationUISelenium.Features;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Features.FormControls;

[TestClass, Smoke]
public class DropdownTests : AppBaseTest
{
    [RetryDataTestMethod]
    [DataRow("Option 1")]
    [DataRow("Option 2")]
    public void SelectingOptionUpdatesSelectedValue(string option)
    {
        var page = NavigateHome().ClickDropdownLink();

        page.SelectOption(option);

        Assert.AreEqual(option, page.GetSelectedOption());
    }
}

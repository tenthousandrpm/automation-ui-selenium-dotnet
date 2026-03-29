using AutomationUISelenium.Core;
using AutomationUISelenium.Features;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Features.FormControls;

[TestClass]
public class CheckboxesTests : AppBaseTest
{
    [RetryDataTestMethod]
    [DataRow(1, false)]
    [DataRow(2, true)]
    public void TogglingCheckboxFlipsItsState(int checkboxIndex, bool initialState)
    {
        var page = NavigateHome().ClickCheckboxesLink();

        Assert.AreEqual(initialState, page.IsChecked(checkboxIndex));

        page.Toggle(checkboxIndex);

        Assert.AreEqual(!initialState, page.IsChecked(checkboxIndex));
    }
}

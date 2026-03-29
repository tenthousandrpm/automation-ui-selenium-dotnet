using AutomationUISelenium.Core;
using AutomationUISelenium.Features;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Features.FormControls;

[TestClass]
public class HorizontalSliderTests : AppBaseTest
{
    [RetryDataTestMethod]
    [DataRow(1.0, "1")]
    [DataRow(2.5, "2.5")]
    [DataRow(5.0, "5")]
    public void AdjustingSliderUpdatesDisplayedValue(double value, string expectedDisplay)
    {
        var page = NavigateHome().ClickHorizontalSliderLink();

        page.SetValue(value);

        Assert.AreEqual(expectedDisplay, page.GetDisplayedValue());
    }
}

using AutomationUISelenium.Workflows;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Tests;

[TestClass]
public class HorizontalSliderTests : BaseTest
{
    [DataTestMethod]
    [DataRow(1.0, "1")]
    [DataRow(2.5, "2.5")]
    [DataRow(5.0, "5")]
    public void AdjustingSliderUpdatesDisplayedValue(double value, string expectedDisplay)
    {
        var page = Context.GetWorkflow<HorizontalSliderWorkflow>().NavigateTo();

        page.SetValue(value);

        Assert.AreEqual(expectedDisplay, page.GetDisplayedValue());
    }
}

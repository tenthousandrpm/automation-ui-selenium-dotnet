using AutomationUISelenium.Workflows;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Tests;

[TestClass]
public class CheckboxesTests : BaseTest
{
    [DataTestMethod]
    [DataRow(1, false)]
    [DataRow(2, true)]
    public void TogglingCheckboxFlipsItsState(int checkboxIndex, bool initialState)
    {
        var page = Context.GetWorkflow<CheckboxesWorkflow>().NavigateTo();

        Assert.AreEqual(initialState, page.IsChecked(checkboxIndex));

        page.Toggle(checkboxIndex);

        Assert.AreEqual(!initialState, page.IsChecked(checkboxIndex));
    }
}

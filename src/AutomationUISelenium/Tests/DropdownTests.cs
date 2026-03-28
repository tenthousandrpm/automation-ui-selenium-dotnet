using AutomationUISelenium.Workflows;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Tests;

[TestClass]
public class DropdownTests : BaseTest
{
    [DataTestMethod]
    [DataRow("Option 1")]
    [DataRow("Option 2")]
    public void SelectingOptionUpdatesSelectedValue(string option)
    {
        var page = Context.GetWorkflow<DropdownWorkflow>().NavigateTo();

        page.SelectOption(option);

        Assert.AreEqual(option, page.GetSelectedOption());
    }
}

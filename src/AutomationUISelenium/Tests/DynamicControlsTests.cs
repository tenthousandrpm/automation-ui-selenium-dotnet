using AutomationUISelenium.Workflows;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Tests;

[TestClass]
public class DynamicControlsTests : BaseTest
{
    [TestMethod]
    public void CheckboxIsPresentByDefault()
    {
        var page = Context.GetWorkflow<DynamicControlsWorkflow>().NavigateTo();

        Assert.IsTrue(page.IsCheckboxPresent());
    }

    [TestMethod]
    public void RemovingCheckboxHidesItAndShowsMessage()
    {
        var page = Context.GetWorkflow<DynamicControlsWorkflow>().NavigateTo();

        page.RemoveCheckbox();

        Assert.IsFalse(page.IsCheckboxPresent());
        Assert.AreEqual("It's gone!", page.GetMessage());
    }

    [TestMethod]
    public void ReAddingCheckboxRestoresItAndShowsMessage()
    {
        var page = Context.GetWorkflow<DynamicControlsWorkflow>().NavigateTo();

        page.RemoveCheckbox();
        page.AddCheckbox();

        Assert.IsTrue(page.IsCheckboxPresent());
        Assert.AreEqual("It's back!", page.GetMessage());
    }

    [TestMethod]
    public void InputIsDisabledByDefault()
    {
        var page = Context.GetWorkflow<DynamicControlsWorkflow>().NavigateTo();

        Assert.IsFalse(page.IsInputEnabled());
    }

    [TestMethod]
    public void EnablingInputMakesItEditableAndShowsMessage()
    {
        var page = Context.GetWorkflow<DynamicControlsWorkflow>().NavigateTo();

        page.EnableInput();

        Assert.IsTrue(page.IsInputEnabled());
        Assert.AreEqual("It's enabled!", page.GetMessage());
    }

    [TestMethod]
    public void DisablingInputMakesItReadOnlyAndShowsMessage()
    {
        var page = Context.GetWorkflow<DynamicControlsWorkflow>().NavigateTo();

        page.EnableInput();
        page.DisableInput();

        Assert.IsFalse(page.IsInputEnabled());
        Assert.AreEqual("It's disabled!", page.GetMessage());
    }
}

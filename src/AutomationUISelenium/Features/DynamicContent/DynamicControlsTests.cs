using AutomationUISelenium.Core;
using AutomationUISelenium.Features;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Features.DynamicContent;

[TestClass]
public class DynamicControlsTests : AppBaseTest
{
    [RetryTestMethod]
    public void CheckboxIsPresentByDefault()
    {
        var page = NavigateHome().ClickDynamicControlsLink();

        Assert.IsTrue(page.IsCheckboxPresent());
    }

    [RetryTestMethod]
    public void RemovingCheckboxHidesItAndShowsMessage()
    {
        var page = NavigateHome().ClickDynamicControlsLink();

        page.RemoveCheckbox();

        Assert.IsFalse(page.IsCheckboxPresent());
        Assert.AreEqual("It's gone!", page.GetMessage());
    }

    [RetryTestMethod]
    public void ReAddingCheckboxRestoresItAndShowsMessage()
    {
        var page = NavigateHome().ClickDynamicControlsLink();

        page.RemoveCheckbox();
        page.AddCheckbox();

        Assert.IsTrue(page.IsCheckboxPresent());
        Assert.AreEqual("It's back!", page.GetMessage());
    }

    [RetryTestMethod]
    public void InputIsDisabledByDefault()
    {
        var page = NavigateHome().ClickDynamicControlsLink();

        Assert.IsFalse(page.IsInputEnabled());
    }

    [RetryTestMethod]
    public void EnablingInputMakesItEditableAndShowsMessage()
    {
        var page = NavigateHome().ClickDynamicControlsLink();

        page.EnableInput();

        Assert.IsTrue(page.IsInputEnabled());
        Assert.AreEqual("It's enabled!", page.GetMessage());
    }

    [RetryTestMethod]
    public void DisablingInputMakesItReadOnlyAndShowsMessage()
    {
        var page = NavigateHome().ClickDynamicControlsLink();

        page.EnableInput();
        page.DisableInput();

        Assert.IsFalse(page.IsInputEnabled());
        Assert.AreEqual("It's disabled!", page.GetMessage());
    }
}

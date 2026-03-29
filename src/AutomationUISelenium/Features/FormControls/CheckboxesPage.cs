using System.Collections.ObjectModel;
using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;
using AutomationUISelenium.Core;

namespace AutomationUISelenium.Features.FormControls;

public class CheckboxesPage : BasePage
{
    private readonly By _checkboxes = By.CssSelector("input[type='checkbox']");

    public CheckboxesPage(IWebDriver driver) : base(driver)
    {
        Wait.Until(ExpectedConditions.ElementIsVisible(_checkboxes));
    }

    public bool IsChecked(int index)
    {
        Logger.LogInformation("Checking state of checkbox {Index}", index);
        return GetCheckboxes()[index - 1].Selected;
    }

    public void Toggle(int index)
    {
        Logger.LogInformation("Toggling checkbox {Index}", index);
        GetCheckboxes()[index - 1].Click();
    }

    private ReadOnlyCollection<IWebElement> GetCheckboxes()
    {
        return Driver.FindElements(_checkboxes);
    }
}

using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using AutomationUISelenium.Core;

namespace AutomationUISelenium.Features.FormControls;

public class DropdownPage : BasePage
{
    private readonly By _dropdown = By.Id("dropdown");

    public DropdownPage(IWebDriver driver) : base(driver)
    {
        Wait.Until(ExpectedConditions.ElementIsVisible(_dropdown));
    }

    public void SelectOption(string option)
    {
        Logger.LogInformation("Selecting option: {Option}", option);
        new SelectElement(Driver.FindElement(_dropdown)).SelectByText(option);
    }

    public string GetSelectedOption()
    {
        Logger.LogInformation("Getting selected option");
        return new SelectElement(Driver.FindElement(_dropdown)).SelectedOption.Text;
    }
}

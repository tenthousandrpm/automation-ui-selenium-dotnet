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
        new SelectElement(Driver.FindElement(_dropdown)).SelectByText(option);
    }

    public string GetSelectedOption()
    {
        return new SelectElement(Driver.FindElement(_dropdown)).SelectedOption.Text;
    }
}

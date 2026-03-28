using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;
using AutomationUISelenium.Core;

namespace AutomationUISelenium.Features.DynamicContent;

public class DynamicControlsPage : BasePage
{
    private readonly By _toggleCheckboxButton = By.CssSelector("#checkbox-example button");
    private readonly By _checkbox = By.CssSelector("#checkbox-example input[type='checkbox']");
    private readonly By _toggleInputButton = By.CssSelector("#input-example button");
    private readonly By _input = By.CssSelector("#input-example input");
    private readonly By _message = By.Id("message");

    public DynamicControlsPage(IWebDriver driver) : base(driver)
    {
        Wait.Until(ExpectedConditions.ElementIsVisible(_toggleInputButton));
    }

    public bool IsCheckboxPresent()
    {
        return Driver.FindElements(_checkbox).Count > 0;
    }

    public void RemoveCheckbox()
    {
        Driver.FindElement(_toggleCheckboxButton).Click();
        Wait.Until(d => Driver.FindElements(_checkbox).Count == 0);
        Wait.Until(ExpectedConditions.ElementIsVisible(_message));
    }

    public void AddCheckbox()
    {
        Driver.FindElement(_toggleCheckboxButton).Click();
        Wait.Until(ExpectedConditions.ElementIsVisible(_checkbox));
        Wait.Until(ExpectedConditions.ElementIsVisible(_message));
    }

    public bool IsInputEnabled()
    {
        return Driver.FindElement(_input).Enabled;
    }

    public void EnableInput()
    {
        Driver.FindElement(_toggleInputButton).Click();
        Wait.Until(ExpectedConditions.ElementIsVisible(_message));
    }

    public void DisableInput()
    {
        Driver.FindElement(_toggleInputButton).Click();
        Wait.Until(ExpectedConditions.ElementIsVisible(_message));
    }

    public string GetMessage()
    {
        return Driver.FindElement(_message).Text;
    }
}

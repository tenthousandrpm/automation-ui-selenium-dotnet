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
        Logger.LogInformation("Checking checkbox is present");
        return Driver.FindElements(_checkbox).Count > 0;
    }

    public void RemoveCheckbox()
    {
        Logger.LogInformation("Clicking Remove to remove checkbox");
        Driver.FindElement(_toggleCheckboxButton).Click();
        Wait.Until(d => Driver.FindElements(_checkbox).Count == 0);
        Wait.Until(ExpectedConditions.ElementIsVisible(_message));
    }

    public void AddCheckbox()
    {
        Logger.LogInformation("Clicking Add to add checkbox");
        Driver.FindElement(_toggleCheckboxButton).Click();
        Wait.Until(ExpectedConditions.ElementIsVisible(_checkbox));
        Wait.Until(ExpectedConditions.ElementIsVisible(_message));
    }

    public bool IsInputEnabled()
    {
        Logger.LogInformation("Checking input field is enabled");
        return Driver.FindElement(_input).Enabled;
    }

    public void EnableInput()
    {
        Logger.LogInformation("Clicking Enable to enable input field");
        Driver.FindElement(_toggleInputButton).Click();
        Wait.Until(ExpectedConditions.ElementIsVisible(_message));
    }

    public void DisableInput()
    {
        Logger.LogInformation("Clicking Disable to disable input field");
        Driver.FindElement(_toggleInputButton).Click();
        Wait.Until(ExpectedConditions.ElementIsVisible(_message));
    }

    public string GetMessage()
    {
        Logger.LogInformation("Getting status message");
        return Driver.FindElement(_message).Text;
    }
}

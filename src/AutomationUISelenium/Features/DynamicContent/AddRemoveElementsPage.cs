using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;
using AutomationUISelenium.Core;

namespace AutomationUISelenium.Features.DynamicContent;

public class AddRemoveElementsPage : BasePage
{
    private readonly By _addButton = By.XPath("//button[text()='Add Element']");
    private readonly By _deleteButtons = By.CssSelector("button.added-manually");

    public AddRemoveElementsPage(IWebDriver driver) : base(driver)
    {
        Wait.Until(ExpectedConditions.ElementIsVisible(_addButton));
    }

    public void AddElement()
    {
        Logger.LogInformation("Clicking Add Element button");
        Driver.FindElement(_addButton).Click();
    }

    public int GetDeleteButtonCount()
    {
        Logger.LogInformation("Getting delete button count");
        return Driver.FindElements(_deleteButtons).Count;
    }

    public void RemoveAll()
    {
        Logger.LogInformation("Removing all added elements");
        var buttons = Driver.FindElements(_deleteButtons);
        while (buttons.Count > 0)
        {
            buttons[0].Click();
            buttons = Driver.FindElements(_deleteButtons);
        }
    }
}

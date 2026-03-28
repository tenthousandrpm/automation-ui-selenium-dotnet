using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using SeleniumExtras.WaitHelpers;
using AutomationUISelenium.Core;

namespace AutomationUISelenium.Features.MouseInteractions;

public class ContextMenuPage : BasePage
{
    private readonly By _hotSpot = By.Id("hot-spot");

    public ContextMenuPage(IWebDriver driver) : base(driver)
    {
        Wait.Until(ExpectedConditions.ElementIsVisible(_hotSpot));
    }

    public void RightClick()
    {
        var hotSpot = Driver.FindElement(_hotSpot);
        new Actions(Driver).ContextClick(hotSpot).Perform();
    }

    public string GetAlertText()
    {
        return Wait.Until(ExpectedConditions.AlertIsPresent()).Text;
    }

    public void DismissAlert()
    {
        Driver.SwitchTo().Alert().Dismiss();
    }
}

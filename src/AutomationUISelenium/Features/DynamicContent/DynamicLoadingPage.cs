using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;
using AutomationUISelenium.Core;

namespace AutomationUISelenium.Features.DynamicContent;

public class DynamicLoadingPage : BasePage
{
    private readonly By _startButton = By.CssSelector("#start button");
    private readonly By _finishText = By.CssSelector("#finish h4");

    public DynamicLoadingPage(IWebDriver driver) : base(driver)
    {
        Wait.Until(ExpectedConditions.ElementIsVisible(_startButton));
    }

    public void ClickStart()
    {
        Logger.LogInformation("Clicking Start button");
        Driver.FindElement(_startButton).Click();
    }

    public string GetFinishText()
    {
        Logger.LogInformation("Waiting for and getting finish text");
        return Wait.Until(ExpectedConditions.ElementIsVisible(_finishText)).Text;
    }
}

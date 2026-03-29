using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;
using AutomationUISelenium.Core;

namespace AutomationUISelenium.Features.FormControls;

public class KeyPressesPage : BasePage
{
    private readonly By _input = By.Id("target");
    private readonly By _result = By.Id("result");

    public KeyPressesPage(IWebDriver driver) : base(driver)
    {
        Wait.Until(ExpectedConditions.ElementIsVisible(_input));
    }

    public void SendKey(string key)
    {
        Logger.LogInformation("Sending key: {Key}", key);
        Driver.FindElement(_input).SendKeys(key);
    }

    public string GetResult()
    {
        Logger.LogInformation("Getting key press result");
        return Wait.Until(d => {
            var text = d.FindElement(_result).Text;
            return text.Length > 0 ? text : null;
        })!;
    }
}

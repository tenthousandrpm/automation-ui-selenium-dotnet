using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;
using AutomationUISelenium.Core;

namespace AutomationUISelenium.Features.FormControls;

public class HorizontalSliderPage : BasePage
{
    private readonly By _slider = By.CssSelector("input[type='range']");
    private readonly By _valueDisplay = By.Id("range");

    public HorizontalSliderPage(IWebDriver driver) : base(driver)
    {
        Wait.Until(ExpectedConditions.ElementIsVisible(_slider));
    }

    public void SetValue(double value)
    {
        Logger.LogInformation("Setting slider value to {Value}", value);
        var slider = Driver.FindElement(_slider);
        slider.SendKeys(Keys.Home);

        var steps = (int)(value / 0.5);
        for (var i = 0; i < steps; i++)
            slider.SendKeys(Keys.ArrowRight);
    }

    public string GetDisplayedValue()
    {
        Logger.LogInformation("Getting displayed slider value");
        return Wait.Until(ExpectedConditions.ElementIsVisible(_valueDisplay)).Text;
    }
}

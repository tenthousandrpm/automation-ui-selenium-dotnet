using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using SeleniumExtras.WaitHelpers;
using AutomationUISelenium.Core;

namespace AutomationUISelenium.Features.MouseInteractions;

public class HoversPage : BasePage
{
    private readonly By _figures = By.CssSelector(".figure");

    public HoversPage(IWebDriver driver) : base(driver)
    {
        Wait.Until(ExpectedConditions.ElementIsVisible(_figures));
    }

    public void HoverOver(int index)
    {
        Logger.LogInformation("Hovering over figure {Index}", index);
        var figure = Driver.FindElements(_figures)[index - 1];
        new Actions(Driver).MoveToElement(figure).Perform();
    }

    public string GetCaptionText(int index)
    {
        Logger.LogInformation("Getting caption text for figure {Index}", index);
        return Wait.Until(_ => {
            var heading = Driver.FindElements(_figures)[index - 1].FindElement(By.CssSelector("h5"));
            return heading.Displayed ? heading.Text : null;
        })!;
    }
}

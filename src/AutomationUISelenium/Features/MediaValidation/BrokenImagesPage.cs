using System.Linq;
using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;
using AutomationUISelenium.Core;

namespace AutomationUISelenium.Features.MediaValidation;

public class BrokenImagesPage : BasePage
{
    private readonly By _images = By.CssSelector(".example img");

    public BrokenImagesPage(IWebDriver driver) : base(driver)
    {
        Wait.Until(ExpectedConditions.ElementIsVisible(_images));
    }

    public int GetTotalImageCount() => Driver.FindElements(_images).Count;

    public int GetBrokenImageCount()
    {
        var js = (IJavaScriptExecutor)Driver;
        return Driver.FindElements(_images)
            .Count(img => (long)js.ExecuteScript("return arguments[0].naturalWidth;", img) == 0);
    }

    public int GetValidImageCount() => GetTotalImageCount() - GetBrokenImageCount();
}

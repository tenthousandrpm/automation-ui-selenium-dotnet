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

    public int GetTotalImageCount()
    {
        Logger.LogInformation("Getting total image count");
        return Driver.FindElements(_images).Count;
    }

    public int GetBrokenImageCount()
    {
        Logger.LogInformation("Getting broken image count");
        var js = (IJavaScriptExecutor)Driver;
        return Driver.FindElements(_images)
            .Count(img => (long)js.ExecuteScript("return arguments[0].naturalWidth;", img) == 0);
    }

    public int GetValidImageCount()
    {
        Logger.LogInformation("Getting valid image count");
        var js = (IJavaScriptExecutor)Driver;
        var images = Driver.FindElements(_images);
        return images.Count(img => (long)js.ExecuteScript("return arguments[0].naturalWidth;", img) != 0);
    }
}

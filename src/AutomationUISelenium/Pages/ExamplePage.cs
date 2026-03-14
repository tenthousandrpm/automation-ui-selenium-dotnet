using OpenQA.Selenium;

namespace AutomationUISelenium.Pages;

public class ExamplePage : BasePage
{
    public ExamplePage(IWebDriver driver) : base(driver) { }

    public void NavigateTo(string url) => Driver.Navigate().GoToUrl(url);
}

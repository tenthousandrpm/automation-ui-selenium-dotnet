using System.Linq;
using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;
using AutomationUISelenium.Core;

namespace AutomationUISelenium.Features.WindowManagement;

public class MultipleWindowsPage : BasePage
{
    private readonly By _clickHereLink = By.LinkText("Click Here");
    private readonly By _heading = By.TagName("h3");

    public MultipleWindowsPage(IWebDriver driver) : base(driver)
    {
        Wait.Until(ExpectedConditions.ElementIsVisible(_clickHereLink));
    }

    public string CurrentHandle => Driver.CurrentWindowHandle;

    public void OpenNewWindow()
    {
        Logger.LogInformation("Clicking link to open new window");
        Driver.FindElement(_clickHereLink).Click();
        Wait.Until(d => d.WindowHandles.Count > 1);
    }

    public void SwitchToNewWindow(string originalHandle)
    {
        Logger.LogInformation("Switching to new window");
        var newHandle = Driver.WindowHandles.First(h => h != originalHandle);
        Driver.SwitchTo().Window(newHandle);
    }

    public string GetHeading()
    {
        Logger.LogInformation("Getting heading text");
        return Wait.Until(ExpectedConditions.ElementIsVisible(_heading)).Text;
    }

    public void CloseWindowAndSwitchTo(string handle)
    {
        Logger.LogInformation("Closing current window and switching back");
        Driver.Close();
        Driver.SwitchTo().Window(handle);
    }
}

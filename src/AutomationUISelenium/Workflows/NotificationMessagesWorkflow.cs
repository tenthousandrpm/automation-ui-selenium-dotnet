using AutomationUISelenium.Config;
using AutomationUISelenium.Pages;
using OpenQA.Selenium;

namespace AutomationUISelenium.Workflows;

public class NotificationMessagesWorkflow : BaseWorkflow
{
    public NotificationMessagesWorkflow(IWebDriver driver) : base(driver) { }

    public NotificationMessagesPage NavigateTo()
    {
        var homePage = new HomePage(Driver);
        homePage.NavigateTo(Settings.Current.BaseUrl);
        return homePage.ClickNotificationMessagesLink();
    }
}

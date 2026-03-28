using AutomationUISelenium.Config;
using AutomationUISelenium.Pages;
using OpenQA.Selenium;

namespace AutomationUISelenium.Workflows;

public class FileUploadWorkflow : BaseWorkflow
{
    public FileUploadWorkflow(IWebDriver driver) : base(driver) { }

    public FileUploadPage NavigateTo()
    {
        var homePage = new HomePage(Driver);
        homePage.NavigateTo(Settings.Current.BaseUrl);
        return homePage.ClickFileUploadLink();
    }
}

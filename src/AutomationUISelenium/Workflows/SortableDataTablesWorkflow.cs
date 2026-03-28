using AutomationUISelenium.Config;
using AutomationUISelenium.Pages;
using OpenQA.Selenium;

namespace AutomationUISelenium.Workflows;

public class SortableDataTablesWorkflow : BaseWorkflow
{
    public SortableDataTablesWorkflow(IWebDriver driver) : base(driver) { }

    public SortableDataTablesPage NavigateTo()
    {
        var homePage = new HomePage(Driver);
        homePage.NavigateTo(Settings.Current.BaseUrl);
        return homePage.ClickSortableDataTablesLink();
    }
}

using System.Collections.Generic;
using System.Linq;
using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;
using AutomationUISelenium.Core;

namespace AutomationUISelenium.Features.ChallengingDom;

public class ChallengingDomPage : BasePage
{
    // Resilient selectors: target CSS classes, not dynamic IDs
    private readonly By _alertButton = By.CssSelector("a.button.alert");
    private readonly By _successButton = By.CssSelector("a.button.success");
    private readonly By _blueButton = By.CssSelector("a.button:not(.alert):not(.success)");
    private readonly By _tableHeaders = By.CssSelector("thead th");
    private readonly By _tableRows = By.CssSelector("tbody tr");

    public ChallengingDomPage(IWebDriver driver) : base(driver)
    {
        Wait.Until(ExpectedConditions.ElementIsVisible(_tableRows));
    }

    public bool IsAlertButtonVisible()
    {
        Logger.LogInformation("Checking alert button is visible");
        return Wait.Until(ExpectedConditions.ElementIsVisible(_alertButton)) != null;
    }

    public bool IsSuccessButtonVisible()
    {
        Logger.LogInformation("Checking success button is visible");
        return Wait.Until(ExpectedConditions.ElementIsVisible(_successButton)) != null;
    }

    public bool IsBlueButtonVisible()
    {
        Logger.LogInformation("Checking blue button is visible");
        return Wait.Until(ExpectedConditions.ElementIsVisible(_blueButton)) != null;
    }

    public List<string> GetTableHeaders()
    {
        Logger.LogInformation("Getting table headers");
        return Driver.FindElements(_tableHeaders).Select(th => th.Text).ToList();
    }

    public int GetRowCount()
    {
        Logger.LogInformation("Getting table row count");
        return Driver.FindElements(_tableRows).Count;
    }

    public bool RowHasActionLinks(int rowIndex)
    {
        Logger.LogInformation("Checking row {RowIndex} has edit/delete links", rowIndex);
        var row = Driver.FindElements(_tableRows)[rowIndex];
        return row.FindElements(By.LinkText("edit")).Count > 0
            && row.FindElements(By.LinkText("delete")).Count > 0;
    }
}

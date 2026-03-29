using System.Collections.Generic;
using System.Linq;
using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;
using AutomationUISelenium.Core;

namespace AutomationUISelenium.Features.DataDisplay;

public class SortableDataTablesPage : BasePage
{
    private readonly By _table1 = By.Id("table1");
    private readonly By _table1Headers = By.CssSelector("#table1 thead th");
    private readonly By _table1Rows = By.CssSelector("#table1 tbody tr");

    public SortableDataTablesPage(IWebDriver driver) : base(driver)
    {
        Wait.Until(ExpectedConditions.ElementIsVisible(_table1));
    }

    public Dictionary<string, string> GetRow(string lookupColumn, string lookupValue)
    {
        Logger.LogInformation("Getting row where {Column} = {Value}", lookupColumn, lookupValue);
        var headers = Driver.FindElements(_table1Headers)
            .Select(th => th.Text)
            .ToList();

        var columnIndex = headers.IndexOf(lookupColumn);

        var matchingRow = Driver.FindElements(_table1Rows)
            .First(row => row.FindElements(By.TagName("td"))[columnIndex].Text == lookupValue);

        var cells = matchingRow.FindElements(By.TagName("td"))
            .Select(td => td.Text)
            .ToList();

        return headers.Zip(cells, (header, cell) => (header, cell))
            .ToDictionary(pair => pair.header, pair => pair.cell);
    }
}

using AutomationUISelenium.Core;
using AutomationUISelenium.Features;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Features.DataDisplay;

[TestClass]
public class SortableDataTablesTests : AppBaseTest
{
    [RetryDataTestMethod]
    [DataRow("Smith", "John", "jsmith@gmail.com", "$50.00")]
    [DataRow("Bach", "Frank", "fbach@yahoo.com", "$51.00")]
    [DataRow("Doe", "Jason", "jdoe@hotmail.com", "$100.00")]
    [DataRow("Conway", "Tim", "tconway@earthlink.net", "$50.00")]
    public void RowDataMatchesExpectedValues(string lastName, string firstName, string email, string due)
    {
        var page = NavigateHome().ClickSortableDataTablesLink();

        var row = page.GetRow("Last Name", lastName);

        Assert.AreEqual(firstName, row["First Name"]);
        Assert.AreEqual(email, row["Email"]);
        Assert.AreEqual(due, row["Due"]);
    }
}

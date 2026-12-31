using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using AventStack.ExtentReports;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;

namespace AutomationUISelenium.Core;

/// <summary>
/// Checks that tests running at the same time don't share a logger. Needs no browser.
/// Uses [TestMethod] because a retry could hide the problem.
/// </summary>
[TestClass]
public class TestExecutionContextTests
{
    // Not the real report, so that these pretend tests don't appear in it.
    private readonly ExtentReports _reports = new();

    [TestMethod]
    public void FinishingOneTestLeavesTheLoggerOfAnotherWorking()
    {
        using var running = StartTest("running");

        OnAnotherThread(() => StartTest("finished").Dispose());
        new ExamplePage(running.Driver).Log("still working");

        CollectionAssert.AreEqual(new[] { "[ExamplePage] still working" }, LoggedIn(running));
    }

    [TestMethod]
    public void LogMessagesAppearOnlyInTheReportEntryOfTheirOwnTest()
    {
        using var first = StartTest("first");
        var firstPage = new ExamplePage(first.Driver);
        firstPage.Log("first, before");

        OnAnotherThread(() =>
        {
            using var second = StartTest("second");
            new ExamplePage(second.Driver).Log("second");
            firstPage.Log("first, during");

            CollectionAssert.AreEqual(new[] { "[ExamplePage] second" }, LoggedIn(second));
        });

        CollectionAssert.AreEqual(
            new[] { "[ExamplePage] first, before", "[ExamplePage] first, during" }, LoggedIn(first));
    }

    private TestExecutionContext StartTest(string name) =>
        new(name, DispatchProxy.Create<IWebDriver, StubDriver>(), _reports.CreateTest(name));

    private static string[] LoggedIn(TestExecutionContext context) =>
        context.Report.Model.Logs.Select(log => log.Details).ToArray();

    // Each test runs on its own thread, as it does in a real run.
    private static void OnAnotherThread(Action action) =>
        Task.Factory.StartNew(action, TaskCreationOptions.LongRunning).GetAwaiter().GetResult();

    public class ExamplePage(IWebDriver driver) : BasePage(driver)
    {
        public void Log(string message) => Logger.LogInformation("{Message}", message);
    }

    // A driver that does nothing.
    public class StubDriver : DispatchProxy
    {
        protected override object? Invoke(MethodInfo? method, object?[]? args) => null;
    }
}

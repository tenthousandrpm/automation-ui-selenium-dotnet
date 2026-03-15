using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Tests;

[TestClass]
public class AssemblySetup
{
    [AssemblyInitialize]
    public static void InitializeReport(TestContext context)
    {
        ReportManager.Initialize();
    }

    [AssemblyCleanup]
    public static void FlushReport()
    {
        ReportManager.Flush();
    }
}

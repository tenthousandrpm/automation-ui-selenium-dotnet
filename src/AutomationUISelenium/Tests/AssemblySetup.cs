using Microsoft.VisualStudio.TestTools.UnitTesting;

[assembly: Parallelize(Workers = 4, Scope = ExecutionScope.MethodLevel)]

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

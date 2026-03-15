using System;
using System.IO;
using System.Threading;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;

namespace AutomationUISelenium.Tests;

public static class ReportManager
{
    private static ExtentReports _extent = null!;
    private static readonly ThreadLocal<ExtentTest> _test = new();

    public static ExtentTest CurrentTest => _test.Value!;

    public static void Initialize()
    {
        var reportsDir = Environment.GetEnvironmentVariable("REPORTS_DIR")
            ?? Path.Combine(AppContext.BaseDirectory, "Reports");
        var reportPath = Path.Combine(reportsDir, "index.html");
        Directory.CreateDirectory(Path.GetDirectoryName(reportPath)!);

        var reporter = new ExtentSparkReporter(reportPath);
        _extent = new ExtentReports();
        _extent.AttachReporter(reporter);
    }

    public static void CreateTest(string name) =>
        _test.Value = _extent.CreateTest(name);

    public static void Flush() => _extent.Flush();
}

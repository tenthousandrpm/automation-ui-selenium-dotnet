using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Core;

/// <summary>
/// Use in place of [TestMethod]. Re-attempts the test up to <c>maxRetries</c> times
/// before marking it as failed, guarding against transient network or timing failures.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public class RetryTestMethodAttribute(int maxRetries = 2) : TestMethodAttribute
{
    public override TestResult[] Execute(ITestMethod testMethod)
    {
        TestResult[] results = null!;
        for (var attempt = 1; attempt <= maxRetries + 1; attempt++)
        {
            results = base.Execute(testMethod);
            if (results[0].Outcome == UnitTestOutcome.Passed) break;
            if (attempt <= maxRetries)
                ReportManager.CurrentTest?.Warning(
                    $"Attempt {attempt} failed — retrying. {results[0].TestFailureException?.Message}");
        }
        return results;
    }
}

/// <summary>
/// Use in place of [DataTestMethod]. Each data row is retried independently.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public class RetryDataTestMethodAttribute(int maxRetries = 2) : DataTestMethodAttribute
{
    public override TestResult[] Execute(ITestMethod testMethod)
    {
        TestResult[] results = null!;
        for (var attempt = 1; attempt <= maxRetries + 1; attempt++)
        {
            results = base.Execute(testMethod);
            if (results[0].Outcome == UnitTestOutcome.Passed) break;
            if (attempt <= maxRetries)
                ReportManager.CurrentTest?.Warning(
                    $"Attempt {attempt} failed — retrying. {results[0].TestFailureException?.Message}");
        }
        return results;
    }
}

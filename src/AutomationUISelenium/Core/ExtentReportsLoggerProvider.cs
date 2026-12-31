using System;
using AventStack.ExtentReports;
using Microsoft.Extensions.Logging;

namespace AutomationUISelenium.Core;

public class ExtentReportsLoggerProvider(ExtentTest report) : ILoggerProvider
{
    public ILogger CreateLogger(string categoryName) => new ExtentReportsLogger(categoryName, report);
    public void Dispose() { }
}

public class ExtentReportsLogger(string categoryName, ExtentTest report) : ILogger
{
    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

    public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Information;

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
        Func<TState, Exception?, string> formatter)
    {
        if (!IsEnabled(logLevel)) return;

        var message = $"[{categoryName}] {formatter(state, exception)}";

        switch (logLevel)
        {
            case LogLevel.Warning:
                report.Warning(message);
                break;
            case LogLevel.Error:
            case LogLevel.Critical:
                report.Fail(message);
                break;
            default:
                report.Info(message);
                break;
        }
    }
}

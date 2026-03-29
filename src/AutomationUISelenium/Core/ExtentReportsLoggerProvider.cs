using System;
using Microsoft.Extensions.Logging;

namespace AutomationUISelenium.Core;

public class ExtentReportsLoggerProvider : ILoggerProvider
{
    public ILogger CreateLogger(string categoryName) => new ExtentReportsLogger(categoryName);
    public void Dispose() { }
}

public class ExtentReportsLogger(string categoryName) : ILogger
{
    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

    public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Information;

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
        Func<TState, Exception?, string> formatter)
    {
        if (!IsEnabled(logLevel)) return;

        var message = $"[{categoryName}] {formatter(state, exception)}";
        var test = ReportManager.CurrentTest;

        switch (logLevel)
        {
            case LogLevel.Warning:
                test?.Warning(message);
                break;
            case LogLevel.Error:
            case LogLevel.Critical:
                test?.Fail(message);
                break;
            default:
                test?.Info(message);
                break;
        }
    }
}

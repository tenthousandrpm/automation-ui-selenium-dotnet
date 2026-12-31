using System.Threading;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace AutomationUISelenium.Core;

/// <summary>
/// Gives pages and workflows the logger of the test they belong to.
/// Each test runs on its own thread, so each thread has its own factory.
/// Tests must not be async: after an await, a test can continue on another thread.
/// </summary>
public static class AppLoggerFactory
{
    private static readonly ThreadLocal<ILoggerFactory> _factory = new(() => NullLoggerFactory.Instance);

    public static void Initialize(ILoggerFactory factory) => _factory.Value = factory;

    public static ILogger CreateLogger(string categoryName) => _factory.Value!.CreateLogger(categoryName);
}

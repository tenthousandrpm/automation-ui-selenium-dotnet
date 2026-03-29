using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace AutomationUISelenium.Core;

public static class AppLoggerFactory
{
    private static ILoggerFactory _factory = NullLoggerFactory.Instance;

    public static void Initialize(ILoggerFactory factory) => _factory = factory;

    public static ILogger CreateLogger(string categoryName) => _factory.CreateLogger(categoryName);
}

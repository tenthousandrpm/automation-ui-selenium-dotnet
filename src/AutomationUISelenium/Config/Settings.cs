using System;
using Microsoft.Extensions.Configuration;

namespace AutomationUISelenium.Config;

public static class Settings
{
    public static readonly TestSettings Current;

    static Settings()
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.local.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        Current = config.Get<TestSettings>()!;
    }
}

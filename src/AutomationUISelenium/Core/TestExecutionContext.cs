using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using AventStack.ExtentReports;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OpenQA.Selenium;

namespace AutomationUISelenium.Core;

public class TestExecutionContext : IDisposable
{
    private static readonly IReadOnlyList<Type> _pageAndWorkflowTypes =
    [
        .. Assembly.GetExecutingAssembly().GetTypes()
            .Where(t => !t.IsAbstract && (t.IsSubclassOf(typeof(BasePage))
                                       || t.IsSubclassOf(typeof(BaseWorkflow))))
    ];

    private readonly ServiceProvider _services;

    public IWebDriver Driver { get; }
    public string TestName { get; }
    public ExtentTest Report { get; }
    public Dictionary<string, object?> Data { get; } = [];

    public TestExecutionContext(string testName, IWebDriver driver, ExtentTest report)
    {
        TestName = testName;
        Driver = driver;
        Report = report;

        var services = new ServiceCollection();
        services.AddSingleton(driver);
        services.AddLogging(builder =>
        {
            builder.SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Information);
            builder.AddConsole();
            builder.AddProvider(new ExtentReportsLoggerProvider(report));
        });

        foreach (var type in _pageAndWorkflowTypes)
            services.AddTransient(type);

        _services = services.BuildServiceProvider();
        AppLoggerFactory.Initialize(_services.GetRequiredService<ILoggerFactory>());
    }

    public T GetPage<T>() where T : BasePage
        => _services.GetRequiredService<T>();

    public T GetWorkflow<T>() where T : BaseWorkflow
        => _services.GetRequiredService<T>();

    public void Dispose()
    {
        Driver.Quit();
        _services.Dispose();
    }
}

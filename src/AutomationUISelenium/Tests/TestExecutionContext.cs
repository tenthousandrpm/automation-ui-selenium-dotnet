using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using AutomationUISelenium.Pages;
using AutomationUISelenium.Workflows;
using AventStack.ExtentReports;
using Microsoft.Extensions.DependencyInjection;
using OpenQA.Selenium;

namespace AutomationUISelenium.Tests;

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
    public static ExtentTest Report => ReportManager.CurrentTest;
    public Dictionary<string, object?> Data { get; } = [];

    public TestExecutionContext(string testName, IWebDriver driver)
    {
        TestName = testName;
        Driver = driver;

        var services = new ServiceCollection();
        services.AddSingleton(driver);

        foreach (var type in _pageAndWorkflowTypes)
            services.AddTransient(type);

        _services = services.BuildServiceProvider();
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

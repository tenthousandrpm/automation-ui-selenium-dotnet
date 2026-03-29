using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Core;

/// <summary>
/// Marks a test or class as part of the smoke suite.
/// Smoke tests run on every push for a fast health check.
/// They are also included in the full regression run on pull requests.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class SmokeAttribute : TestCategoryBaseAttribute
{
    public override IList<string> TestCategories { get; } = ["Smoke"];
}

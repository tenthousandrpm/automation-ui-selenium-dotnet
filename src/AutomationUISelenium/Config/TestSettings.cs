namespace AutomationUISelenium.Config;

public class TestSettings
{
    public string BaseUrl { get; set; } = string.Empty;
    public bool Headless { get; set; } = true;
    public int TimeoutSeconds { get; set; } = 10;
    public string? SeleniumHub { get; set; }
    public string Browser { get; set; } = "chrome";
    public string ReportsDir { get; set; } = string.Empty;
}

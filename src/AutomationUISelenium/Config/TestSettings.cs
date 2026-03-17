namespace AutomationUISelenium.Config;

public class TestSettings
{
    public string BaseUrl { get; set; } = "https://example.com";
    public bool Headless { get; set; } = true;
    public int TimeoutSeconds { get; set; } = 10;
    public string? SeleniumHub { get; set; }
    public string ReportsDir { get; set; } = string.Empty;
}

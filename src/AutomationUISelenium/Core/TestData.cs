namespace AutomationUISelenium.Core;

public static class TestData
{
    public static class Users
    {
        public static readonly UserProfile Standard = new("tomsmith", "SuperSecretPassword!");
    }
}

public record UserProfile(string Username, string Password);

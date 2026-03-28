using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;

namespace AutomationUISelenium.Pages;

public class HomePage : BasePage
{
    private readonly By _formAuthLink = By.LinkText("Form Authentication");
    private readonly By _statusCodesLink = By.LinkText("Status Codes");
    private readonly By _dropdownLink = By.LinkText("Dropdown");

    public HomePage(IWebDriver driver) : base(driver) { }

    public LoginPage ClickFormAuthenticationLink()
    {
        Wait.Until(ExpectedConditions.ElementToBeClickable(_formAuthLink)).Click();
        return new LoginPage(Driver);
    }

    public StatusCodesPage ClickStatusCodesLink()
    {
        Wait.Until(ExpectedConditions.ElementToBeClickable(_statusCodesLink)).Click();
        return new StatusCodesPage(Driver);
    }

    public DropdownPage ClickDropdownLink()
    {
        Wait.Until(ExpectedConditions.ElementToBeClickable(_dropdownLink)).Click();
        return new DropdownPage(Driver);
    }
}

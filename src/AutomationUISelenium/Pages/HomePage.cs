using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;

namespace AutomationUISelenium.Pages;

public class HomePage : BasePage
{
    private readonly By _formAuthLink = By.LinkText("Form Authentication");
    private readonly By _statusCodesLink = By.LinkText("Status Codes");
    private readonly By _dropdownLink = By.LinkText("Dropdown");
    private readonly By _checkboxesLink = By.LinkText("Checkboxes");
    private readonly By _keyPressesLink = By.LinkText("Key Presses");
    private readonly By _brokenImagesLink = By.LinkText("Broken Images");
    private readonly By _hoversLink = By.LinkText("Hovers");
    private readonly By _challengingDomLink = By.LinkText("Challenging DOM");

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

    public CheckboxesPage ClickCheckboxesLink()
    {
        Wait.Until(ExpectedConditions.ElementToBeClickable(_checkboxesLink)).Click();
        return new CheckboxesPage(Driver);
    }

    public KeyPressesPage ClickKeyPressesLink()
    {
        Wait.Until(ExpectedConditions.ElementToBeClickable(_keyPressesLink)).Click();
        return new KeyPressesPage(Driver);
    }

    public BrokenImagesPage ClickBrokenImagesLink()
    {
        Wait.Until(ExpectedConditions.ElementToBeClickable(_brokenImagesLink)).Click();
        return new BrokenImagesPage(Driver);
    }

    public HoversPage ClickHoversLink()
    {
        Wait.Until(ExpectedConditions.ElementToBeClickable(_hoversLink)).Click();
        return new HoversPage(Driver);
    }

    public ChallengingDomPage ClickChallengingDomLink()
    {
        Wait.Until(ExpectedConditions.ElementToBeClickable(_challengingDomLink)).Click();
        return new ChallengingDomPage(Driver);
    }
}

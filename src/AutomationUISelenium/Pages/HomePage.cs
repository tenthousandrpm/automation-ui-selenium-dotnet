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
    private readonly By _horizontalSliderLink = By.LinkText("Horizontal Slider");
    private readonly By _contextMenuLink = By.LinkText("Context Menu");
    private readonly By _sortableDataTablesLink = By.LinkText("Sortable Data Tables");
    private readonly By _notificationMessagesLink = By.LinkText("Notification Messages");
    private readonly By _addRemoveElementsLink = By.LinkText("Add/Remove Elements");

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

    public HorizontalSliderPage ClickHorizontalSliderLink()
    {
        Wait.Until(ExpectedConditions.ElementToBeClickable(_horizontalSliderLink)).Click();
        return new HorizontalSliderPage(Driver);
    }

    public ContextMenuPage ClickContextMenuLink()
    {
        Wait.Until(ExpectedConditions.ElementToBeClickable(_contextMenuLink)).Click();
        return new ContextMenuPage(Driver);
    }

    public SortableDataTablesPage ClickSortableDataTablesLink()
    {
        Wait.Until(ExpectedConditions.ElementToBeClickable(_sortableDataTablesLink)).Click();
        return new SortableDataTablesPage(Driver);
    }

    public NotificationMessagesPage ClickNotificationMessagesLink()
    {
        Wait.Until(ExpectedConditions.ElementToBeClickable(_notificationMessagesLink)).Click();
        return new NotificationMessagesPage(Driver);
    }

    public AddRemoveElementsPage ClickAddRemoveElementsLink()
    {
        Wait.Until(ExpectedConditions.ElementToBeClickable(_addRemoveElementsLink)).Click();
        return new AddRemoveElementsPage(Driver);
    }
}

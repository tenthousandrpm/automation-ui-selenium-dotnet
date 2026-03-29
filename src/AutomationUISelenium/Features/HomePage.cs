using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;
using AutomationUISelenium.Core;
using AutomationUISelenium.Features.Authentication;
using AutomationUISelenium.Features.HttpNavigation;
using AutomationUISelenium.Features.FormControls;
using AutomationUISelenium.Features.MediaValidation;
using AutomationUISelenium.Features.MouseInteractions;
using AutomationUISelenium.Features.ChallengingDom;
using AutomationUISelenium.Features.DataDisplay;
using AutomationUISelenium.Features.Dialogs;
using AutomationUISelenium.Features.DynamicContent;
using AutomationUISelenium.Features.WindowManagement;
using AutomationUISelenium.Features.FileHandling;

namespace AutomationUISelenium.Features;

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
    private readonly By _fileUploadLink = By.LinkText("File Upload");
    private readonly By _nestedFramesLink = By.LinkText("Nested Frames");
    private readonly By _multipleWindowsLink = By.LinkText("Multiple Windows");
    private readonly By _javaScriptAlertsLink = By.LinkText("JavaScript Alerts");
    private readonly By _dynamicLoadingLink = By.LinkText("Dynamic Loading");
    private readonly By _dynamicControlsLink = By.LinkText("Dynamic Controls");

    public HomePage(IWebDriver driver) : base(driver) { }

    public LoginPage ClickFormAuthenticationLink()
    {
        Logger.LogInformation("Clicking Form Authentication link");
        Wait.Until(ExpectedConditions.ElementToBeClickable(_formAuthLink)).Click();
        return new LoginPage(Driver);
    }

    public StatusCodesPage ClickStatusCodesLink()
    {
        Logger.LogInformation("Clicking Status Codes link");
        Wait.Until(ExpectedConditions.ElementToBeClickable(_statusCodesLink)).Click();
        return new StatusCodesPage(Driver);
    }

    public DropdownPage ClickDropdownLink()
    {
        Logger.LogInformation("Clicking Dropdown link");
        Wait.Until(ExpectedConditions.ElementToBeClickable(_dropdownLink)).Click();
        return new DropdownPage(Driver);
    }

    public CheckboxesPage ClickCheckboxesLink()
    {
        Logger.LogInformation("Clicking Checkboxes link");
        Wait.Until(ExpectedConditions.ElementToBeClickable(_checkboxesLink)).Click();
        return new CheckboxesPage(Driver);
    }

    public KeyPressesPage ClickKeyPressesLink()
    {
        Logger.LogInformation("Clicking Key Presses link");
        Wait.Until(ExpectedConditions.ElementToBeClickable(_keyPressesLink)).Click();
        return new KeyPressesPage(Driver);
    }

    public BrokenImagesPage ClickBrokenImagesLink()
    {
        Logger.LogInformation("Clicking Broken Images link");
        Wait.Until(ExpectedConditions.ElementToBeClickable(_brokenImagesLink)).Click();
        return new BrokenImagesPage(Driver);
    }

    public HoversPage ClickHoversLink()
    {
        Logger.LogInformation("Clicking Hovers link");
        Wait.Until(ExpectedConditions.ElementToBeClickable(_hoversLink)).Click();
        return new HoversPage(Driver);
    }

    public ChallengingDomPage ClickChallengingDomLink()
    {
        Logger.LogInformation("Clicking Challenging DOM link");
        Wait.Until(ExpectedConditions.ElementToBeClickable(_challengingDomLink)).Click();
        return new ChallengingDomPage(Driver);
    }

    public HorizontalSliderPage ClickHorizontalSliderLink()
    {
        Logger.LogInformation("Clicking Horizontal Slider link");
        Wait.Until(ExpectedConditions.ElementToBeClickable(_horizontalSliderLink)).Click();
        return new HorizontalSliderPage(Driver);
    }

    public ContextMenuPage ClickContextMenuLink()
    {
        Logger.LogInformation("Clicking Context Menu link");
        Wait.Until(ExpectedConditions.ElementToBeClickable(_contextMenuLink)).Click();
        return new ContextMenuPage(Driver);
    }

    public SortableDataTablesPage ClickSortableDataTablesLink()
    {
        Logger.LogInformation("Clicking Sortable Data Tables link");
        Wait.Until(ExpectedConditions.ElementToBeClickable(_sortableDataTablesLink)).Click();
        return new SortableDataTablesPage(Driver);
    }

    public NotificationMessagesPage ClickNotificationMessagesLink()
    {
        Logger.LogInformation("Clicking Notification Messages link");
        Wait.Until(ExpectedConditions.ElementToBeClickable(_notificationMessagesLink)).Click();
        return new NotificationMessagesPage(Driver);
    }

    public AddRemoveElementsPage ClickAddRemoveElementsLink()
    {
        Logger.LogInformation("Clicking Add/Remove Elements link");
        Wait.Until(ExpectedConditions.ElementToBeClickable(_addRemoveElementsLink)).Click();
        return new AddRemoveElementsPage(Driver);
    }

    public FileUploadPage ClickFileUploadLink()
    {
        Logger.LogInformation("Clicking File Upload link");
        Wait.Until(ExpectedConditions.ElementToBeClickable(_fileUploadLink)).Click();
        return new FileUploadPage(Driver);
    }

    public NestedFramesPage ClickNestedFramesLink()
    {
        Logger.LogInformation("Clicking Nested Frames link");
        Wait.Until(ExpectedConditions.ElementToBeClickable(_nestedFramesLink)).Click();
        return new NestedFramesPage(Driver);
    }

    public MultipleWindowsPage ClickMultipleWindowsLink()
    {
        Logger.LogInformation("Clicking Multiple Windows link");
        Wait.Until(ExpectedConditions.ElementToBeClickable(_multipleWindowsLink)).Click();
        return new MultipleWindowsPage(Driver);
    }

    public JavaScriptAlertsPage ClickJavaScriptAlertsLink()
    {
        Logger.LogInformation("Clicking JavaScript Alerts link");
        Wait.Until(ExpectedConditions.ElementToBeClickable(_javaScriptAlertsLink)).Click();
        return new JavaScriptAlertsPage(Driver);
    }

    public DynamicLoadingPage ClickDynamicLoadingLink()
    {
        Logger.LogInformation("Clicking Dynamic Loading link");
        Wait.Until(ExpectedConditions.ElementToBeClickable(_dynamicLoadingLink)).Click();
        return new DynamicLoadingPage(Driver);
    }

    public DynamicControlsPage ClickDynamicControlsLink()
    {
        Logger.LogInformation("Clicking Dynamic Controls link");
        Wait.Until(ExpectedConditions.ElementToBeClickable(_dynamicControlsLink)).Click();
        return new DynamicControlsPage(Driver);
    }
}

using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;
using AutomationUISelenium.Core;

namespace AutomationUISelenium.Features.Dialogs;

public class JavaScriptAlertsPage : BasePage
{
    private readonly By _jsAlertButton = By.XPath("//button[text()='Click for JS Alert']");
    private readonly By _jsConfirmButton = By.XPath("//button[text()='Click for JS Confirm']");
    private readonly By _jsPromptButton = By.XPath("//button[text()='Click for JS Prompt']");
    private readonly By _result = By.Id("result");

    public JavaScriptAlertsPage(IWebDriver driver) : base(driver)
    {
        Wait.Until(ExpectedConditions.ElementIsVisible(_jsPromptButton));
    }

    public void AcceptAlert()
    {
        Driver.FindElement(_jsAlertButton).Click();
        Wait.Until(ExpectedConditions.AlertIsPresent()).Accept();
    }

    public void AcceptConfirm()
    {
        Driver.FindElement(_jsConfirmButton).Click();
        Wait.Until(ExpectedConditions.AlertIsPresent()).Accept();
    }

    public void DismissConfirm()
    {
        Driver.FindElement(_jsConfirmButton).Click();
        Wait.Until(ExpectedConditions.AlertIsPresent()).Dismiss();
    }

    public void SubmitPrompt(string text)
    {
        Driver.FindElement(_jsPromptButton).Click();
        var alert = Wait.Until(ExpectedConditions.AlertIsPresent());
        alert.SendKeys(text);
        alert.Accept();
    }

    public string GetResult()
    {
        return Wait.Until(ExpectedConditions.ElementIsVisible(_result)).Text;
    }
}

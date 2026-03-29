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
        Logger.LogInformation("Clicking JS Alert button and accepting alert");
        Driver.FindElement(_jsAlertButton).Click();
        Wait.Until(ExpectedConditions.AlertIsPresent()).Accept();
    }

    public void AcceptConfirm()
    {
        Logger.LogInformation("Clicking JS Confirm button and accepting");
        Driver.FindElement(_jsConfirmButton).Click();
        Wait.Until(ExpectedConditions.AlertIsPresent()).Accept();
    }

    public void DismissConfirm()
    {
        Logger.LogInformation("Clicking JS Confirm button and dismissing");
        Driver.FindElement(_jsConfirmButton).Click();
        Wait.Until(ExpectedConditions.AlertIsPresent()).Dismiss();
    }

    public void SubmitPrompt(string text)
    {
        Logger.LogInformation("Clicking JS Prompt button and submitting: {Text}", text);
        Driver.FindElement(_jsPromptButton).Click();
        var alert = Wait.Until(ExpectedConditions.AlertIsPresent());
        alert.SendKeys(text);
        alert.Accept();
    }

    public string GetResult()
    {
        Logger.LogInformation("Getting alert result text");
        return Wait.Until(ExpectedConditions.ElementIsVisible(_result)).Text;
    }
}

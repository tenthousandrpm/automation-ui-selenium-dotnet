using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;
using AutomationUISelenium.Core;

namespace AutomationUISelenium.Features.FileHandling;

public class FileUploadPage : BasePage
{
    private readonly By _fileInput = By.Id("file-upload");
    private readonly By _uploadButton = By.Id("file-submit");
    private readonly By _uploadedFilename = By.Id("uploaded-files");

    public FileUploadPage(IWebDriver driver) : base(driver)
    {
        Wait.Until(ExpectedConditions.ElementIsVisible(_fileInput));
    }

    public void UploadFile(string filePath)
    {
        Driver.FindElement(_fileInput).SendKeys(filePath);
        Driver.FindElement(_uploadButton).Click();
    }

    public string GetUploadedFilename()
    {
        return Wait.Until(ExpectedConditions.ElementIsVisible(_uploadedFilename)).Text;
    }
}

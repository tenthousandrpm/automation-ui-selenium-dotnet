using System.IO;
using AutomationUISelenium.Core;
using AutomationUISelenium.Features;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Features.FileHandling;

[TestClass]
public class FileUploadTests : AppBaseTest
{
    [RetryTestMethod]
    public void UploadedFileIsConfirmed()
    {
        var filePath = Path.Combine(Path.GetTempPath(), "upload-test.txt");
        File.WriteAllText(filePath, "selenium upload test");

        try
        {
            var page = NavigateHome().ClickFileUploadLink();

            page.UploadFile(filePath);

            StringAssert.Contains(page.GetUploadedFilename(), Path.GetFileName(filePath));
        }
        finally
        {
            File.Delete(filePath);
        }
    }
}

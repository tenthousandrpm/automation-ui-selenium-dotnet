using System.IO;
using AutomationUISelenium.Workflows;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Tests;

[TestClass]
public class FileUploadTests : BaseTest
{
    [TestMethod]
    public void UploadedFileIsConfirmed()
    {
        var filePath = Path.Combine(Path.GetTempPath(), "upload-test.txt");
        File.WriteAllText(filePath, "selenium upload test");

        try
        {
            var page = Context.GetWorkflow<FileUploadWorkflow>().NavigateTo();

            page.UploadFile(filePath);

            StringAssert.Contains(page.GetUploadedFilename(), Path.GetFileName(filePath));
        }
        finally
        {
            File.Delete(filePath);
        }
    }
}

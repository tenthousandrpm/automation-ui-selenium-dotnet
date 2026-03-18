using System.Threading;
using AutomationUISelenium.Config;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace AutomationUISelenium.Pages;

public class ProductsPage : BasePage
{
    private readonly By _productCards = By.CssSelector("a[data-test^='product-']");

    public ProductsPage(IWebDriver driver) : base(driver) { }

    public void NavigateTo() =>
        Driver.Navigate().GoToUrl(Settings.Current.BaseUrl);

    public void FilterByCategory(string categoryName)
    {
        var label = Wait.Until(ExpectedConditions.ElementIsVisible(
            By.XPath($"//label[normalize-space()='{categoryName}']")));
        label.Click();
        // Wait for the product list to refresh after filtering
        Thread.Sleep(1500);
        Wait.Until(ExpectedConditions.ElementIsVisible(_productCards));
    }

    public string ClickFirstProduct()
    {
        var firstProduct = Wait.Until(ExpectedConditions.ElementIsVisible(_productCards));
        var productName  = firstProduct.FindElement(By.CssSelector("[data-test='product-name']")).Text.Trim();
        firstProduct.Click();
        return productName;
    }
}
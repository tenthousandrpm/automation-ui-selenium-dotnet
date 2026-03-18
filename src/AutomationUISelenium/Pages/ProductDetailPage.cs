using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace AutomationUISelenium.Pages;

public class ProductDetailPage : BasePage
{
    private readonly By _addToCartButton = By.CssSelector("[data-test='add-to-cart']");

    public ProductDetailPage(IWebDriver driver) : base(driver) { }

    public void AddToCart()
    {
        Wait.Until(ExpectedConditions.ElementToBeClickable(_addToCartButton)).Click();
    }
}
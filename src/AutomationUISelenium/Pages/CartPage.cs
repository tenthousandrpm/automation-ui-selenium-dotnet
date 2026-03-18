using System.Collections.Generic;
using System.Linq;
using AutomationUISelenium.Config;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace AutomationUISelenium.Pages;

public class CartPage : BasePage
{
    private readonly By _cartItems = By.CssSelector("[data-test='product-title']");

    public CartPage(IWebDriver driver) : base(driver) { }

    public void NavigateTo() =>
        Driver.Navigate().GoToUrl($"{Settings.Current.BaseUrl}/checkout");

    public IList<string> GetCartProductNames()
    {
        var items = Wait.Until(ExpectedConditions.VisibilityOfAllElementsLocatedBy(_cartItems));
        return items.Select(e => e.Text.Trim()).ToList();
    }
}
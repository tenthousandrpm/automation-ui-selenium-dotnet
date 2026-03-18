using System.Linq;
using System.Threading;
using AutomationUISelenium.Pages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AutomationUISelenium.Tests;

[TestClass]
public class ShoppingCartTests : BaseTest
{
    private const string UserEmail    = "customer@practicesoftwaretesting.com";
    private const string UserPassword = "welcome01";

    [TestMethod]
    [TestCategory("Critical")]
    public void AddedProductAppearsInCart()
    {
        var loginPage = new LoginPage(Driver);
        loginPage.NavigateTo();
        loginPage.Login(UserEmail, UserPassword);
        Thread.Sleep(1000);

        var productsPage = new ProductsPage(Driver);
        productsPage.NavigateTo();
        Thread.Sleep(1000);
        productsPage.FilterByCategory("Screwdriver");
        Thread.Sleep(1000);
        var productName = productsPage.ClickFirstProduct();
        Thread.Sleep(1000);

        var detailPage = new ProductDetailPage(Driver);
        detailPage.AddToCart();
        Thread.Sleep(1000);

        var cartPage = new CartPage(Driver);
        cartPage.NavigateTo();
        Thread.Sleep(1000);

        var cartItems = cartPage.GetCartProductNames();
        Assert.IsTrue(
            cartItems.Any(item => item == productName),
            $"Expected '{productName}' in cart but found: [{string.Join(", ", cartItems)}]");
    }
}
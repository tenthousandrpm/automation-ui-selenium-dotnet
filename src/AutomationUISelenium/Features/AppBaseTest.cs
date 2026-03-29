using AutomationUISelenium.Config;
using AutomationUISelenium.Core;

namespace AutomationUISelenium.Features;

public abstract class AppBaseTest : BaseTest
{
    protected HomePage NavigateHome()
    {
        var homePage = new HomePage(Context.Driver);
        homePage.NavigateTo(Settings.Current.BaseUrl);
        return homePage;
    }
}

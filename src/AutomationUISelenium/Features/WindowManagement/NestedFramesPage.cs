using System;
using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;
using AutomationUISelenium.Core;

namespace AutomationUISelenium.Features.WindowManagement;

public class NestedFramesPage : BasePage
{
    public const string TopFrame = "frame-top";
    public const string BottomFrame = "frame-bottom";
    public const string LeftFrame = "frame-left";
    public const string MiddleFrame = "frame-middle";
    public const string RightFrame = "frame-right";

    public NestedFramesPage(IWebDriver driver) : base(driver)
    {
        Wait.Until(ExpectedConditions.FrameToBeAvailableAndSwitchToIt(BottomFrame));
        Driver.SwitchTo().DefaultContent();
    }

    /// <summary>
    /// Switches into a chain of frames and returns the body text.
    /// Resets to the top-level document after reading.
    /// </summary>
    public string GetFrameText(params string[] frameChain)
    {
        Logger.LogInformation("Getting text from frame chain: {FrameChain}", string.Join(" > ", frameChain));
        Driver.SwitchTo().DefaultContent();
        foreach (var frame in frameChain)
            Driver.SwitchTo().Frame(frame);
        var text = Driver.FindElement(By.TagName("body")).Text;
        Driver.SwitchTo().DefaultContent();
        return text;
    }
}

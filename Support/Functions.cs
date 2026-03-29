using NLog;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SeleniumReqnrollCSharp.Support;

public class Functions
{
    public static Logger Logger = LogManager.GetLogger("debugger");

    /// <summary>
    /// Waits until the specified element is displayed on the page.
    /// Repeats the check up to counterInSeconds times, waiting 1 second between each attempt.
    /// </summary>
    public static bool WaitUntil(IWebDriver driver, By by, int counterInSeconds)
    {
        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        Thread.Sleep(1000);

        bool isElementPresent = false;
        for (int i = 0; i < counterInSeconds; i++)
        {
            try
            {
                wait.Until(d => d.FindElement(by).Enabled);
                isElementPresent = true;
                break;
            }
            catch (UnhandledAlertException)
            {
                Logger.Warn("UnhandledAlertException try to find after set intervals");
            }
            catch (WebDriverTimeoutException)
            {
                Logger.Warn("WebDriverTimeoutException try to find after set intervals");
            }
            catch (NoSuchElementException)
            {
                Logger.Warn("NoSuchElementException try to find after set intervals");
            }
        }
        return isElementPresent;
    }

    public static ICollection<IWebElement> GetElements(IWebDriver driver, By by, int counter)
    {
        WaitUntil(driver, by, counter);
        return driver.FindElements(by);
    }

    public static void ScrollAndClick(IWebDriver driver, By by, int counter)
    {
        var element = driver.FindElement(by);
        for (int i = 0; i < counter; i++)
        {
            try
            {
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({behavior: 'auto'});", element);
                element.Click();
                break;
            }
            catch (ElementClickInterceptedException)
            {
                Logger.Warn("ElementClickInterceptedException scroll and trying to click again");
            }
        }
    }

    public static byte[] TakeScreenshot(IWebDriver driver)
    {
        try
        {
            return ((ITakesScreenshot)driver).GetScreenshot().AsByteArray;
        }
        catch
        {
            return [];
        }
    }
}

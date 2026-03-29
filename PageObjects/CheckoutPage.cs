using OpenQA.Selenium;
using SeleniumReqnrollCSharp.Support;

namespace SeleniumReqnrollCSharp.PageObjects;

public class CheckoutPage
{
    private static By FirstNameField => By.Id("first-name");
    private static By LastNameField => By.Id("last-name");
    private static By PostalCodeField => By.Id("postal-code");
    private static By ContinueButton => By.Id("continue");
    private static By FinishButton => By.Id("finish");
    private static By CompleteHeader => By.CssSelector(".complete-header");

    public static void FillCheckoutInfo(IWebDriver driver, string firstName, string lastName, string postalCode)
    {
        Functions.WaitUntil(driver, FirstNameField, 5);
        driver.FindElement(FirstNameField).SendKeys(firstName);
        driver.FindElement(LastNameField).SendKeys(lastName);
        driver.FindElement(PostalCodeField).SendKeys(postalCode);
        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", driver.FindElement(ContinueButton));
        Functions.WaitUntil(driver, FinishButton, 5);
    }

    public static bool IsProductInCheckout(IWebDriver driver, string productName)
    {
        Functions.WaitUntil(driver, By.CssSelector(".cart_item"), 3);
        var items = driver.FindElements(By.CssSelector(".cart_item"));
        return items.Any(item => item.FindElement(By.CssSelector(".inventory_item_name")).Text == productName);
    }

    public static void CompleteOrder(IWebDriver driver)
    {
        Functions.WaitUntil(driver, FinishButton, 3);
        driver.FindElement(FinishButton).Click();
    }

    public static string GetCompleteHeader(IWebDriver driver)
    {
        Functions.WaitUntil(driver, CompleteHeader, 3);
        return driver.FindElement(CompleteHeader).Text;
    }
}

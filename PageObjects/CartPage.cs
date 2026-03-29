using OpenQA.Selenium;
using SeleniumReqnrollCSharp.Support;

namespace SeleniumReqnrollCSharp.PageObjects;

public class CartPage
{
    private static By CheckoutButton => By.Id("checkout");
    private static By CartItems => By.CssSelector(".cart_item");

    public static bool IsProductInCart(IWebDriver driver, string productName)
    {
        var items = driver.FindElements(CartItems);
        return items.Any(item => item.FindElement(By.CssSelector(".inventory_item_name")).Text == productName);
    }

    public static void RemoveProduct(IWebDriver driver, string productName)
    {
        var items = driver.FindElements(CartItems);
        foreach (var item in items)
        {
            var name = item.FindElement(By.CssSelector(".inventory_item_name"));
            if (name.Text == productName)
            {
                item.FindElement(By.CssSelector("button[id^='remove']")).Click();
                return;
            }
        }
    }

    public static void Checkout(IWebDriver driver)
    {
        Functions.WaitUntil(driver, CheckoutButton, 3);
        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", driver.FindElement(CheckoutButton));
        Functions.WaitUntil(driver, By.Id("first-name"), 5);
    }
}

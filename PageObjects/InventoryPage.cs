using OpenQA.Selenium;
using SeleniumReqnrollCSharp.Support;

namespace SeleniumReqnrollCSharp.PageObjects;

public class InventoryPage
{
    private static By ProductNames => By.CssSelector(".inventory_item_name");
    private static By CartLink => By.CssSelector(".shopping_cart_link");
    private static By MenuButton => By.Id("react-burger-menu-btn");
    private static By LogoutLink => By.Id("logout_sidebar_link");

    public static IList<string> GetAllProductNames(IWebDriver driver)
    {
        Functions.WaitUntil(driver, ProductNames, 3);
        var elements = driver.FindElements(ProductNames);
        return elements.Select(e => e.Text).ToList();
    }

    public static void AddProductToCart(IWebDriver driver, string productName)
    {
        Functions.WaitUntil(driver, By.CssSelector(".inventory_item"), 3);
        var items = driver.FindElements(By.CssSelector(".inventory_item"));
        Functions.Logger.Info($"    Found {items.Count} inventory items");
        foreach (var item in items)
        {
            var name = item.FindElement(By.CssSelector(".inventory_item_name"));
            if (name.Text == productName)
            {
                var btn = item.FindElement(By.CssSelector("button"));
                Functions.Logger.Info($"    Clicking button '{btn.Text}' id='{btn.GetAttribute("id")}' for '{productName}'");
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", btn);
                Thread.Sleep(500);
                var btnAfter = item.FindElement(By.CssSelector("button"));
                Functions.Logger.Info($"    Button after click: '{btnAfter.Text}'");
                return;
            }
        }
        throw new Exception($"Product '{productName}' not found");
    }

    public static void GoToCart(IWebDriver driver)
    {
        Functions.WaitUntil(driver, CartLink, 3);
        var cartElement = driver.FindElement(CartLink);
        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", cartElement);
        Functions.WaitUntil(driver, By.Id("checkout"), 5);
    }

    public static void Logout(IWebDriver driver)
    {
        driver.FindElement(MenuButton).Click();
        Functions.WaitUntil(driver, LogoutLink, 3);
        var logoutElement = driver.FindElement(LogoutLink);
        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", logoutElement);
        Functions.WaitUntil(driver, By.Id("login-button"), 5);
    }
}

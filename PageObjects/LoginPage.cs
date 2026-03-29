using OpenQA.Selenium;
using SeleniumReqnrollCSharp.Support;

namespace SeleniumReqnrollCSharp.PageObjects;

public class LoginPage
{
    private static By UsernameField => By.Id("user-name");
    private static By PasswordField => By.Id("password");
    private static By LoginButton => By.Id("login-button");

    public class LoginCommand(IWebDriver driver, string username)
    {
        private string _password = string.Empty;

        public LoginCommand WithPassword(string password)
        {
            _password = password;
            return this;
        }

        public void Login()
        {
            Functions.WaitUntil(driver, UsernameField, 3);
            driver.FindElement(UsernameField).SendKeys(username);
            driver.FindElement(PasswordField).SendKeys(_password);
            driver.FindElement(LoginButton).Click();
        }
    }

    public static LoginCommand LoginAs(IWebDriver driver, string username) => new(driver, username);

    public static bool IsLoginPageDisplayed(IWebDriver driver)
    {
        return Functions.WaitUntil(driver, LoginButton, 10);
    }
}

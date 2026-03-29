using OpenQA.Selenium;
using SeleniumReqnrollCSharp.Hooks;
using SeleniumReqnrollCSharp.PageObjects;
using Shouldly;

namespace SeleniumReqnrollCSharp.Steps;

[Binding]
public sealed class LoginLogoutSteps(ScenarioContext scenarioContext)
{
    private IWebDriver Driver => TestHooks.GetDriver(scenarioContext);

    [Given("Login to the application")]
    public void GivenLoginToTheApplication()
    {
        LoginPage.LoginAs(Driver, TestHooks.Username).WithPassword(TestHooks.Password).Login();
        Driver.Url.ShouldContain("inventory");
    }

    [When("Open menu and click on Logout")]
    public void WhenOpenMenuAndClickOnLogout()
    {
        InventoryPage.Logout(Driver);
    }

    [Then("Validate user is logged out")]
    public void ThenValidateUserIsLoggedOut()
    {
        LoginPage.IsLoginPageDisplayed(Driver).ShouldBeTrue();
    }
}

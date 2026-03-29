using OpenQA.Selenium;
using SeleniumReqnrollCSharp.Hooks;
using SeleniumReqnrollCSharp.PageObjects;
using Shouldly;

namespace SeleniumReqnrollCSharp.Steps;

[Binding]
public sealed class SauceDemoSteps(ScenarioContext scenarioContext)
{
    private IWebDriver Driver => TestHooks.GetDriver(scenarioContext);

    [Then("Validate all products exist")]
    public void ThenValidateAllProductsExist(DataTable dataTable)
    {
        var expectedProducts = dataTable.Rows.Select(row => row["ProductName"]).ToList();
        var actualProducts = InventoryPage.GetAllProductNames(Driver);

        foreach (var product in expectedProducts)
        {
            actualProducts.ShouldContain(product);
        }
    }

    [When("Add products to cart")]
    public void WhenAddProductsToCart(DataTable dataTable)
    {
        foreach (var row in dataTable.Rows)
        {
            InventoryPage.AddProductToCart(Driver, row["ProductName"]);
        }
    }

    [When("Go to Cart")]
    public void WhenGoToCart()
    {
        InventoryPage.GoToCart(Driver);
    }

    [Then("Validate products in cart")]
    public void ThenValidateProductsInCart(DataTable dataTable)
    {
        foreach (var row in dataTable.Rows)
        {
            CartPage.IsProductInCart(Driver, row["ProductName"]).ShouldBeTrue();
        }
    }

    [When("Click on checkout")]
    public void WhenClickOnCheckout()
    {
        CartPage.Checkout(Driver);
    }

    [When("Checkout")]
    public void WhenCheckout(DataTable dataTable)
    {
        var row = dataTable.Rows[0];
        CheckoutPage.FillCheckoutInfo(Driver, row["FirstName"], row["LastName"], row["PostalCode"]);
    }

    [Then("Validate products in checkout")]
    public void ThenValidateProductsInCheckout(DataTable dataTable)
    {
        foreach (var row in dataTable.Rows)
        {
            CheckoutPage.IsProductInCheckout(Driver, row["ProductName"]).ShouldBeTrue();
        }
    }

    [Then("Complete order")]
    public void ThenCompleteOrder()
    {
        CheckoutPage.CompleteOrder(Driver);
    }

    [Then("Validate order is complete Thank you for your order!")]
    public void ThenValidateOrderIsComplete()
    {
        CheckoutPage.GetCompleteHeader(Driver).ShouldBe("Thank you for your order!");
    }

    [When("Remove product from cart")]
    public void WhenRemoveProductFromCart(DataTable dataTable)
    {
        foreach (var row in dataTable.Rows)
        {
            CartPage.RemoveProduct(Driver, row["ProductName"]);
        }
    }

    [Then("Validate product {string} is removed in checkout")]
    public void ThenValidateProductIsRemovedInCheckout(string productName)
    {
        CheckoutPage.IsProductInCheckout(Driver, productName).ShouldBeFalse();
    }
}

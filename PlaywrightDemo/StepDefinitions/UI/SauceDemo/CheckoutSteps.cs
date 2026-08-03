using PlaywrightDemo.Fixtures;
using PlaywrightDemo.Pages.SauceDemo;
using Reqnroll;

namespace PlaywrightDemo.StepDefinitions.UI.SauceDemo;

[Binding]
public class CheckoutSteps
{
    private readonly PlaywrightDriver _driver;
    private InventoryPage _inventoryPage = null!;
    private CartPage _cartPage = null!;
    private CheckoutStepOnePage _checkoutStepOne = null!;
    private CheckoutOverviewPage _checkoutOverview = null!;
    private CheckoutCompletePage _checkoutComplete = null!;

    public CheckoutSteps(PlaywrightDriver driver)
    {
        _driver = driver;
    }

    [Given(@"I am logged into SauceDemo as ""(.*)""")]
    public async Task GivenIAmLoggedIntoSauceDemoAs(string username)
    {
        var loginPage = new LoginPage(_driver.Page);
        await loginPage.GotoAsync();
        await loginPage.LoginAsync(username, "secret_sauce");
        _inventoryPage = new InventoryPage(_driver.Page);
    }

    [When(@"I add ""(.*)"" to the cart")]
    public async Task WhenIAddToTheCart(string productName) =>
        await _inventoryPage.AddToCartAsync(productName);

    [When("I go to the cart")]
    public async Task WhenIGoToTheCart()
    {
        await _inventoryPage.GoToCartAsync();
        _cartPage = new CartPage(_driver.Page);
    }

    [Then(@"the cart should contain ""(.*)""")]
    public async Task ThenTheCartShouldContain(string productName) =>
        Assert.That(await _cartPage.GetItemNamesAsync(), Does.Contain(productName));

    [When("I proceed to checkout")]
    public async Task WhenIProceedToCheckout()
    {
        await _cartPage.CheckoutAsync();
        _checkoutStepOne = new CheckoutStepOnePage(_driver.Page);
    }

    [When(@"I fill in checkout information ""(.*)"" ""(.*)"" ""(.*)""")]
    public async Task WhenIFillInCheckoutInformation(string firstName, string lastName, string postalCode)
    {
        await _checkoutStepOne.FillInformationAsync(firstName, lastName, postalCode);
        await _checkoutStepOne.ContinueAsync();
        _checkoutOverview = new CheckoutOverviewPage(_driver.Page);
    }

    [When("I finish the checkout")]
    public async Task WhenIFinishTheCheckout()
    {
        await _checkoutOverview.FinishAsync();
        _checkoutComplete = new CheckoutCompletePage(_driver.Page);
    }

    [Then(@"I should see the order confirmation ""(.*)""")]
    public async Task ThenIShouldSeeTheOrderConfirmation(string message) =>
        Assert.That(await _checkoutComplete.GetConfirmationMessageAsync(), Is.EqualTo(message));
}

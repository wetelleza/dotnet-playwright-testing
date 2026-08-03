using PlaywrightDemo.Fixtures;
using PlaywrightDemo.Pages.SauceDemo;
using Reqnroll;

namespace PlaywrightDemo.StepDefinitions.UI.SauceDemo;

[Binding]
public class LoginSteps
{
    private readonly PlaywrightDriver _driver;
    private LoginPage _loginPage = null!;

    public LoginSteps(PlaywrightDriver driver)
    {
        _driver = driver;
    }

    [Given("I open the SauceDemo login page")]
    public async Task GivenIOpenTheSauceDemoLoginPage()
    {
        _loginPage = new LoginPage(_driver.Page);
        await _loginPage.GotoAsync();
    }

    [When(@"I log in as ""(.*)"" with password ""(.*)""")]
    public async Task WhenILogIn(string username, string password) =>
        await _loginPage.LoginAsync(username, password);

    [Then(@"I should see the login error ""(.*)""")]
    public async Task ThenIShouldSeeTheLoginError(string error) =>
        Assert.That(await _loginPage.GetErrorMessageAsync(), Does.Contain(error));

    [Then("I should see the inventory page")]
    public async Task ThenIShouldSeeTheInventoryPage() =>
        Assert.That(await new InventoryPage(_driver.Page).IsLoadedAsync(), Is.True);
}

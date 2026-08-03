using Microsoft.Playwright;
using PlaywrightDemo.Config;

namespace PlaywrightDemo.Pages.SauceDemo;

public class LoginPage
{
    public static string Url => TestSettings.SauceDemoUrl;

    private readonly IPage _page;

    private ILocator UsernameInput => _page.Locator("#user-name");
    private ILocator PasswordInput => _page.Locator("#password");
    private ILocator LoginButton => _page.Locator("#login-button");
    private ILocator ErrorMessage => _page.Locator("[data-test='error']");

    public LoginPage(IPage page)
    {
        _page = page;
    }

    public async Task GotoAsync()
    {
        await _page.GotoAsync(Url);
    }

    public async Task LoginAsync(string username, string password)
    {
        await UsernameInput.FillAsync(username);
        await PasswordInput.FillAsync(password);
        await LoginButton.ClickAsync();
    }

    public async Task<string> GetErrorMessageAsync() => await ErrorMessage.InnerTextAsync();
}

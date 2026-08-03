using Microsoft.Playwright;

namespace PlaywrightDemo.Pages.SauceDemo;

public class CheckoutCompletePage
{
    private readonly IPage _page;

    private ILocator CompleteHeader => _page.Locator(".complete-header");

    public CheckoutCompletePage(IPage page)
    {
        _page = page;
    }

    public async Task<string> GetConfirmationMessageAsync() => await CompleteHeader.InnerTextAsync();
}

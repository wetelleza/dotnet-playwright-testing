using Microsoft.Playwright;

namespace PlaywrightDemo.Pages.SauceDemo;

public class CheckoutOverviewPage
{
    private readonly IPage _page;

    private ILocator FinishButton => _page.Locator("#finish");

    public CheckoutOverviewPage(IPage page)
    {
        _page = page;
    }

    public async Task FinishAsync() => await FinishButton.ClickAsync();
}

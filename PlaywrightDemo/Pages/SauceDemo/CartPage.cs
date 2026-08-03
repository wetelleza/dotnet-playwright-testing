using Microsoft.Playwright;

namespace PlaywrightDemo.Pages.SauceDemo;

public class CartPage
{
    private readonly IPage _page;

    private ILocator CartItemNames => _page.Locator(".cart_item .inventory_item_name");
    private ILocator CheckoutButton => _page.Locator("#checkout");

    public CartPage(IPage page)
    {
        _page = page;
    }

    public async Task<IReadOnlyList<string>> GetItemNamesAsync() => await CartItemNames.AllInnerTextsAsync();

    public async Task CheckoutAsync() => await CheckoutButton.ClickAsync();
}

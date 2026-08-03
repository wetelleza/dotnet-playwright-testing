using Microsoft.Playwright;

namespace PlaywrightDemo.Pages.SauceDemo;

public class InventoryPage
{
    private readonly IPage _page;

    private ILocator InventoryList => _page.Locator(".inventory_list");
    private ILocator CartLink => _page.Locator(".shopping_cart_link");

    public InventoryPage(IPage page)
    {
        _page = page;
    }

    public async Task AddToCartAsync(string productName)
    {
        var slug = productName.ToLowerInvariant().Replace(" ", "-");
        await _page.Locator($"[data-test='add-to-cart-{slug}']").ClickAsync();
    }

    public async Task GoToCartAsync() => await CartLink.ClickAsync();

    public async Task<bool> IsLoadedAsync() => await InventoryList.IsVisibleAsync();
}

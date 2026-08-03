using Microsoft.Playwright;

namespace PlaywrightDemo.Pages.SauceDemo;

public class CheckoutStepOnePage
{
    private readonly IPage _page;

    private ILocator FirstNameInput => _page.Locator("#first-name");
    private ILocator LastNameInput => _page.Locator("#last-name");
    private ILocator PostalCodeInput => _page.Locator("#postal-code");
    private ILocator ContinueButton => _page.Locator("#continue");

    public CheckoutStepOnePage(IPage page)
    {
        _page = page;
    }

    public async Task FillInformationAsync(string firstName, string lastName, string postalCode)
    {
        await FirstNameInput.FillAsync(firstName);
        await LastNameInput.FillAsync(lastName);
        await PostalCodeInput.FillAsync(postalCode);
    }

    public async Task ContinueAsync() => await ContinueButton.ClickAsync();
}

using Microsoft.Playwright;

namespace ChaloStore.AcceptanceTests.Support;

internal sealed class CheckoutUiDriver : IAsyncDisposable
{
    private readonly CheckoutApiDriver _apiDriver;
    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private IPage? _page;

    public CheckoutUiDriver(CheckoutApiDriver apiDriver)
    {
        _apiDriver = apiDriver;
    }

    public async Task InitializeAsync()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = true
        });
        _page = await _browser.NewPageAsync();
    }

    public async Task CompleteCheckoutAsync(int productId, string email)
    {
        if (_page is null)
        {
            throw new InvalidOperationException("Playwright page has not been initialized.");
        }

        var url = new Uri(_apiDriver.BaseAddress, "/checkout");
        await _page.GotoAsync(url.AbsoluteUri);
        await _page.Locator("#product-id").FillAsync(productId.ToString());
        await _page.Locator("#customer-email").FillAsync(email);
        await _page.Locator("#submit-button").ClickAsync();
    }

    public Task ExpectResultAsync(string text)
    {
        var page = _page ?? throw new InvalidOperationException("Browser not initialized.");
        return Assertions.Expect(page.Locator("#result")).ToContainTextAsync(text);
    }

    public async ValueTask DisposeAsync()
    {
        if (_page is not null)
        {
            await _page.CloseAsync();
        }

        if (_browser is not null)
        {
            await _browser.CloseAsync();
        }

        _playwright?.Dispose();
    }
}

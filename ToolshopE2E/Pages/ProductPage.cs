using Microsoft.Playwright;

namespace ToolshopE2E.Pages;

public class ProductPage
{
    private readonly IPage _page;

    public ProductPage(IPage page) => _page = page;

    private ILocator FirstProductCard => _page.GetByTestId("product-name").First;
    private ILocator AddToCartButton => _page.GetByTestId("add-to-cart");
    private ILocator CartQuantityBadge => _page.GetByTestId("cart-quantity");

    public ILocator ProductName => _page.GetByTestId("product-name");

    public async Task GotoFirstProductAsync()
    {
        await _page.GotoAsync("/");
        await FirstProductCard.ClickAsync();
        await _page.WaitForURLAsync("**/product/**");
    }

    public async Task AddToCartAsync()
    {
        await AddToCartButton.ClickAsync();
        await CartQuantityBadge.WaitForAsync(new() { State = WaitForSelectorState.Visible });
    }
}

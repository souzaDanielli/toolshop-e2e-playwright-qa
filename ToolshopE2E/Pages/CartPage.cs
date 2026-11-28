using Microsoft.Playwright;

namespace ToolshopE2E.Pages;

public class CartPage
{
    private readonly IPage _page;

    public CartPage(IPage page) => _page = page;

    public ILocator Quantity => _page.GetByTestId("product-quantity").First;
    public ILocator Subtotal => _page.GetByTestId("line-price").First;
    public ILocator Total => _page.GetByTestId("cart-total");
    public ILocator ProductTitle => _page.GetByTestId("product-title").First;
    public ILocator Alert => _page.GetByRole(AriaRole.Alert).Filter(new() { HasText = "99" });

    public Task GotoAsync() => _page.GotoAsync("/checkout");

    public async Task SetQuantityAsync(string valor)
    {
        await Quantity.FillAsync(valor);
        await Quantity.PressAsync("Enter");
    }
}

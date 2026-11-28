using ToolshopE2E.Pages;
using ToolshopE2E.Support;

namespace ToolshopE2E.Tests.Cart;

public class CartTests : BaseTest
{
    [Theory(DisplayName = "CT-005 - Valores limite de quantidade no carrinho")]
    [Trait("Suite", "Regressao")]
    [Trait("Module", "Carrinho")]
    [InlineData("0", "1")]
    [InlineData("-1", "1")]
    [InlineData("999", "99")]
    public async Task CT005_ValoresLimiteDeQuantidade(string digitado, string esperado)
    {
        var productPage = new ProductPage(Page);
        await productPage.GotoFirstProductAsync();
        await productPage.AddToCartAsync();

        var cart = new CartPage(Page);
        await cart.GotoAsync();

        await Expect(cart.Subtotal).ToBeVisibleAsync();
        var subtotalInicial = (await cart.Subtotal.InnerTextAsync()).Trim();

        await cart.SetQuantityAsync(digitado);

        await Expect(cart.Quantity).ToHaveValueAsync(esperado);

        if (esperado == "1")
        {
            await Expect(cart.Subtotal).ToHaveTextAsync(subtotalInicial);
        }
        else
        {
            await Expect(cart.Subtotal).Not.ToHaveTextAsync(subtotalInicial);
            await Expect(cart.Alert).ToBeVisibleAsync();
        }
    }

    [Fact(DisplayName = "CT-006 - Persistência dos itens do carrinho após recarregar a página")]
    [Trait("Suite", "Regressao")]
    [Trait("Module", "Carrinho")]
    public async Task CT006_PersistenciaDoCarrinhoAposReload()
    {
        var productPage = new ProductPage(Page);
        await productPage.GotoFirstProductAsync();
        await productPage.AddToCartAsync();

        var cart = new CartPage(Page);
        await cart.GotoAsync();

        await Expect(cart.ProductTitle).ToBeVisibleAsync();
        var tituloAntes = (await cart.ProductTitle.InnerTextAsync()).Trim();
        var subtotalAntes = (await cart.Subtotal.InnerTextAsync()).Trim();

        await Page.ReloadAsync();

        await Expect(cart.ProductTitle).ToBeVisibleAsync();
        await Expect(cart.ProductTitle).ToContainTextAsync(tituloAntes);
        await Expect(cart.Quantity).ToHaveValueAsync("1");
        await Expect(cart.Subtotal).ToHaveTextAsync(subtotalAntes);
    }
}

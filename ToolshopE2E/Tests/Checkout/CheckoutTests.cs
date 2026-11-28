using ToolshopE2E.Pages;
using ToolshopE2E.Support;

namespace ToolshopE2E.Tests.Checkout;

public class CheckoutTests : BaseTest
{
    private async Task<CheckoutPage> PrepararCheckoutAteOPagamentoAsync(
        string country = "BR",
        string postalCode = "17000000",
        string houseNumber = "00",
        string? street = null,
        string? city = null,
        string? state = null)
    {
        await LoginComoUsuarioAsync();

        var productPage = new ProductPage(Page);
        await productPage.GotoFirstProductAsync();
        await productPage.AddToCartAsync();

        await new CartPage(Page).GotoAsync();

        var checkout = new CheckoutPage(Page);
        await checkout.ProceedFromCartAsync();
        await checkout.ProceedFromLoginAsync();
        await checkout.FillBillingAsync(country, postalCode, houseNumber, street, city, state);

        return checkout;
    }

    [Fact(DisplayName = "CT-007 - Checkout completo com endereço válido (Caminho Feliz)")]
    [Trait("Suite", "Smoke")]
    [Trait("Module", "Checkout")]
    public async Task CT007_CheckoutCompletoComEnderecoValido()
    {
        var checkout = await PrepararCheckoutAteOPagamentoAsync();

        await checkout.SelectBankTransferAsync();
        await checkout.FillBankDetailsAsync("Itau", "Nome Teste", "1234567890");

        var response = await checkout.ConfirmAsync();

        Assert.Equal(200, response.Status);
        await Expect(checkout.SuccessMessage).ToContainTextAsync("Payment was successful");
    }

    [Fact(
        DisplayName = "CT-008A - Checkout com cidade incompatível com o país selecionado",
        Skip = "BUG-001/003: sem mensagem visivel no 422 do endereco")]
    [Trait("Suite", "Regressao")]
    [Trait("Module", "Checkout")]
    public async Task CT008A_CheckoutComCidadeIncompativel()
    {
        var checkout = await PrepararCheckoutAteOPagamentoAsync("BR", "17000000", "00", "Test", "Test", "Goia");

        await checkout.SelectBankTransferAsync();
        await checkout.FillBankDetailsAsync("Itau", "Nome Teste", "1234567890");
        await checkout.ClickConfirmAsync();

        await Expect(checkout.ErrorAlert).ToBeVisibleAsync();
    }

    [Fact(
        DisplayName = "CT-008B - Checkout com nome da conta contendo apenas espaço em branco",
        Skip = "BUG-002: front exibe 'Unknown error'")]
    [Trait("Suite", "Regressao")]
    [Trait("Module", "Checkout")]
    public async Task CT008B_CheckoutComNomeDaContaEmBranco()
    {
        var checkout = await PrepararCheckoutAteOPagamentoAsync();

        await checkout.SelectBankTransferAsync();
        await checkout.FillBankDetailsAsync("Itau", " ", "1234567890");
        await checkout.ClickConfirmAsync();

        await Expect(checkout.ErrorAlert).ToContainTextAsync("account name");
    }
}

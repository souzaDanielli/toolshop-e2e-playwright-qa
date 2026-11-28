using Microsoft.Playwright;
using ToolshopE2E.Support;
using static Microsoft.Playwright.Assertions;

namespace ToolshopE2E.Pages;

public class CheckoutPage
{
    private readonly IPage _page;

    public CheckoutPage(IPage page) => _page = page;

    private ILocator ProceedCartButton => _page.GetByTestId("proceed-1");
    private ILocator ProceedLoginButton => _page.GetByTestId("proceed-2");
    private ILocator ProceedBillingButton => _page.GetByTestId("proceed-3");

    private ILocator CountrySelect => _page.GetByTestId("country");
    private ILocator PostalCodeInput => _page.GetByTestId("postal_code");
    private ILocator HouseNumberInput => _page.GetByTestId("house_number");
    private ILocator StreetInput => _page.GetByTestId("street");
    private ILocator CityInput => _page.GetByTestId("city");
    private ILocator StateInput => _page.GetByTestId("state");

    private ILocator PaymentMethodSelect => _page.GetByTestId("payment-method");
    private ILocator BankNameInput => _page.GetByTestId("bank_name");
    private ILocator AccountNameInput => _page.GetByTestId("account_name");
    private ILocator AccountNumberInput => _page.GetByTestId("account_number");
    private ILocator FinishButton => _page.GetByTestId("finish");

    public ILocator SuccessMessage => _page.GetByTestId("payment-success-message");
    public ILocator ErrorAlert => _page.Locator(".alert-danger, [role='alert']").First;

    public Task ProceedFromCartAsync() => ProceedCartButton.ClickAsync();

    public Task ProceedFromLoginAsync() => ProceedLoginButton.ClickAsync();

    public async Task FillBillingAsync(
        string country,
        string postalCode,
        string houseNumber,
        string? street = null,
        string? city = null,
        string? state = null)
    {
        await CountrySelect.SelectOptionAsync(country);
        await PostalCodeInput.FillAsync(postalCode);
        await HouseNumberInput.FillAsync(houseNumber);

        // Espera o autopreenchimento terminar antes de sobrescrever ou avançar.
        await Expect(StreetInput).Not.ToHaveValueAsync("");
        await Expect(CityInput).Not.ToHaveValueAsync("");

        if (street is not null) await StreetInput.FillAsync(street);
        if (city is not null) await CityInput.FillAsync(city);
        if (state is not null) await StateInput.FillAsync(state);

        await ProceedBillingButton.ClickAsync();
    }

    public Task SelectBankTransferAsync() => PaymentMethodSelect.SelectOptionAsync("bank-transfer");

    public async Task FillBankDetailsAsync(string bankName, string accountName, string accountNumber)
    {
        await BankNameInput.FillAsync(bankName);
        await AccountNameInput.FillAsync(accountName);
        await AccountNumberInput.FillAsync(accountNumber);
    }

    public Task<IResponse> ConfirmAsync() =>
        _page.RunAndWaitForResponseAsync(
            () => FinishButton.ClickAsync(),
            r => r.Url == $"{TestSettings.ApiBaseUrl}/payment/check" && r.Request.Method == "POST");

    public Task ClickConfirmAsync() => FinishButton.ClickAsync();
}

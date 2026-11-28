using Microsoft.Playwright;
using ToolshopE2E.Support;

namespace ToolshopE2E.Pages;

public class LoginPage
{
    private readonly IPage _page;

    public LoginPage(IPage page) => _page = page;

    private ILocator EmailInput => _page.GetByTestId("email");
    private ILocator PasswordInput => _page.GetByTestId("password");
    private ILocator SubmitButton => _page.GetByTestId("login-submit");

    public ILocator LoginError => _page.GetByTestId("login-error");
    public ILocator EmailError => _page.GetByTestId("email-error");
    public ILocator PasswordError => _page.GetByTestId("password-error");

    public Task GotoAsync() => _page.GotoAsync("/auth/login");

    public async Task<IResponse> LoginAsync(string email, string password)
    {
        await EmailInput.FillAsync(email);
        await PasswordInput.FillAsync(password);

        return await _page.RunAndWaitForResponseAsync(
            () => SubmitButton.ClickAsync(),
            r => r.Url == $"{TestSettings.ApiBaseUrl}/users/login" && r.Request.Method == "POST");
    }

    public Task SubmitEmptyAsync() => SubmitButton.ClickAsync();
}

using System.Text.Json;
using System.Text.RegularExpressions;
using ToolshopE2E.Pages;
using ToolshopE2E.Support;

namespace ToolshopE2E.Tests.Auth;

public class LoginTests : BaseTest
{
    [Fact(DisplayName = "CT-001 - Login com credenciais válidas redireciona para a área da conta")]
    [Trait("Suite", "Smoke")]
    [Trait("Module", "Autenticacao")]
    public async Task CT001_LoginComCredenciaisValidas()
    {
        var loginPage = new LoginPage(Page);
        await loginPage.GotoAsync();

        var response = await loginPage.LoginAsync(TestSettings.UserEmail, TestSettings.UserPassword);

        Assert.Equal(200, response.Status);
        await Expect(Page).ToHaveURLAsync(new Regex("/account$"));
        await Expect(Page.GetByTestId("nav-menu")).ToContainTextAsync(TestSettings.UserName);
    }

    [Fact(DisplayName = "CT-002 - Login com senha incorreta exibe mensagem de erro (HTTP 401)")]
    [Trait("Suite", "Regressao")]
    [Trait("Module", "Autenticacao")]
    public async Task CT002_LoginComSenhaIncorreta()
    {
        var loginPage = new LoginPage(Page);
        await loginPage.GotoAsync();

        var emailInexistente = $"qa.invalido.{Guid.NewGuid():N}@example.com";
        var response = await loginPage.LoginAsync(emailInexistente, "SenhaErrada123");

        Assert.Equal(401, response.Status);
        await Expect(loginPage.LoginError).ToHaveTextAsync("Invalid email or password");
        await Expect(Page).ToHaveURLAsync(new Regex("/auth/login$"));
    }

    [Fact(DisplayName = "CT-003 - Login com campos vazios é bloqueado no front-end")]
    [Trait("Suite", "Regressao")]
    [Trait("Module", "Autenticacao")]
    public async Task CT003_LoginComCamposVazios()
    {
        var loginPage = new LoginPage(Page);
        var loginCalled = false;
        Page.Request += (_, r) =>
        {
            if (r.Url.EndsWith("/users/login")) loginCalled = true;
        };

        await loginPage.GotoAsync();
        await loginPage.SubmitEmptyAsync();

        await Expect(loginPage.EmailError).ToBeVisibleAsync();
        await Expect(loginPage.PasswordError).ToBeVisibleAsync();
        Assert.False(loginCalled);
    }

    [Fact(DisplayName = "CT-004 - Segurança no retorno do token de autenticação (ausência na URL)")]
    [Trait("Suite", "Regressao")]
    [Trait("Module", "Autenticacao")]
    public async Task CT004_SegurancaNoRetornoDoToken()
    {
        string? loginBody = null;
        await Page.RouteAsync($"{TestSettings.ApiBaseUrl}/users/login", async route =>
        {
            if (route.Request.Method != "POST")
            {
                await route.ContinueAsync();
                return;
            }

            var apiResponse = await route.FetchAsync();
            loginBody = await apiResponse.TextAsync();
            await route.FulfillAsync(new() { Response = apiResponse });
        });

        var loginPage = new LoginPage(Page);
        await loginPage.GotoAsync();
        var response = await loginPage.LoginAsync(TestSettings.UserEmail, TestSettings.UserPassword);

        Assert.Equal(200, response.Status);
        Assert.NotNull(loginBody);

        using var json = JsonDocument.Parse(loginBody!);
        var token = json.RootElement.GetProperty("access_token").GetString();

        Assert.False(string.IsNullOrEmpty(token));
        await Expect(Page).ToHaveURLAsync(new Regex("/account$"));
        Assert.DoesNotContain(token!, Page.Url);
    }
}

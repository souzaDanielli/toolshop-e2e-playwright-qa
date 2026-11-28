using System.Text.RegularExpressions;
using ToolshopE2E.Support;

namespace ToolshopE2E.Tests.Auth;

public class LoginTests : BaseTest
{
    [Fact(DisplayName = "CT-001 - Login com credenciais válidas redireciona para a área da conta")]
    [Trait("Suite", "Smoke")]
    [Trait("Module", "Autenticacao")]
    public async Task CT001_LoginComCredenciaisValidas()
    {
        // Dado que o usuário está deslogado na página de login
        await Page.GotoAsync("/auth/login");

        // Quando ele preenche e-mail e senha válidos e clica em "Login"
        await Page.GetByTestId("email").FillAsync(TestSettings.UserEmail);
        await Page.GetByTestId("password").FillAsync(TestSettings.UserPassword);

        var response = await Page.RunAndWaitForResponseAsync(
            () => Page.GetByTestId("login-submit").ClickAsync(),
            r => r.Url == $"{TestSettings.ApiBaseUrl}/users/login" && r.Request.Method == "POST");

        // Então a API retorna 200
        Assert.Equal(200, response.Status);

        // E o usuário é redirecionado para a área da conta
        await Expect(Page).ToHaveURLAsync(new Regex("/account$"));

        // E o nome do usuário logado aparece no menu de navegação
        await Expect(Page.GetByTestId("nav-menu")).ToBeVisibleAsync();
        await Expect(Page.GetByTestId("nav-menu")).Not.ToHaveTextAsync(new Regex(@"^\s*$"));
    }
}

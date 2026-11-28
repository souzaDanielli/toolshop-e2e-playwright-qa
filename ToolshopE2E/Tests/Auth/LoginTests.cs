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
}

using DotNetEnv;

namespace ToolshopE2E.Support;

/// <summary>
/// Configurações da suíte. Carrega o arquivo .env (procurando nas pastas acima de bin/)
/// sem sobrescrever variáveis já definidas — no CI elas vêm dos secrets do GitHub.
/// </summary>
public static class TestSettings
{
    static TestSettings()
    {
        Env.NoClobber().TraversePath().Load();
    }

    public const string BaseUrl = "https://practicesoftwaretesting.com";
    public const string ApiBaseUrl = "https://api.practicesoftwaretesting.com";
    public const string TestIdAttribute = "data-test";

    public static string UserEmail => Required("TEST_USER_EMAIL");
    public static string UserPassword => Required("TEST_USER_PASSWORD");
    public static string UserName => Required("TEST_USER_NAME");
    public static string UserBEmail => Required("TEST_USER_B_EMAIL");

    public static bool IsCi => !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("CI"));

    private static string Required(string name) =>
        Environment.GetEnvironmentVariable(name) is { Length: > 0 } value
            ? value
            : throw new InvalidOperationException(
                $"Variável de ambiente '{name}' não definida. Configure o arquivo .env (veja .env.example) ou os secrets do CI.");
}

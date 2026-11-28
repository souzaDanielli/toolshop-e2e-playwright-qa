# toolshop-e2e-playwright-qa

Testes E2E da aplicação [Practice Software Testing (Toolshop)](https://practicesoftwaretesting.com) com **C# / .NET 10**, **Playwright** e **xUnit**.

## Estrutura

```
ToolshopE2E.slnx
ToolshopE2E/
  Support/BaseTest.cs       # baseURL, data-test, trace/screenshot/vídeo em falhas
  Support/TestSettings.cs   # URLs e credenciais (.env / variáveis de ambiente)
  Tests/Auth/LoginTests.cs  # CT-001
  .runsettings              # navegador (chromium), headless, timeout do Expect
docs/
  test-cases.md             # casos de teste (BDD)
  bugreports.md             # bugs encontrados
```

## Pré-requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)

## Configuração

1. Copie `.env.example` para `.env` e preencha `TEST_USER_EMAIL` e `TEST_USER_PASSWORD`.
2. Compile e instale o Chromium:

```powershell
dotnet build
powershell -ExecutionPolicy Bypass -File ToolshopE2E/bin/Debug/net10.0/playwright.ps1 install chromium
```

> Com PowerShell 7 instalado, use `pwsh ToolshopE2E/bin/Debug/net10.0/playwright.ps1 install chromium`.

## Execução

```powershell
dotnet test                                   # toda a suíte
dotnet test --filter "Suite=Smoke"            # apenas smoke
dotnet test --filter "DisplayName~CT-001"     # um caso específico
```

Para ver o navegador: `$env:HEADED=1; dotnet test`.

Em falhas, trace, screenshot e vídeo ficam em `ToolshopE2E/bin/Debug/net10.0/playwright-artifacts/`.
Abra um trace com:

```powershell
powershell -File ToolshopE2E/bin/Debug/net10.0/playwright.ps1 show-trace <arquivo>.zip
```

## Decisões técnicas

- Testes de credencial inválida usam e-mail aleatório, porque a API bloqueia contas após tentativas falhas (HTTP 423).

## CI

O workflow `.github/workflows/playwright.yml` roda a suíte a cada push/PR em `main`/`master`.
Cadastre os secrets `TEST_USER_EMAIL` e `TEST_USER_PASSWORD` em **Settings → Secrets and variables → Actions**.

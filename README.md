# toolshop-e2e-playwright-qa

## Visão geral

Suíte de testes automatizados End-to-End (E2E) para o e-commerce de treinamento [Practice Software Testing (Toolshop)](https://practicesoftwaretesting.com).
Os testes cobrem os fluxos críticos de **autenticação** (login, validação de formulário e segurança do token), **carrinho** (valores limite de quantidade e persistência após reload) e **checkout** (pagamento via transferência bancária e validação de erros).

## Stack

- **Playwright** (`Microsoft.Playwright.Xunit`)
- **C# / .NET 10**
- **xUnit** + **DotNetEnv**
- **GitHub Actions** (build)

## Cobertura

| ID | Cenário | Suíte | Status |
| :--- | :--- | :--- | :--- |
| **CT-001** | Login com credenciais válidas | Smoke | Passa |
| **CT-002** | Login com senha incorreta (e-mail aleatório, HTTP 401) | Regressão | Passa |
| **CT-003** | Login com campos obrigatórios vazios (bloqueio no front-end) | Regressão | Passa |
| **CT-004** | Segurança do token na resposta de login (ausência na URL) | Regressão | Passa |
| **CT-005** | Valores limite de quantidade no carrinho (`0`, `-1`, `999`) | Regressão | Passa |
| **CT-006** | Persistência do carrinho após recarregar a página (F5) | Regressão | Passa |
| **CT-007** | Checkout completo com endereço válido (Caminho Feliz) | Smoke | Passa |
| **CT-008A** | Checkout com cidade incompatível com o país selecionado | Regressão | Ignorado (`BUG-001`/`003`) |
| **CT-008B** | Checkout com nome da conta contendo apenas espaço em branco | Regressão | Ignorado (`BUG-002`) |
| **CT-009** | Tentativa de confirmar pedido com token expirado (300s) | Regressão | Manual (`BUG-004`) |

## Como rodar

1. Copie `.env.example` para `.env` na raiz do repositório e preencha `TEST_USER_EMAIL`, `TEST_USER_PASSWORD` e `TEST_USER_NAME`.
2. Entre na pasta `ToolshopE2E`, compile e instale o Chromium:
   - **PowerShell 7 / Linux / macOS:** `cd ToolshopE2E && dotnet build && pwsh bin/Debug/net10.0/playwright.ps1 install chromium`
   - **Windows PowerShell:** `cd ToolshopE2E; dotnet build; powershell -ExecutionPolicy Bypass -File bin/Debug/net10.0/playwright.ps1 install chromium`
3. Ainda dentro de `ToolshopE2E`, rode toda a suíte com `dotnet test` ou apenas os testes críticos com `dotnet test --filter "Suite=Smoke"`.

## Estrutura

```text
ToolshopE2E/
  Pages/      # Page Objects (LoginPage, ProductPage, CartPage, CheckoutPage)
  Tests/      # Suítes organizadas por módulo (Auth/, Cart/, Checkout/)
  Support/    # BaseTest (baseURL, artefatos em falha, helper de login) e TestSettings (.env)
docs/         # Especificação BDD (test-cases.md), relatório de defeitos (bugreports.md) e evidências
```

## Decisões técnicas

- **Seletores por `data-test`:** o atributo `data-test` é definido no `.runsettings`, para que todos os testes o usem de forma consistente, inclusive em execução paralela.
- **Page Object Model (POM):** cada tela concentra seus seletores e ações em `Pages/`, mantendo os testes legíveis e isolando mudanças de UI em um único arquivo.
- **Contas próprias:** credenciais isoladas em `.env` local (fora do Git), sem depender de contas compartilhadas.
- **E-mail aleatório no teste de senha inválida:** o CT-002 gera um e-mail inexistente a cada execução porque a API bloqueia contas após tentativas falhas consecutivas (HTTP `423`).
- **Interceptação de rota no CT-004:** no CT-004, o corpo da resposta de login é capturado por interceptação de rota, porque o redirecionamento imediato descartava a resposta no Chromium.

## Antes vs. Depois

A evolução do `CT-001` ilustra a refatoração de seletores espalhados no teste para Page Object Model:

- **Antes (seletores direto no teste):** https://github.com/souzaDanielli/toolshop-e2e-playwright-qa/commit/184cf1a
- **Depois (refatorado com `LoginPage`):** https://github.com/souzaDanielli/toolshop-e2e-playwright-qa/commit/932bc60

## Bugs encontrados

Os defeitos levantados durante os testes exploratórios e automatizados estão documentados em [`docs/bugreports.md`](docs/bugreports.md), com prints em [`docs/evidencias/`](docs/evidencias/).
O padrão recorrente observado é que o front-end não trata adequadamente erros retornados pela API (como nos casos **BUG-001**, **BUG-002** e **BUG-004**), omitindo mensagens de validação ou exibindo erros genéricos (`Unknown error`).

## Limitações e próximos passos

- O site público bloqueia execuções vindas do GitHub Actions por verificação anti-bot (Cloudflare). Por isso o CI apenas compila o projeto, e os testes E2E são executados localmente.
- Os testes dependem de um site público de terceiros, então podem falhar se ele estiver fora do ar ou mudar.
- O **CT-009** (expiração de token JWT após 300s) é mantido como teste manual para não adicionar 5 minutos de espera à suíte automatizada.
- Os cenários do **CT-008** (`CT-008A` e `CT-008B`) estão marcados com `[Fact(Skip = "...")]` referenciando os bugs conhecidos (`BUG-001`, `BUG-002` e `BUG-003`) para manter a suíte verde até correção na aplicação.
- Próximo passo: executar a suíte no CI contra uma instância local do Toolshop em Docker, além de reativar `CT-008A`/`CT-008B` assim que os defeitos forem corrigidos.

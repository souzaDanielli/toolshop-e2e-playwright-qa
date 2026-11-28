# Casos de Teste (BDD) — Toolshop (Practice Software Testing)

* **Aplicação:** `https://practicesoftwaretesting.com`
* **API Base:** `https://api.practicesoftwaretesting.com`
* **Ambiente / Navegador:** Chrome 158.0.8127.37 | **Data:** 27/11/2026
* **Credenciais de teste:** Armazenadas em variáveis de ambiente (`.env`: `TEST_USER_EMAIL` e `TEST_USER_PASSWORD`)

---

## Visão Geral da Suíte

| ID | Cenário | Módulo | Suíte | Execução | Status Esperado |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **CT-001** | Login com credenciais válidas | Autenticação | Smoke | Automatizado (Playwright) | Passa |
| **CT-002** | Login com senha incorreta | Autenticação | Regressão | Automatizado (Playwright) | Passa |
| **CT-003** | Login com campos obrigatórios vazios | Autenticação | Regressão | Automatizado (Playwright) | Passa |
| **CT-004** | Segurança do token na resposta de login | Autenticação | Regressão | Automatizado (Playwright) | Passa |
| **CT-005** | Valores limite de quantidade no carrinho (`0`, `-1`, `999`) | Carrinho | Regressão | Automatizado (Playwright) | Passa |
| **CT-006** | Persistência do carrinho após recarregar a página (F5) | Carrinho | Regressão | Automatizado (Playwright) | Passa |
| **CT-007** | Checkout completo com endereço válido (Caminho Feliz) | Checkout | Smoke | Automatizado (Playwright) | Passa |
| **CT-008A** | Checkout com cidade incompatível com o país selecionado | Checkout | Regressão | Automatizado (Playwright — `Skip`) | Ignorado (`BUG-001`/`003`) |
| **CT-008B** | Checkout com nome da conta contendo apenas espaço em branco | Checkout | Regressão | Automatizado (Playwright — `Skip`) | Ignorado (`BUG-002`) |
| **CT-009** | Tentativa de confirmar pedido com token expirado (300s) | Checkout | Regressão | Manual | Falha (`BUG-004`) |

---

## Especificação dos Casos de Teste

### CT-001 — Login com credenciais válidas redireciona para a área da conta
* **Módulo:** Autenticação / Login  
* **Tipo:** Caminho Feliz (Positivo) | **Suíte:** Smoke | **Execução:** Automatizado (Playwright)  

```gherkin
Dado que o usuário está deslogado na página de login ("/auth/login")
Quando ele preenche o e-mail e a senha válidos (via variáveis de ambiente)
  E clica no botão "Login"
Então a requisição POST para "https://api.practicesoftwaretesting.com/users/login" deve retornar status 200
  E a aplicação deve redirecionar o usuário para a área da conta ("/account")
  E o nome do usuário logado deve estar visível no menu de navegação superior
```

---

### CT-002 — Login com senha incorreta exibe mensagem de erro (HTTP 401)
* **Módulo:** Autenticação / Login  
* **Tipo:** Teste Negativo | **Suíte:** Regressão | **Execução:** Automatizado (Playwright)  

```gherkin
Dado que o usuário está deslogado na página de login ("/auth/login")
Quando ele preenche o campo de e-mail com um e-mail inexistente, gerado a cada execução, para não bloquear contas reais
  E preenche o campo de senha com um valor inválido ("SenhaErrada123")
  E clica no botão "Login"
Então a requisição POST para "https://api.practicesoftwaretesting.com/users/login" deve retornar status 401
  E a mensagem exata "Invalid email or password" deve ficar visível na tela
  E o usuário deve permanecer na rota "/auth/login" sem receber token de sessão
```

---

### CT-003 — Login com campos vazios é bloqueado no front-end
* **Módulo:** Autenticação / Login  
* **Tipo:** Teste Negativo (Validação de Campos) | **Suíte:** Regressão | **Execução:** Automatizado (Playwright)  

```gherkin
Dado que o usuário está deslogado na página de login ("/auth/login")
Quando ele mantém os campos de e-mail e senha em branco (ou preenche apenas um deles)
  E clica no botão "Login"
Então o formulário deve impedir o envio no front-end sem disparar requisição POST para "/users/login"
  E as mensagens de obrigatoriedade dos campos vazios devem ficar visíveis na tela
```

---

### CT-004 — Segurança no retorno do token de autenticação (ausência na URL)
* **Módulo:** Autenticação / Segurança  
* **Tipo:** Teste Funcional / Segurança | **Suíte:** Regressão | **Execução:** Automatizado (Playwright)  

```gherkin
Dado que o usuário está deslogado na página de login ("/auth/login")
Quando ele realiza o login com credenciais válidas
Então o token de acesso ("access_token") deve ser retornado exclusivamente no corpo JSON da resposta da API
  E a URL do navegador não deve conter o token exposto como parâmetro em nenhuma etapa do redirecionamento
```

---

### CT-005 — Valores limite de quantidade no carrinho (`0`, `-1` e `999`)
* **Módulo:** Carrinho de Compras  
* **Tipo:** Teste de Valor Limite (Boundary Value) | **Suíte:** Regressão | **Execução:** Automatizado (Playwright)  

```gherkin
Dado que o usuário possui um produto adicionado ao carrinho na tela de revisão ("/checkout")
Quando ele digita "0" no campo de quantidade e pressiona Enter
Então o campo deve ajustar automaticamente a quantidade para "1" e manter o subtotal positivo

Quando ele digita "-1" no campo de quantidade e pressiona Enter
Então o campo deve corrigir o valor negativo para "1" e restaurar o subtotal positivo correspondente a 1 unidade

Quando ele digita "999" no campo de quantidade
Então o sistema deve exibir um alerta informando que o máximo permitido para compra é "99" unidades
  E deve ajustar automaticamente a quantidade para "99" com o subtotal recalculado
```

> **Observação:** Durante a digitação de `-1` antes de confirmar com `Enter`, o front-end calcula temporariamente o subtotal em valor negativo na interface.

---

### CT-006 — Persistência dos itens do carrinho após recarregar a página (F5)
* **Módulo:** Carrinho de Compras  
* **Tipo:** Funcional | **Suíte:** Regressão | **Execução:** Automatizado (Playwright)  

```gherkin
Dado que o usuário adicionou um produto ao carrinho e acessou a tela de revisão ("/checkout")
Quando o usuário recarrega a página do navegador (F5 / page.reload())
Então o item adicionado, sua quantidade e o valor subtotal devem permanecer visíveis e inalterados na tabela do carrinho
```

---

### CT-007 — Checkout completo com endereço válido (Caminho Feliz)
* **Módulo:** Checkout / Pagamento  
* **Tipo:** Caminho Feliz (E2E) | **Suíte:** Smoke | **Execução:** Automatizado (Playwright)  

```gherkin
Dado que o usuário está autenticado com um produto no carrinho na etapa de checkout
Quando ele avança até o endereço e preenche dados válidos compatíveis (CEP "17000000", cidade/estado reais autopreenchidos para o Brasil e número "00")
  E avança para o pagamento, seleciona transferência bancária ("bank-transfer") e preenche dados bancários válidos
  E clica no botão "Confirm"
Então a API deve responder com sucesso (HTTP 200/201)
  E a mensagem de confirmação da compra ("Payment was successful") deve ser exibida na tela
```

---

### CT-008A — Checkout com cidade incompatível com o país selecionado
* **Módulo:** Checkout / Endereço  
* **Tipo:** Teste Negativo | **Suíte:** Regressão | **Execução:** Automatizado (Playwright — marcado com `Skip` até correção)  
* **Rastreabilidade:** `BUG-001`, `BUG-003`  

```gherkin
Dado que o usuário está autenticado com um produto no carrinho na etapa de endereço
Quando ele preenche cidade "Test", estado "Goia" e país "BR"
  E avança para o pagamento, seleciona "bank-transfer" com dados válidos e clica em "Confirm"
Então a API retorna status 422 em "POST /invoices"
  E uma mensagem de erro visível deve informar que a cidade não pertence ao país selecionado
```

---

### CT-008B — Checkout com nome da conta contendo apenas espaço em branco
* **Módulo:** Checkout / Pagamento  
* **Tipo:** Teste Negativo | **Suíte:** Regressão | **Execução:** Automatizado (Playwright — marcado com `Skip` até correção)  
* **Rastreabilidade:** `BUG-002`  

```gherkin
Dado que o usuário está autenticado na etapa de pagamento do checkout com endereço válido
Quando ele seleciona "bank-transfer", preenche banco e número da conta válidos
  E preenche o campo "Account Name" apenas com um espaço (" ") e clica em "Confirm"
Então a API retorna status 422 em "POST /payment/check"
  E a tela deve exibir a mensagem específica de obrigatoriedade do nome da conta em vez de "Unknown error"
```

---

### CT-009 — Tentativa de confirmar pedido com token expirado (300s)
* **Módulo:** Checkout / Sessão  
* **Tipo:** Teste Negativo / Expiração de Sessão | **Suíte:** Regressão | **Execução:** Manual *(omitido da automação para evitar espera de 5 minutos na suíte)*  
* **Rastreabilidade:** `BUG-004`  

```gherkin
Dado que o usuário realizou login e avançou com um pedido até a etapa de confirmação de pagamento
Quando ele aguarda mais de 300 segundos (tempo de expiração do token JWT)
  E clica no botão "Confirm"
Então ao receber status 401 da API, a aplicação deve exibir uma mensagem informando que a sessão expirou
  E redirecionar o usuário para a tela de login preservando os itens do carrinho
```
# Bug Reports — Toolshop (Practice Software Testing)

**Ambiente:** https://practicesoftwaretesting.com (site público de prática)
**Conta usada:** conta de teste cadastrada na plataforma / `customer@practicesoftwaretesting.com`
**Navegador:** versão 158.0.8127.37
**Data:** 27–28/11/2026
**Método:** teste exploratório manual com Chrome DevTools (abas Network e Console)

---

## Resumo

| ID | Título | Severidade (proposta) | Status |
|---|---|---|---|
| BUG-001 | Checkout sem nenhuma mensagem de erro quando o endereço é inconsistente (422 em `POST /invoices`) | Alta | Confirmado |
| BUG-002 | Pagamento exibe "Unknown error" em vez da mensagem de validação devolvida pela API (422 em `POST /payment/check`) | Média | Confirmado |
| BUG-003 | Inconsistência entre cidade e país só é detectada na última etapa do checkout | Baixa/Média | Confirmado |
| BUG-004 | Token expirado: "Confirmar" não responde e nenhuma mensagem é exibida (401 em `POST /invoices` ignorado pelo front-end) | Média | Confirmado |

---

## BUG-001 — Botão "Confirmar" não responde e nenhuma mensagem é exibida quando o endereço é inconsistente

**Severidade:** Alta — o usuário não consegue concluir a compra e não recebe nenhuma pista do motivo.
**Prioridade:** Alta

**Passos para reproduzir**
1. Fazer login na aplicação.
2. Adicionar um produto ao carrinho e avançar até o endereço de cobrança.
3. Preencher: rua `Test`, cidade `Test`, estado `Goia`, país `BR`, CEP `17000000`.
4. Avançar para o pagamento, escolher um método (ex.: `bank-transfer` ou `cash-on-delivery`) e confirmar.
5. Clicar em "Confirm".

**Resultado esperado:** uma mensagem visível informando que a cidade não pertence ao país selecionado, permitindo corrigir o endereço.

**Resultado atual:** o botão fica parado e nada é exibido na tela. Na aba Network, a requisição `POST https://api.practicesoftwaretesting.com/invoices` retorna **422 Unprocessable Content** com o corpo:
```json
{"billing_country": ["The billing_country does not match the entered address. The city does not belong to the selected country."]}
```

**Controle:** com cidade e estado reais do mesmo país, o pedido é concluído normalmente:
```json
{
  "billing_street": "Rua Pereira",
  "billing_city": "Porto Pietra d'Oeste",
  "billing_state": "Goiás",
  "billing_country": "BR",
  "billing_postal_code": "17000000"
}
```
O problema é a ausência de feedback visual no front-end, não a rejeição do dado inválido.

**Evidências:**
- [Aba Network — `POST /invoices` retornando 422 e tela sem mensagem de erro](evidencias/bug-001-network-422.jpg)
- [Aba Console — erro `POST /invoices 422 (Unprocessable Content)`](evidencias/bug-001-console-422.png)

---

## BUG-002 — Erro de validação do pagamento aparece como "Unknown error"

**Severidade:** Média — o usuário é informado de que algo falhou, mas não de qual campo corrigir.
**Prioridade:** Média

**Passos para reproduzir**
1. Fazer login, adicionar um item ao carrinho e avançar até o pagamento (transferência bancária).
2. Escolher transferência bancária (`bank-transfer`), preencher o nome do banco (`Itau`), o número da conta com dados de teste e o nome da conta (`account_name`) apenas com um espaço (`" "`).
3. Clicar em "Check payment" / confirmar o pedido.

**Resultado esperado:** mensagem indicando que o nome da conta é obrigatório (ou orientando o formato válido).

**Resultado atual:** a tela exibe `"Unknown error"`. O payload enviado tinha `payment_method: "bank-transfer"` e `payment_details: {bank_name: "Itau", account_name: " ", ...}`. A requisição `POST https://api.practicesoftwaretesting.com/payment/check` retorna **422 Unprocessable Content** com a causa específica:
```json
{"message": "The payment details.account name field is required.", "errors": {"payment_details.account_name": ["The payment details.account name field is required."]}}
```

**Observação:** quando o campo é preenchido fora do padrão no front-end, a validação local informa que o nome da conta deve conter letras, números, espaços ou hífens; porém, um único espaço passa pela validação local, o servidor rejeita corretamente o valor como vazio (422) e o front-end descarta a mensagem da API exibindo `"Unknown error"`.

**Evidências:**
- [Aba Network — `POST /payment/check` retornando 422 com `"Unknown error"` na tela](evidencias/bug-002-network-422.png)
- [Tela de pagamento exibindo `"Unknown error"`](evidencias/bug-002-tela-unknown-error.png)

---

## BUG-003 — Cidade incompatível com o país só é rejeitada na etapa de pagamento

**Severidade:** Baixa/Média — o usuário perde tempo preenchendo o pagamento antes de saber que o endereço estava errado.
**Prioridade:** Baixa

**Passos para reproduzir:** os mesmos do BUG-001, observando em qual etapa o erro aparece.

**Resultado esperado:** a etapa de endereço valida a combinação cidade/país e avisa antes de avançar.

**Resultado atual:** a etapa de endereço aceita a combinação inconsistente sem aviso. O problema só se manifesta no `POST /invoices` ao confirmar o pedido (ver BUG-001).

**Evidências:**
- [Erro 422 disparado apenas na etapa 4 (`Payment`) em `POST /invoices`](evidencias/bug-001-network-422.jpg)

---

## BUG-004 — Com o token expirado, "Confirmar" não responde e nenhuma mensagem é exibida

**Severidade:** Média — o usuário não consegue concluir o pedido e não sabe que precisa entrar de novo. Existe contorno (novo login), mas ele não é indicado em lugar nenhum.
**Prioridade:** Média
**Status:** confirmado. O token da API expira em 300 s (`expires_in: 300`), então a expiração em si é esperada; o defeito é o tratamento do erro no front-end.

**Passos para reproduzir**
1. Fazer login e montar o pedido normalmente até a etapa de confirmação.
2. Deixar passar mais de 5 minutos desde o login.
3. Clicar em "Confirm".

**Resultado esperado:** ao receber 401, a aplicação informa que a sessão expirou e leva o usuário ao login, sem perder o carrinho.

**Resultado atual:** o botão "Confirm" não responde e nenhuma mensagem de erro aparece na tela, por mais que se clique. Na aba Network, a requisição `POST https://api.practicesoftwaretesting.com/invoices` retorna **401 Unauthorized** com o corpo:
```json
{"message":"Unauthorized"}
```
O usuário fica preso na etapa de confirmação.

**Observação:** mesmo padrão do BUG-001 e do BUG-002: o front-end não trata respostas de erro da API na confirmação do pedido.

**Evidências:**
- [Aba Network — `POST /invoices` retornando `401 Unauthorized` com tela travada em "Confirm"](evidencias/bug-004-network-401.png)

---

## Comportamentos validados (sem defeito)
- Login com senha errada retorna 401 e a mensagem na tela condiz com a resposta da API.
- Login com campos vazios é barrado no front-end, sem enviar a requisição.
- Token é devolvido no corpo da resposta e não aparece na URL.
- Quantidade 0 no carrinho é corrigida automaticamente para 1.
- O carrinho persiste após recarregar a página.
- Campos obrigatórios do checkout são validados no front-end e no back-end.
- O campo de número da casa aceita letras, o que é legítimo ("12A", "S/N"). Sem requisito em contrário, não é defeito.

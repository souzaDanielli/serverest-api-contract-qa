# serverest-api-contract-qa

Suíte de testes automatizados de **API e contrato JSON** para o [ServeRest](https://serverest.dev/), uma API REST open-source voltada para prática de QA.
Os testes cobrem os fluxos essenciais de **autenticação** (`POST /login`), **gestão de usuários** (`POST /usuarios`, `GET /usuarios`) e **produtos** (`POST /produtos`, `GET /produtos`), além da validação de contrato das respostas com JSON Schema.

## Stack

- **Playwright APIRequest** (`Microsoft.Playwright` — sem necessidade de instalar navegador)
- **C# / .NET 10**
- **xUnit**
- **NJsonSchema** (validação de contratos JSON)
- **GitHub Actions** (sobe o ServeRest local com `npx serverest@latest` e executa `dotnet test`)

## Cobertura

| ID | Cenário | Esperado | Status |
| :--- | :--- | :--- | :--- |
| **API-001** | Login válido | `200` + token (`authorization`) | Passa |
| **API-002** | Login com senha errada | `401` | Passa |
| **API-003** | Cadastro de usuário válido | `201` | Passa |
| **API-004** | Cadastro com e-mail duplicado | `400` | Passa |
| **API-005** | Cadastro com campo obrigatório ausente | `400` | Passa |
| **API-006** | Criar produto sem token | `401` | Passa |
| **API-007** | Criar produto com token de administrador | `201` | Passa |
| **API-008** | Listar produtos | `200` contendo o produto criado | Passa |
| **Contrato 1** | Schema de login (`Schemas/login.json`) | Sem erros de validação | Passa |
| **Contrato 2** | Schema de listagem de usuários (`Schemas/usuarios-lista.json`) | Sem erros de validação | Passa |
| **Contrato 3** | Schema de produto criado (`Schemas/produto-criado.json`) | Sem erros de validação | Passa |

## Como rodar

Pré-requisitos: **Node.js 20+** (para subir o ServeRest) e **.NET 10 SDK**. Não é preciso instalar navegadores do Playwright.

1. Em um terminal, inicie a API ServeRest localmente (porta padrão `3000`):
   ```bash
   npx serverest@latest
   ```
   A documentação Swagger fica disponível em `http://localhost:3000/docs`.
2. Em outro terminal, entre na pasta `ServeRestApiTests` e execute a suíte:
   ```bash
   cd ServeRestApiTests
   dotnet test
   ```
3. *(Opcional)* Para apontar para outra URL sem alterar o código, defina a variável de ambiente `API_BASE_URL`:
   - **PowerShell:** `$env:API_BASE_URL = "http://localhost:3000"; dotnet test`
   - **Bash / Linux / macOS:** `API_BASE_URL="http://localhost:3000" dotnet test`

## Estrutura

```text
.github/workflows/
  api-tests.yml         # Pipeline CI que sobe o ServeRest e executa dotnet test
docs/
  test-cases.md         # Especificação BDD dos 8 fluxos explorados no Postman
ServeRestApiTests/
  ApiTestBase.cs        # Classe base (IAsyncLifetime, API_BASE_URL, helpers de usuário/login)
  LoginTests.cs         # API-001 e API-002
  UsuariosTests.cs      # API-003, API-004 e API-005
  ProdutosTests.cs      # API-006, API-007 e API-008
  ContractTests.cs      # Validação de contratos JSON com NJsonSchema
  Schemas/              # login.json, usuarios-lista.json e produto-criado.json
```

## Decisões técnicas

- **E-mail único por teste:** cada teste cria seus próprios dados usando `$"qa.{Guid.NewGuid():N}@example.com"` (e nomes únicos de produto), evitando dependência de dados fixos, senhas reais ou sujeira entre execuções e permitindo rodar em paralelo.
- **Contratos em JSON Schema:** as respostas de login, listagem de usuários e criação de produto são validadas com `NJsonSchema` contra arquivos em `Schemas/*.json` (copiados para o diretório de saída via `CopyToOutputDirectory` no `.csproj`).
- **Cliente HTTP sem navegador:** uso direto de `IAPIRequestContext` do Playwright, mantendo a execução rápida e sem necessidade de baixar binários de browser.
- **Endereço desacoplado (`API_BASE_URL`):** a URL base é lida de variável de ambiente com fallback para `http://localhost:3000`.
- **Helper de autenticação na classe base:** `CriarAdminEFazerLoginAsync()` em `ApiTestBase` encapsula a criação de usuário administrador e login para reaproveitamento nos testes de produtos e contratos.

## Por que validar o contrato se o status já é 200?

Um código HTTP `200` (ou `201`) garante apenas que o servidor processou a requisição sem erro, ele não garante que a estrutura do JSON retornado continua compatível com os consumidores (frontend, apps mobile ou outros serviços).

Validar o contrato com JSON Schema pega regressões silenciosas que passariam despercebidas olhando apenas o status code:
- **Campos obrigatórios removidos ou renomeados** (ex.: `authorization` mudar para `token` ou `_id` mudar para `id`).
- **Mudança de tipo de dado** (ex.: `preco` vir como `string` em vez de `integer`, ou `usuarios` deixar de ser um array).
- **Valores inválidos ou nulos** em propriedades obrigatórias.
- **Campos extras inesperados** (`additionalProperties: false`), prevenindo vazamento acidental de dados internos.

# Casos de Teste — ServeRest API (BDD)

Documentação exploratória dos fluxos validados manualmente no Postman contra a API **ServeRest** (`http://localhost:3000`) e automatizados na suíte `ServeRestApiTests`.

---

## Autenticação (`POST /login`)

### API-001 — Login válido
- **Dado** que existe um usuário cadastrado com e-mail e senha válidos
- **Quando** envio uma requisição `POST /login` com esse `email` e `password`
- **Então** a API retorna status `200 OK`
- **E** o corpo contém `message: "Login realizado com sucesso"` e o campo `authorization` no formato `"Bearer <jwt>"`

```json
{
  "message": "Login realizado com sucesso",
  "authorization": "Bearer <jwt>"
}
```

### API-002 — Login com senha errada
- **Dado** que existe um usuário cadastrado com um e-mail válido
- **Quando** envio uma requisição `POST /login` com esse `email` e uma senha incorreta
- **Então** a API retorna status `401 Unauthorized`
- **E** o corpo contém `message: "Email e/ou senha inválidos"`

```json
{
  "message": "Email e/ou senha inválidos"
}
```

---

## Usuários (`POST /usuarios`, `GET /usuarios`)

### API-003 — Cadastro de usuário válido
- **Dado** que possuo dados válidos de um novo usuário (`nome`, `email` único, `password`, `administrador`)
- **Quando** envio uma requisição `POST /usuarios` com esse payload
- **Então** a API retorna status `201 Created`
- **E** o corpo contém `message: "Cadastro realizado com sucesso"` e o identificador `_id` do usuário criado

```json
{
  "message": "Cadastro realizado com sucesso",
  "_id": "<id>"
}
```

### API-004 — Cadastro com e-mail duplicado
- **Dado** que já existe um usuário cadastrado com determinado e-mail
- **Quando** envio uma requisição `POST /usuarios` utilizando o mesmo e-mail
- **Então** a API retorna status `400 Bad Request`
- **E** o corpo contém `message: "Este email já está sendo usado"`

```json
{
  "message": "Este email já está sendo usado"
}
```

### API-005 — Cadastro com campo obrigatório ausente
- **Dado** que monto um payload de usuário sem o campo obrigatório `administrador`
- **Quando** envio uma requisição `POST /usuarios` com esse payload incompleto
- **Então** a API retorna status `400 Bad Request`
- **E** o corpo indica a obrigatoriedade do campo ausente

```json
{
  "administrador": "administrador é obrigatório"
}
```

---

## Produtos (`POST /produtos`, `GET /produtos`)

### API-006 — Criar produto sem token
- **Dado** que não informo o cabeçalho `Authorization`
- **Quando** envio uma requisição `POST /produtos` com dados válidos de produto (`nome`, `preco`, `descricao`, `quantidade`)
- **Então** a API retorna status `401 Unauthorized`
- **E** o corpo contém `message: "Token de acesso ausente, inválido, expirado ou usuário do token não existe mais"`

```json
{
  "message": "Token de acesso ausente, inválido, expirado ou usuário do token não existe mais"
}
```

### API-007 — Criar produto com token de administrador
- **Dado** que existe um usuário com `administrador: "true"` autenticado via `POST /login`
- **Quando** envio uma requisição `POST /produtos` com o cabeçalho `Authorization` contendo o token retornado e dados válidos de produto
- **Então** a API retorna status `201 Created`
- **E** o corpo contém `message: "Cadastro realizado com sucesso"` e o `_id` do produto criado

```json
{
  "message": "Cadastro realizado com sucesso",
  "_id": "<id>"
}
```

### API-008 — Listar produtos
- **Dado** que um produto foi criado com sucesso por um usuário administrador
- **Quando** envio uma requisição `GET /produtos`
- **Então** a API retorna status `200 OK`
- **E** o corpo contém `quantidade` e a lista `produtos` contendo o produto recém-criado

```json
{
  "quantidade": 3,
  "produtos": [
    {
      "nome": "Garrafa Térmica Stanley Classic 1L",
      "preco": 280,
      "descricao": "Garrafa Térmica",
      "quantidade": 145,
      "_id": "<id>"
    }
  ]
}
```

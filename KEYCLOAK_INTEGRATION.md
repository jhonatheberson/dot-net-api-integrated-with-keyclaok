# Integração com Keycloak

Este documento descreve como configurar e usar a integração com Keycloak na API .NET.

## Configuração do Keycloak

### 1. Configuração do Cliente no Keycloak

No seu Keycloak, você precisa configurar o cliente `app` com as seguintes configurações:

#### Configurações Básicas

- **Client ID**: `app`
- **Client Protocol**: `openid-connect`
- **Access Type**: `public` (ou `bearer-only` para APIs)
- **Valid Redirect URIs**: `http://localhost:3000/*` (para desenvolvimento)
- **Web Origins**: `http://localhost:3000` (para desenvolvimento)

#### Configurações Avançadas

- **Service Accounts Enabled**: `OFF` (não necessário para clientes públicos)
- **Authorization Enabled**: `ON` (opcional, para usar roles)
- **Direct Access Grants Enabled**: `ON` (necessário para login com username/password)

### 2. Configurar Roles (Opcional)

Se você quiser usar roles para autorização:

1. Vá para `Roles` no Keycloak
2. Crie roles como `user`, `admin`, etc.
3. Atribua as roles aos usuários
4. Configure o cliente para incluir roles no token JWT

## Configuração da API

### 1. Arquivo appsettings.json

```json
{
  "Keycloak": {
    "Authority": "https://auth-sandbox.neuai.com.br/realms/neuai",
    "Audience": "app",
    "ClientId": "app",
    "Realm": "neuai",
    "BaseUrl": "https://auth-sandbox.neuai.com.br"
  }
}
```

### 2. Variáveis de Ambiente (Recomendado)

Para produção, use variáveis de ambiente:

```bash
export Keycloak__Authority="https://auth-sandbox.neuai.com.br/realms/neuai"
export Keycloak__Audience="app"
```

## Como Funciona

### 1. Autenticação

1. O cliente (React Native) obtém um token do Keycloak via login
2. O token é enviado no header `Authorization: Bearer <token>`
3. A API valida o token JWT com o Keycloak
4. Se válido, extrai as informações do usuário do próprio token

### 2. Autorização

1. A API extrai o `sub` (user ID) do token JWT
2. Extrai `email` e `name` do token JWT
3. Busca ou cria o usuário no banco local usando o Keycloak ID
4. Filtra todos os dados por usuário

### 3. Sincronização de Dados

- **Primeira vez**: Cria o usuário no banco local com dados do JWT
- **Subsequente**: Usa o usuário local, mas pode sincronizar via endpoint `/api/auth/sync`
- **Atualização**: Atualiza dados locais quando o JWT contém informações diferentes

## Endpoints Disponíveis

### Autenticação

- `POST /api/auth/login` - Login com username e password
- `GET /api/auth/me` - Informações do usuário atual
- `POST /api/auth/sync` - Sincronizar dados do JWT token
- `GET /api/auth/roles` - Roles do usuário (do JWT token)
- `GET /api/auth/has-role/{role}` - Verificar se tem role específica

### Produtos (Protegidos)

- `GET /api/products` - Listar produtos do usuário
- `GET /api/products/{id}` - Obter produto específico
- `POST /api/products` - Criar produto
- `PUT /api/products/{id}` - Atualizar produto
- `DELETE /api/products/{id}` - Deletar produto

### Inferências (Protegidas)

- `GET /api/inferences` - Listar inferências do usuário
- `GET /api/inferences/{id}` - Obter inferência específica
- `POST /api/inferences` - Criar inferência
- `PUT /api/inferences/{id}` - Atualizar inferência
- `DELETE /api/inferences/{id}` - Deletar inferência

## Exemplo de Uso

### 1. Login

```javascript
// Login com username e password
const loginResponse = await fetch('https://your-api.com/api/auth/login', {
  method: 'POST',
  headers: {
    'Content-Type': 'application/json'
  },
  body: JSON.stringify({
    username: 'user@example.com',
    password: 'password123'
  })
});

const loginData = await loginResponse.json();
const token = loginData.accessToken;
```

### 2. Fazer Requisição

```javascript
const response = await fetch('https://your-api.com/api/products', {
  headers: {
    'Authorization': `Bearer ${token}`,
    'Content-Type': 'application/json'
  }
});
```

### 3. Criar Produto

```javascript
const product = await fetch('https://your-api.com/api/products', {
  method: 'POST',
  headers: {
    'Authorization': `Bearer ${token}`,
    'Content-Type': 'application/json'
  },
  body: JSON.stringify({
    name: 'Meu Produto',
    description: 'Descrição do produto',
    URL_Logo: 'https://example.com/logo.png',
    api_key: 'minha-api-key',
    assistant_id: 'assistant-123',
    realm_id: 'realm-456'
  })
});
```

### 4. Criar Inferência

```javascript
const inference = await fetch('https://your-api.com/api/inferences', {
  method: 'POST',
  headers: {
    'Authorization': `Bearer ${token}`,
    'Content-Type': 'application/json'
  },
  body: JSON.stringify({
    field: 'campo_exemplo',
    value: 'valor_exemplo'
  })
});
```

## Resposta do Login

### Sucesso (200 OK)

```json
{
  "accessToken": "eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "tokenType": "Bearer",
  "expiresIn": 300,
  "scope": "openid profile email"
}
```

### Erro (401 Unauthorized)

```json
{
  "error": "invalid_grant",
  "error_description": "Invalid user credentials"
}
```

## Segurança

### 1. Isolamento de Dados

- Cada usuário só vê seus próprios produtos e inferências
- Não é possível acessar dados de outros usuários
- Validação em todas as operações CRUD

### 2. Validação de Token

- Tokens são validados a cada requisição
- Verificação de expiração
- Validação de assinatura
- Validação de audience e issuer

### 3. Logs e Monitoramento

- Todas as operações são logadas
- Erros de autenticação são registrados
- Métricas de performance disponíveis

## Troubleshooting

### 1. Token Inválido

```
401 Unauthorized
```

**Solução**: Verificar se o token não expirou e se está sendo enviado corretamente.

### 2. Login Falhou

```
401 Unauthorized: Invalid user credentials
```

**Solução**: Verificar se o usuário existe no Keycloak e se as credenciais estão corretas.

### 3. Claims Não Encontrados

```
400 Bad Request: Email not found in token claims
```

**Solução**: Verificar se o token JWT contém os claims necessários (sub, email, name).

### 4. Produto/Inferência Não Encontrado

```
404 Not Found
```

**Solução**: Verificar se o recurso pertence ao usuário autenticado.

## Migrações do Banco

Execute as migrações para criar as tabelas necessárias:

```bash
dotnet ef migrations add AddUsersAndUpdateProducts --project src/Infrastructure --startup-project src/API
dotnet ef database update --project src/Infrastructure --startup-project src/API
```

## Configuração do Docker

Para usar com Docker, adicione as variáveis de ambiente no `docker-compose.yml`:

```yaml
environment:
  - Keycloak__Authority=https://auth-sandbox.neuai.com.br/realms/neuai
  - Keycloak__Audience=app
```

## Vantagens da Abordagem Pública

### 1. Simplicidade

- Não precisa de Client Secret
- Configuração mais simples
- Menos pontos de falha

### 2. Segurança

- Tokens JWT são auto-contidos
- Validação local sem chamadas adicionais
- Menor latência

### 3. Performance

- Não há chamadas para API do Keycloak
- Validação rápida de tokens
- Cache local de usuários

## Limitações

### 1. Dados Limitados

- Só tem acesso aos dados do JWT token
- Não pode buscar informações adicionais do Keycloak
- Roles devem estar no token

### 2. Sincronização

- Dados são sincronizados apenas quando o token é usado
- Mudanças no Keycloak não são refletidas imediatamente
- Precisa de nova autenticação para atualizar dados

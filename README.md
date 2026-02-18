# Product Catalog API

API RESTful para gestão de produtos desenvolvida em .NET 8.

## Requisitos
- .NET 8 SDK

## Como rodar o projeto

1. **Restaurar dependências:**
   ```
dotnet restore
   ```

2. **Build do projeto:**
   ```
dotnet build
   ```

3. **Executar a aplicação:**
   ```
dotnet run
   ```

4. **Acessar o Swagger:**
   - Acesse: [http://localhost:5102](http://localhost:5102) (ou a porta exibida no terminal)
   - A documentação e testes dos endpoints estarão disponíveis na interface Swagger UI.

## Autenticação JWT

Todos os endpoints de produtos exigem autenticação via token JWT.

### Como obter o token JWT

1. No Swagger, localize o endpoint `POST /auth/login`.
2. Clique em **Try it out**.
3. Envie o seguinte JSON:
   ```json
   {
     "username": "admin",
     "password": "admin"
   }
   ```
4. Clique em **Execute**.
5. O token JWT será retornado no campo `token` da resposta.

### Como autorizar no Swagger

1. Clique no botão **Authorize** (ícone de cadeado no topo da página Swagger).
2. No campo exibido, cole o token no formato:
   ```
   Bearer {seu_token}
   ```
   Exemplo:
   ```
   Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
   ```
3. Clique em **Authorize** e depois em **Close**.
4. Agora você pode testar todos os endpoints protegidos normalmente.

## Testes Unitários

Para rodar os testes unitários:

1. Navegue até a raiz do projeto.
2. Execute:
   ```
dotnet test
   ```

## Observações
- O banco de dados é InMemory, não é necessário instalar nenhum SGBD.
- O projeto já valida que o preço do produto deve ser maior que zero.
- O exemplo do Swagger pode mostrar `price: 0`, mas a API não aceitará esse valor.

---


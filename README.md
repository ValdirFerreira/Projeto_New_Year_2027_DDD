# Catalog API — DDD, Identity e JWT

Projeto de estudo em **C# / .NET 10** com arquitetura **DDD**, autenticação com **ASP.NET Identity + JWT** e APIs de cadastro de produtos.

Use este repositório junto com os materiais do vídeo:

- [Arquitetura explicada](docs/ARQUITETURA.md)
- [Roteiro do vídeo](docs/ROTEIRO-VIDEO.md)
- [Título, thumbnail e descrição](docs/YOUTUBE.md)

## Como executar

```bash
dotnet restore
dotnet test
dotnet run --project src/Catalog.Api --launch-profile http
```

Abra o Swagger em [http://localhost:5274/swagger](http://localhost:5274/swagger).

Usuário demo:

- e-mail: `admin@catalog.local`
- senha: `Admin@123`

## Fluxo rápido

1. `POST /api/auth/login`
2. Copie o `accessToken`
3. No Swagger, clique em **Authorize** e cole o token
4. `POST /api/products` para cadastrar um produto

Listar e consultar produtos é público. Cadastrar, atualizar e inativar exige JWT.

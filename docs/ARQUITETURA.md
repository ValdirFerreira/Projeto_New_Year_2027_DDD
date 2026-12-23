# Arquitetura do Catalog API

Este documento explica **como o sistema está organizado** e **por que cada camada existe**. Use como base para o vídeo.

## 1. O problema que a arquitetura resolve

Uma API simples pode colocar controller, regra de negócio, Identity e banco no mesmo arquivo. Funciona no começo e fica difícil de manter depois.

Neste projeto, cada responsabilidade tem um lugar:

| Camada | Pergunta que ela responde |
| --- | --- |
| Domain | Quais são as regras do negócio? |
| Application | Quais casos de uso o sistema oferece? |
| Infrastructure | Como isso é gravado, autenticado e tokenizado? |
| API | Como o mundo externo conversa com o sistema? |

A regra de ouro do DDD aqui é: **o Domain não depende de ninguém**. Identity, JWT, EF Core e SQLite ficam nas bordas.

## 2. Visão das camadas

```mermaid
flowchart TB
    Cliente[Cliente / Swagger / Front]
    API[Catalog.Api<br/>Controllers + Middleware]
    APP[Catalog.Application<br/>Casos de uso]
    DOM[Catalog.Domain<br/>Entidades e regras]
    INF[Catalog.Infrastructure<br/>EF Core + Identity + JWT]
    DB[(SQLite)]

    Cliente --> API
    API --> APP
    APP --> DOM
    APP --> INF
    INF --> DOM
    INF --> DB
```

Dependências entre projetos:

- `Catalog.Domain` → nenhuma dependência de framework de aplicação
- `Catalog.Application` → Domain
- `Catalog.Infrastructure` → Application + Domain
- `Catalog.Api` → Application + Infrastructure

A API conhece a Infrastructure só para **montar o sistema** no `Program.cs`. Os controllers falam com Application, nunca com o banco.

## 3. Domain: o núcleo

Pasta: `src/Catalog.Domain`

### Entidade e Aggregate Root

`Product` é o **agregado**. Ele protege o próprio estado:

- nome entre 3 e 120 caracteres
- preço não negativo
- estoque não negativo
- produto inativo não pode ser alterado

Ninguém de fora faz `product.Price = -10`. A alteração passa por métodos como `Create`, `UpdateDetails` e `Deactivate`.

### Value Objects

`ProductName` e `Money` não têm identidade. Dois nomes `"Mouse"` são iguais porque o valor é igual.

Isso evita espalhar validação de preço e nome pela API.

### Evento de domínio

Quando um produto nasce, o agregado registra `ProductCreated`. A Infrastructure, na hora de salvar, lê esses eventos e registra no log. No vídeo, isso mostra que o domínio **avisa o que aconteceu**, sem conhecer e-mail, fila ou banco.

### Repositório

`IProductRepository` mora no Domain. A implementação `ProductRepository` mora na Infrastructure. O domínio pede "me dê o produto X" sem saber se o dado vem de SQLite, SQL Server ou memória.

## 4. Application: casos de uso

Pasta: `src/Catalog.Application`

Aqui entram as orquestrações:

- `AuthAppService`: cadastrar usuário e fazer login
- `ProductAppService`: listar, buscar, criar, atualizar e inativar produto

A Application **não cria JWT** e **não usa UserManager**. Ela depende de portas:

- `IIdentityGateway`
- `IJwtTokenGenerator`
- `IUnitOfWork`
- `IProductRepository`

Isso é inversão de dependência: a regra de aplicação define o contrato; a Infrastructure entrega a implementação.

DTOs (`CreateProductRequest`, `AuthResponse`) impedem que a entidade de domínio vaze para o JSON da API.

## 5. Infrastructure: detalhes técnicos

Pasta: `src/Catalog.Infrastructure`

### Identity

`ApplicationUser` estende `IdentityUser` com `FullName` e `CreatedAtUtc`.

O Identity cuida de:

- hash de senha
- e-mail único
- regras de senha forte
- validação de credenciais

`IdentityGateway` traduz isso para a Application.

### JWT

Depois do login válido, `JwtTokenGenerator` emite um token com:

- `sub` / `NameIdentifier`: id do usuário
- e-mail
- nome
- expiração

A API valida o token em cada request protegido com `AddJwtBearer`.

### EF Core + SQLite

`AppDbContext` herda de `IdentityDbContext<ApplicationUser>`, então as tabelas de usuário e as de produto ficam no mesmo banco `catalog.db`.

`ProductConfiguration` mapeia Value Objects:

- `ProductName` vira coluna `Name`
- `Money` vira colunas `Price` e `Currency`

`UnitOfWork.SaveChangesAsync` persiste a transação e despacha os eventos de domínio para o log.

## 6. API: a porta de entrada

Pasta: `src/Catalog.Api`

Controllers finos:

- `AuthController`: `/api/auth/register` e `/api/auth/login`
- `ProductsController`: CRUD de produtos

Autorização:

- GET de produtos: público
- POST, PUT e DELETE: `[Authorize]`

`ExceptionHandlingMiddleware` converte exceções em HTTP:

| Exceção | Status |
| --- | --- |
| `DomainException` / `ValidationAppException` | 400 |
| `UnauthorizedAppException` | 401 |
| `NotFoundException` | 404 |
| `ConflictException` | 409 |

## 7. Fluxo de login

```mermaid
sequenceDiagram
    participant C as Cliente
    participant API as AuthController
    participant APP as AuthAppService
    participant ID as IdentityGateway
    participant JWT as JwtTokenGenerator

    C->>API: POST /api/auth/login
    API->>APP: LoginAsync
    APP->>ID: ValidateCredentialsAsync
    ID-->>APP: usuário válido
    APP->>JWT: Generate
    JWT-->>APP: accessToken
    APP-->>API: AuthResponse
    API-->>C: 200 + JWT
```

## 8. Fluxo de cadastro de produto

```mermaid
sequenceDiagram
    participant C as Cliente
    participant API as ProductsController
    participant APP as ProductAppService
    participant DOM as Product
    participant REPO as ProductRepository
    participant UoW as UnitOfWork

    C->>API: POST /api/products + Bearer JWT
    API->>APP: CreateAsync
    APP->>DOM: Product.Create
    DOM-->>APP: agregado válido + evento ProductCreated
    APP->>REPO: AddAsync
    APP->>UoW: SaveChangesAsync
    UoW-->>APP: persistido
    APP-->>API: ProductResponse
    API-->>C: 201 Created
```

Se o nome for `"AB"`, o Domain lança `DomainException` e o middleware devolve `400`. A regra de negócio fica no centro, não no controller.

## 9. O que mostrar no vídeo, nesta ordem

1. Pastas da solução e a regra de dependência
2. `Product.Create` e os Value Objects
3. `ProductAppService` chamando repositório e unit of work
4. Identity + geração do JWT
5. Controller pedindo `[Authorize]`
6. Demo no Swagger: login, token, cadastro, erro 401 sem token, erro 400 com nome inválido

## 10. Decisões didáticas

- SQLite para o aluno rodar sem instalar servidor de banco
- `EnsureCreated` + seed para a demo começar com dados
- exclusão lógica (`Deactivate`) em vez de apagar o registro
- mensagens em português para o público do canal
- testes de domínio para provar que a regra vive no núcleo

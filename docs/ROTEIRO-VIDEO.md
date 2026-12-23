# Roteiro do vídeo

Duração sugerida: 18 a 25 minutos.

## Abertura (0:00 – 1:00)

Fala sugerida:

> Neste vídeo eu vou te mostrar uma API em C# organizada com DDD de verdade: o domínio guarda as regras, a aplicação orquestra os casos de uso, a infraestrutura cuida de Identity, JWT e banco, e a API só expõe os endpoints.

Mostre a thumbnail na tela e o Swagger já aberto.

## Bloco 1 — Por que DDD aqui (1:00 – 3:30)

- Problema: controller gordo, regra espalhada, Identity misturado com produto
- Desenhe as 4 caixas: Domain, Application, Infrastructure, API
- Frase-chave: **dependência aponta para dentro; o domínio não conhece JWT nem EF Core**

## Bloco 2 — Domain (3:30 – 8:00)

Abra nesta ordem:

1. `Entity`, `AggregateRoot`, `ValueObject`
2. `ProductName` e `Money`
3. `Product.Create`, `UpdateDetails`, `Deactivate`
4. `ProductCreated`
5. `IProductRepository`

Mostre um teste em `ProductTests` falhando de propósito com nome curto, se quiser reforçar.

## Bloco 3 — Application (8:00 – 11:00)

- `ProductAppService.CreateAsync`
- DTOs de entrada e saída
- Portas: `IIdentityGateway`, `IJwtTokenGenerator`, `IUnitOfWork`

Frase-chave: **a aplicação orquestra, o domínio decide**.

## Bloco 4 — Identity e JWT (11:00 – 15:00)

- `ApplicationUser`
- `IdentityGateway.RegisterAsync` e `ValidateCredentialsAsync`
- `JwtTokenGenerator`
- `AddJwtBearer` em `DependencyInjection` da Infrastructure
- `[Authorize]` no `ProductsController`

Explique o token: o cliente faz login uma vez e envia `Authorization: Bearer ...` nas próximas chamadas.

## Bloco 5 — Demo ao vivo (15:00 – 21:00)

1. Subir a API
2. Abrir Swagger
3. Login com `admin@catalog.local` / `Admin@123`
4. Listar produtos sem token
5. Tentar cadastrar sem token → 401
6. Authorize + cadastrar produto → 201
7. Nome inválido → 400
8. Inativar produto → 204

## Encerramento (21:00 – 23:00)

Recapitule as 4 camadas e o fluxo login → JWT → cadastro.

CTA:

> Se esse mapa de arquitetura te ajudou, deixa o like, se inscreve e comenta se você quer a parte 2 com refresh token, roles e migrations.

## Checklist de gravação

- [ ] Código compilando
- [ ] Swagger abrindo
- [ ] Usuário demo funcionando
- [ ] Token colado no Authorize
- [ ] Um 401 e um 400 aparecendo na tela
- [ ] Diagrama das camadas visível

# Marketplace Fullstack

Aplicacao dividida em backend (.NET 8) e frontend (React + Vite) com carrinho e checkout.

## Estrutura
- `backend/Marketplace.Api`: API ASP.NET Core (controllers, services, repositorios, EF Core/PostgreSQL, RabbitMQ publisher)
- `backend/Marketplace.Api.Tests`: testes unitarios xUnit
- `frontend`: app React com Vite, Jest e Testing Library
- `docker-compose.yml`: sobe API, frontend, Postgres e RabbitMQ

## Requisitos
- .NET 8 SDK
- Node 20+ e npm
- PostgreSQL (local ou DATABASE_URL) e opcional RabbitMQ

## Como rodar local
1) Backend
```
dotnet restore backend/Marketplace.sln
dotnet run --project backend/Marketplace.Api/Marketplace.Api.csproj
```
API fica em `http://localhost:8080` (Swagger em `/swagger`).
Variaveis uteis: `DB_HOST`, `DB_PORT`, `DB_NAME`, `DB_USER`, `DB_PASSWORD`, `DATABASE_URL`, `RabbitMq__HostName`, `RabbitMq__Port`, `RabbitMq__UserName`, `RabbitMq__Password`, `RabbitMq__QueueName`.

2) Frontend
```
cd frontend
npm install
npm run dev -- --host
```
App em `http://localhost:5173`. Ajuste `VITE_API_BASE_URL` (padrao `http://localhost:8080/api`).

## Testes
- Backend: `dotnet test backend/Marketplace.sln`
- Frontend: `cd frontend && npm test`

## Docker
```
docker-compose up --build
```
Servicos: API `http://localhost:8080`, frontend `http://localhost:5173`, Postgres porta `5432`, RabbitMQ UI `http://localhost:15672` (guest/guest).

## Endpoints principais
- `GET /api/products`
- `POST /api/products`
- `PUT /api/products/{id}`
- `DELETE /api/products/{id}`
- `POST /api/cart/checkout`
Regras: preco nao pode ser negativo; checkout reduz estoque e falha se faltar estoque.

## Deploy (sugestoes)
- Backend (Render): apontar build para `backend`, comando `dotnet publish` ou `dotnet run`, definir `ASPNETCORE_URLS=http://0.0.0.0:8080`, apontar `DATABASE_URL` do Postgres do Render e variaveis de RabbitMQ se usar.
- Frontend (Vercel/Render): build `npm install && npm run build` dentro de `frontend`, definir `VITE_API_BASE_URL` para URL publica da API.

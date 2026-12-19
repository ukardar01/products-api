# Products

.NET 8 Products API with an Angular UI. The API uses Clean Architecture and JWT auth. SQLite is used for local storage.

## What is included

- Anonymous `GET /health`
- `POST /api/auth/login` for a demo token
- Secured `POST /api/products`
- Secured `GET /api/products`
- Colour filter: `GET /api/products?colour=red`
- Optional paging: `GET /api/products?page=1&pageSize=5`
- Unit and integration tests
- Angular client

Demo login:

- Username: `admin`
- Password: `Password123!`

## Run the API

```bash
dotnet restore
dotnet test
dotnet run --project src/Products.Api --launch-profile http
```

The API listens on `http://localhost:5106`. Swagger is at `/swagger`.

## Run the UI

```bash
cd web/products-ui
npm install
npm start
```

Open `http://localhost:4200`.

## Project layout

```
src/Products.Domain          entities
src/Products.Application     use cases and interfaces
src/Products.Infrastructure  EF Core, JWT, repository
src/Products.Api             HTTP endpoints
web/products-ui              Angular app
tests                        unit and integration tests
```

Dependencies point inwards. The API and Infrastructure layers depend on Application. Application depends on Domain. Domain has no project references.

## Architecture

The Products service can sit behind a gateway with Orders and Payments. Each service owns its data and publishes events to a shared bus.

```mermaid
flowchart TB
  Client[Angular UI]
  Gateway[API Gateway]
  Products[Products Service]
  Orders[Orders Service]
  Payments[Payments Service]
  Bus[Event Bus]
  ProductsDb[(Products DB)]
  OrdersDb[(Orders DB)]
  PaymentsDb[(Payments DB)]

  Client --> Gateway
  Gateway --> Products
  Gateway --> Orders
  Gateway --> Payments
  Products --> ProductsDb
  Orders --> OrdersDb
  Payments --> PaymentsDb
  Products -->|ProductCreated| Bus
  Orders -->|OrderPlaced| Bus
  Payments -->|PaymentCompleted| Bus
  Bus -->|OrderPlaced| Products
  Bus -->|ProductCreated| Orders
  Bus -->|OrderPlaced| Payments
```

A typical flow:

1. A product is created in Products and `ProductCreated` is published.
2. Orders uses that catalogue data and publishes `OrderPlaced`.
3. Payments takes payment for the order and publishes the result.

This repo implements the Products HTTP API only. Event publishing is left as the next step. An `IEventPublisher` in Application would keep that change out of the domain model.

## Scaling notes

The API is stateless. JWT is checked on each request, so more than one instance can run behind a load balancer.

List queries filter by colour in the database and support optional paging. SQLite is enough for local use. The repository boundary is there so the database can be swapped later without changing the use cases.

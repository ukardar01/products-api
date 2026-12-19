# Products

.NET 8 Products API with an Angular UI. The API uses Clean Architecture and JWT auth.

## What is included

- Anonymous `GET /health`
- `POST /api/auth/register`, `POST /api/auth/login`, and `POST /api/auth/refresh`
- Secured product create, list, get by id, update, and delete
- Colour filter, name search, sorting, and paging
- Unit and integration tests
- Angular client
- Docker Compose with PostgreSQL

Demo login:

- Username: `admin`
- Password: `Password123!`

You can also create another account from the sign-up page. New users are stored in the database and can sign in with the username and password they chose.

Local development reads the JWT key and password hash from `appsettings.Development.json`. For any shared environment, set `Jwt__Key` and `DemoAuth__PasswordHash` instead of committing secrets.

## Run the API

```bash
dotnet restore
dotnet test
dotnet run --project src/Products.Api --launch-profile http
```

The HTTP profile listens on `http://localhost:5106`. The HTTPS profile is also available:

```bash
dotnet run --project src/Products.Api --launch-profile https
```

Swagger is at `/swagger` in Development.

## Run the UI

```bash
cd web/products-ui
npm install
npm start
```

Open `http://localhost:4200`. The architecture diagram is linked from the login page and the products header.

To run the Angular tests:

```bash
npm test -- --watch=false --browsers=ChromeHeadless
```

## Run with Docker

```bash
docker compose up --build
```

The UI is on `http://localhost:4200` and the API is on `http://localhost:5106`.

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

Create, update, and delete currently publish through `IEventPublisher`. The default implementation writes the event to the application log so a broker can be added later without changing the use cases.

## Scaling notes

The API is stateless. JWT is checked on each request, so more than one instance can run behind a load balancer.

List queries filter, search, and sort in the database. Local runs use SQLite. Docker Compose uses PostgreSQL, which is the better fit when more than one API instance is running.

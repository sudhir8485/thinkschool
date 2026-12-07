# Order API

An ASP.NET Core 10 Web API refactored from a legacy Minimal API order handler. It uses Entity Framework Core's InMemory provider so it can run without an external database.

## Architecture

- **Controller** in `Controllers/OrderController.cs` handles HTTP requests and translates service validation/not-found errors into `ProblemDetails`.
- **Services** validate requests, apply order rules, calculate discounts, tax, shipping, and totals, and map typed API responses.
- **Repositories** own EF Core queries and persistence. Database calls are asynchronous and accept cancellation tokens.
- **Data** contains the EF Core context and persisted order entities.
- **Contracts** contains request and response DTOs; database entities are not returned by the API.

The original legacy `MapPost` handler is preserved under `Original_Controller/` and excluded from compilation in `OrderApi.csproj`. The active refactored API uses an MVC controller so the final architecture follows the Controller–Service–Repository pattern.

## Run the application

From this directory:

```bash
dotnet restore
dotnet run
```

The application listens on the URLs shown by `dotnet run` (the development HTTP URL is `http://localhost:5035`).

## Run the tests

From this directory:

```bash
dotnet test OrderApi.Tests/OrderApi.Tests.csproj
```

Tests use isolated in-memory databases and do not connect to a production database.

## API endpoints

- `GET /weatherforecast` — existing sample endpoint.
- `POST /api/orders` — validate and create an order, or append items to an open order for the same customer.
- `GET /api/orders/{id}` — retrieve an order and its items; returns `404` when it does not exist.

Order totals use an 8% tax rate. `SAVE10` and `SAVE20` apply fixed discounts of 10 and 20 currency units to the item subtotal, capped at the subtotal. Shipping is 20 for subtotals up to 100, 12.50 for subtotals above 100 through 500, and free above 500.

## Limitations

The InMemory provider is volatile and does not model relational database behavior or relational transactions. Replace it with the intended production provider and configuration before deployment.

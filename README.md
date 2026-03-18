# CqrsDemo — CQRS with MediatR Tutorial

A .NET 8 tutorial solution demonstrating **CQRS**, **MediatR**, **AutoMapper**,
**EF Core In-Memory** database, and **In-Memory Caching** in an ASP.NET Core Web API
consumed by a **Blazor Interactive Server** front-end.

---

## Solution structure

```
CqrsDemo.sln
├── CqrsDemo.Api            ← ASP.NET Core Web API (CQRS back-end)
└── CqrsDemo.BlazorApp      ← Blazor Web App — Interactive Server mode
```

---

## Running the solution

You need to run **both** projects simultaneously.

### Option A — Two terminal windows

```bash
# Terminal 1 — API
cd CqrsDemo.Api
dotnet run

# Terminal 2 — Blazor app
cd CqrsDemo.BlazorApp
dotnet run
```

### Option B — Visual Studio / Rider

Set the solution to start **multiple projects**: `CqrsDemo.Api` and `CqrsDemo.BlazorApp`.

### Default URLs

| Project            | URL                      | Notes                         |
|--------------------|--------------------------|-------------------------------|
| `CqrsDemo.Api`     | https://localhost:7245   | Swagger UI at `/`             |
| `CqrsDemo.BlazorApp` | https://localhost:7065 | Home page with navigation     |

---

## Package versions

| Package                             | Version | Why                                      |
|-------------------------------------|---------|------------------------------------------|
| `MediatR`                           | 12.2.0  | Pre-licensing-change version (Apache 2.0)|
| `AutoMapper`                        | 13.0.1  | Latest stable; DI extensions built-in    |
| `Microsoft.EntityFrameworkCore.InMemory` | 8.0.3 | In-memory DB for demos & tests        |

---

## API Endpoints

| Method | Route                  | Handler                      | Cached? |
|--------|------------------------|------------------------------|---------|
| GET    | /api/products          | GetAllProductsQueryHandler   | ✅ 5 min |
| GET    | /api/products/{id}     | GetProductByIdQueryHandler   | ✅ 10 min |
| POST   | /api/products          | CreateProductCommandHandler  | ❌ (invalidates list) |
| PUT    | /api/products/{id}     | UpdateProductCommandHandler  | ❌ (invalidates list + item) |
| DELETE | /api/products/{id}     | DeleteProductCommandHandler  | ❌ (invalidates list + item) |

---

## Key concepts illustrated

### CQRS — Commands vs Queries

```
Commands  ─►  mutate state  ─►  no caching
Queries   ─►  read state    ─►  can be cached safely
```

Every MediatR message is either a **command** (`CreateProductCommand`) or a
**query** (`GetAllProductsQuery`). Each has exactly one handler — the _Single
Responsibility Principle_ applied at the feature level.

### MediatR wiring

```
Controller
    │
    └─► ISender.Send(new GetAllProductsQuery())
                │
                └─► GetAllProductsQueryHandler.Handle(...)
                            │
                            └─► returns IEnumerable<ProductDto>
```

The controller never imports the handler — MediatR resolves it from DI at runtime.
Handlers are auto-registered via `RegisterServicesFromAssembly`.

### AutoMapper

```
Product  (domain entity)
    │ mapper.Map<ProductDto>(product)
    ▼
ProductDto  (DTO sent over the wire)
```

For updates, `mapper.Map(command, existingEntity)` patches only the fields
defined in the `UpdateProductCommand → Product` mapping — the tracked entity
is mutated in place so EF Core generates an `UPDATE` statement.

### In-Memory Caching

```
GetAllProductsQueryHandler:
    1. cache.TryGetValue("products_all") → hit? return cached value
    2. miss → query DB → cache.Set("products_all", result, 5 min)

CreateProductCommandHandler:
    after SaveChanges → cache.Remove("products_all")  ← invalidate
```

Cache keys are centralised in `CacheKeys.cs` to prevent typo bugs.

### Feature Folder layout (API)

```
Features/Products/
├── Commands/
│   ├── CreateProduct/
│   │   ├── CreateProductCommand.cs      ← IRequest<ProductDto>
│   │   └── CreateProductCommandHandler.cs
│   ├── UpdateProduct/  ...
│   └── DeleteProduct/  ...
├── Queries/
│   ├── GetAllProducts/
│   │   ├── GetAllProductsQuery.cs       ← IRequest<IEnumerable<ProductDto>>
│   │   └── GetAllProductsQueryHandler.cs
│   └── GetProductById/  ...
├── DTOs/
│   ├── ProductDto.cs
│   ├── CreateProductRequest.cs
│   └── UpdateProductRequest.cs
└── Mappings/
    └── ProductMappingProfile.cs
```

Each feature folder is self-contained — you can understand, test, and delete a
feature without touching unrelated code.

---

## Suggested extension exercises

1. **Add FluentValidation** — install `FluentValidation.AspNetCore` and add a
   `CreateProductCommandValidator` that ensures `Price > 0` and `Name` is not empty.

2. **Add a MediatR Pipeline Behaviour** — implement `IPipelineBehavior<TRequest, TResponse>`
   for cross-cutting concerns like logging or validation that run before every handler.

3. **Add a second entity** (e.g. `Category`) and demonstrate a one-to-many relationship
   with EF Core navigation properties.

4. **Replace the in-memory DB** with SQLite (swap `UseInMemoryDatabase` for
   `UseSqlite`) to see how the same CQRS code works with a real database.

5. **Add distributed caching** — swap `IMemoryCache` for `IDistributedCache` backed
   by Redis to understand the difference between in-process and out-of-process caching.

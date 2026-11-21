# SovereignStore - Project Status & Roadmap

## Tech Stack & Architecture
- **Framework:** .NET 9 Web API (Controllers + MediatR CQRS)
- **Architecture:** Clean Architecture (`Domain`, `Application`, `Infrastructure`, `Api`)
- **Database:** Entity Framework Core (SQL Server)
- **Validation & Errors:** FluentValidation + `CustomExceptionHandler` (`IExceptionHandler` returning RFC `ProblemDetails`)

## Completed Features
- [x] **Repository & Solution Setup:** Clean Architecture projects initialized and pushed to `main`.
- [x] **Products CRUD:** Create, Read (GetById & Paginated), Update, Delete via MediatR commands/queries.
- [x] **Categories CRUD:** Full CRUD vertical slice with CQRS.
- [x] **Global Exception Handling:** `CustomExceptionHandler` mapping `ValidationException` (400), `NotFoundException` (404), and `ArgumentException` (400).
- [x] **Pagination, Filtering & Sorting:** `GetProductsWithPaginationQuery` with `AsNoTracking()`, dynamic `SortBy`, `SearchItem` filter, and `PagedList<ProductDto>`.

## In Progress (Current Sprint)
- [ ] **Domain Relationship (`Product` -> `Category`):**
  - [ ] Add `CategoryId` foreign key and navigation properties to `Product` and `Category`.
  - [ ] Configure EF Core relationship and apply database migration.
  - [ ] Validate `CategoryId` existence in `CreateProduct` and `UpdateProduct` handlers (throw `NotFoundException` if missing).
  - [ ] Include Category info in `ProductDto` and product queries.

## Up Next (Backlog)
- [ ] **Validation Pipeline Behavior:** Automatic MediatR `IPipelineBehavior` for FluentValidation so handlers stay clean.
- [ ] **Inventory / Stock Management:** Domain methods to safely increase/decrease stock and prevent negative inventory.
- [ ] **Authentication & Authorization:** ASP.NET Core Identity + JWT Bearer tokens (Admin vs. Customer roles).
- [ ] **Unit & Integration Testing:** xUnit tests for Domain/Application handlers and `WebApplicationFactory` API tests.
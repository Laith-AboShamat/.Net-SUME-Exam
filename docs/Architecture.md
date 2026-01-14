# University Management System – Architecture Overview

## Layered Solution Structure

```
Solution
├─ UMS.Api (Presentation)
│  ├─ Controllers
│  ├─ Middleware
│  └─ Security
├─ UMS.Application (Application / Business)
│  ├─ Services (Admin, Student)
│  ├─ Contracts (DTOs)
│  ├─ Interfaces (Repositories)
│  └─ Common (Exceptions, Utilities)
├─ UMS.Infrastructure (Infrastructure / Persistence)
│  ├─ Persistence (DbContext, Seeds, Migrations)
│  ├─ Repositories (EF Core implementation)
│  └─ DependencyInjection (service wiring)
└─ UMS.Domain (Domain Model)
   └─ Entities (Student, Course, CourseClass, Enrollment)
```

## Component Interaction

1. Client sends HTTP request to API endpoint.
2. ASP.NET Core controller authenticates (Basic auth) and authorizes the call.
3. Controller delegates work to the relevant Application service.
4. Service executes business rules (validation, schedule conflict checks) and calls repository abstractions.
5. Infrastructure repository translates calls into EF Core queries/commands against the database.
6. DbContext persists changes to SQLite and returns results.

## Key Patterns & Practices

- **Layered Architecture**: Presentation → Application → Infrastructure → Database with Domain entities shared across layers.
- **Repository Pattern**: `IUniversityRepository` hides EF Core details behind an interface consumed by services.
- **Service Layer**: `CourseAdminService` and `StudentPortalService` centralize business rules and validation.
- **Dependency Injection**: Each layer exposes an extension method (`AddApplication`, `AddInfrastructure`) for clean registration in `Program.cs`.
- **Middleware**: `ExceptionHandlingMiddleware` converts domain exceptions into consistent HTTP problem payloads.
- **Authentication/Authorization**: Custom Basic auth handler injects hard-coded users/roles, supporting role-based policies.
- **Configuration-Driven Persistence**: Connection string resolved from `appsettings` with fallback to local `ums.db`.

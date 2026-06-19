# Products API

A RESTful API built with **ASP.NET Core 8 (C#)** and **SQL Server** for
performing CRUD operations on products. Includes Swagger/OpenAPI docs,
JWT authentication, a global exception handler, and Docker setup.

## Tech stack
- ASP.NET Core 8 Web API
- Entity Framework Core 8 (Code-First) + SQL Server provider
- SQL Server (2014+ on-prem, or any modern version via Docker/Azure SQL)
- JWT Bearer authentication
- Swashbuckle (Swagger / OpenAPI)
- Docker + Docker Compose

## Creating this project in Visual Studio

If you want to recreate the project shell yourself rather than using
these files directly:

1. **File → New → Project**
2. Choose **ASP.NET Core Web API** (not "Web API (native AOT)")
3. Framework: **.NET 8.0 (Long Term Support)**
4. Uncheck "Use controllers" only if you prefer minimal APIs — this
   project uses controllers, so leave it checked
5. Uncheck "Enable OpenAPI support" if present as a separate toggle —
   Swashbuckle is added manually via NuGet here for more control

Equivalent CLI command:
```bash
dotnet new webapi -n ProductsApi -controllers
```

Then add the NuGet packages listed in `ProductsApi.csproj` (EF Core,
SQL Server provider, Swashbuckle, JWT Bearer) via the NuGet Package
Manager or:
```bash
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Swashbuckle.AspNetCore
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
```

## How the database aligns with the code (Code-First with EF Core)

- `Models/Product.cs` is the source of truth for the schema — it's a
  plain C# class with data-annotation attributes (`[Required]`,
  `[MaxLength]`, etc.).
- `Data/AppDbContext.cs` maps that class to a `Products` table and
  configures extra rules (unique `Sku` index, decimal precision) in
  `OnModelCreating`.
- **EF Core Migrations** translate the C# model into SQL Server DDL:
  ```bash
  dotnet ef migrations add InitialCreate   # generates migration files
  dotnet ef database update                # applies them to SQL Server
  ```
- The connection string (`ConnectionStrings:DefaultConnection`) tells
  EF Core which SQL Server instance/database to talk to. `Program.cs`
  registers the provider with `options.UseSqlServer(connectionString)`.
- On every app startup, `Program.cs` calls `db.Database.Migrate()`, so
  the schema (and the database itself, if missing) is always brought up
  to date automatically — including inside the Docker container.
- Controllers never touch EF Core directly — they call `IProductService`,
  which calls `IProductRepository`, which is the only layer that talks
  to `AppDbContext`. This keeps the database concern isolated and easy
  to swap providers later by changing the repository + provider only.
- You can browse the resulting tables (`Products`,
  `__EFMigrationsHistory`) directly in **SQL Server Management Studio**
  after running the migration.

## Project structure (31 files)

```
ProductsApi/
├── ProductsApi.csproj            # Project file + NuGet dependencies
├── Program.cs                    # App startup, DI, Swagger, JWT, middleware
├── appsettings.json               # Connection string, JWT config
├── appsettings.Development.json   # Dev-only logging overrides
├── Dockerfile                     # Multi-stage build for the API image
├── docker-compose.yml             # API + SQL Server orchestration
├── .dockerignore
├── .env.example                   # Template for docker-compose secrets
├── .gitignore
├── README.md                      # This file
├── Controllers/
│   ├── ProductsController.cs      # CRUD endpoints
│   └── AuthController.cs          # /api/auth/login
├── Models/
│   └── Product.cs                 # EF Core entity
├── DTOs/
│   ├── ProductDto.cs               # Response shape
│   ├── CreateProductDto.cs         # POST payload
│   ├── UpdateProductDto.cs         # PUT payload
│   └── LoginDto.cs                 # Login payload
├── Data/
│   └── AppDbContext.cs             # EF Core DbContext
├── Repositories/
│   ├── IProductRepository.cs
│   └── ProductRepository.cs        # EF Core data access
├── Services/
│   ├── IProductService.cs
│   ├── ProductService.cs           # Business logic + mapping
│   ├── ITokenService.cs
│   └── TokenService.cs             # JWT generation
├── Middleware/
│   └── ExceptionHandlingMiddleware.cs
├── Exceptions/
│   ├── NotFoundException.cs
│   └── BadRequestException.cs
├── Common/
│   └── ApiResponse.cs              # Consistent response envelope
└── docs/
    ├── AUTHENTICATION_FLOW.md
    ├── ENVIRONMENT_SETUP.md
    └── DEPLOYMENT.md
```

28 C#/config/Docker files + 3 markdown docs (this README plus the 3
inside `docs/`) = **31 files total**.

## Quick start (Docker — fastest path, no local SQL Server install needed)
```bash
cp .env.example .env       # edit values
docker-compose up --build
```
Then open `http://localhost:8080/swagger`.

## Quick start (with your existing SQL Server + SSMS)
```sql
-- In SSMS:
CREATE DATABASE productsdb;
```
Then update `appsettings.json` → `ConnectionStrings:DefaultConnection`
with your server name/credentials (see `docs/ENVIRONMENT_SETUP.md` for
exact connection-string formats, including Windows Authentication),
and run:
```bash
dotnet restore
dotnet ef database update
dotnet run
```

See `docs/ENVIRONMENT_SETUP.md` for full setup details, `docs/DEPLOYMENT.md`
for production deployment, and `docs/AUTHENTICATION_FLOW.md` for the auth flow.

## Sample requests

**Login**
```bash
curl -X POST http://localhost:8080/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"admin123"}'
```

**Create a product (use the token from login)**
```bash
curl -X POST http://localhost:8080/api/products \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer <token>" \
  -d '{"name":"Wireless Mouse","sku":"WM-001","price":19.99,"stockQuantity":100,"category":"Electronics"}'
```

**List / get / update / delete**
```bash
curl http://localhost:8080/api/products
curl http://localhost:8080/api/products/1
curl -X PUT http://localhost:8080/api/products/1 -H "Authorization: Bearer <token>" -H "Content-Type: application/json" -d '{...}'
curl -X DELETE http://localhost:8080/api/products/1 -H "Authorization: Bearer <token>"
```

## XML doc comments → Swagger
Every controller action and public method has C# XML doc comments
(`/// <summary>...`). `GenerateDocumentationFile` is enabled in the
`.csproj`, and `Program.cs` feeds the generated XML into Swashbuckle, so
those comments appear directly in the Swagger UI descriptions — this is
the .NET equivalent of JSDoc.

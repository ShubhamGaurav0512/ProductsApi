# Environment Setup (High Level)

## Option A — Run locally with SQL Server Management Studio (SSMS)

**Prerequisites**
- .NET 8 SDK
- SQL Server (Express, Developer, or Standard edition) — SSMS itself is just
  the management tool; you need the SQL Server *engine* installed/running too
- SQL Server Management Studio (already have this)
- (Optional) Visual Studio 2022 17.8+ or VS Code with the C# Dev Kit extension

**Steps**
1. In SSMS, connect to your local SQL Server instance (e.g. `localhost` or
   `localhost\SQLEXPRESS` depending on how it was installed).
2. Create the database:
   ```sql
   CREATE DATABASE productsdb;
   ```
3. Update `ConnectionStrings:DefaultConnection` in `appsettings.json`
   (or better, in User Secrets — see below) to match your instance:
   ```
   Server=localhost;Database=productsdb;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True;
   ```
   If your SQL Server uses **Windows Authentication** instead of SQL login,
   use this form instead (no username/password needed):
   ```
   Server=localhost;Database=productsdb;Trusted_Connection=True;TrustServerCertificate=True;
   ```
   If you installed SQL Server Express with a named instance, the server
   part looks like `Server=localhost\SQLEXPRESS;...`.
4. Set a strong `Jwt:Key` (32+ characters).
5. Restore packages and run migrations:
   ```bash
   dotnet restore
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```
6. Run the API:
   ```bash
   dotnet run
   ```
7. Open Swagger UI at `https://localhost:<port>/swagger`.
8. Back in SSMS, refresh the database — you'll see the `Products` table
   and an EF Core `__EFMigrationsHistory` table created automatically.

## Option B — Run with Docker Compose (no local SQL Server install needed)

**Prerequisites**
- Docker + Docker Compose

**Steps**
1. Copy `.env.example` to `.env` and set a real `DB_SA_PASSWORD` and `JWT_KEY`.
   SQL Server requires the SA password to be reasonably strong (8+ chars,
   upper/lower/digit/special character).
2. Build and start everything:
   ```bash
   docker-compose up --build
   ```
3. The API is available at `http://localhost:8080/swagger`.
4. SQL Server is exposed on `localhost:1433` — you can still connect to it
   from SSMS on your laptop using `localhost,1433` as the server name and
   the SA password from your `.env` file, if you want to browse the data.
5. EF Core migrations run automatically on container startup
   (see `Program.cs` → `db.Database.Migrate()`), which also creates the
   `productsdb` database itself.

## Configuration reference

| Setting                                | Purpose                              |
|-----------------------------------------|---------------------------------------|
| `ConnectionStrings:DefaultConnection`   | SQL Server connection string          |
| `Jwt:Key`                                | Secret used to sign JWTs              |
| `Jwt:Issuer` / `Jwt:Audience`            | Token validation claims               |
| `Jwt:ExpiryMinutes`                      | Token lifetime                        |
| `Demo:Username` / `Demo:Password`       | Demo login credentials                |

## Note on SQL Server 2014

This project's EF Core provider targets modern SQL Server but the
generated SQL for this simple CRUD model (a single table, no advanced
features) works fine against SQL Server 2014. If you point the
connection string at an existing on-prem SQL Server 2014 instance
instead of the Docker container, everything in this guide still
applies — just skip Option B and use Option A.

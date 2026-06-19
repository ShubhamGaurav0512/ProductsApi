# Deployment Procedures (High Level)

## 1. Containerize
The project already includes a multi-stage `Dockerfile` that builds and
publishes a self-contained runtime image:
```bash
docker build -t products-api:latest .
```

## 2. Push to a registry
```bash
docker tag products-api:latest <your-registry>/products-api:latest
docker push <your-registry>/products-api:latest
```
(`<your-registry>` = Docker Hub, Azure Container Registry, AWS ECR, etc.)

## 3. Provision the database
Use a managed SQL Server instance in production (Azure SQL Database,
AWS RDS for SQL Server, etc.) rather than a container, for durability
and backups.

## 4. Configure environment variables on the host platform
Set these as secrets/environment variables (never commit them):
- `ConnectionStrings__DefaultConnection`
- `Jwt__Key`
- `Jwt__Issuer`, `Jwt__Audience`

## 5. Run database migrations
Either let the app apply them automatically on startup (already wired
in `Program.cs`), or run them as a one-off release step:
```bash
dotnet ef database update --connection "<production-connection-string>"
```

## 6. Deploy the container
Examples:
- **Azure App Service (containers):** point the Web App at the pushed
  image; set env vars in Configuration → Application settings.
- **AWS ECS/Fargate:** create a task definition referencing the image;
  inject env vars via the task definition or Secrets Manager.
- **Any VM/Kubernetes:** `docker-compose up -d` or apply a Kubernetes
  Deployment + Service manifest referencing the same image and env vars.

## 7. Verify
- `GET /health` returns `{ "status": "healthy" }`.
- `GET /swagger` loads the OpenAPI docs.
- `POST /api/auth/login` issues a token; a protected `POST /api/products`
  call succeeds with that token.

## 8. Rollback
Keep the previous image tag available; redeploy it if the new release
fails health checks.

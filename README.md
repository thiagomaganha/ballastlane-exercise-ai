# Task Management API

ASP.NET Core 8 REST API for task management with Clean Architecture, CQRS, EF Core + SQL Server, and JWT authentication.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)
- SQL Server (local or Docker)

## Setup

### 1. Configure the connection string

Edit `src/TaskManagement.API/appsettings.json` (or use user-secrets / environment variables):

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=TaskManagement;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### 2. Configure the JWT secret

Replace the placeholder `SecretKey` in `appsettings.json` with a strong secret (≥ 32 characters). In production use an environment variable or secrets manager:

```json
"JwtSettings": {
  "SecretKey": "your-strong-secret-here"
}
```

### 3. Apply EF Core migrations

```bash
dotnet ef migrations add InitialCreate \
  --project src/TaskManagement.Infrastructure \
  --startup-project src/TaskManagement.API

dotnet ef database update \
  --project src/TaskManagement.Infrastructure \
  --startup-project src/TaskManagement.API
```

### 4. Run the API

```bash
dotnet run --project src/TaskManagement.API
```

Swagger UI is available at `https://localhost:{port}/swagger` in Development.

## Running Tests

```bash
# All tests
dotnet test

# Single test project
dotnet test tests/TaskManagement.Application.Tests

# Single test class or method (filter by display name)
dotnet test --filter "FullyQualifiedName~CreateTaskCommandHandlerTests"
```

## Authentication

The API uses JWT Bearer tokens. To call protected endpoints:

1. Generate a token (integrate your own auth endpoint or use a tool like jwt.io with the configured secret).
2. Set the `Authorization: Bearer <token>` header.
3. The `sub` claim (or `nameidentifier`) must be a valid `Guid` matching a `User.Id` in the database.

In Swagger, click **Authorize** and enter `Bearer <your-token>`.

## API Endpoints

| Method | Path | Description |
|--------|------|-------------|
| `GET` | `/api/tasks` | List tasks (filterable, paginated) |
| `GET` | `/api/tasks/{id}` | Get task by id |
| `POST` | `/api/tasks` | Create a task |
| `PUT` | `/api/tasks/{id}` | Update a task |
| `DELETE` | `/api/tasks/{id}` | Soft-delete a task |

### Query parameters for `GET /api/tasks`

| Param | Type | Description |
|-------|------|-------------|
| `status` | enum | `Pending`, `InProgress`, `Done`, `Cancelled` |
| `dueDateFrom` | ISO 8601 | Inclusive start of due date range |
| `dueDateTo` | ISO 8601 | Inclusive end of due date range |
| `page` | int | Page number (default: 1) |
| `pageSize` | int | Items per page, 1–100 (default: 20) |

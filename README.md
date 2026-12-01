# Kanban_AKM
An implementation of a kanban board. We can ban you.

## Docker development setup

Docker Compose runs PostgreSQL and the React/Vite frontend. The ASP.NET Core backend can continue running from Visual Studio or `dotnet run`.

Requirements:

- Docker Desktop
- .NET 10 SDK for running the backend

Node.js and PostgreSQL do not need to be installed locally.

Start PostgreSQL and the frontend from the repository root:

```powershell
docker compose up --build
```

Open the frontend at `http://localhost:5173`. Start the backend separately with the Development environment and the HTTP profile so the frontend proxy can reach it at `http://localhost:5275`:

```powershell
dotnet run --project .\src\Kanban_AKM.Web --launch-profile http
```

The frontend container proxies `/api` requests to the backend through `host.docker.internal`. The PostgreSQL service is available to applications running on the host at:

```text
Host=localhost;Port=5433;Database=kanban;Username=postgres;Password=kanban_dev_password
```

Adminer is available at `http://localhost:8080` for viewing the database through a browser. Use these login values:

| Field | Value |
| --- | --- |
| System | PostgreSQL |
| Server | `postgres` |
| Username | `postgres` |
| Password | `kanban_dev_password` |
| Database | `kanban` |

Use `postgres` as the Adminer server because Adminer runs inside the Docker Compose network.

The Compose file uses a named volume, so stopping the containers does not remove database data:

```powershell
docker compose down
```

To remove the containers and reset the local database completely:

```powershell
docker compose down -v
```

### Applying EF Core migrations

Docker creates the PostgreSQL instance, and the ASP.NET Core application applies the committed EF Core migrations automatically when it starts in the `Development` environment. The backend retries the migration while PostgreSQL finishes starting.

After creating or resetting the database, start the backend normally and the tables will be recreated:

```powershell
dotnet run --project .\src\Kanban_AKM.Web --launch-profile http
```

The migration files are stored under `src/Kanban_AKM.Web/Data/Migrations`. Production startup does not apply migrations automatically.

### Seeding the Development test database

Test data is not inserted automatically when the backend starts. To populate the Development database with the test board and tasks, run the existing seed script from the repository root:

```powershell
.\src\Kanban_AKM.Web\Scripts\Seed-TestData.ps1
```

The script sets `ASPNETCORE_ENVIRONMENT` to `Development`, applies any pending migrations, inserts the test data, and then restores the previous environment value. It is safe to run again because the seeder checks whether the test board already exists.

The default Compose password is intended only for local development. Use environment variables or deployment secrets for shared or production environments.

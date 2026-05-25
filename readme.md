# Api Clean Architecture

A simple .NET API starter based on the clean architecture guide.

## Structure

```text
src/
  Model/      Domain entities, DTOs, and contracts
  Service/    Use cases, validation, and orchestration
  Database/   Persistence implementations
  Api/        HTTP endpoints, Swagger, and dependency injection
tests/
  Service.Tests/
  Api.Tests/
```

## Dependency Rules

- `Model` does not reference `Service`, `Database`, or `Api`.
- `Service` references `Model` only.
- `Database` references `Model` only.
- `Api` references `Model`, `Service`, and `Database` because it is the composition root.

## Run

```powershell
dotnet build
dotnet run --project .\src\Api\Api.csproj
```

Open Swagger UI after the API starts:

```text
/swagger
```

## Sample Endpoints

- `GET /` returns API status.
- `GET /api/customers` returns all customers.
- `GET /api/customers/{id}` returns one customer.
- `POST /api/customers` creates a customer.

Example request body:

```json
{
  "name": "Ada Lovelace",
  "email": "ada@example.com"
}
```

## Notes

The `Database` project currently uses an in-memory repository so the starter can build without external packages. Replace it with EF Core, migrations, and provider configuration when you choose a database.

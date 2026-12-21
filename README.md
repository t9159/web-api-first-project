# Online Store Web API

A REST API for an online store (users, categories, products and orders), written in **.NET 10** with ASP.NET Core.

## Technologies

- **ASP.NET Core (.NET 10)**: Web API controllers and static client files
- **Entity Framework Core + SQL Server**: the ORM for database access (database-first)
- **AutoMapper**: maps entities to DTOs
- **NLog**: infrastructure logging
- **OpenAPI / Swagger UI**: lists and tests the endpoints
- **zxcvbn-core**: checks password strength
- **xUnit + Moq**: unit and integration tests

## Architecture

The API follows the REST architectural style: resources have their own URLs, and are accessed with HTTP methods and standard status codes.

The project is divided into layers:

| Layer | Project | Responsibility |
|---|---|---|
| Application | `WebAPI` | Controllers, middleware, and the static client files in `wwwroot` |
| Services | `Services` | Business logic |
| Repositories | `Repositories` | Database access |
| Entities | `Entities` | Classes that represent the database tables |
| DTOs | `DTOs` | Objects transferred between the client and the server |

Each layer depends only on the layers below it, never on the ones above:

```
WebAPI
  └─> Services
        └─> Repositories
              └─> Entities
                    └─> DTOs
```

A request goes down through the layers: the controller calls a service, the service calls a repository, and the repository accesses the database. The result returns the same way up. As a result, a change in an upper layer does not affect the layers below it.

### Design decisions

- **Dependency Injection:** the layers communicate through interfaces, registered in `Program.cs`. This keeps them loosely coupled and easy to test.
- **DTOs:** prevent circular references and hide fields that should not be exposed, such as a user's password. They are `record`s, which suit immutable data transfer.
- **AutoMapper:** converts between entities and DTOs. The maps are in `WebAPI/Mapping.cs`.
- **Async/await:** used through all the layers for scalability, so threads are free to serve other requests while waiting for the database.

## Middleware

- **Error handling:** catches every unhandled exception, writes it to the log and returns status `500`.
- **Rating:** records each API request (host, method, path, referer, user agent and date) in the `RATING` table, for traffic monitoring.
- **HTTPS:** `UseHttpsRedirection()` is used to encourage HTTPS.

## Logging

Logging uses **NLog**, configured in `WebAPI/nlog.config`. Information and above is written to daily log files, and errors are also sent by email.

## Configuration

Application settings, such as the connection string, are kept in `appsettings.json`, outside the code. Environment-specific values go in `appsettings.{Environment}.json`, for example `appsettings.Development.json`.

## Getting Started

Requirements: the .NET 10 SDK and SQL Server LocalDB, with an existing `StoreDB` database.

1. If your SQL Server is not LocalDB, change the connection string `ConnectionStrings:Home` in `WebAPI/appsettings.json`.
2. Run the project:

   ```bash
   dotnet run --project WebAPI --launch-profile https
   ```

3. Open `https://localhost:7125/Home.html` for the client, or `https://localhost:7125/swagger` for the API.

## Tests

```bash
dotnet test WebAPI.slnx                                   # all tests (requires LocalDB)
dotnet test WebAPI.slnx --filter "Category!=Integration"  # unit tests only
```

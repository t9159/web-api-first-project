# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

Solution file is `WebAPI.slnx` (new XML solution format; requires a recent .NET SDK). All projects target `net10.0`.

```bash
dotnet build WebAPI.slnx                 # build everything
dotnet run --project WebAPI              # run API (http://localhost:5148, https://localhost:7125 with --launch-profile https)
```

- Swagger UI is served in Development at `/swagger`; OpenAPI JSON at `/openapi/v1.json`.
- `WebAPI/WebAPI.http` can be used for ad-hoc requests.
- Static frontend lives in `WebAPI/wwwroot` (`Home.html`, `Login.html`) and calls the API via relative `fetch('api/...')`.
- Tests (xUnit), all in the solution. Run with `dotnet test WebAPI.slnx`; unit tests only: `dotnet test WebAPI.slnx --filter Category!=Integration`. No linter configured.
  - `Tests/Repositories.Tests`: repository unit tests (Moq + Moq.EntityFrameworkCore 10.x, `ReturnsDbSet`) and integration tests; shared sample data in `TestData`.
  - `Tests/Services.Tests`: service unit tests (mocked repositories; `StrongPasswordService` uses real zxcvbn).
  - `Tests/WebAPI.Tests`: `Mapping` + controller unit tests (mocked services, real `Mapping` profile) and API integration tests.
  - Naming: one class per tested class, `<Class>UnitTest` / `<Class>IntegrationTest` / `<Controller>ApiIntegrationTest`; integration classes have `[Trait("Category", "Integration")]` and need LocalDB.
  - Repository integration tests: `DatabaseFixture` (`IClassFixture`) creates `StoreDB_Test_<guid>` from the EF model per test class and deletes it after; each test rolls back its transaction.
  - API integration tests: `ApiFactory` (`WebApplicationFactory<Program>`) uses its own `StoreDB_ApiTest_<guid>` per class (deleted after), removes NLog providers, and throws if the app isn't pointed at the test DB.
  - zxcvbn's `Result.Score` is read-only, so tests use the real `StrongPasswordService` instead of faking a score.
  - Some tests intentionally fail until the code is fixed: `ProductRepository` filter + paging, `Mapping` `Ignore()` for unmapped entity members, empty password in `StrongPasswordController`.

## Database

- SQL Server LocalDB, database `StoreDB`, connection string `ConnectionStrings:Home` in `WebAPI/appsettings.json`.
- Database-first: `Repositories/StoreDBContext.cs` and the classes in `Entities/` were scaffolded with **EF Core Power Tools** (config in `Repositories/efpt.config.json`, fluent API only). There are no EF migrations — schema changes are made in the database and then re-scaffolded / hand-edited. Note that `StoreDBContext` and the entities are `partial` and contain column-name mappings (e.g. `Category_name`, `Order_Items`, `User_Id`) that must match the DB.
- `FK_Orders_Users` was added to `StoreDBContext` by hand (no navigation properties); keep it when re-scaffolding — integration tests build their DB from the model, so a missing FK there goes unnoticed.
- `StoreDBContext` is registered with **Transient** lifetime (as are all repositories/services).

## Database MCP (Data API builder)

- MCP server `storedb` (`.mcp.json`) runs DAB on `dab-config.json`. Install: `dotnet tool install -g Microsoft.DataApiBuilder`.
- All 5 tables are **read-only**; `User.Password` is hidden.
- Connection string is in `.env` (`STOREDB_CONNECTION_STRING`, git-ignored).
- Results use DB column names (`Category_name`, `Total_Sum`).
- Restart Claude Code after config or schema changes.

## Architecture

Layered N-tier, one project per layer:

```
WebAPI (controllers, AutoMapper profile, Program.cs)
  └─> Services  (business logic; I*Service + impl)
        └─> Repositories (EF Core data access; I*Repository + impl, StoreDBContext)
              └─> Entities (EF entity classes)
DTOs (C# records used as API contracts) — referenced by WebAPI and Entities
```

- **Controllers never expose entities.** They accept/return DTOs (`DTOs/*.cs`, positional `record`s, often split into `*RequestDTO` / `*ResponseDTO`) and convert with AutoMapper.
- **Status codes:** a missing resource returns `404 NotFound` (`Users`, `Orders`, `Products` `Get`); a failed `Users/Login` returns `204 NoContent` (kept on purpose).
- **Mapping:** all AutoMapper maps are in `WebAPI/Mapping.cs`. Because DTOs are positional records, flattened fields are mapped with `ForCtorParam(...)` (e.g. `ProductDTO.CategoryName` from `Product.Category.CategoryName`). Adding a DTO field that doesn't match an entity property requires a `ForCtorParam` entry here.
- **Services** are currently thin pass-throughs to repositories; place business rules here rather than in controllers/repositories.
- **DI registration:** every new service/repository pair must be registered manually in `WebAPI/Program.cs` (`AddTransient<IFoo, Foo>()`).
- **Password strength:** `StrongPasswordService` wraps `zxcvbn-core`. `UsersController` compares the zxcvbn score against `StrongPasswordScore:Developer` (or `:User`) in `appsettings.json` when registering/updating users.
- **Logging:** NLog (`WebAPI/nlog.config`) — Info+ to daily files under `logger/` (absolute path `D:\API\WebAPI\logger`), Error+ also emailed via the MailKit target. Inject `ILogger<T>` as usual.

## Code Style

Clean-code rules for C# files are in `.claude/rules/clean-code.md`.

Keep this file up to date after every change: see `.claude/rules/update-claude-md.md`.

## Permissions

- `.claude/settings.json` sets Claude's permissions: **allow** build/run, read-only git and MCP reads; **ask** before commits, pushes, package changes, `sqlcmd` and edits to config files; **deny** reading or editing `.env`, editing log files (`/Logging/**`) and destructive commands (`rm -rf`, force push, `git reset --hard`).

## Skills

- **`/new-endpoint`**: use for every new endpoint. Plans the DTO with the user first, then builds the full chain with AutoMapper, transient DI, async/await and REST rules.
- **`/xunit`**: xUnit best practices for unit tests (`Tests/<Project>.Tests` project, AAA pattern, `MethodName_Scenario_ExpectedBehavior` names, Moq for mocks, `dotnet test`). Follow the test conventions in **Commands** above.

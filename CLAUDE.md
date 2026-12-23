# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

A REST API for an online store: users, categories, products and orders. Built with ASP.NET Core (.NET 10), EF Core and SQL Server, with a small static frontend.

## Commands

The solution file is `WebAPI.slnx`. All projects target `net10.0`. No linter is configured.

```bash
dotnet build WebAPI.slnx
dotnet run --project WebAPI                                  # http://localhost:5148, Swagger UI at /swagger

dotnet test WebAPI.slnx                                      # all tests; integration tests need SQL Server LocalDB
dotnet test WebAPI.slnx --filter "Category!=Integration"     # unit tests only
dotnet test Tests/Repositories.Tests --filter "FullyQualifiedName~UserRepositoryUnitTest"   # one class (append .MethodName for one test)
```

## Architecture

Layered N-tier, one project per layer:

```
WebAPI (controllers, AutoMapper profile, Program.cs, static frontend in wwwroot)
  └─> Services (business logic)
        └─> Repositories (EF Core data access, StoreDBContext)
              └─> Entities (EF entity classes)
DTOs (API contracts), referenced by WebAPI and Entities
```

- **DTOs:** controllers accept and return DTOs (positional `record`s), never entities.
- **Mapping:** all AutoMapper maps are in `WebAPI/Mapping.cs`. A DTO field with no matching entity property needs a `ForCtorParam` entry, e.g. `ProductDTO.CategoryName`.
- **DI:** register every new service/repository pair by hand in `WebAPI/Program.cs`. Everything is transient, including `StoreDBContext`.
- **Services** are mostly thin pass-throughs; put new business rules there.
- **Async:** all database calls use `async`/`await` through every layer (controller → service → repository), with EF Core's async methods (e.g. `ToListAsync`). Never block with `.Result` or `.Wait()`.
- **Status codes:** a missing resource returns `404`.
- **Logging:** NLog (`WebAPI/nlog.config`). Info+ goes to daily files under logger/, Error+ is also emailed.

## Database

- **Connection:** SQL Server LocalDB, database `StoreDB`; connection string `ConnectionStrings:Home` in `WebAPI/appsettings.json`.
- **Database-first (no EF migrations):** `StoreDBContext` and `Entities/` are scaffolded with EF Core Power Tools (Fluent API, underscored column names). Edit the schema in the DB, then re-scaffold or update by hand.
- **Manual FK:** keep `FK_Orders_Users` in `StoreDBContext` when re-scaffolding—integration tests build their DB from the model, so a missing FK goes unnoticed there.

## Tests

- xUnit + Moq; integration test classes require `[Trait("Category", "Integration")]` and SQL Server LocalDB (they create/delete temporary GUID-named DBs, never `StoreDB`).
- **Naming:** classes are `<Class>UnitTest`, `<Class>IntegrationTest` or `<Controller>ApiIntegrationTest`; methods are `MethodName_Scenario_ExpectedBehavior`.
- Keep `Moq.EntityFrameworkCore` on 10.x (11.x requires net11).
- **Known failing tests (do not fix unless asked):**
  - `ProductRepositoryIntegrationTest` (4): category filter overrides other filters; paging params ignored.
  - `MappingUnitTest.Configuration_AllMaps_IsValid`: unmapped entity members.
  - `StrongPasswordApiIntegrationTest.Post_EmptyPassword_ReturnsBadRequest`: returns 500.

## Rules, Skills and MCP

**Rules** (`.claude/rules/`)
- `clean-code.md`: code style and layering rules for all C# files.
- `update-claude-md.md`: when and how to update this file (important project-level changes only).

**Skills** (`.claude/skills/`)
- `/new-endpoint`: use for every new API endpoint. Plans the DTO with the user first, then builds the full chain from controller to repository.
- `/xunit`: use when writing tests. If it conflicts with **Tests** above, follow **Tests**.

**Hooks** (`.claude/hooks/`, registered in `.claude/settings.json`)
- `ask-before-test-edit.sh`: PreToolUse hook; editing any file under `Tests/` (or `*Test.cs`/`*Tests.cs`), or a Bash command that changes one, prompts the user first. Running or reading tests does not.

**MCP servers** (`.mcp.json`)
- `storedb`: read-only access to the `StoreDB` tables, for checking data and schema. Runs on Data API builder (`dab-config.json`) and needs the `dab` tool and `STOREDB_CONNECTION_STRING` in `.env`. Restart Claude Code after config or schema changes.

---
paths:
  - "**/*.cs"
---

# Clean, Organized Code

Follow these rules for all new and modified C# code. When editing an existing file, bring the code you touch in line with them, but don't reformat untouched code in the same change.

## Layering
- Each layer does only its own job: controllers handle HTTP (validation, status codes, mapping DTO ↔ entity); services hold business rules; repositories only query and save through `StoreDBContext`.
- No EF / `DbContext` usage outside `Repositories`. No `IConfiguration` or HTTP concerns inside repositories.
- Controllers depend on service interfaces only, never on repositories or concrete classes.
- Every repository and service has a matching interface in the same project.

## Naming
- Use one plural/singular form per feature across the whole chain: `ProductsController` → `IProductsService` / `ProductsService` → `IProductsRepository` / `ProductsRepository`.
- PascalCase for types, methods and properties; `_camelCase` for private fields; camelCase for locals and parameters.
- Name methods for what they do (`GetUserById`, `GetUserByCredentials`) rather than overloading on parameter type.
- DTOs are positional `record`s named `<Entity>RequestDTO` / `<Entity>ResponseDTO`, or `<Entity>DTO` when one shape serves both.

## Class Structure
- Member order: private fields → constructor → public methods → private helpers.
- Injected dependencies are `private readonly` fields, assigned once in the constructor.
- One public type per file; the file name matches the type name (DTO records of the same entity may share a file).
- Remove unused `using` directives, commented-out code and template comments.

## Methods
- Keep methods short and single-purpose.
- Return early on invalid input instead of wrapping the main logic in a large `if` / `else`.
- No magic numbers or repeated config keys inline — read configuration once and store it in a well-named field or options class.
- No dead code and no queries whose results are unused.
- Use `async` / `await` all the way; never `.Result` or `.Wait()`.
- Return the correct HTTP result: `NotFound()` for a missing resource, `BadRequest()` for invalid input, `CreatedAtAction(...)` after creating.

## Formatting
- 4-space indentation and Allman braces (opening brace on its own line).
- One blank line between members; no consecutive blank lines; no trailing whitespace.
- Spaces around operators and after commas: `class Foo : IFoo`, `a != null ? a : b`.
- Log messages use clear English and structured placeholders: `_logger.LogInformation("User {Email} logged in", email)`, not string interpolation.

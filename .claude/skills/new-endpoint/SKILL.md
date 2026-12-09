---
name: new-endpoint
description: Add a new API endpoint to this WebAPI project (controller action + service + repository + DTO + AutoMapper map + DI registration). Use when asked to create, add or build a new endpoint, route, API action or controller. Always stops to plan the DTO with the user before writing code.
---

# Create a new endpoint

Paths are relative to the repo root (`d:\API\WebAPI`). Follow `.claude/rules/clean-code.md` for every file you touch.

## 1. Understand the request

Find out (ask only for what the request doesn't already say):
- Which feature/entity (e.g. `Products`, `Orders`).
- HTTP verb and route (e.g. `GET api/Products/{id}`).
- What it does: input, output, business rules, error cases (404 / 400 / 201).

Then read the existing chain for that feature, if there is one:
- `Entities/<Entity>.cs` and its mapping in `Repositories/StoreDBContext.cs` (navigation properties, column names).
- `WebAPI/Controllers/<Feature>Controller.cs`, `Services/I<Feature>Service.cs` + impl, `Repositories/I<Feature>Repository.cs` + impl.
- `DTOs/<Entity>DTO.cs` and the entity's existing maps in `WebAPI/Mapping.cs`.

Reuse existing classes. Add methods to them rather than creating parallel ones.

## 2. STOP: plan the DTO with the user

**Do not write or edit any code before this step is done.**

Present a DTO proposal and wait for the user's explicit approval:

```
Endpoint:  POST api/Orders
Request:   OrderRequestDTO(int UserId, DateTime Date, ICollection<OrderItemRequestDTO> OrderItems)   ← new / existing / changed
Response:  OrderResponseDTO(int Id, int UserId, DateTime Date, decimal TotalSum, ...)                 ← reuse existing
Mapping:   OrderRequestDTO -> Order (plain)
           Order -> OrderResponseDTO (ForCtorParam "X" from src.Nav.Y)   ← only for flattened / renamed fields
Open questions: should TotalSum be computed server-side? expose CategoryId or CategoryName?
```

Cover:
- Whether an existing DTO fits, or a new one is needed (`<Entity>RequestDTO` / `<Entity>ResponseDTO`, or `<Entity>DTO` when one shape serves both).
- Every field: name, type, and where it comes from on the entity.
- Fields left out on purpose (passwords, internal ids, navigation collections that would cycle).
- Fields that don't match an entity property name and so need `ForCtorParam`.

Use `AskUserQuestion` when there are real choices to make. If the user changes the plan, show the revised plan and get approval again. Continue only after a clear "yes".

## 3. Implement (bottom-up)

1. **DTO**: positional `record` in `DTOs/<Entity>DTO.cs` (records of the same entity share the file).
2. **Repository**: add the method to `I<Feature>Repository` and its implementation. EF access only here, through `StoreDBContext`. Use `Include(...)` for any navigation property the DTO maps from.
3. **Service**: add the method to `I<Feature>Service` and its implementation. Business rules go here, not in the controller or repository.
4. **Controller**: inject the **service interface** (never a repository) and `IMapper` as `private readonly` fields. Accept and return DTOs only, never entities. Map with `_mapper.Map<TSource, TDest>(...)`. Return `NotFound()`, `BadRequest()`, `Ok(...)`, or `CreatedAtAction(...)` after a create.
5. **AutoMapper**: add the `CreateMap<...>()` lines to `WebAPI/Mapping.cs`, with `ForCtorParam("Param", opt => opt.MapFrom(src => ...))` for every flattened or renamed field agreed in step 2.
6. **DI**: register every **new** interface/implementation pair in `WebAPI/Program.cs`, always as transient, next to the existing registrations:
   ```csharp
   builder.Services.AddTransient<IFooRepository, FooRepository>();
   builder.Services.AddTransient<IFooService, FooService>();
   ```
   Never use `AddScoped` or `AddSingleton`: `StoreDBContext` is registered as Transient and everything else follows it.

### REST rules (mandatory for every new endpoint)

Every endpoint added with this skill must follow these rules. Check the verb, route and status codes against them in the step 2 plan, and again when writing the controller action. If the user's request breaks a rule (e.g. a verb in the route), point it out and suggest the REST form.

- Routes are plural nouns, never verbs: `api/Products`, `api/Products/{id}`, `api/Users/{id}/Orders`. Not `api/Products/GetById`.
- `GET` only reads → `200`. A collection returns `200` with an empty list, not `404`.
- `POST` creates → `201` via `CreatedAtAction(...)`.
- `PUT {id}` updates → `204 NoContent`. `DELETE {id}` → `204 NoContent`. Both return `404` if the item doesn't exist.
- The id comes from the route, not the body.
- Invalid input → `400`. Duplicate or conflicting data → `409 Conflict`.
- Filtering and search use query strings (`api/Products?categoryId=3`), not new routes.

### async / await

- Anything that reaches the database is `async Task<T>` all the way up: repository (`ToListAsync`, `FirstOrDefaultAsync`, `FindAsync`, `SaveChangesAsync`) → service → controller action.
- Never use `.Result`, `.Wait()`, or `async void`.
- Pure in-memory or CPU work (for example `StrongPasswordService`) stays synchronous. Don't wrap it in `Task.FromResult` or mark it `async` with nothing to await.
- A service method that only forwards to the repository may `return await _repo.X();`, matching the existing services.

## 4. Verify

```bash
dotnet build WebAPI.slnx
```

Fix all errors and any new warnings in the files you touched. To try the endpoint, run `dotnet run --project WebAPI` and call it at `http://localhost:5148/api/...` (or through Swagger at `/swagger`). This needs the LocalDB `StoreDB` database.

## 5. Report

List each file changed and what was added (DTO, repo method, service method, controller action, map, DI lines), plus the final route and verb.

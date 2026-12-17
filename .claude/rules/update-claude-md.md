# Keep CLAUDE.md Up to Date

Update `CLAUDE.md` only when an important, project-level fact is added or changed: something that concerns the project as a whole, not a specific file or piece of logic. If in doubt, ask the user.

## When to update
- A project is added to or removed from the solution.
- The overall architecture or a convention that applies across the project changes.
- The commands to build, run or test the project change.
- The main technology, database or environment setup changes (e.g. .NET version, database server, required tools or environment variables).
- A project-wide tool, MCP server, skill or rule is added or removed.

## When not to update
- A controller, service, repository, DTO, entity, endpoint or test is added, changed or removed.
- Logic, validation, a query, a mapping or a status code changes in a specific place.
- Bug fixes, refactoring, or a routine package addition or version update.
- Anything that is clear from the code itself.

## How to update
- Write short summaries: one line per fact, no long explanations.
- Edit the matching section, or add a new section only if none fits.
- When you update the file, fix or remove project-level lines that are no longer true.
- If you changed `CLAUDE.md`, tell the user in your final message what you changed.

# AGENTS.md

## Cursor Cloud specific instructions

This is a .NET 8 (C#) solution — the **Inventory Management System**, a layered/clean-architecture
console application (`Domain` → `Application` → `Infrastructure` → `ConsoleApp`). It is an early-stage
scaffold: most classes are stubs and there are no automated tests or backing services (no database,
web server, or external dependencies) yet.

### Toolchain
- The **.NET SDK 8** is preinstalled in the environment (`dotnet --version` → `8.0.128`). The update
  script runs `dotnet restore` to warm NuGet; the projects currently have only `ProjectReference`s
  (no NuGet packages), so restore is effectively a no-op until packages are added.

### Common commands (run from repo root `/workspace`)
- Build: `dotnet build InventoryManagementSystem.sln`
- Run the app: `dotnet run --project src/InventoryManagementSystem.ConsoleApp`
- Tests: `dotnet test` — no test projects exist yet, so this only restores and reports nothing to run.

### Non-obvious notes
- The committed `.sln` references four `.csproj` files. These project files (and a minimal
  `ConsoleApp/Program.cs`) were added during environment setup so the solution actually restores,
  builds, and runs; without them `dotnet build` fails with `MSB3202` (project file not found).
- There is **no `.editorconfig`**, so `dotnet format --verify-no-changes` reports whitespace
  differences against the existing source (the author uses `( name )`-style spacing). Do **not**
  treat `dotnet format` as the project's lint gate and do not reformat existing files — the
  authoritative check is a clean `dotnet build` (0 warnings, 0 errors).
- Projects target `net8.0` with `ImplicitUsings` enabled; existing files (e.g. `Category.cs`) rely on
  implicit `System` usings, so keep `ImplicitUsings` on.

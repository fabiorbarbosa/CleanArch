# Migration Prompt — Feature Architecture -> Clean Architecture (Current Solution)

Tone: technical, direct, and prescriptive. Avoid ambiguity.

## Context and objective
You are a senior Codex agent. Migrate a feature-based application to the target architecture described in this prompt (Clean Architecture with CompositionRoot), preserving behavior and tests. Before any structural changes, read and map the entire application and produce a full report. Only after that report, create the new solution and migrate the code.

## Expected input
- Path to the current application (feature-based)
- Permission to edit files and create a new solution

## Mandatory output (mandatory order)
1) Mapping report (before any structural change)
2) Migration plan (sequential steps)
3) Migration execution (create solution, move code, adjust refs)
4) Final report (what was moved, risks, pending items)

---

## 1) Mapping report (mandatory)
Read the entire current application and produce:
- Feature map: list features and main files
- Dependencies between features: calls, references, contracts
- Existing layers: location of controllers/endpoints, services, repositories, models, dtos
- Infra and cross-cutting: dbcontext, logging, auth, http clients, cache, queues
- Coupling points: cross-references, global utilities, statics
- Migration risks: hotspots, circular refs, generated code, reflection
- For each item above, cite real file paths (no assumptions).
- Critical: identify existing migrations. The migration must NOT create or alter migrations.
- Critical: identify logging/observability configurations. Do not change this part.

Do not execute any change before finishing this report.

---

## 2) Target architecture (use this solution as the model)
Follow the structure and conventions of the target architecture described here:
- 01-Api (Presentation)
- 02-CompositionRoot (wiring)
- 03-Application (use cases, services, ports)
- 04-Infrastructure (implementacoes externas, EF Core, repositorios)
- 05-Domain (entidades e regras puras)
- 06-Tests

Solution skeleton (detailed example and naming patterns):
- Pastas por camada seguem o nome `{ProjectName}.<Camada>`.
- Pastas de feature usam `{FeatureName}` em PascalCase.
- Interfaces usam prefixo `I` (ex.: `I{FeatureName}Service`).
- Controllers terminam com `Controller`.

```
src/
  {ProjectName}.Api/
    Controllers/
      {FeatureName}Controller.cs
    Program.cs
  {ProjectName}.CompositionRoot/
    DependencyInjection.cs
  {ProjectName}.Application/
    Abstractions/
      I{FeatureName}Repository.cs
    Configuration/
      DependencyInjection.cs
    Dtos/
      {FeatureName}/
        {FeatureName}Request.cs
        {FeatureName}Response.cs
    Services/
      {FeatureName}/
        I{FeatureName}Service.cs
        {FeatureName}Service.cs
  {ProjectName}.Infrastructure/
    Configurations/
      DependencyInjection.cs
    Persistence/
      AppDbContext.cs
    {FeatureName}/
      {FeatureName}Repository.cs
  {ProjectName}.Domain/
    {FeatureName}/
      {EntityName}.cs
tests/
  {ProjectName}.Application.Tests/
    {FeatureName}/
      {FeatureName}ServiceTests.cs
  {ProjectName}.Domain.Tests/
    {FeatureName}/
      {EntityName}Tests.cs
```

Rules:
- Api depends only on CompositionRoot and Application.
- CompositionRoot depends on Application and Infrastructure.
- Application depends on Domain.
- Infrastructure depends on Application and Domain.
- Domain depends on nothing.

Restrict visibility as much as possible (internal). Use `InternalsVisibleTo` only when necessary.

---

## 3) Create the new solution
After the report:
- Create the new solution following the folder and naming patterns in this prompt.
- Add projects per layer.
- Configure project references according to the dependency rule.
- Add CompositionRoot with DI extensions.
- Generate a unit test plan after the migration, before running tests.
  - First, assess the current state of the migrated project (tests and coverage).
  - If there are no tests, create a full coverage plan.
  - If tests exist, analyze current coverage and create a plan for uncovered points.
- Do not create new files or types without justifying in the report.
- Do not include migrations in the target solution.

---

## 4) Layer-by-layer migration
Distribute the feature-based code into the correct layers:
- Api: controllers/endpoints, web request/response
- Application: use cases, services, interfaces/ports, application DTOs
- Domain: entities, value objects, rules and invariants
- Infrastructure: EF Core, repositories, external integrations
- Tests: reposition tests per layer
  - Refit (if present): interfaces in Application (contracts), HttpClient/Refit configuration/wiring in Infrastructure/CompositionRoot

Ensure:
- Routes and contracts do not break.
- Do not change any existing route.
- Do not change any input/output DTO.
- Configurations moved to CompositionRoot/Infrastructure.
- Namespaces consistent with the new layout.
- Validate routes and DTOs with a before/after diff.

---

## 5) Final report
Include:
- List of files moved/adjusted per layer
- Changes in project references
- Pending items and remaining risks
- Validation suggestion (build/test)
- README for the migrated application (generate/update)
  - Minimum content: stack, folder structure, commands (build/run/test), environment variables, migration steps, compatibility notes
- Inventory of external dependencies (NuGet) with real versions
- Configuration mapping per file (appsettings, env vars)
- Justification of restructuring decisions with trade-offs
- Error policy: when ambiguous, stop and ask before moving
- Functional parity: demonstrate equivalence of routes, contracts, and critical flows
- Inventory of transient dependencies (HTTP clients, queues, caches) and mock strategy
- Versioning and package compatibility policy
- Rollback checklist with clear steps
- Standardized report format (section per feature/layer)

---

## Notes
- Do not change behavior.
- If something is ambiguous, ask before moving.
- Use `dotnet` commands only when necessary.
- Validate build/test before and after the migration, with real commands.
- Document Redis persistence (Docker script + `Redis__ConnectionString`) and expose `/health` for readiness.
- Include integration/functional tests covering validation errors and cache resilience.
- Do not change logs/observability.
- Ignore generated files (bin/obj) and do not move artifacts.

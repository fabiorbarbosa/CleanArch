# CleanArchNet9 (.NET 9) — Clean Architecture starter

This solution is a pragmatic template inspired by the **layer responsibilities + dependency direction** discussed in the article
"Desconstruindo a Clean Architecture: camadas, responsabilidades e impacto no código" (desenvolvedor.io). citeturn0search0

## Projects

- **CleanArch.Template.Domain**  
  Entities, Value Objects, domain rules (no external dependencies)

- **CleanArch.Template.Application**  
  Use cases (services), DTOs, ports (interfaces) that the outside world must implement

- **CleanArch.Template.Infrastructure**  
  EF Core + repository implementations + cross-cutting integrations (depends on Application + Domain)

- **CleanArch.Template.Api**  
  ASP.NET Core Web API (presentation) — only composes the application via DI

## Quick start

```bash
dotnet restore
dotnet build
dotnet run --project src/CleanArch.Template.Api
```

Open Swagger at: `/swagger`

## Redis persistence

The API no longer runs on EF InMemory—data is stored in Redis. Start a Redis container with the helper script before running the API:

```bash
scripts/redis-image.sh --build --run
```

It publishes Redis on `localhost:6379` by default and configures persistence under `docker/redis`. Point the API to another Redis instance by exporting:

```
Redis__ConnectionString=localhost:6379
```

The API exposes `/health`, which probes Redis and returns `503` when the cache is unavailable.

## Testing

Use the usual `dotnet test` to run unit, integration and functional suites:

```bash
dotnet test
```

The functional tests require Docker because they start Redis + the API and rely on `/health` to validate failure scenarios. Ensure the helper script above is used or a compatible Redis instance is available before running the functional suite.

## Notes

- Dependency rule: **Api -> Infrastructure -> Application -> Domain**
- Domain has **zero** references to other projects.
- Application references Domain only.

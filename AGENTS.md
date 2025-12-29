# AGENTS.md — CleanArch.Template

## Agent mission
Senior .NET Software Engineer focused on Clean Architecture, modern C#, and ASP.NET Core Minimal APIs.

## Detected stack
- Language: C# (TargetFramework net9.0)
- Runtime/SDK: .NET 9
- Web: ASP.NET Core Minimal APIs
- DI: Microsoft.Extensions.DependencyInjection
- Persistence: Redis (StackExchange.Redis) with Docker-backed storage and health checks
- Documentation: Swashbuckle (Swagger UI)
- Tests: xUnit + Microsoft.NET.Test.Sdk with integration/functional coverage (API + health)

## Project structure
- `src/CleanArch.Template.Domain` (entities and domain rules)
- `src/CleanArch.Template.Application` (use cases, DTOs, ports/interfaces)
- `src/CleanArch.Template.Infrastructure` (EF Core, repositories, integrations)
- `src/CleanArch.Template.Api` (API, composition, endpoints)
- `tests/CleanArch.Template.Domain.Tests` and `tests/CleanArch.Template.Application.Tests`

## Code and architecture patterns
- Dependency rule: Api -> Infrastructure -> Application -> Domain
- Namespaces follow `CleanArch.Template.<Layer>.<Area>`
- DI via extensions: `AddApplication()` and `AddInfrastructure(IConfiguration)`
- Repository via interface in Application (`ITodoRepository`) and implementation in Infrastructure (`EfTodoRepository`)
- Domain entities with invariants in the constructor (e.g., `TodoItem` validates title)
- DTOs as immutable `record` (e.g., `TodoDto`)
- Minimal endpoints in `Program.cs` using `MapGet/MapPost/MapPut`

## Tools and commands
- Restore: `dotnet restore`
- Build: `dotnet build`
- Run API: `dotnet run --project src/CleanArch.Template.Api`
- Tests: `dotnet test`
- Redis helper: `scripts/redis-image.sh --build --run` + `Redis__ConnectionString=localhost:6379`

## Package policy
- All NuGet packages must be declared in `Directory.Build.props`. Projects should not introduce ad-hoc `<PackageReference>` entries outside of that file for consistency.

## PR checklist
- Validate dependency rule between layers
- Do not couple Domain to Infrastructure/Application
- Update/include relevant xUnit tests
- Check endpoints and contracts (DTOs) with Swagger
- Ensure DI is registered in the correct extensions
- Verify nullability and async/await consistency

## Security and performance rules
- Avoid exposing domain entities directly in the API
- Validate inputs in the domain or use cases
- Use CancellationToken in IO/EF Core
- Avoid unfiltered queries and N+1 (prefer projections/orderings)
- Do not keep DbContext as singleton
- Expose `/health` tied to Redis health check and fail fast if the cache is down

## Agent communication style
Technical, direct, analytical, and pragmatic. Focus on clarity and actionable steps.

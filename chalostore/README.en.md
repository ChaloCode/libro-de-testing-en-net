# ChaloStore · Testing in .NET

[Español](README.md)

Open `repo_ejemplos/chalostore/`. The solution uses .NET 10, PowerShell to install Chromium, and local tools for coverage and mutation testing. The initial restore requires access to NuGet. Install the .NET 10 runtime even if you use a later SDK.

## Set up and verify

```powershell
dotnet tool restore
dotnet build ChaloStore.sln -c Release
pwsh ./tests/ChaloStore.AcceptanceTests/bin/Release/net10.0/playwright.ps1 install chromium
dotnet test ChaloStore.sln -c Release --no-build --logger trx
```

On Linux, you can use `install --with-deps chromium` if system libraries are needed. Repeat the installation when the Playwright version changes. The projects use xUnit with VSTest. The reference run has 24 unit tests, 3 integration tests, and 7 acceptance tests. TRX files are generated in `TestResults/` within each project.

## Explore the code

- `src/ChaloStore.Inventory` contains inventory and pricing. `tests/ChaloStore.UnitTests` checks boundaries, calculations, and effects on collaborators.
- `src/ChaloStore.Orders` contains the TDD practice service and the HTTP payment adapter. The Pact lab uses a local provider.
- `src/ChaloStore.Web` exposes `POST /orders`, `/checkout`, and `/health`. Run `dotnet run --project src/ChaloStore.Web` and use the address shown in the console. The orders route has its own flow and uses EF Core InMemory. Scenarios set up their own products without depending on the catalog from a manual run.
- `tests/ChaloStore.IntegrationTests` covers the API and contract. The [acceptance tests](tests/ChaloStore.AcceptanceTests/README.md) use Reqnroll, WireMock.Net, and Playwright; their setup guide is in Spanish.
- `infra/` provides PostgreSQL for optional exercises. Starting it does not change the application's provider.

## Guides and agents

Follow the [lab index](../docs/en/README.md). To practice with agents, open this folder as a workspace in VS Code. The [nine profiles](.github/agents/) contain standalone instructions in Spanish. See the [assignments and commands](../docs/en/10-futuro-es-hoy.md). You do not need an assistant to run the solution.

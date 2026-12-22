# 4. Testing pyramid

Compare a pricing rule with order persistence.

[Chapter](../../../capitulos/en/02-contenido/04-piramide-de-testing.md) · [PricingServiceTests.cs](../../chalostore/tests/ChaloStore.UnitTests/PricingServiceTests.cs) · [OrderEndpointTests.cs](../../chalostore/tests/ChaloStore.IntegrationTests/OrderEndpointTests.cs)

## Run

From the [solution folder](../../chalostore/README.en.md), after setting up the dependencies, run:

```powershell
dotnet test tests/ChaloStore.UnitTests -c Release --filter "FullyQualifiedName~PricingServiceTests"
```

## What to check

The free-shipping theory distinguishes the amount threshold from the VIP prefix. The API verifies an effect that depends on several components.

## Exercise

Decide which test would detect a disabled purchase button. Explain why the other levels could remain green.

## Compare durations

From the ChaloStore folder, run the projects separately and compare the durations of a second run after building. Distinguish startup time from the time taken by each case.

```bash
dotnet build ChaloStore.sln
dotnet test tests/ChaloStore.UnitTests --no-build
dotnet test tests/ChaloStore.IntegrationTests --no-build
dotnet test tests/ChaloStore.AcceptanceTests --no-build --filter "Category!=ui"
```

The last command deliberately excludes the browser. Also run the UI scenario before publishing a form change. The [acceptance guide](03-pruebas-de-aceptacion.md) links to the Chromium setup steps.

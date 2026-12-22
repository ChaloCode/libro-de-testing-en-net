# 2. Integration testing

Submit two consecutive orders with only one item in stock.

[Chapter](../../../capitulos/en/02-contenido/02-pruebas-de-integracion.md) · [OrderEndpointTests.cs](../../chalostore/tests/ChaloStore.IntegrationTests/OrderEndpointTests.cs) · [Program.cs](../../chalostore/src/ChaloStore.Web/Program.cs)

## Run

From the [solution folder](../../chalostore/README.en.md), after setting up the dependencies, run:

```powershell
dotnet test tests/ChaloStore.IntegrationTests -c Release --filter "FullyQualifiedName~OrderEndpointTests"
```

## What to check

The first request returns 200 and the second 400. Query the database from another scope and count the saved orders.

## Exercise

Explain why this case does not demonstrate mutual exclusion between two concurrent requests.

## Setup and isolation

The factory, seed data, and cleanup are in OrderEndpointTests.cs. If the case fails, check the initial stock, the order of the calls, and the saved order.

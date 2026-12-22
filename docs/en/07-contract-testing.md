# 7. Contract testing

Generate a pact using the HTTP adapter and verify it against a local provider.

[Chapter](../../../capitulos/en/02-contenido/07-contract-testing.md) · [PaymentContractTests.cs](../../chalostore/tests/ChaloStore.IntegrationTests/PaymentContractTests.cs) · [HttpPaymentGateway.cs](../../chalostore/src/ChaloStore.Orders/HttpPaymentGateway.cs)

## Run

From the [solution folder](../../chalostore/README.en.md), after setting up the dependencies, run:

```powershell
dotnet test tests/ChaloStore.IntegrationTests -c Release --filter "FullyQualifiedName~PaymentContractTests"
```

## What to check

PactNet validates `POST /payments` and the JSON with `productId` and `customerEmail`. The file is deleted afterward.

## Exercise

In a copy, change only the provider route and identify the phase that fails. The lab does not call the real gateway.

## Lab lifecycle

The mock server receives the adapter's request during generation. To verify the file, the test starts a local provider with Kestrel and uses a temporary directory that it cleans up afterward.

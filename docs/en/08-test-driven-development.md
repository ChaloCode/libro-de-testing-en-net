# 8. Test-driven development

Check that the service stops checkout when inventory is out of stock.

[Chapter](../../../capitulos/en/02-contenido/08-test-driven-development.md) · [CheckoutServiceTests.cs](../../chalostore/tests/ChaloStore.UnitTests/CheckoutServiceTests.cs) · [CheckoutService.cs](../../chalostore/src/ChaloStore.Orders/CheckoutService.cs)

## Run

From the [solution folder](../../chalostore/README.en.md), after setting up the dependencies, run:

```powershell
dotnet test tests/ChaloStore.UnitTests -c Release --filter "FullyQualifiedName~CheckoutServiceTests"
```

## What to check

The exception occurs before the reservation, email, and event publication. This service is a separate exercise from the HTTP route.

## Exercise

Apply the chapter's second iteration to cover the in-stock case. Check the three interactions and the returned state.

## Prepare the cycle

In a copy, replace the body of ProcessAsync with an exception indicating that implementation is pending. Use the filter above. The chapter's in-stock case is an exercise for that copy.

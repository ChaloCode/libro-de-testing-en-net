# 9. Behavior-driven development

Connect the last-item example to its Reqnroll steps.

[Chapter](../../../capitulos/en/02-contenido/09-behavior-driven-development.md) · [Checkout.feature](../../chalostore/tests/ChaloStore.AcceptanceTests/Features/Checkout.feature) · [CheckoutSteps.cs](../../chalostore/tests/ChaloStore.AcceptanceTests/Steps/CheckoutSteps.cs)

## Run

From the [solution folder](../../chalostore/README.en.md), after setting up the dependencies, run:

```powershell
dotnet test tests/ChaloStore.AcceptanceTests -c Release --filter "Category=lastUnit"
```

## What to check

The filter should select one scenario. Check the order, final stock, and notifications.

## Exercise

Describe the result of a second attempt with the business team. Review which steps can be reused and which condition is missing.

## Diagnose a step

If two bindings match a phrase, remove the ambiguity before adding another step. Edit Checkout.feature and CheckoutSteps.cs. Reqnroll regenerates the binding code when you build.

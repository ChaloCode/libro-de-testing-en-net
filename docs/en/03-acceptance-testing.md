# 3. Acceptance testing

Run the checkout scenarios, including the Chromium form.

[Chapter](../../../capitulos/en/02-contenido/03-pruebas-de-aceptacion.md) · [Checkout.feature](../../chalostore/tests/ChaloStore.AcceptanceTests/Features/Checkout.feature) · [CheckoutSteps.cs](../../chalostore/tests/ChaloStore.AcceptanceTests/Steps/CheckoutSteps.cs)

## Run

From the [solution folder](../../chalostore/README.en.md), after setting up the dependencies, run:

```powershell
dotnet test tests/ChaloStore.AcceptanceTests -c Release
```

## What to check

When payment is rejected, stock remains unchanged and no orders, emails, or events appear. The browser confirms a successful purchase.

## Exercise

Add `--filter "Category=ui"` to isolate the browser scenario. Identify the step that checks the message.

## Server and drivers

See the [Chromium setup and filters](../../chalostore/tests/ChaloStore.AcceptanceTests/README.md) (in Spanish). The acceptance factory starts Kestrel on an available port. [CheckoutApiDriver](../../chalostore/tests/ChaloStore.AcceptanceTests/Support/CheckoutApiDriver.cs) configures WireMock.Net. The simulated provider rejection is 502 and the store response is 503. [CheckoutUiDriver](../../chalostore/tests/ChaloStore.AcceptanceTests/Support/CheckoutUiDriver.cs) opens the form and waits for the message.

## Run in CI

```powershell
dotnet build ChaloStore.sln -c Release
$tests = "tests/ChaloStore.AcceptanceTests"
pwsh "$tests/bin/Release/net10.0/playwright.ps1" install chromium
dotnet test ChaloStore.sln -c Release --no-build --logger trx
```

Publish the TRX files even if a test fails. On Linux, consult the README if browser libraries are missing.

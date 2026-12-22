# 3. Pruebas de aceptación

Ejecuta los escenarios de la compra, incluido el formulario de Chromium.

[Capítulo](../../../capitulos/es/02-contenido/03-pruebas-de-aceptacion.md) · [Checkout.feature](../../chalostore/tests/ChaloStore.AcceptanceTests/Features/Checkout.feature) · [CheckoutSteps.cs](../../chalostore/tests/ChaloStore.AcceptanceTests/Steps/CheckoutSteps.cs)

## Ejecutar

Desde [la carpeta de la solución](../../chalostore/README.md), con las dependencias preparadas, ejecuta lo siguiente.

```powershell
dotnet test tests/ChaloStore.AcceptanceTests -c Release
```

## Qué comprobar

Al rechazar el pago se conserva el stock y no aparecen pedidos, correos ni eventos. El navegador confirma la compra válida.

## Ejercicio

Añade `--filter "Category=ui"` para aislar el navegador. Identifica el paso que comprueba el mensaje.

## Servidor y controladores

Consulta la [preparación de Chromium y los filtros](../../chalostore/tests/ChaloStore.AcceptanceTests/README.md). La fábrica de aceptación inicia Kestrel en un puerto libre. [CheckoutApiDriver](../../chalostore/tests/ChaloStore.AcceptanceTests/Support/CheckoutApiDriver.cs) configura WireMock.Net. El rechazo simulado del proveedor es 502 y la respuesta de la tienda es 503. [CheckoutUiDriver](../../chalostore/tests/ChaloStore.AcceptanceTests/Support/CheckoutUiDriver.cs) abre el formulario y espera el mensaje.

## Ejecutar en CI

```powershell
dotnet build ChaloStore.sln -c Release
$tests = "tests/ChaloStore.AcceptanceTests"
pwsh "$tests/bin/Release/net10.0/playwright.ps1" install chromium
dotnet test ChaloStore.sln -c Release --no-build --logger trx
```

Publica los TRX aunque falle una prueba. En Linux, consulta el README si faltan bibliotecas del navegador.

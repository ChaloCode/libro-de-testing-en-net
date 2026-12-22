# Aceptación de ChaloStore

Desde la [carpeta de la solución](../../README.md), compila e instala Chromium antes del primer recorrido. La suite prepara la aplicación y el catálogo de cada escenario. No inicies otro servidor.

```powershell
dotnet build ChaloStore.sln -c Release
pwsh ./tests/ChaloStore.AcceptanceTests/bin/Release/net10.0/playwright.ps1 install chromium
dotnet test tests/ChaloStore.AcceptanceTests -c Release
dotnet test tests/ChaloStore.AcceptanceTests -c Release --filter "Category=lastUnit"
dotnet test tests/ChaloStore.AcceptanceTests -c Release --filter "Category=ui"
```

Escribe escenarios en [Checkout.feature](Features/Checkout.feature). Busca los enlaces de Reqnroll en `Steps/` y los controladores de API y navegador en `Support/`. El código derivado del archivo Gherkin se genera bajo `obj/` durante la compilación.

El caso `@ui` visita `/checkout` con Chromium. Si falta el ejecutable, repite la instalación con el script de la configuración que acabas de compilar. El caso `@lastUnit` comprueba la compra por API. Para diagnosticar rechazos, revisa la respuesta del proveedor simulado y los efectos en el pedido, el stock, el correo y el evento.

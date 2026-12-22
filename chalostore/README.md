# ChaloStore · Testing en .NET

[English](README.en.md)

Abre `repo_ejemplos/chalostore/`. La solución usa .NET 10, PowerShell para instalar Chromium y herramientas locales para cobertura y mutación. La primera restauración necesita acceso a NuGet. Instala el entorno de ejecución de .NET 10 también si usas un SDK posterior.

## Preparar y comprobar

```powershell
dotnet tool restore
dotnet build ChaloStore.sln -c Release
pwsh ./tests/ChaloStore.AcceptanceTests/bin/Release/net10.0/playwright.ps1 install chromium
dotnet test ChaloStore.sln -c Release --no-build --logger trx
```

En Linux puedes usar `install --with-deps chromium` si necesitas las bibliotecas del sistema. Repite la instalación cuando cambies la versión de Playwright. Los proyectos usan xUnit con VSTest. El resultado de referencia es de 24 pruebas unitarias, 3 de integración y 7 de aceptación. Los archivos TRX se generan en `TestResults/` dentro de cada proyecto.

## Explorar el código

- `src/ChaloStore.Inventory` contiene inventario y precios. `tests/ChaloStore.UnitTests` comprueba límites, cálculos y efectos sobre los colaboradores.
- `src/ChaloStore.Orders` contiene el servicio de práctica para TDD y el adaptador HTTP de pagos. El laboratorio de Pact usa un proveedor local.
- `src/ChaloStore.Web` expone `POST /orders`, `/checkout` y `/health`. Ejecuta `dotnet run --project src/ChaloStore.Web` y usa la dirección que aparece en consola. La ruta de pedidos tiene su propio flujo y usa EF Core InMemory. Los escenarios preparan sus productos, sin depender del catálogo de una ejecución manual.
- `tests/ChaloStore.IntegrationTests` cubre la API y el contrato. Las [pruebas de aceptación](tests/ChaloStore.AcceptanceTests/README.md) usan Reqnroll, WireMock.Net y Playwright.
- `infra/` ofrece PostgreSQL para prácticas opcionales. Arrancarlo no cambia el proveedor de la aplicación.

## Guías y agentes

Sigue el [índice de laboratorios](../docs/es/README.md). Para practicar con agentes, abre esta carpeta como espacio de trabajo en VS Code. Los [nueve perfiles](.github/agents/) incluyen instrucciones independientes. Consulta los [encargos y comandos](../docs/es/10-futuro-es-hoy.md). No se necesita un asistente para ejecutar la solución.

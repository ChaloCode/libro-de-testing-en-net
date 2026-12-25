<a href="https://a.co/d/09KVTxpT"><img src="img/portada-testing-dotnet.png" alt="Portada del libro Testing en .NET" width="300"></a>

> La segunda edición de **Testing en .NET** ya está disponible, exclusivamente en Amazon, en español e inglés.

No es otro libro de testing lleno de recetas mágicas: es una guía pensada para programadores que quieren tocar código sin miedo.

En estas páginas encontrarás un recorrido práctico, desde los fundamentos hasta técnicas avanzadas de testing en .NET, con ejemplos reales, criterios de diseño, TDD, BDD y automatización aplicada al día a día de equipos de desarrollo. El foco no está en la herramienta, sino en cómo pensar y diseñar pruebas que generen confianza, sean rápidas y se mantengan en el tiempo.

> The second edition of **Testing in .NET** is now available exclusively on Amazon, in Spanish and English.

This is a practical guide for developers who want to change code with confidence. It covers testing fundamentals and advanced .NET techniques, with real-world examples, design principles, TDD, BDD, and automation. The focus is on designing reliable, fast, and maintainable tests.

- [Comprar la segunda edición en español en Amazon](https://a.co/d/09KVTxpT)
- [Buy the second edition in English on Amazon](https://a.co/d/0imTcJX8)

---

## Español

### Laboratorios y documentación

Este repositorio contiene los laboratorios prácticos y el código de ejemplo del libro **Testing en .NET**.

- Consulta el [índice de laboratorios](docs/es/README.md).
- Prepara la solución siguiendo la [guía de ChaloStore](chalostore/README.md).
- Explora los perfiles de agentes y los ejercicios de [IA aplicada a testing](docs/es/10-futuro-es-hoy.md).

### Capítulos

| Capítulo | Laboratorio |
|----------|-------------|
| I | [Pruebas unitarias](docs/es/01-pruebas-unitarias.md) |
| II | [Pruebas de integración](docs/es/02-pruebas-de-integracion.md) |
| III | [Pruebas de aceptación](docs/es/03-pruebas-de-aceptacion.md) |
| IV | [Pirámide de pruebas](docs/es/04-piramide-de-testing.md) |
| V | [Cobertura de código](docs/es/05-code-coverage.md) |
| VI | [Pruebas de mutación](docs/es/06-mutation-testing.md) |
| VII | [Pruebas de contrato](docs/es/07-contract-testing.md) |
| VIII | [Desarrollo guiado por pruebas](docs/es/08-test-driven-development.md) |
| IX | [Desarrollo guiado por comportamiento](docs/es/09-behavior-driven-development.md) |
| X | [Agentes independientes de pruebas](docs/es/10-futuro-es-hoy.md) |

### Requisitos

- **.NET 10 SDK** 10.0.2 o superior.
- PowerShell para instalar el navegador de Playwright.
- Conexión a NuGet durante la restauración inicial.

### Ejecución rápida

```powershell
cd chalostore

dotnet tool restore
dotnet build ChaloStore.sln -c Release
pwsh ./tests/ChaloStore.AcceptanceTests/bin/Release/net10.0/playwright.ps1 install chromium

# Todas las pruebas
dotnet test ChaloStore.sln -c Release --no-build

# Por suite específica
dotnet test tests/ChaloStore.UnitTests -c Release --no-build
dotnet test tests/ChaloStore.IntegrationTests -c Release --no-build
dotnet test tests/ChaloStore.AcceptanceTests -c Release --no-build
```

---

## English

### Labs and documentation

This repository contains the practical labs and sample code for the book **Testing in .NET**.

- View the [lab index](docs/en/README.md).
- Prepare the solution using the [ChaloStore setup guide](chalostore/README.en.md).
- Explore agent profiles and exercises for [AI applied to testing](docs/en/10-futuro-es-hoy.md).

### Chapters

| Chapter | Lab |
|---------|-----|
| I | [Unit testing](docs/en/01-pruebas-unitarias.md) |
| II | [Integration testing](docs/en/02-pruebas-de-integracion.md) |
| III | [Acceptance testing](docs/en/03-pruebas-de-aceptacion.md) |
| IV | [Testing pyramid](docs/en/04-piramide-de-testing.md) |
| V | [Code coverage](docs/en/05-code-coverage.md) |
| VI | [Mutation testing](docs/en/06-mutation-testing.md) |
| VII | [Contract testing](docs/en/07-contract-testing.md) |
| VIII | [Test-driven development](docs/en/08-test-driven-development.md) |
| IX | [Behavior-driven development](docs/en/09-behavior-driven-development.md) |
| X | [Independent testing agents](docs/en/10-futuro-es-hoy.md) |

### Requirements

- **.NET 10 SDK** 10.0.2 or later.
- PowerShell to install the Playwright browser.
- NuGet access during the initial restore.

### Quick start

```powershell
cd chalostore

dotnet tool restore
dotnet build ChaloStore.sln -c Release
pwsh ./tests/ChaloStore.AcceptanceTests/bin/Release/net10.0/playwright.ps1 install chromium

# Run all tests
dotnet test ChaloStore.sln -c Release --no-build

# Run a specific suite
dotnet test tests/ChaloStore.UnitTests -c Release --no-build
dotnet test tests/ChaloStore.IntegrationTests -c Release --no-build
dotnet test tests/ChaloStore.AcceptanceTests -c Release --no-build
```

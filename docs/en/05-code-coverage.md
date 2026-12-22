# 5. Code coverage

Generate a report for all three suites. Use a new results folder for each measurement to avoid mixing runs.

[Chapter](../../../capitulos/en/02-contenido/05-code-coverage.md) · [InventoryServiceTests.cs](../../chalostore/tests/ChaloStore.UnitTests/InventoryServiceTests.cs) · [InventoryService.cs](../../chalostore/src/ChaloStore.Inventory/InventoryService.cs)

## Run

From the [solution folder](../../chalostore/README.en.md), after setting up the dependencies, run:

```powershell
dotnet tool restore
dotnet test ChaloStore.sln -c Release --collect:"XPlat Code Coverage" --results-directory TestResults/medicion
dotnet reportgenerator "-reports:TestResults/medicion/**/coverage.cobertura.xml" "-targetdir:coverage-report" "-reporttypes:Html;TextSummary"
```

## What to check

Open `coverage-report/index.html`. The reference measurement covered 191 of 199 lines and 43 of 48 branches. These are results for this sample.

## Exercise

Find an uncovered branch, add a case with an observable result, and repeat the measurement using the same projects.

## Interpreting the sample

In a reference Release run of all three suites, ReportGenerator showed these values. They may vary if you change the tests, instrumentation, or compiler.

| Measure | Covered elements | Coverage |
|---|---:|---:|
| Lines | 191 of 199 | 95.9% |
| Branches | 43 of 48 | 89.5% |
| Methods | 32 of 33 | 96.9% |

### Other ways to collect coverage

If your editor needs LCOV, request that format from the same collector in another run.

```bash
dotnet test tests/ChaloStore.UnitTests \
  --collect:"XPlat Code Coverage;Format=lcov" \
  --results-directory TestResults/editor
```

Configure the editor extension to locate `coverage.info` under that directory. If it does not appear, check the actual filename in the run attachments and the folder from which you opened the project.

In other repositories you may find `/p:CollectCoverage=true`. That option belongs to `coverlet.msbuild`. Native Microsoft.Testing.Platform integration uses `coverlet.MTP` and its own options. Choose the integration appropriate for your runner and avoid installing two collectors for the same run.

# 6. Mutation testing

Analyze only `PricingService.cs` with the local Stryker.NET configuration.

[Chapter](../../../capitulos/en/02-contenido/06-mutation-testing.md) · [PricingServiceTests.cs](../../chalostore/tests/ChaloStore.UnitTests/PricingServiceTests.cs) · [stryker-config.json](../../chalostore/tests/ChaloStore.UnitTests/stryker-config.json)

## Run

From the [solution folder](../../chalostore/README.en.md), after setting up the dependencies, run:

```powershell
dotnet tool restore
cd tests/ChaloStore.UnitTests
dotnet stryker
cd ../..
```

## What to check

Open the HTML report under `tests/ChaloStore.UnitTests/StrykerOutput/`. The reference suite detected all 17 evaluated mutants.

## Exercise

In a copy, remove the zero-amount case and rerun the analysis. Find the condition that now rejects zero.

## Configuration, results, and automation

### Set up the tool

The solution includes Stryker.NET 5.2.0 in the local manifest. From `repo_ejemplos/chalostore/`, run:

```bash
dotnet tool restore
cd tests/ChaloStore.UnitTests
dotnet test
dotnet stryker
```

Stryker first checks that the original suite passes. If a test already fails, fix the environment or implementation first. Otherwise you cannot attribute failures to mutations.

The `stryker-config.json` file is next to the unit test project.

```json
{
  "stryker-config": {
    "project": "ChaloStore.Inventory.csproj",
    "mutate": [
      "**/PricingService.cs"
    ],
    "reporters": [
      "progress",
      "html",
      "json"
    ],
    "thresholds": {
      "high": 85,
      "low": 70,
      "break": 0
    }
  }
}
```

The unit test project references two libraries. `project` identifies the one to mutate and `mutate` limits the analysis to the pricing class. The `high` and `low` thresholds classify the result. `break` determines the score below which the tool returns a failure to the invoking process. The lab starts with zero to allow exploration.

Run `dotnet stryker` again. The new test passes with the original formula and fails when the mutant rejects the amount. The reference solution already contains the test. To reproduce the first result, work in a copy, temporarily remove that method, and restore it afterward.

| PricingService suite | Killed | Survived | Score |
|---|---:|---:|---:|
| Without the zero-amount test | 16 | 1 | 94.12% |
| With the zero-amount test | 17 | 0 | 100% |

### Automate without losing the signal

In a pull request, you can compare against a Git reference available on the agent using `dotnet stryker --since:origin/main`. Ensure the agent has downloaded the required reference and history. If you changed only tests, also run the full module analysis to evaluate the new assertions.

In a scheduled run, review the scope of `mutate`. Removing the pricing filter expands the measurement to the selected library. Publish reports from the current run alongside the change identifier. To decide whether to stop the workflow, configure `break` and preserve Stryker's exit code. Reading `thresholds.high` as the result would measure the configuration you wrote yourself.

# Testing agents for ChaloStore

Open `repo_ejemplos/chalostore/` in VS Code with Copilot. Choose a profile in a new chat, copy its assignment, review the change, and run the command from that folder. Each link contains the full instructions; the linked profiles are in Spanish. You can copy a profile's body into another assistant. Already solved cases serve as a reference. To practice generation, use a copy without the selected case.

## [Unit tests](../../chalostore/.github/agents/unitarias.agent.md)

> With one item in stock, removing one saves zero once. Removing two returns an error without saving anything.

```bash
dotnet test tests/ChaloStore.UnitTests -c Release --filter "FullyQualifiedName~InventoryServiceTests"
```

Mentally remove the write. If the test still passes, a check is missing.

## [Integration](../../chalostore/.github/agents/integracion.agent.md)

> Set up one item. Submit two consecutive orders. Expect success, then rejection for insufficient stock, one order, and zero stock.

```bash
dotnet test tests/ChaloStore.IntegrationTests -c Release --filter "FullyQualifiedName~OrderEndpointTests"
```

Two successive requests test the sequence. To study a race, you would need concurrent requests and a database representative of production.

## [Acceptance](../../chalostore/.github/agents/aceptacion.agent.md)

> With one item and a rejected payment, check the message, unchanged stock, and absence of an order, email, and event.

```bash
dotnet test tests/ChaloStore.AcceptanceTests -c Release
```

If only the message is checked, an order saved by mistake goes unnoticed.

## [Pyramid](../../chalostore/.github/agents/piramide.agent.md)

> For an ordinary SKU, shipping is free from 100 inclusive. Cover the exact amount and one cent below it.

```bash
dotnet test tests/ChaloStore.UnitTests -c Release --filter "FullyQualifiedName~PricingServiceTests"
```

A form test does not exercise PricingService. Find the call before attributing coverage to it.

## [Coverage](../../chalostore/.github/agents/cobertura.agent.md)

> If FindById does not find the product, verify the error and that the quantity is never updated.

```bash
dotnet test tests/ChaloStore.UnitTests -c Release --filter "FullyQualifiedName~InventoryServiceTests"
```

Measure again using the coverage chapter's procedure. Distinguish the branch executed from the error the assertion would detect.

## [Mutation](../../chalostore/.github/agents/mutacion.agent.md)

> A mutant rejects amounts equal to zero. A discount on zero must return zero without throwing an exception.

```bash
dotnet test tests/ChaloStore.UnitTests -c Release --filter "FullyQualifiedName~PricingServiceTests"
```

Then run Stryker from the unit test project. Find that specific mutant and check which test detects it.

## [Contracts](../../chalostore/.github/agents/contratos.agent.md)

> Check POST /payments with productId and customerEmail, a successful response, and verification of the generated pact.

```bash
dotnet test tests/ChaloStore.IntegrationTests -c Release --filter "FullyQualifiedName~PaymentContractTests"
```

An example provider demonstrates the mechanism. The payments team must also verify its real implementation.

## [TDD](../../chalostore/.github/agents/tdd.agent.md)

> With no stock, ProcessAsync must throw InvalidOperationException without reserving, sending confirmation email, or publishing events.

```bash
dotnet test tests/ChaloStore.UnitTests -c Release --filter "FullyQualifiedName~CheckoutServiceTests"
```

If the code already satisfies the rule, the test will be green. To practice the cycle starting from red, use a copy with the method yet to be implemented.

## [BDD](../../chalostore/.github/agents/bdd.agent.md)

> The last item can be sold. Use @lastUnit and check that the order is recorded, stock is zero, and confirmation and event are sent.

```bash
dotnet test tests/ChaloStore.AcceptanceTests -c Release --filter "Category=lastUnit"
```

Read the scenario with the person who defined the rule. If confirmation must be sent exactly once, check whether the step verifies the count.

## Activate a profile and reproduce the workshop

1. Open the folder containing `ChaloStore.sln` in Visual Studio Code with GitHub Copilot. Set up dependencies and Chromium as described in the README.
2. To create your own agent, save the Unit tests profile, including the `---` delimiters, to `.github/agents/unitarias.agent.md`. It already exists in the book's copy and can be used directly.
3. Open a new chat, choose **Unitarias** in the agent selector, and send only the assignment. To change specialties, open another chat and select another profile. If your editor accepts only text instructions, copy the standalone assignment from the chapter.
4. Review the differences and run the specified command yourself from the ChaloStore root. Check that the expected case was discovered. If it fails, return the test name and error to the same agent, without sensitive data.

Run the unit suite yourself before the change, after changing the comparison in a copy, and after restoring the file. Rebuild if restoration preserves an old timestamp.

```powershell
dotnet build tests/ChaloStore.UnitTests -c Release --no-incremental
dotnet test tests/ChaloStore.UnitTests -c Release --no-build
```

# 1. Unit testing

Distinguish between selling the last available item and removing more items than are available.

[Chapter](../../../capitulos/en/02-contenido/01-pruebas-unitarias.md) · [InventoryServiceTests.cs](../../chalostore/tests/ChaloStore.UnitTests/InventoryServiceTests.cs) · [InventoryService.cs](../../chalostore/src/ChaloStore.Inventory/InventoryService.cs)

## Run

From the [solution folder](../../chalostore/README.en.md), after setting up the dependencies, run:

```powershell
dotnet test tests/ChaloStore.UnitTests -c Release --filter "FullyQualifiedName~InventoryServiceTests"
```

## What to check

Verify that selling the last item requests a write with zero. Attempting to remove too many returns an error without writing.

## Exercise

Test an input that reaches exactly `int.MaxValue` and compare it with one that exceeds it.

## xUnit configuration and reference

### Should I migrate to MTP?

This book uses .NET 10 LTS, xUnit 2, and VSTest. The adapter package has its own version numbering. Updating it does not change the xUnit generation you use.

xUnit v3 has native MTP support. To evaluate a migration, start with one project, compare the number of discovered cases, and check filters, TRX reports, and coverage. A run without errors that discovers only half the suite is not a successful migration.

See the guides to [xUnit and MTP](https://xunit.net/docs/getting-started/v3/microsoft-testing-platform) and [running tests with .NET](https://learn.microsoft.com/dotnet/core/testing/unit-testing-with-dotnet-test).

## Set up the project

From `repo_ejemplos/chalostore/`, run these commands. The first checks available SDKs; the second restores and builds the solution projects.

```bash
dotnet --list-sdks
dotnet build ChaloStore.sln
dotnet test tests/ChaloStore.UnitTests
```

This is the repository's `ChaloStore.UnitTests.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <IsTestProject>true</IsTestProject>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <CopyLocalLockFileAssemblies>true</CopyLocalLockFileAssemblies>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="coverlet.collector" Version="10.1.1" PrivateAssets="all" />
    <PackageReference Include="xunit" Version="2.9.3" />
    <PackageReference Include="xunit.runner.visualstudio" Version="4.0.2">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    </PackageReference>
    <PackageReference Include="FluentAssertions" Version="8.12.0" />
    <PackageReference Include="NSubstitute" Version="6.2.0" />
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="18.13.0" />
  </ItemGroup>
  <ItemGroup>
    <ProjectReference Include="../../src/ChaloStore.Inventory/ChaloStore.Inventory.csproj" />
    <ProjectReference Include="../../src/ChaloStore.Orders/ChaloStore.Orders.csproj" />
  </ItemGroup>
</Project>
```

Project references connect the tests to inventory and orders. NSubstitute creates test doubles and FluentAssertions makes results easier to read. Coverlet collects coverage when requested. Execution and measurement dependencies stay in the test project.

## Run the tests

To run your suite:

```bash
dotnet test
```

The SDK discovers tests in the selected projects. From the solution folder, you can limit the run to one method.

```bash
dotnet test tests/ChaloStore.UnitTests --filter "FullyQualifiedName~UpdateStock_ShouldReserveQuantity"
```

### Create a separate project

To experiment outside the repository, open an empty directory and run `dotnet new xunit -n Laboratorio --framework net10.0`. Review the packages created by your SDK template before copying snippets. In the lab you can start with a simple class and the assertions included in xUnit.

## xUnit attribute comparison

| Attribute | Description | Common use |
|---|---|---|
| `[Fact]` | Defines a test method without parameters. | Simple unit tests. |
| `[Theory]` | Defines a parameterized test run with different input data. | Multiple cases using variable data. |
| `[InlineData]` | Supplies data to a `[Theory]`. | Define inputs for parameterized tests. |
| `[ClassData]` | Supplies data from a class implementing `IEnumerable<object[]>`. | Complex data sets. |
| `[MemberData]` | Obtains data from a member that returns a data set. | Share test data within or between classes. |
| `[Collection]` | Groups tests to share a context or run sequentially. | Shared context or no parallelism. |
| `[CollectionDefinition]` | Declares a collection. | Configure a shared context. |
| `IClassFixture<T>` | Shares a resource within one class. | Reuse an expensive connection. |
| `ICollectionFixture<T>` | Shares a resource across classes. | Prepare a common environment. |
| `[Trait]` | Assigns metadata. | Filter by category. |
| `Skip` | Property of `Fact` or `Theory`. | Skip a case and explain why. |

## Key attributes in more detail

**`[Fact]`:** Runs a test without input parameters. It is useful for validating one behavior.

**`[Theory]`:** Runs the same test method several times with different data, allowing the same logic to be validated under different scenarios.

**`[InlineData]`:** Used with `[Theory]` to supply multiple data sets in the test method, avoiding duplication of tests that differ only in their inputs.

**Fixtures:** Implement `IClassFixture<T>` or `ICollectionFixture<T>` to share expensive setup. Keep the data modified by each case isolated.

**`[Trait]`:** Labels tests with custom categories or tags, making it possible to filter a particular group, such as integration or fast unit tests.

## xUnit examples

The following example retains the Spanish identifiers and messages used in the original:

```csharp
using System;
using Xunit;
public class Calculadora
{
    public int Sumar(int a, int b) => a + b;
    public int Dividir(int a, int b) => b == 0 ? throw new DivideByZeroException() : a / b;
}

// Example using [Fact]
public class CalculadoraFactTests
{
    [Fact]
    [Trait("Categoría", "Unitarias")]
    public void Sumar_DeberiaRetornarResultadoCorrecto()
    {
        // Arrange
        var calculadora = new Calculadora();
        // Act
        var resultado = calculadora.Sumar(2, 3);
        // Assert
        Assert.Equal(5, resultado);
    }
    [Fact(Skip = "This test is temporarily skipped.")]
    public void Dividir_DeberiaLanzarExcepcionSiDivisionPorCero()
    {
        var calculadora = new Calculadora();
        Assert.Throws<DivideByZeroException>(() => calculadora.Dividir(10, 0));
    }
}

// Example using [Theory] y [InlineData]
public class CalculadoraTheoryTests
{
    [Theory]
    [Trait("Categoría", "Pruebas parametrizadas")]
    [InlineData(2, 3, 5)]
    [InlineData(-2, -3, -5)]
    [InlineData(0, 0, 0)]
    public void Sumar_DeberiaRetornarResultadoCorrectoConVariosDatos(int a, int b, int resultadoEsperado)
    {
        // Arrange
        var calculadora = new Calculadora();
        // Act
        var resultado = calculadora.Sumar(a, b);
        // Assert
        Assert.Equal(resultadoEsperado, resultado);
    }
}

// Example using [ClassFixture]
public class BaseDeDatosFixture : IDisposable
{
    public string Conexion { get; private set; }
    public BaseDeDatosFixture()
    {
        // Simulate database connection setup
        Conexion = "Database connection established";
        Console.WriteLine("Database connection initialized");
    }
    public void Dispose()
    {
        // Simulate closing the connection
        Conexion = null;
        Console.WriteLine("Database connection closed");
    }
}

public class BaseDeDatosTests : IClassFixture<BaseDeDatosFixture>
{
    private readonly BaseDeDatosFixture _fixture;
    public BaseDeDatosTests(BaseDeDatosFixture fixture)
    {
        _fixture = fixture;
    }
    [Fact]
  [Trait("Categoría", "Integración")]
    public void PruebaConexionBaseDeDatos()
    {
        // Use the fixture connection
        Assert.NotNull(_fixture.Conexion);
        Console.WriteLine("Test using connection: " + _fixture.Conexion);
    }
}

// Example using [Collection] y [CollectionFixture]
[CollectionDefinition("BaseDeDatos collection")]
public class BaseDeDatosCollection : ICollectionFixture<BaseDeDatosFixture>
{
    // This class shares the fixture context.
}

[Collection("BaseDeDatos collection")]
public class OtraPruebaDeBaseDeDatos
{
    private readonly BaseDeDatosFixture _fixture;
    public OtraPruebaDeBaseDeDatos(BaseDeDatosFixture fixture)
    {
        _fixture = fixture;
    }
    [Fact]
    public void OtraPruebaConBaseDeDatos()
    {
        // Share the collection fixture context
        Assert.NotNull(_fixture.Conexion);
        Console.WriteLine("Another test using connection: " + _fixture.Conexion);
    }
}
```

## Additional exercises

### Beginner · unit testing fundamentals

1. Calculator
   - Create a calculator class with add, subtract, multiply, and divide methods.
   - Write unit tests for each operation, checking positive and negative inputs and zero.
   - Extra case: division by zero should throw an exception.

2. Password validator
   - A method `EsPasswordValida(string password)` should validate at least eight characters, including an uppercase letter, a lowercase letter, and a number.
   - Test multiple combinations to cover all cases.

### Intermediate · assertions, theories, and parameterization

1. Prime number generator
   - Implement `EsPrimo(int numero)`.
   - Test prime, non-prime, and negative numbers.
   - Use `[Theory]` with `[InlineData(...)]` for several cases.

2. Temperature converter
   - Implement `ConvertirCelsiusAFahrenheit(double celsius)`.
   - Use `[Fact]` and `[Theory]` to cover known conversions and boundary cases.

3. User class with logic
   - Create a `Usuario` class with `Nombre`, `Edad`, and `EsMayorDeEdad()`.
   - Verify behavior at boundary ages 17, 18, and 19.

### Advanced · doubles and behavior tests

1. Data repository
   - Define `IRepositorio` with `Guardar()` and `ObtenerPorId()`.
   - Create a `Servicio` class that depends on `IRepositorio`.
   - Use NSubstitute to mock the repository and test the service behavior.

2. Shopping cart
   - Create a `Carrito` class with methods to add and remove products and calculate the total.
   - Add an `ILogger` interface and inject it into the cart.
   - Test that logging is called whenever an item is added or removed.

3. Email notifier
   - Create a `Notificador` service that depends on `IEmailSender`.
   - Test that no email is sent if the address is invalid.
   - Use NSubstitute to verify the behavior.

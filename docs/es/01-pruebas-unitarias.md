# 1. Pruebas unitarias

Distingue entre agotar las existencias y retirar más unidades de las disponibles.

[Capítulo](../../../capitulos/es/02-contenido/01-pruebas-unitarias.md) · [InventoryServiceTests.cs](../../chalostore/tests/ChaloStore.UnitTests/InventoryServiceTests.cs) · [InventoryService.cs](../../chalostore/src/ChaloStore.Inventory/InventoryService.cs)

## Ejecutar

Desde [la carpeta de la solución](../../chalostore/README.md), con las dependencias preparadas, ejecuta lo siguiente.

```powershell
dotnet test tests/ChaloStore.UnitTests -c Release --filter "FullyQualifiedName~InventoryServiceTests"
```

## Qué comprobar

Verifica que al vender la última unidad se solicita una escritura con cero. En el sobregiro se devuelve un error sin escritura.

## Ejercicio

Prueba una entrada que llegue justo a `int.MaxValue` y contrástala con otra que lo supere.

## Configuración y referencia de xUnit

### ¿Debo migrar a MTP?

En este libro usamos .NET 10 LTS, xUnit 2 y VSTest. El paquete del adaptador tiene su propia numeración. Actualizarlo no cambia la generación de xUnit que utilizas.

xUnit v3 ofrece soporte nativo para MTP. Si quieres evaluar la migración, empieza por un proyecto, compara el número de casos descubiertos y comprueba los filtros, los informes TRX y la cobertura. Una ejecución sin errores que dejó de descubrir la mitad de la suite no es una migración satisfactoria.

Consulta las guías de [xUnit y MTP](https://xunit.net/docs/getting-started/v3/microsoft-testing-platform) y de [ejecución de pruebas con .NET](https://learn.microsoft.com/dotnet/core/testing/unit-testing-with-dotnet-test).

## Preparar el proyecto

Desde `repo_ejemplos/chalostore/` ejecuta estos comandos. El primero permite comprobar qué SDK tienes disponible. El segundo restaura y compila los proyectos de la solución.

```bash
dotnet --list-sdks
dotnet build ChaloStore.sln
dotnet test tests/ChaloStore.UnitTests
```

Este es el archivo `ChaloStore.UnitTests.csproj` del repositorio.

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

Las referencias a proyectos conectan las pruebas con el inventario y los pedidos. NSubstitute crea dobles y FluentAssertions facilita la lectura de los resultados. Coverlet recopila cobertura cuando se la solicitas. Las dependencias de ejecución y medición se quedan en el proyecto de pruebas.

## Ejecución de las pruebas

Para poner en marcha tu suite:

```bash
dotnet test
```

El SDK descubre las pruebas de los proyectos seleccionados. Desde la carpeta de la solución puedes limitar la ejecución a un método.

```bash
dotnet test tests/ChaloStore.UnitTests --filter "FullyQualifiedName~UpdateStock_ShouldReserveQuantity"
```

### Crear un proyecto aparte

Si quieres experimentar fuera del repositorio, abre un directorio vacío y ejecuta `dotnet new xunit -n Laboratorio --framework net10.0`. Revisa los paquetes que creó la plantilla de tu SDK antes de copiar fragmentos. En el laboratorio puedes empezar con una clase simple y las aserciones incluidas en xUnit.

## **Comparativo de los atributos xUnit**

| Atributo  | Descripción  | Uso Común  |
| :---- | :---- | :---- |
| **\[Fact\]**  | Define un método de prueba que no requiere parámetros.  | Usado para pruebas unitarias simples que no necesitan parámetros.    |
| **\[Theory\]**  | Define un método de prueba parametrizada que se ejecuta con diferentes datos de entrada.    | Usado para pruebas con múltiples casos de prueba usando datos variables.  |
| **\[InlineData\]**  | Proporciona datos de prueba para una prueba parametrizada definida con \[Theory\].    | Define diferentes entradas para pruebas parametrizadas.  |
| **\[ClassData\]**  | Permite proporcionar datos de prueba desde una clase que implemente IEnumerable\<object\[\]\>.    | Usado cuando se necesitan conjuntos de datos complejos para pruebas.  |
| **\[MemberData\]**  | Permite obtener datos de prueba desde un miembro de la clase que devuelve un conjunto de datos.    | Usado para compartir datos de prueba dentro de la misma clase o entre clases.  |
| **\[Collection\]**  | Agrupa varias pruebas para que puedan compartir un contexto común o ejecutarse secuencialmente.    | Útil para garantizar que las pruebas relacionadas compartan un mismo contexto o se ejecuten sin paralelismo.  |
| `[CollectionDefinition]` | Declara una colección. | Configurar un contexto compartido. |
| `IClassFixture<T>` | Comparte un recurso en una clase. | Reutilizar una conexión costosa. |
| `ICollectionFixture<T>` | Comparte un recurso entre clases. | Preparar un entorno común. |
| `[Trait]` | Asigna metadatos. | Filtrar por categoría. |
| `Skip` | Propiedad de `Fact` o `Theory`. | Omitir un caso y explicar el motivo. |

## **Descripción más detallada de algunos atributos clave:**

**\[Fact\]:** Este atributo es el más básico en xUnit. Se usa para ejecutar una prueba sin parámetros de entrada. Es equivalente a un método de prueba individual, muy útil para validar un solo comportamiento.

**\[Theory\]:** A diferencia de \[Fact\], este atributo permite ejecutar un mismo método de prueba varias veces con diferentes datos. Es extremadamente útil cuando quieres validar una misma lógica bajo diferentes escenarios.

**\[InlineData\]:** Este atributo se utiliza junto con \[Theory\] para proporcionar múltiples conjuntos de datos dentro del propio método de prueba. Ayuda a evitar duplicar pruebas que sólo varían en sus datos de entrada.

**Fixtures.** Implementa `IClassFixture<T>` o `ICollectionFixture<T>` para compartir una preparación costosa. Mantén aislados los datos que cada caso modifica.

**\[Trait\]:** Facilita el etiquetado de pruebas con categorías o etiquetas personalizadas. Es útil cuando quieres filtrar pruebas específicas para ejecutar sólo aquellas que pertenecen a un conjunto particular (como pruebas de integración o pruebas unitarias rápidas).

## **Ejemplos de uso xUnit**
```csharp
using System;
using Xunit;
public class Calculadora
{
    public int Sumar(int a, int b) => a + b;
    public int Dividir(int a, int b) => b == 0 ? throw new DivideByZeroException() : a / b;
}

// Ejemplo usando [Fact]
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
    [Fact(Skip = "Esta prueba se omite temporalmente.")]
    public void Dividir_DeberiaLanzarExcepcionSiDivisionPorCero()
    {
        var calculadora = new Calculadora();
        Assert.Throws<DivideByZeroException>(() => calculadora.Dividir(10, 0));
    }
}

// Ejemplo usando [Theory] y [InlineData]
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

// Ejemplo usando [ClassFixture]
public class BaseDeDatosFixture : IDisposable
{
    public string Conexion { get; private set; }
    public BaseDeDatosFixture()
    {
        // Simulamos la configuración de una conexión a la base de datos
        Conexion = "Conexión a base de datos establecida";
        Console.WriteLine("Conexión a base de datos inicializada");
    }
    public void Dispose()
    {
        // Simulamos el cierre de la conexión
        Conexion = null;
        Console.WriteLine("Conexión a base de datos cerrada");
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
        // Usamos la conexión del fixture
        Assert.NotNull(_fixture.Conexion);
        Console.WriteLine("Prueba usando la conexión: " + _fixture.Conexion);
    }
}

// Ejemplo usando [Collection] y [CollectionFixture]
[CollectionDefinition("BaseDeDatos collection")]
public class BaseDeDatosCollection : ICollectionFixture<BaseDeDatosFixture>
{
    // Esta clase no contiene código, su propósito es compartir el contexto del fixture.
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
        // Compartimos el contexto del fixture de la colección
        Assert.NotNull(_fixture.Conexion);
        Console.WriteLine("Otra prueba usando la conexión: " + _fixture.Conexion);
    }
}
```

## Ejercicios adicionales

### Nivel básico · fundamentos de pruebas unitarias

1. Calculadora
   - Crea una clase Calculadora con métodos: Sumar, Restar, Multiplicar y Dividir.
   - Escribe pruebas unitarias para cada operación, validando entradas positivas, negativas y casos con cero.
   - Casos extra: división por cero debe lanzar una excepción.

2. Validador de contraseñas
   - Método `EsPasswordValida(string password)` que valida:
   - Mínimo 8 caracteres
   - Al menos una mayúscula, una minúscula, un número
   - Prueba múltiples combinaciones para cubrir todos los casos.

### Nivel intermedio · aserciones, teoría y parametrización

1. Generador de números primos
   - Método `EsPrimo(int numero)`
   - Prueba con números primos, no primos, y negativos.
   - Usa `[Theory]` con `[InlineData(...)]` para varios casos.

2. Conversor de temperatura
   - `ConvertirCelsiusAFahrenheit(double celsius)`
   - Usa `[Fact]` y `[Theory]` para cubrir conversiones conocidas y casos límite.

3. Clase de usuario con lógica
   - Clase Usuario con propiedades Nombre, Edad, y método `EsMayorDeEdad()`.
   - Verifica el comportamiento del método con edades límites (17, 18, 19).

### Nivel avanzado · dobles y pruebas de comportamiento

1. Repositorio de datos
   - Interfaz IRepositorio con métodos `Guardar()` y `ObtenerPorId()`.
   - Crea una clase Servicio que depende de IRepositorio.
   - Usa NSubstitute para simular el repositorio y probar el comportamiento del servicio.

2. Carrito de compras
   - Clase Carrito con métodos para AgregarProducto, EliminarProducto, CalcularTotal.
   - Agrega una interfaz ILogger e inyecta en el carrito.
   - Prueba que se llama al log cada vez que se agrega o elimina algo.

3. Notificador de correos
   - Servicio Notificador que depende de IEmailSender.
   - Probar que no se envía correo si el email es inválido.
   - Usar NSubstitute para verificar el comportamiento.

# 4. Pirámide de pruebas

Compara una regla de precios con la persistencia de pedidos.

[Capítulo](../../../capitulos/es/02-contenido/04-piramide-de-testing.md) · [PricingServiceTests.cs](../../chalostore/tests/ChaloStore.UnitTests/PricingServiceTests.cs) · [OrderEndpointTests.cs](../../chalostore/tests/ChaloStore.IntegrationTests/OrderEndpointTests.cs)

## Ejecutar

Desde [la carpeta de la solución](../../chalostore/README.md), con las dependencias preparadas, ejecuta lo siguiente.

```powershell
dotnet test tests/ChaloStore.UnitTests -c Release --filter "FullyQualifiedName~PricingServiceTests"
```

## Qué comprobar

La teoría de envío gratuito distingue entre el límite del importe y el prefijo VIP. La API verifica un efecto que depende de varias piezas.

## Ejercicio

Decide qué prueba detectaría un botón de compra deshabilitado. Justifica por qué los otros niveles podrían quedar en verde.

## Comparar duraciones

Desde la carpeta de ChaloStore, ejecuta los proyectos por separado y compara las duraciones de una segunda ejecución, después de compilar. Distingue el tiempo de arranque del tiempo que tarda cada caso.

```bash
dotnet build ChaloStore.sln
dotnet test tests/ChaloStore.UnitTests --no-build
dotnet test tests/ChaloStore.IntegrationTests --no-build
dotnet test tests/ChaloStore.AcceptanceTests --no-build --filter "Category!=ui"
```

La última orden excluye el navegador por diseño. Ejecuta también el escenario de interfaz antes de publicar un cambio en el formulario. La [guía de aceptación](03-pruebas-de-aceptacion.md) enlaza los pasos para preparar Chromium.

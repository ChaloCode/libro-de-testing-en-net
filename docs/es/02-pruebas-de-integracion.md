# 2. Pruebas de integración

Envía dos pedidos consecutivos con una sola unidad disponible.

[Capítulo](../../../capitulos/es/02-contenido/02-pruebas-de-integracion.md) · [OrderEndpointTests.cs](../../chalostore/tests/ChaloStore.IntegrationTests/OrderEndpointTests.cs) · [Program.cs](../../chalostore/src/ChaloStore.Web/Program.cs)

## Ejecutar

Desde [la carpeta de la solución](../../chalostore/README.md), con las dependencias preparadas, ejecuta lo siguiente.

```powershell
dotnet test tests/ChaloStore.IntegrationTests -c Release --filter "FullyQualifiedName~OrderEndpointTests"
```

## Qué comprobar

El primero responde 200 y el segundo 400. Consulta la base desde otro ámbito y cuenta los pedidos guardados.

## Ejercicio

Explica por qué este caso no demuestra exclusión mutua entre dos solicitudes simultáneas.

## Preparación y aislamiento

La fábrica, la siembra y la limpieza están en OrderEndpointTests.cs. Si falla el caso, revisa las existencias iniciales, el orden de las llamadas y el pedido guardado.

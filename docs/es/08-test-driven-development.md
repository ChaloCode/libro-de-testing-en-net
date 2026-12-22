# 8. Desarrollo guiado por pruebas

Comprueba que el servicio interrumpe la compra si el inventario no tiene existencias.

[Capítulo](../../../capitulos/es/02-contenido/08-test-driven-development.md) · [CheckoutServiceTests.cs](../../chalostore/tests/ChaloStore.UnitTests/CheckoutServiceTests.cs) · [CheckoutService.cs](../../chalostore/src/ChaloStore.Orders/CheckoutService.cs)

## Ejecutar

Desde [la carpeta de la solución](../../chalostore/README.md), con las dependencias preparadas, ejecuta lo siguiente.

```powershell
dotnet test tests/ChaloStore.UnitTests -c Release --filter "FullyQualifiedName~CheckoutServiceTests"
```

## Qué comprobar

La excepción aparece antes de la reserva, el correo y la publicación del evento. Este servicio es un ejercicio separado de la ruta HTTP.

## Ejercicio

Aplica la segunda vuelta del capítulo para cubrir el caso con existencias. Comprueba las tres interacciones y el estado devuelto.

## Preparar el ciclo

En una copia, reemplaza el cuerpo de ProcessAsync por una excepción de implementación pendiente. Usa el filtro de arriba. El caso con existencias del capítulo es un ejercicio para esa copia.

# 9. Desarrollo guiado por comportamiento

Relaciona el ejemplo de la última unidad con sus pasos de Reqnroll.

[Capítulo](../../../capitulos/es/02-contenido/09-behavior-driven-development.md) · [Checkout.feature](../../chalostore/tests/ChaloStore.AcceptanceTests/Features/Checkout.feature) · [CheckoutSteps.cs](../../chalostore/tests/ChaloStore.AcceptanceTests/Steps/CheckoutSteps.cs)

## Ejecutar

Desde [la carpeta de la solución](../../chalostore/README.md), con las dependencias preparadas, ejecuta lo siguiente.

```powershell
dotnet test tests/ChaloStore.AcceptanceTests -c Release --filter "Category=lastUnit"
```

## Qué comprobar

El filtro debe seleccionar un escenario. Comprueba el pedido, el stock final y las notificaciones.

## Ejercicio

Describe con negocio el resultado de un segundo intento. Revisa qué pasos pueden reutilizarse y qué condición falta.

## Diagnosticar un paso

Si hay dos coincidencias para una frase, elimina la ambigüedad antes de añadir otro paso. Edita Checkout.feature y CheckoutSteps.cs. Reqnroll vuelve a generar el código de enlace al compilar.

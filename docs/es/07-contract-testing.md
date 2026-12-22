# 7. Pruebas de contrato

Genera un pacto con el adaptador HTTP y compruébalo contra un proveedor local.

[Capítulo](../../../capitulos/es/02-contenido/07-contract-testing.md) · [PaymentContractTests.cs](../../chalostore/tests/ChaloStore.IntegrationTests/PaymentContractTests.cs) · [HttpPaymentGateway.cs](../../chalostore/src/ChaloStore.Orders/HttpPaymentGateway.cs)

## Ejecutar

Desde [la carpeta de la solución](../../chalostore/README.md), con las dependencias preparadas, ejecuta lo siguiente.

```powershell
dotnet test tests/ChaloStore.IntegrationTests -c Release --filter "FullyQualifiedName~PaymentContractTests"
```

## Qué comprobar

PactNet valida `POST /payments` y el JSON con `productId` y `customerEmail`. El archivo se elimina al terminar.

## Ejercicio

Cambia solo la ruta del proveedor en una copia e identifica la fase que falla. El laboratorio no consulta la pasarela real.

## Ciclo de vida del laboratorio

El servidor simulado recibe la petición del adaptador durante la generación. Para verificar el archivo, la prueba inicia un proveedor local con Kestrel y usa un directorio temporal que limpia al terminar.

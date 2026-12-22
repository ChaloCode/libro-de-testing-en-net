# Agentes de pruebas para ChaloStore

Abre `repo_ejemplos/chalostore/` en VS Code con Copilot. Elige un perfil en un chat nuevo, copia su encargo, revisa el cambio y ejecuta el comando desde esa carpeta. Cada enlace contiene las instrucciones completas. Puedes copiar el cuerpo del perfil en otro asistente. Los casos ya resueltos sirven de referencia. Para practicar la generación, usa una copia sin el caso elegido.

## [Unitarias](../../chalostore/.github/agents/unitarias.agent.md)

> Con una unidad, retirar una guarda cero una vez. Retirar dos devuelve un error sin guardar nada.

```bash
dotnet test tests/ChaloStore.UnitTests -c Release --filter "FullyQualifiedName~InventoryServiceTests"
```

Elimina mentalmente la escritura. Si la prueba aún pasa, falta una comprobación.

## [Integracion](../../chalostore/.github/agents/integracion.agent.md)

> Prepara una unidad. Envía dos pedidos consecutivos. Espera éxito, luego rechazo por falta de existencias, un solo pedido y stock cero.

```bash
dotnet test tests/ChaloStore.IntegrationTests -c Release --filter "FullyQualifiedName~OrderEndpointTests"
```

Dos solicitudes sucesivas prueban la secuencia. Para estudiar una carrera necesitarías solicitudes concurrentes y una base que reproduzca la de producción.

## [Aceptacion](../../chalostore/.github/agents/aceptacion.agent.md)

> Con una unidad y pago rechazado, comprueba el mensaje, el stock intacto y la ausencia de pedido, correo y evento.

```bash
dotnet test tests/ChaloStore.AcceptanceTests -c Release
```

Si solo se comprueba el mensaje, un pedido guardado por error pasa inadvertido.

## [Piramide](../../chalostore/.github/agents/piramide.agent.md)

> Para un SKU ordinario, el envío es gratis desde 100 inclusive. Cubre el importe exacto y un céntimo por debajo.

```bash
dotnet test tests/ChaloStore.UnitTests -c Release --filter "FullyQualifiedName~PricingServiceTests"
```

Una prueba del formulario no recorre PricingService. Busca la llamada antes de atribuirle cobertura.

## [Cobertura](../../chalostore/.github/agents/cobertura.agent.md)

> Si FindById no encuentra el producto, verifica el error y que nunca se actualice la cantidad.

```bash
dotnet test tests/ChaloStore.UnitTests -c Release --filter "FullyQualifiedName~InventoryServiceTests"
```

Vuelve a medir con el procedimiento del capítulo de cobertura. Distingue la rama ejecutada del error que detectaría la aserción.

## [Mutacion](../../chalostore/.github/agents/mutacion.agent.md)

> Un mutante rechaza los importes iguales a cero. El descuento sobre cero debe devolver cero sin lanzar una excepción.

```bash
dotnet test tests/ChaloStore.UnitTests -c Release --filter "FullyQualifiedName~PricingServiceTests"
```

Ejecuta después Stryker desde el proyecto unitario. Busca ese mutante concreto y comprueba qué prueba lo detecta.

## [Contratos](../../chalostore/.github/agents/contratos.agent.md)

> Comprueba POST /payments con productId y customerEmail, respuesta de éxito y verificación del pacto generado.

```bash
dotnet test tests/ChaloStore.IntegrationTests -c Release --filter "FullyQualifiedName~PaymentContractTests"
```

Un proveedor de ejemplo demuestra el mecanismo. El equipo de pagos debe verificar también su implementación real.

## [TDD](../../chalostore/.github/agents/tdd.agent.md)

> Sin existencias, ProcessAsync debe lanzar InvalidOperationException sin reservar, confirmar por correo ni publicar eventos.

```bash
dotnet test tests/ChaloStore.UnitTests -c Release --filter "FullyQualifiedName~CheckoutServiceTests"
```

Si el código ya cumple la regla, verás verde. Para practicar el ciclo desde rojo, usa una copia con el método pendiente de implementar.

## [BDD](../../chalostore/.github/agents/bdd.agent.md)

> La última unidad se puede vender. Usa @lastUnit y comprueba pedido registrado, stock cero, confirmación y evento.

```bash
dotnet test tests/ChaloStore.AcceptanceTests -c Release --filter "Category=lastUnit"
```

Lee el escenario con quien definió la regla. Si la confirmación debe enviarse una sola vez, revisa si el paso comprueba la cantidad.

## Activar un perfil y reproducir el taller

1. Abre la carpeta que contiene `ChaloStore.sln` en Visual Studio Code con GitHub Copilot. Prepara las dependencias y Chromium como indica el README.
2. Para crear tu propio agente, guarda el archivo del perfil de Unitarias, incluidos los delimitadores `---`, en `.github/agents/unitarias.agent.md`. En la copia del libro ya existe. Puedes usarlo directamente.
3. Abre un chat nuevo, elige **Unitarias** en el selector de agentes y envía únicamente el encargo. Para cambiar de especialidad, abre otro chat y selecciona otro perfil. Si tu editor solo acepta instrucciones de texto, copia el encargo autónomo del capítulo.
4. Revisa las diferencias y ejecuta tú el comando indicado desde la raíz de ChaloStore. Comprueba que se descubrió el caso esperado. Si falla, devuelve al mismo agente el nombre de la prueba y el error, sin datos sensibles.

Ejecuta tú la suite unitaria antes del cambio, tras cambiar la comparación en una copia y después de restaurar el archivo. Recompila si la restauración conserva una marca de tiempo antigua.

```powershell
dotnet build tests/ChaloStore.UnitTests -c Release --no-incremental
dotnet test tests/ChaloStore.UnitTests -c Release --no-build
```

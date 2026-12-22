# 6. Pruebas de mutación

Analiza solo `PricingService.cs` con la configuración local de Stryker.NET.

[Capítulo](../../../capitulos/es/02-contenido/06-mutation-testing.md) · [PricingServiceTests.cs](../../chalostore/tests/ChaloStore.UnitTests/PricingServiceTests.cs) · [stryker-config.json](../../chalostore/tests/ChaloStore.UnitTests/stryker-config.json)

## Ejecutar

Desde [la carpeta de la solución](../../chalostore/README.md), con las dependencias preparadas, ejecuta lo siguiente.

```powershell
dotnet tool restore
cd tests/ChaloStore.UnitTests
dotnet stryker
cd ../..
```

## Qué comprobar

Abre el informe HTML bajo `tests/ChaloStore.UnitTests/StrykerOutput/`. La suite de referencia detectó los 17 mutantes evaluados.

## Ejercicio

En una copia, retira el caso de importe cero y vuelve a ejecutar el análisis. Busca la condición que ahora rechaza cero.

## Configuración, resultados y automatización

### Preparar la herramienta

La solución incluye Stryker.NET 5.2.0 en el manifiesto local. Desde `repo_ejemplos/chalostore/` ejecuta lo siguiente.

```bash
dotnet tool restore
cd tests/ChaloStore.UnitTests
dotnet test
dotnet stryker
```

Stryker empieza comprobando que la suite original funciona. Si ya falla una prueba, arregla primero el entorno o la implementación. De lo contrario no podrás atribuir los fallos a las mutaciones.

El archivo `stryker-config.json` se encuentra junto al proyecto unitario.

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

El proyecto unitario referencia dos bibliotecas. `project` indica cuál debe mutarse y `mutate` limita el análisis a la clase de precios. Los umbrales `high` y `low` clasifican el resultado. `break` determina a partir de qué puntuación la herramienta devuelve un fallo al proceso que la invoca. El laboratorio comienza con cero para permitir la exploración.

Vuelve a ejecutar `dotnet stryker`. La prueba nueva pasa con la fórmula original y falla cuando el mutante rechaza el importe. La solución de referencia ya contiene la prueba. Si quieres reproducir el primer resultado, trabaja en una copia, retira temporalmente ese método y restáuralo al terminar.

| Suite sobre PricingService | Detectados | Supervivientes | Puntuación |
|---|---:|---:|---:|
| Sin la prueba de importe cero | 16 | 1 | 94,12 % |
| Con la prueba de importe cero | 17 | 0 | 100 % |

### Automatizar sin perder la señal

En una solicitud de cambios puedes comparar con una referencia Git disponible en el agente mediante `dotnet stryker --since:origin/main`. Asegúrate de que el agente haya descargado la referencia y el historial necesarios. Si cambiaste solo pruebas, ejecuta también el análisis completo del módulo para evaluar las nuevas aserciones.

En la ejecución periódica, revisa el alcance de `mutate`. Eliminar el filtro de precios amplía la medición a la biblioteca seleccionada. Publica los informes de la ejecución actual junto al identificador del cambio. Para decidir si se detiene el trabajo, configura `break` y conserva el código de salida de Stryker. Leer `thresholds.high` como si fuera el resultado mediría la configuración que escribiste tú mismo.

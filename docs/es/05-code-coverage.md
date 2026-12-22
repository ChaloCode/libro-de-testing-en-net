# 5. Cobertura de código

Genera un informe de las tres suites. Usa una carpeta de resultados nueva en cada medición para evitar mezclar ejecuciones.

[Capítulo](../../../capitulos/es/02-contenido/05-code-coverage.md) · [InventoryServiceTests.cs](../../chalostore/tests/ChaloStore.UnitTests/InventoryServiceTests.cs) · [InventoryService.cs](../../chalostore/src/ChaloStore.Inventory/InventoryService.cs)

## Ejecutar

Desde [la carpeta de la solución](../../chalostore/README.md), con las dependencias preparadas, ejecuta lo siguiente.

```powershell
dotnet tool restore
dotnet test ChaloStore.sln -c Release --collect:"XPlat Code Coverage" --results-directory TestResults/medicion
dotnet reportgenerator "-reports:TestResults/medicion/**/coverage.cobertura.xml" "-targetdir:coverage-report" "-reporttypes:Html;TextSummary"
```

## Qué comprobar

Abre `coverage-report/index.html`. La medición de referencia cubrió 191 de 199 líneas y 43 de 48 ramas. Son resultados de esta muestra.

## Ejercicio

Busca una rama sin recorrer, añade un caso con un resultado observable y repite la medición con los mismos proyectos.

## Interpretación de la muestra

En una ejecución de referencia de las tres suites en Release, ReportGenerator mostró estos valores. Pueden variar si cambias las pruebas, la instrumentación o el compilador.

| Medida | Elementos cubiertos | Cobertura |
|---|---:|---:|
| Líneas | 191 de 199 | 95,9 % |
| Ramas | 43 de 48 | 89,5 % |
| Métodos | 32 de 33 | 96,9 % |

### Otras formas de recopilar cobertura

Si tu editor necesita LCOV, puedes solicitar ese formato al mismo recolector en otra ejecución.

```bash
dotnet test tests/ChaloStore.UnitTests \
  --collect:"XPlat Code Coverage;Format=lcov" \
  --results-directory TestResults/editor
```

Configura la extensión del editor para localizar `coverage.info` bajo ese directorio. Si no aparece, comprueba el nombre real del archivo en los adjuntos de la ejecución y la carpeta desde la que abriste el proyecto.

En otros repositorios quizá encuentres `/p:CollectCoverage=true`. Esa opción pertenece a `coverlet.msbuild`. La integración nativa con Microsoft.Testing.Platform emplea `coverlet.MTP` y sus propias opciones. Elige la integración adecuada para tu ejecutor y evita instalar dos recolectores para medir la misma ejecución.

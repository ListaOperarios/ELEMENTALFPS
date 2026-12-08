# Progreso · Fase 1

Se prepararon las definiciones de ScriptableObjects y un generador de Editor desde la revisión vigente del GDD v1.1. El JSON es una transcripción de arranque. Los assets generados se pueden ajustar desde el Inspector. Al repetir el menú se reutilizan los assets existentes y se completan los que falten. La validación señala referencias vacías, duplicados y valores incoherentes, sin modificar los datos.

## Archivos creados

- `Assets/ElementalFPS/Scripts/Datos/`: `Ficha.cs`, `Elemental.cs`, `Arma.cs`, `Habilidad.cs`, `Estadisticas.cs`, `TablaDeTipos.cs`, `MejoraTienda.cs`, `Placa.cs` y `Catalogo.cs`.
- `Assets/ElementalFPS/Editor/`: `GeneradorDatosGDD.cs` y `ValidacionDatosGDD.cs`.
- `Assets/ElementalFPS/Datos/Fuente/GDD_v1_1.json`.
- `Docs/PROGRESO.md` y `Docs/PREGUNTAS_PENDIENTES.md`.

## Prueba en Unity

1. Abre `Unity/My project (1)` con el Editor **6000.6.6f1**. Espera a que termine la importación y abre **Window → General → Console**.
2. En la barra principal, elige **ElementalFPS → Generar datos desde GDD**. Se seleccionará **Catalogo**. Si el menú tarda en aparecer, comprueba que la consola no tenga errores de compilación.
3. En **Project**, abre `Assets/ElementalFPS/Datos/Generados`. Verás **Catalogo**, **Estadisticas**, **TablaDeTipos** y las carpetas de Elementales, Armas, Habilidades, MejorasTienda y Placas.
4. La consola debe indicar validación correcta con **10 Elementales, 10 armas, 30 habilidades, 15 mejoras, 3 placas y 25 afinidades**. En el Inspector revisa **Elementales → Prisma** desde el catálogo. Su arma debe ser **Escopeta de combate** y su kit debe quedar enlazado a **Neblina**, **Ola** y **Cárcel Acuática**.
5. Para comprobar que se respetan los ajustes, cambia el coste de un pasivo a otro valor positivo y ejecuta otra vez **Generar datos desde GDD**. El coste editado debe conservarse. Restaura el valor original con **Ctrl+Z** o editándolo en el Inspector.
6. Para comprobar los avisos, pon temporalmente el coste en negativo y ejecuta **ElementalFPS → Validar datos del GDD**. Debe señalar la ficha afectada. Restaura el valor y vuelve a validar. Si aparece otro error, guarda el texto exacto de la consola y la ficha afectada.

Los identificadores técnicos definitivos y los parámetros ambiguos están anotados en `Docs/PREGUNTAS_PENDIENTES.md`. El menú se prueba en el Editor y la fase se cierra cuando confirmes el resultado.

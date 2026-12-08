# Fase 3 · Estadísticas, afinidades y salud

El host consulta el catálogo generado y calcula los impactos. El cliente recibe vida, placa y escudo como datos de red de solo lectura. El panel del host administra impactos de prueba. Prisma e Ignio son perfiles exclusivos de esta prueba.

## Preparación

1. Abre el proyecto y espera a que Unity compile.
2. Fuera de Play, ejecuta **ElementalFPS → Preparar prueba de combate local**. El menú añade SaludRed al prefab de jugador y el panel de prueba a la escena PruebaRedLocal.
3. Activa Player 2 desde **Window → Multiplayer → Multiplayer Play Mode**, pulsa Play, inicia el host y conecta el cliente.
4. En la ventana del host usa Esc para liberar el ratón. Después de cada prueba, pulsa **Restaurar Ignio para otra prueba** para volver a 905 PV.

| Prueba | Resultado esperado en ambas ventanas |
|---|---|
| Agua → Fuego | Ignio pierde 41,40 PV y queda en 863,60. |
| Tierra → Fuego | Pierde 36 PV y queda en 869. |
| Naturaleza → Fuego | Pierde 30,96 PV y queda en 874,04. |
| Agua → Fuego (crítico forzado) | Pierde 49,68 PV y queda en 855,32. |
| Equipar placa aislante y escudo, luego dos impactos Agua → Fuego | La placa comienza en 72,40 y el escudo en 226,25. El primer impacto deja la placa en 32,80. El segundo agota la placa y deja el escudo en 219,45. Los PV siguen en 905. |
| Impactos repetidos hasta agotar todos los PV | Ignio queda en 0 y el host bloquea su desplazamiento. El botón de restaurar permite repetir la prueba. |

Los impactos parten de los 36 PV por perdigón de la ficha de Prisma. La tirada se fuerza solo en el botón de crítico. Las armas, los disparos y la reaparición de partida se integran en fases posteriores.

## Archivos

- `CalculoCombate.cs`: fórmulas consultando el catálogo.
- `SaludRed.cs`: aplicación de daño y reservas en el host, con sincronización de valores.
- `PruebaCombateLocal.cs`: configuración y panel de la prueba.
- `PrepararPruebaCombate.cs`: preparación desde el menú.
- `JugadorRedLocal.cs`: bloquea el desplazamiento al agotar los PV.

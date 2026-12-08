# Fase 2 · Red local

## Qué hace cada instancia

El host juega y a la vez actúa como servidor. El cliente lee su teclado y ratón y manda dirección y giro. El host valida la entrada, aplica colisiones y comparte la posición. La cámara responde al ratón localmente. El movimiento de prueba usa 5 m/s, un valor provisional independiente del balance del GDD.

## Archivos

- `Packages/manifest.json` declara Netcode for GameObjects 2.14.0 y Multiplayer Play Mode 3.0.0. Unity resolverá Unity Transport como dependencia.
- `Assets/ElementalFPS/Scripts/Red/SesionRedLocal.cs` inicia host o cliente en 127.0.0.1:7777 y prepara las posiciones de aparición.
- `Assets/ElementalFPS/Scripts/Jugador/JugadorRedLocal.cs` gestiona entrada, cámara y movimiento validado por el host.
- `Assets/ElementalFPS/Editor/PrepararPruebaRedLocal.cs` crea o abre la escena de prueba con suelo, referencia central, luz y gestor de red. Genera el prefab de jugador con NetworkObject y NetworkTransform. El gestor usa Unity Transport y tiene asignado el prefab como Player Prefab.
- El menú crea `Assets/ElementalFPS/Escenas/PruebaRedLocal.unity` y `Assets/ElementalFPS/Prefabs/JugadorRedLocal.prefab` si faltan.

## Prueba

1. Abre el proyecto desde Unity Hub y espera a que importe los paquetes.
2. Pulsa **ElementalFPS → Preparar prueba de red local**.
3. En **Window → Multiplayer Play Mode**, activa **Player 2** y pulsa **Play** en el Editor principal.
4. En la vista Game principal pulsa **Iniciar Host**. En la secundaria pulsa **Conectar Cliente**.
5. Alterna ventanas con Alt+Tab o libera el cursor con Esc. Pulsa en la vista para volver a capturarlo. Usa WASD y ratón en ambas ventanas. Cada ventana debe controlar su propio jugador y ver al otro moverse.
6. Libera el cursor en Player 2 y pulsa **Desconectar**. El host debe dejar de ver al segundo jugador. Vuelve a conectarlo para comprobar que reaparece.

Si la importación falla, revisa el primer error de Console o Package Manager. Si el host no puede arrancar, comprueba si otra instancia ocupa el puerto. Si hay conexión pero no aparece el jugador, revisa el Player Prefab del NetworkManager y los componentes de red del prefab.

La ejecución automatizada de Unity se detuvo durante el arranque en el entorno de trabajo. La importación de paquetes, la generación de assets y la prueba con dos jugadores requieren comprobarse desde el Editor.

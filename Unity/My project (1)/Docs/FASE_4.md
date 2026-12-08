# Fase 4 · Primera prueba de disparo

1. Fuera de Play, ejecuta **ElementalFPS → Preparar prueba de combate local** otra vez. El menú guarda el componente nuevo en el prefab.
2. Activa Player 2, pulsa Play, inicia el host y conecta el cliente.
3. En el host, dispara al aire con clic izquierdo. Prisma pasa de 8/32 a 7/32 y registra 0 impactos. Pulsa R. Al acabar la recarga debe mostrar 8/31.
4. Acércate a Ignio, apunta al torso y dispara. Cada perdigón comprueba su propio impacto. Contrasta el contador de impactos y la vida de Ignio en las dos ventanas.
5. Cambia a Player 2 y dispara a Prisma. Comprueba que se reduce la munición de Ignio y que la vida de Prisma cambia también en la ventana del host.
6. Pulsa Esc en el host para liberar el cursor. **Restaurar vida y munición de ambos** permite repetir las pruebas.

Ignio dispara mientras mantienes pulsado el clic izquierdo. Prisma dispara una vez por pulsación y usa una dispersión provisional de 3°. Cerca de la mira aparece la cifra de daño efectivo del último disparo que impactó, incluida la parte absorbida por placa o escudo. En la escopeta se suman los perdigones. Si alguno aplica daño crítico, la cifra se resalta en dorado.

Esta prueba usa una zona alta provisional en la cápsula para impactos de cabeza. El host calcula cadencia, munición, distancia, crítico e impactos. El cliente envía la orientación de apuntado. El retroceso y el resto de perfiles se incorporarán después.

Archivos nuevos o actualizados: `ArmaPruebaRed.cs`, `MunicionArma.cs`, `CalculoCombate.cs`, `SaludRed.cs`, `JugadorRedLocal.cs`, `PruebaCombateLocal.cs` y `PrepararPruebaCombate.cs`.

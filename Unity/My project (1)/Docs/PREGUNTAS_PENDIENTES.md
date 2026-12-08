# Preguntas pendientes · Fase 1

Fuente: ELEMENTALFPS GDD v1.1, revisión de cierre. Los datos desconocidos que afectan a las fichas llevan `PENDIENTE`. El valor `0` de un recurso no aplicable se interpreta junto con la clase de habilidad. El lanzagranadas marca el multiplicador de cabeza como no aplicable.

## Antes de implementar

- **Habilidades con varias cargas.** ¿Qué intervalo mínimo hay entre usos de Paso Acuático, Raíces Curativas, Raíces Mortífagas y Retroceso? El GDD fija sus cargas por ronda. Todas las definitivas tienen coste y las duraciones, avisos y pulsos definidos se conservan.
- **Bala Eléctrica.** La ficha dice que conserva el daño en cada salto y Estadísticas pide tirar crítico de nuevo y recalcular la afinidad y Defensa. ¿Confirmamos que lo conservado es el daño base? ¿Incluye ya Fuerza, distancia y zona del impacto que inició la cadena?
- **Doble revólver.** ¿El cargador y reserva cuentan balas o pulsaciones dobles? ¿Qué ocurre si queda una sola bala?
- **Armas.** ¿Qué dispersión y retroceso inicial corresponde a cada arma de bala? Para Lanzagranadas, ¿cuál es la velocidad del proyectil y qué activa la explosión?
- **Movimiento.** ¿Cuál es la velocidad base en metros por segundo a la que se aplica Versatilidad?
- **Partida.** La tabla indica victoria a 8 rondas, cambio después de 7 y máximo de 15. Con victoria inmediata a 8, un 7–7 ya se decide en la ronda 15. ¿Se sortea el lado de esa última ronda y se conserva el cambio inicial tras la séptima?
- **Objetivo de plantado.** ¿Qué nombre, aspecto y efecto visual tendrá el dispositivo ficticio? Sus tiempos de juego ya están en el catálogo.
- **Identificadores y plataformas.** ¿Qué identificadores técnicos definitivos y plataformas objetivo usará la beta? En esta fase las referencias son de Unity y los nombres visibles se conservan con sus tildes.

## Comprobaciones de coherencia

- Los valores de vida de los diez Elementales coinciden con la fórmula de Vitalidad. Las cifras de daño total de Escopeta de combate y Doble revólver coinciden con la cantidad de proyectiles y el daño individual.
- La matriz vigente usa exactamente 0,86 en los cruces desfavorables. No debe calcularse como una reducción del 15 %. ¿Se quiere conservar esa diferencia deliberadamente si se revisa el sistema elemental?
- Fisión expresa el aturdimiento exterior como fracción del intermedio y también en segundos. Ambos valores coinciden hoy. Si se ajusta el balance, ¿qué campo debe prevalecer?

# ELEMENTALFPS — Documento de Diseño (GDD) v1.1

## Registro de cambios

### Revisión de cierre de la v1.1

- Confirmada la selección por tipo y equipo.
- Añadidas las fichas visuales de los artefactos de compra y las placas.
- Diseñados dos planos de beta con zonas de plantado, rutas interiores y líneas abiertas.
- Aplazados el trasfondo y el online. Registrada la ubicación del proyecto Unity.

### Versión 1.1 inicial

- Incorporados los formatos, selección, objetivo de plantado y desactivación, sala de beta y plan de mapas.
- Cerrada la matriz elemental y su aplicación a armas y habilidades. Añadidos el cálculo de impactos, las fichas base y el armamento de prueba.
- Añadidas la economía por rondas, placas persistentes y las tres gamas de objetos pasivos.
- Confirmadas las cargas de beta y completados los parámetros de las habilidades. Ante diferencias con la tabla pegada, se aplican las correcciones explícitas posteriores y las curaciones porcentuales.
- Actualizadas las preguntas pendientes, los riesgos y el resumen reutilizable.

**Convención de lectura.** Las reglas acordadas se describen en su sección. **Prueba** identifica valores operativos de beta sujetos a validación, incluidos los ajustes de balance delegados en esta revisión. **Pendiente** indica que falta una decisión. En las tablas, **—** significa que el campo no aplica. Los porcentajes relativos se distinguen de los puntos porcentuales (pp).

## 1. Visión general

FPS táctico multijugador por rondas con estadísticas de RPG, desarrollado en Unity. Cada Elemental combina un arma incorporada, un perfil de estadísticas y habilidades que reflejan su elemento y su rol. La tienda al inicio de ronda permite adaptar el personaje a la composición del equipo y a cómo juega el rival.

- **Combate FPS.** La puntería, la posición y las características del arma importan en cada duelo.
- **Identidad RPG.** La vida, la movilidad y el crítico varían entre personajes. Las compras cambian decisiones de combate.
- **Combinaciones de equipo.** Las habilidades abren ventanas que otros personajes pueden aprovechar. La coordinación debe tener una recompensa proporcional a la preparación.
- **Lectura visual.** El vestuario, la silueta y los efectos comunican el elemento y el rol.

## 2. Ambientación y tono

Estética estilizada, apta para adolescentes. Cada personaje expresa su elemento de forma propia. Agua abarca el surf y el buceo sigiloso. Fuego abarca un soldado que arde y un motero punk que despliega fuego mediante sus herramientas. Naturaleza contrapone vitalidad y marchitamiento en dos hermanas gemelas. Tierra reúne a un tanque de inspiración mexica y una exploradora. Rayo se manifiesta como electricidad en Voltio y como velocidad en Rebob.

Las raíces de Savia parecen penetrar y emerger de su cuerpo mediante transiciones de corteza, con apariencia vegetal y sin heridas visibles. Los efectos de combate favorecen una silueta reconocible. Las fichas visuales usan vistas frontal, lateral, trasera y en tres cuartos, con el arma aparte y detalles del efecto elemental y del accesorio principal. El mundo y el trasfondo quedan abiertos.

## 3. Modos de juego y reglas de partida

Ataque y defensa se enfrentan por rondas. Ataque puede eliminar al equipo rival o plantar un artefacto elemental provisional y defenderlo hasta la detonación. Defensa puede ganar eliminando a ataque antes del plantado, agotando el reloj sin plantado o desactivando el artefacto. Una vez plantado, la eliminación de ataque por sí sola deja el artefacto activo. Si defensa queda eliminada y sin regreso pendiente, ataque gana. El plantado solo termina si se completa antes del fin del reloj de combate.

La selección de Elemental se hace antes de la partida y se mantiene hasta el final. Se permite un Elemental de cada tipo por equipo y el mismo tipo puede aparecer en equipos opuestos. En 4v4 cada equipo elige cuatro tipos distintos y deja uno fuera. La restricción es independiente para cada equipo. En personalizada, la sala puede mover jugadores entre equipos y empezar con equipos desparejos.

| entidad | parámetro | valor | unidad | estado |
| --- | --- | --- | --- | --- |
| Formato 2v2 | jugadores_por_equipo | 2 | jugadores | Acordado |
| Formato 4v4 | jugadores_por_equipo | 4 | jugadores | Acordado |
| Personalizada | jugadores_totales_maximos | 4 | jugadores | Acordado |
| Selección | elementales_del_mismo_tipo_maximos | 1 | por equipo | Acordado |
| Ronda | vidas_iniciales | 1 | por personaje | Acordado |
| Ronda | regresos_maximos | 1 | por personaje | Acordado |
| Mapas | cantidad_beta | 2 | mapas | Acordado |

La tabla fija capacidades y límites. El máximo de personalizada se aplica a la sala completa. Florecer y Cuerpo Gaseoso comparten el límite de regresos.

| entidad | parámetro | valor | unidad | estado |
| --- | --- | --- | --- | --- |
| Partida | duracion_media_objetivo | 20 | min | Prueba |
| Partida | rondas_para_ganar | 8 | rondas | Prueba |
| Partida | cambio_de_lado_despues_de | 7 | rondas | Prueba |
| Partida | rondas_maximas | 15 | rondas | Prueba |
| Compra | duracion | 20 | s | Prueba |
| Combate | duracion_antes_del_plantado | 90 | s | Prueba |
| Artefacto | plantado | 4 | s | Prueba |
| Artefacto | tiempo_hasta_detonacion | 35 | s | Prueba |
| Artefacto | desactivacion | 6 | s | Prueba |
| Cierre | duracion | 5 | s | Prueba |
| Definitiva | puntos_inicio_partida | 0 | puntos | Prueba |
| Definitiva | puntos_por_eliminacion | 1 | punto | Prueba |
| Definitiva | puntos_por_cierre_de_ronda | 1 | punto | Prueba |
| Definitiva | usos_maximos_por_ronda | 1 | uso | Prueba |

Los relojes y el marcador son valores de beta. Si tras el cambio de lado se iguala el marcador a falta de una ronda, la última decide y el lado atacante se sortea. Plantar sustituye el reloj de combate por el de detonación. Si una ejecución deja un Cuerpo Gaseoso disponible, el cierre por eliminación espera a que vuelva o caduque la elección. La detonación, desactivación y fin del reloj previo al plantado mantienen prioridad. El reloj de ronda y el tamaño de mapa deben medirse en pruebas para acercarse a la duración media objetivo.

Las definitivas ganan puntos por eliminaciones y cierres de ronda, acumulados hasta su coste. Las bajas se acreditan al producirse y los puntos pueden volver a acumularse después de gastar la definitiva. No se asignan puntos extra a asistencias, muertes propias ni acciones del artefacto en esta beta. El gasto ocurre al confirmar la activación. En habilidades con apuntado previo, cancelar antes de confirmar conserva los puntos.

### Plan de mapas

Cada mapa combina combate cercano (CQB) con rutas abiertas y tiene dos zonas de plantado. El norte queda arriba, ataque aparece al sur y defensa al norte.

| mapa | ancho_este_oeste_m | largo_norte_sur_m | zonas_plantado | llegada_ataque_cruce_s | llegada_defensa_cruce_s |
|---|---:|---:|---:|---:|---:|
| Dársena | 84 | 70 | 2 | 10–12 | 8–10 |
| Invernadero | 76 | 72 | 2 | 10–12 | 8–10 |

Cada fila fija dimensiones y tiempos de prueba. Los tiempos se miden desde la aparición hasta el primer cruce disputado con movilidad base. Se verifican junto con la duración real de las rondas.

#### Dársena

Terminal costera con nave cerrada al oeste, patio de carga al este y un cruce de aduanas cubierto.

| sector | posición | conecta directamente con | geometría |
|---|---|---|---|
| Aparición ataque | Sur | Servicio, Acceso central, Muelle | Explanada con salidas separadas. |
| Servicio | Suroeste | Aparición ataque, A | Pasillo cubierto con dos giros y salida a la nave. |
| Acceso central | Centro sur | Aparición ataque, Aduanas | Rampa corta con quiebre. |
| Muelle | Sureste | Aparición ataque, B | Línea abierta con pilas de carga espaciadas. |
| Aduanas | Centro | Acceso central, A, B, Pasarela | Cruce con mostrador central y accesos laterales. |
| A · Nave | Oeste | Servicio, Aduanas, Pasarela | Plantado interior junto a maquinaria. Una isla de cobertura separa las entradas. |
| B · Patio | Este | Muelle, Aduanas, Pasarela | Plantado abierto tras un contenedor, con flanco lateral y una diagonal larga. |
| Pasarela | Norte | A, B, Aduanas, Aparición defensa | Rotación con recodos en ambos extremos. |
| Aparición defensa | Norte, detrás de Pasarela | Pasarela | Salida protegida hacia la rotación. |

Cada fila representa un sector. Los enlaces son transitables en ambos sentidos. Marca un tabique ligero penetrable entre Aduanas y A. Los contenedores y muros perimetrales son cobertura sólida.

#### Invernadero

Complejo de cultivo con jardín abierto al oeste, sala de bombas al este y galería cubierta en el centro.

| sector | posición | conecta directamente con | geometría |
|---|---|---|---|
| Aparición ataque | Sur | Paseo, Entrada galería, Túnel | Salida cubierta con accesos separados. |
| Paseo | Suroeste | Aparición ataque, A | Línea abierta con jardineras de piedra y pasos laterales. |
| Entrada galería | Centro sur | Aparición ataque, Galería | Descansillo cubierto antes de un giro. |
| Túnel | Sureste | Aparición ataque, B | Pasillo estrecho con puertas desalineadas. |
| Galería | Centro | Entrada galería, A, B, Pasillo norte | Cruce cubierto con un banco central que divide las líneas de visión. |
| A · Jardín | Oeste | Paseo, Galería, Pasillo norte | Plantado abierto tras un banco de cultivo, con cobertura en los bordes. |
| B · Bombas | Este | Túnel, Galería, Pasillo norte | Plantado interior con maquinaria central y esquinas que cortan la visión. |
| Pasillo norte | Norte | A, B, Galería, Aparición defensa | Rotación interior con acceso al cruce central. |
| Aparición defensa | Norte, detrás del Pasillo norte | Pasillo norte | Salida protegida hacia ambas zonas. |

Cada fila representa un sector. Los enlaces son transitables en ambos sentidos. Marca un tabique ligero penetrable entre Galería y B. Las jardineras y la maquinaria son cobertura sólida.

**Instrucciones para dibujar los planos.** Generar una planta cenital ortográfica por mapa, con cuadrícula, norte arriba, muros gruesos y puertas visibles. Usar la tabla como topología y dibujar solo las conexiones indicadas. Etiquetar apariciones y zonas A y B. Distinguir interiores, patios, cobertura baja y tabiques penetrables con una leyenda. Representar pasarela y túnel en la misma planta jugable, sin superponer pisos.

## 4. Sistema de tipos

| Ataca ↓ / Recibe → | Agua | Fuego | Naturaleza | Tierra | Rayo |
|---|---:|---:|---:|---:|---:|
| Agua | 1,00 | 1,15 | 1,00 | 1,00 | 0,86 |
| Fuego | 0,86 | 1,00 | 1,15 | 1,00 | 1,00 |
| Naturaleza | 1,00 | 0,86 | 1,00 | 1,15 | 1,00 |
| Tierra | 1,00 | 1,00 | 0,86 | 1,00 | 1,15 |
| Rayo | 1,15 | 1,00 | 1,00 | 0,86 | 1,00 |

Cada celda es un multiplicador base dirigido. Se aplica a todo daño cuantificado de un Elemental a otro, incluidas armas y habilidades. El daño usa el tipo del personaje que lo origina. Las ejecuciones se resuelven por su condición y el coste de vida de Fisión se trata como coste.

| entidad | parámetro | valor | unidad | estado |
| --- | --- | --- | --- | --- |
| Daño Elemental | puntos_iniciales | 0 | pp | Prueba |
| Afinidad | multiplicador_minimo | 0 | factor | Prueba |
| Defensa | reduccion_maxima | 100 | % | Prueba |

La tabla fija el valor inicial y los límites matemáticos. En un cruce favorable para el atacante se suman sus puntos al factor base y se restan los puntos del defensor, convertidos a fracción. En un cruce desfavorable se restan los puntos del defensor al factor base. Los cruces neutros conservan el valor de la matriz. Así se respeta el valor desfavorable exacto indicado en la matriz. Una resistencia elevada puede hacer que un cruce recibido con ventaja quede por debajo de un cruce neutro. Daño Elemental carece de un tope de acumulación. Defensa puede bajar de su valor inicial por penalizaciones, y su reducción efectiva se limita para evitar daño negativo.

## 5. Estadísticas

| Estadística | Definición y cálculo |
|---|---|
| Vitalidad | Determina los PV máximos. Se suman los PV base de fórmula y los PV por punto de Vitalidad. |
| Fuerza | Proviene del arma. Representa el daño base al cuerpo a distancia óptima. Las compras de Fuerza modifican ese daño en porcentaje. En escopetas se distingue daño por perdigón y total con todos los impactos. |
| Versatilidad | Modifica velocidad de movimiento y tiempo de recarga respecto al valor de referencia. Los modificadores se aplican sobre los valores base correspondientes. Tiempo de apuntado y cadencia pertenecen a la ficha del arma. |
| Crítico | Tirada por bala que impacta al cuerpo. En escopetas se tira por disparo y el resultado se aplica al daño de los perdigones que acierten al cuerpo. Los impactos en la cabeza usan el multiplicador del arma. |
| Defensa | Porcentaje inicial neutro. Un valor positivo reduce el daño recibido. Un valor negativo lo aumenta. El factor es la unidad menos Defensa expresada como fracción. |
| Daño Elemental | Puntos porcentuales que refuerzan la ventaja ofensiva y defensiva según la sección de tipos. |

Cada fila define una estadística. Las estadísticas de la beta son las definidas en esta tabla. El sigilo de Alca se expresa en su comportamiento y habilidades.

| entidad | parámetro | valor | unidad | estado |
|---|---|---:|---|---|
| Vitalidad | puntos_base_formula | 450 | PV | Acordado |
| Vitalidad | vida_por_punto | 65 | PV | Acordado |
| Vitalidad | minimo_base_de_prueba | 2 | puntos | Prueba |
| Vitalidad | maximo_base_de_prueba | 10 | puntos | Prueba |
| Vitalidad | vida_minima_de_prueba | 580 | PV | Prueba |
| Vitalidad | vida_maxima_de_prueba | 1100 | PV | Prueba |
| Versatilidad | referencia | 5 | puntos | Prueba |
| Versatilidad | velocidad_por_punto | +2 | % | Prueba |
| Versatilidad | tiempo_recarga_por_punto | −3 | % | Prueba |
| Crítico | probabilidad_base_minima | 4 | % | Prueba |
| Crítico | probabilidad_base_maxima | 10 | % | Prueba |
| Crítico | rango_automaticas_minimo | 4 | % | Prueba |
| Crítico | rango_automaticas_maximo | 6 | % | Prueba |
| Crítico | rango_armas_lentas_minimo | 7 | % | Prueba |
| Crítico | rango_armas_lentas_maximo | 10 | % | Prueba |
| Crítico | daño_adicional | 20 | % | Prueba |
| Crítico | tope_compras_normales | 15 | % | Prueba |
| Defensa | valor_inicial | 0 | % | Acordado |

La tabla contiene los parámetros de las fórmulas. Para Versatilidad se multiplica la distancia a la referencia por el cambio por punto. El daño de un crítico equivale al daño elegible multiplicado por la unidad más el bono de crítico. En media, la mejora relativa es la probabilidad por el bono. Las combinaciones de objetos y habilidades pueden elevar estadísticas según sus reglas de acumulación y límites. Las excepciones al tope de crítico quedan fuera del alcance de la beta. El crítico es un ejemplo de esta posibilidad, junto con Defensa y Vitalidad.

Para el daño, Fuerza ajusta el valor base del arma. La zona de impacto, distancia y crítico se determinan según el arma y el impacto. Defensa modifica el daño antes de descontar la placa. Orden de cálculo: daño base del arma o habilidad → Fuerza si es daño del arma → distancia y zona si corresponden → crítico si procede → afinidad → Defensa → placa → escudo de habilidad → PV. La placa y los escudos transfieren el sobrante a la siguiente reserva. Se conservan decimales internamente y se redondea al entero más próximo al mostrar el daño. Si un impacto rompe la Placa aislante, su reducción elemental cuenta para ese impacto completo. Curación, escudos de habilidad y vida al reaparecer se calculan sobre un porcentaje de la vida máxima correspondiente. Las zonas de daño del lanzagranadas tiran crítico una vez por enemigo e instancia de daño, tanto para la explosión como para cada pulso. El doble revólver tira por bala. Cada salto de Bala Eléctrica tira de nuevo y resuelve la afinidad y Defensa del nuevo blanco. Parte del daño base del impacto que inició la cadena, antes de crítico, afinidad y Defensa.

## 6. Fase de compra y economía

La fase de compra abre antes del combate. Las compras recientes se pueden devolver durante la misma fase si siguen en posesión del comprador. Después quedan comprometidas. Los objetos pasivos se conservan entre rondas, nunca se revenden y se pueden soltar para que otro jugador los recoja si tiene hueco. Los duplicados del mismo objeto equipado quedan deshabilitados para la beta. Las placas conservan su absorción restante entre rondas si superan su umbral de rotura. Los objetos activos quedan para después de la beta.

| entidad | parámetro | valor | unidad | estado |
| --- | --- | --- | --- | --- |
| Compra | huecos_compartidos | 2 | huecos | Prueba |
| Compra | placas_maximas | 1 | placa | Prueba |
| Economía | saldo_inicial | 650 | créditos | Prueba |
| Economía | ingreso_por_cierre | 300 | créditos | Prueba |
| Economía | ingreso_por_victoria_adicional | 50 | créditos | Prueba |
| Economía | ingreso_por_eliminacion | 0 | créditos | Prueba |
| Economía | ingreso_por_objetivo | 0 | créditos | Prueba |

La tabla define la economía de prueba en créditos genéricos. Se conserva el saldo entre rondas. Las gamas dependen del precio, por lo que ahorrar puede adelantar una compra. El bono de victoria es pequeño para limitar la ventaja económica acumulada.

| placa | coste_creditos | absorcion_vida_maxima_pct | rotura_daño_capacidad_pct | reduccion_elemental_recibida_pp |
| --- | --- | --- | --- | --- |
| Ligera | 250 | 12 | 80 | 0 |
| Aislante | 350 | 8 | 90 | 5 |
| Reforzada | 450 | 18 | 75 | 0 |

Cada umbral se mide sobre la capacidad original y el daño absorbido acumulado. Se comprueba al cierre de ronda. En combate la placa sigue absorbiendo hasta agotar su reserva. La Aislante resta sus puntos solamente en impactos con afinidad no neutra mientras conserve absorción. Se aplica el suelo de afinidad.

| objeto | gama | coste_creditos | parámetro | valor | unidad |
| --- | --- | --- | --- | --- | --- |
| Arnés ligero | Barata | 250 | vitalidad | 1 | punto |
| Cargador equilibrado | Barata | 300 | versatilidad | 1 | punto |
| Munición reforzada | Barata | 350 | fuerza | 4 | % |
| Mira calibrada | Barata | 300 | probabilidad_critico | 3 | pp |
| Aislante básico | Barata | 300 | daño_elemental | 3 | pp |
| Arnés de campo | Media | 1150 | vitalidad | 2 | puntos |
| Equipo de maniobra | Media | 1200 | versatilidad | 2 | puntos |
| Munición de alto impacto | Media | 1350 | fuerza | 7 | % |
| Óptica afinada | Media | 1250 | probabilidad_critico | 5 | pp |
| Revestimiento táctico | Media | 1300 | defensa | 6 | pp |
| Arnés pesado | Cara | 2400 | vitalidad | 3 | puntos |
| Equipo de movilidad | Cara | 2450 | versatilidad | 3 | puntos |
| Munición de precisión | Cara | 2700 | fuerza | 10 | % |
| Revestimiento compuesto | Cara | 2600 | defensa | 10 | pp |
| Núcleo elemental | Cara | 2550 | daño_elemental | 8 | pp |

Cada fila es un pasivo propuesto para beta. Los modificadores del mismo parámetro se suman y luego se aplica su regla. Los objetos de una gama superior pueden reemplazar a uno antiguo soltándolo. El saldo inicial permite equipar objetos baratos o combinar una placa con un pasivo asequible. Comprar continuamente placas compite con ahorrar para las gamas superiores.

### Fichas visuales de artefactos

Cada fila describe un icono para el objeto del mismo nombre en la tabla de compras. Los efectos y precios se leen allí. Para la IA de dibujo, usa vista en tres cuartos, fondo transparente, silueta clara y ningún texto. Aplica borde mate a la gama barata, acabado metálico a la media y un acento luminoso a la cara.

| artefacto | gama | descripción para dibujo 2D |
|---|---|---|
| Arnés ligero | Barata | Arnés de tela gris con hebilla cuadrada y almohadilla verde. |
| Cargador equilibrado | Barata | Cargador corto azul mate con base blanca de goma. |
| Munición reforzada | Barata | Paquete cerrado de cartuchos con banda naranja. |
| Mira calibrada | Barata | Mira circular compacta con lente violeta. |
| Aislante básico | Barata | Ficha hexagonal blanca de cerámica con borde turquesa. |
| Arnés de campo | Media | Arnés de lona oliva cruzada con dos hebillas de acero. |
| Equipo de maniobra | Media | Par de módulos de tobillo con muelles visibles y cierres azules. |
| Munición de alto impacto | Media | Estuche rígido color cobre con ranuras y cierre negro. |
| Óptica afinada | Media | Visor rectangular de doble lente ámbar. |
| Revestimiento táctico | Media | Parche flexible de escamas gris oscuro con borde plateado. |
| Arnés pesado | Cara | Arnés carmesí con placas curvas y cierre verde luminoso. |
| Equipo de movilidad | Cara | Botas ligeras con aletas cortas y guías cian luminosas. |
| Munición de precisión | Cara | Estuche negro alargado con compartimentos dorados. |
| Revestimiento compuesto | Cara | Lámina oscura de capas superpuestas y núcleo opalino. |
| Núcleo elemental | Cara | Prisma translúcido suspendido en un aro con luces de colores. |

| placa | descripción para dibujo 2D |
|---|---|
| Ligera | Placa delgada de esquinas redondeadas, color pizarra y banda blanca. |
| Aislante | Placa de cerámica marfil con canales turquesa y bordes de goma. |
| Reforzada | Placa gruesa de acero oscuro con costillas visibles y esquinas cobrizas. |

Cada fila de la segunda tabla define la silueta de una placa de la tienda.

## 7. Elementales

Las estadísticas se centralizan aquí. Fuerza remite al arma incorporada. Defensa y Daño Elemental parten de sus valores globales.

| Elemental | elemento | rol | vitalidad_puntos | vida_maxima_pv | versatilidad_puntos | critico_pct | arma |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Prisma | Agua | Protectora | 6 | 840 | 5 | 6 | Escopeta de combate |
| Alca | Agua | Escaramuzador | 4 | 710 | 9 | 5 | Subfusil |
| Ignio | Fuego | Asalto | 7 | 905 | 3 | 5 | Ametralladora pesada |
| Averno | Fuego | Control | 5 | 775 | 4 | 7 | Lanzagranadas |
| Brote | Naturaleza | Soporte | 6 | 840 | 6 | 7 | Pistola básica |
| Savia | Naturaleza | Emboscadora | 4 | 710 | 6 | 8 | Doble revólver |
| Monolito | Tierra | Tanque | 10 | 1100 | 2 | 4 | Minigun |
| Estrato | Tierra | Tiradora | 4 | 710 | 5 | 10 | Rifle de tirador |
| Voltio | Rayo | Iniciador | 2 | 580 | 8 | 8 | Pistola pesada |
| Rebob | Rayo | Hostigador | 3 | 645 | 10 | 8 | Rifle semiautomático |

Cada fila es un perfil inicial de beta. Monolito concentra aguante, Alca y Rebob ganan movilidad y Estrato tiene el crítico más alto de partida.

### Prisma · Agua · Protectora

Surfista de vestuario veraniego, trenzas con mechas prismarina y colgante translúcido. Un delfín de agua sobre el hombro y gotas flotantes refuerzan su silueta. Escopeta de combate. Habilidades **Neblina**, **Ola** y **Cárcel Acuática**.

### Alca · Agua · Escaramuzador

Figura ninja de identidad ambigua con traje de neopreno oscuro, capucha y máscara inspirada en el alca torda, de pico corto y franja clara. El agua aparece bajo los pies y envuelve su cuerpo al embestir. Subfusil. Habilidades **Paso Acuático**, **Embestida Acuática** y **Cuerpo Gaseoso**.

### Ignio · Fuego · Asalto

Chico negro con uniforme de soldado, guantes gruesos y botas de campaña. Las llamas salen por costuras, hombros y antebrazos. Conserva una silueta militar al encenderse. Ametralladora pesada. Habilidades **Llamarada**, **Sobrecalentamiento** y **Fisión**.

### Averno · Fuego · Control

Motero punk de chaqueta de cuero, camiseta y accesorios con motivos diabólicos, collar de cadena y pinchos en lugar de pelo. El fuego se concentra en la botella, el Fénix y el sol que invoca. Lanzagranadas. Habilidades **Cóctel del Diablo**, **Fénix** y **Gran Sol**.

### Brote · Naturaleza · Soporte

Gemela alegre de Savia, con dos moños, cinturón de macetas y accesorios de herbolaria. Muchas raíces finas y hojas se enredan en prendas y complementos. Pistola básica. Habilidades **Raíces Curativas**, **Árbol de Sol** y **Florecer**.

### Savia · Naturaleza · Emboscadora

Comparte facciones con Brote. Tiene expresión triste, maquillaje gótico y ropa amplia, oscura y rota. Pocas raíces gruesas y marchitas se integran en el hombro y el abdomen con textura de corteza. Doble revólver. Habilidades **Raíces Mortífagas**, **Árbol Bajo Eclipse** y **Marchitar**.

### Monolito · Tierra · Tanque

Hombre fornido de torso descubierto, con indumentaria de inspiración mexica, textiles geométricos y tatuajes de piedra. En la forma de Gólem, las marcas se leen entre placas de roca. Minigun. Habilidades **Stonehenge**, **Tótem** y **Gólem**.

### Estrato · Tierra · Tiradora

Exploradora con chaqueta corta, pañuelo, cuerda, bolsillos de campo y cámara mineral plegable. Su equipo y su postura reflejan experiencia sobre el terreno. Rifle de tirador. Habilidades **Piedra en el Camino**, **Ojo en la Tierra** y **Cañón de Roca**.

### Voltio · Rayo · Iniciador

Chico de pelo largo con el cuerpo compuesto en gran parte de electricidad en movimiento. La silueta y el corte de la ropa siguen siendo distinguibles. Los ojos y el pelo brillan por encima del cuerpo. Pistola pesada. Habilidades **Relámpago**, **Bala Eléctrica** y **Gran Trueno**.

### Rebob · Rayo · Hostigador

Chico chulesco con ropa adolescente noventera, cortavientos holgado, zapatillas gruesas y auriculares. El poder se expresa mediante estelas, poses retrasadas y ropa arrastrada por la velocidad. Rifle semiautomático. Habilidades **Manos Rápidas**, **Retroceso** y **Hipertiempo**.

## 8. Tabla maestra de armas

| arma | elemental | daño_base_pv | cadencia_disparos_s | apuntado_s | recarga_s | cargador_disparos | reserva_disparos | alcance_optimo_m | multiplicador_cabeza |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Escopeta de combate | Prisma | 36 | 2 | 0,26 | 2,4 | 8 | 32 | 12 | 1,35 |
| Subfusil | Alca | 94 | 12 | 0,2 | 1,8 | 28 | 112 | 14 | 1,6 |
| Ametralladora pesada | Ignio | 112 | 9 | 0,38 | 3,8 | 65 | 130 | 26 | 1,55 |
| Lanzagranadas | Averno | 295 | 1,15 | 0,34 | 2,8 | 5 | 20 | 24 | — |
| Pistola básica | Brote | 122 | 5,5 | 0,16 | 1,45 | 14 | 56 | 17 | 1,7 |
| Doble revólver | Savia | 145 | 2,8 | 0,2 | 2,3 | 12 | 48 | 18 | 1,6 |
| Minigun | Monolito | 70 | 14 | 0,45 | 4,2 | 90 | 180 | 23 | 1,4 |
| Rifle de tirador | Estrato | 325 | 1,35 | 0,42 | 2,6 | 6 | 24 | 42 | 1,75 |
| Pistola pesada | Voltio | 225 | 3,2 | 0,23 | 1,9 | 8 | 32 | 22 | 1,75 |
| Rifle semiautomático | Rebob | 187 | 5 | 0,27 | 2,1 | 14 | 56 | 30 | 1,65 |

Daño base significa daño corporal a alcance óptimo. Prisma indica daño por perdigón y Savia indica daño por bala, con cadencia expresada en pulsaciones que disparan ambas armas. El lanzagranadas indica daño máximo de la explosión. Los tiempos se expresan antes de Versatilidad.

| entidad | parámetro | valor | unidad | estado |
| --- | --- | --- | --- | --- |
| Armas de bala | caida_lineal_hasta_multiplo_alcance_optimo | 2 | factor | Prueba |
| Armas de bala | daño_minimo_por_distancia | 65 | % | Prueba |
| Escopeta de combate | perdigones | 8 | por disparo | Prueba |
| Escopeta de combate | daño_corporal_total_optimo | 288 | PV | Prueba |
| Doble revólver | balas_por_pulsacion | 2 | balas | Prueba |
| Doble revólver | daño_corporal_total_optimo | 290 | PV | Prueba |
| Minigun | preparacion_del_giro | 0,35 | s | Prueba |
| Lanzagranadas | radio_explosion | 2,2 | m | Prueba |
| Lanzagranadas | daño_borde_explosion | 50 | % del máximo | Prueba |
| Lanzagranadas | radio_fuego | 1,8 | m | Prueba |
| Lanzagranadas | duracion_fuego | 3 | s | Prueba |
| Lanzagranadas | intervalo_pulso | 0,5 | s | Prueba |
| Lanzagranadas | daño_por_pulso | 20 | PV | Prueba |
| Lanzagranadas | alcance_maximo_proyectil | 32 | m | Prueba |

Cada fila define un parámetro de prueba. En armas de bala, el daño cae de forma lineal desde el alcance óptimo hasta el multiplicador de distancia indicado y conserva el mínimo más allá. El lanzagranadas usa caída radial por distancia al centro de la explosión. Prende el terreno dentro del área de fuego cuando hay superficie alcanzada. Los charcos de una misma fuente refrescan duración en zonas solapadas.

## 9. Tabla maestra de habilidades

| habilidad | elemental | clase | cargas_ronda | coste_definitiva_puntos | comportamiento |
|---|---|---|---:|---:|---|
| Neblina | Prisma | Normal | 1 | — | Esfera de niebla que bloquea la visión de ambos equipos. |
| Ola | Prisma | Normal | 1 | — | Ola en cono que ralentiza y enturbia la visión. Puede dispararse o dejarse colocada para activación remota. La versión colocada es destructible en beta. |
| Cárcel Acuática | Prisma | Definitiva | — | 8 | Atrapa y acaba ejecutando a los cautivos. Con el máximo de cautivos tarda el doble. Los cautivos pueden disparar y sus compañeros pueden romper la cárcel desde fuera. |
| Paso Acuático | Alca | Normal | 2 | — | Carrera acelerada sobre agua que amortigua las pisadas. Solo se oye de cerca o con poco ruido ambiente. |
| Embestida Acuática | Alca | Normal | 1 | — | Protección rompible alrededor del cuerpo. Puede disparar con dispersión de movimiento. El primer impacto inflige daño, empuja y aturde. Romper la protección deja el movimiento restante. |
| Cuerpo Gaseoso | Alca | Definitiva | — | 8 | Si muere durante la ventana activa, elige un lugar recorrido en la ronda y reaparece allí. El vapor anticipa la aparición en la versión de prueba. |
| Llamarada | Ignio | Normal | 1 | — | Ataque lineal cargado, lento, potente y de largo alcance, con función similar a un disparo de francotirador. |
| Sobrecalentamiento | Ignio | Normal | 1 | — | Aumenta la cadencia y permite disparar más balas. Al terminar hay una pausa de enfriamiento. |
| Fisión | Ignio | Definitiva | — | 8 | Carga con escudo rompible. Si se rompe, Ignio puede recibir daño. Al detonar pierde vida. En el anillo inmediato ejecuta. Los demás anillos aplican daño y aturdimiento decrecientes. Tras cobertura sólida queda mareo. También daña a aliados. |
| Cóctel del Diablo | Averno | Normal | 1 | — | Lanza una botella que explota y deja suelo en llamas. |
| Fénix | Averno | Normal | 1 | — | Controla el ave y ve desde ella. Deja un rastro de fuego mientras el cuerpo de Averno queda expuesto. |
| Gran Sol | Averno | Definitiva | — | 7 | Marca zonas en minimapa. Cada descarga hace daño de impacto y deja fuego. Los impactos sucesivos pueden volver a dañar. Las zonas de fuego superpuestas refrescan su duración sin sumar daño por segundo. |
| Raíces Curativas | Brote | Normal | 2 | — | Cura un porcentaje de la vida máxima del receptor. |
| Árbol de Sol | Brote | Normal | 1 | — | Envuelve al aliado, lo escuda y regenera vida. El árbol puede romperse. |
| Florecer | Brote | Definitiva | — | 8 | Canaliza junto al lugar de caída y revive al aliado con un porcentaje de su vida máxima. La floración avisa mientras ocurre. |
| Raíces Mortífagas | Savia | Normal | 2 | — | Trampas que se activan al pisarlas, se adhieren y dañan con el tiempo hasta romperse. |
| Árbol Bajo Eclipse | Savia | Normal | 1 | — | Atrapa y eleva al rival, haciéndolo visible. Si completa el ascenso, elimina sus mejoras temporales y lo deja caer con mareo. El árbol se puede destruir. |
| Marchitar | Savia | Definitiva | — | 8 | La visión continua habilita una marca visible para Savia. Puede moverse y disparar mientras observa. Al activar, avisa al rival y canaliza con el arma bajada. Perder visión en cualquier fase reinicia el progreso. Si completa la canalización, ejecuta. |
| Stonehenge | Monolito | Normal | 1 | — | Crea piedras que forman un muro y pueden romperse por separado. |
| Tótem | Monolito | Normal | 1 | — | Aumenta temporalmente la vida máxima y aporta escudo en su área. La curación puede llenar la vida adicional. Al salir, la vida actual se recorta al máximo correspondiente. |
| Gólem | Monolito | Definitiva | — | 8 | Transformación con reserva de vida propia y lanzamiento de rocas. Si la destruyen, Monolito vuelve con parte de su vida. Al caducar, recupera el porcentaje previo hasta el límite de prueba. |
| Piedra en el Camino | Estrato | Normal | 1 | — | Preselecciona al rival visible más cercano al centro de la mira, dentro del cono y alcance. Una flecha visible para Estrato indica el blanco. Al confirmar se valida y se detiene su movimiento. Puede seguir apuntando y disparando. Si queda sin blanco válido antes de confirmar, conserva la carga. |
| Ojo en la Tierra | Estrato | Normal | 1 | — | Coloca una cámara destructible en una superficie visible. Marca la última posición vista para su combinación con el cañón. |
| Cañón de Roca | Estrato | Definitiva | — | 7 | Convierte el rifle en un cañón de proyectiles de roca. Cada tiro tiene aviso, atraviesa pared y pierde daño al hacerlo. |
| Relámpago | Voltio | Normal | 1 | — | Marca impactos con aviso muy breve. El destello ciega fuera del impacto si se mira hacia él con visión directa. Dentro ciega y aturde aunque se mire en otra dirección. |
| Bala Eléctrica | Voltio | Normal | 1 | — | Cada impacto encadena al rival elegible más cercano. Conserva el daño en cada salto y puede continuar mientras encuentre blancos nuevos. Ningún blanco se repite en la misma cadena. |
| Gran Trueno | Voltio | Definitiva | — | 7 | Marca en minimapa una zona grande con aviso breve. Paraliza y vacía el cargador actual de todos los personajes dentro, incluidos usuario y aliados. Conserva la munición de reserva. Puede usarse desde el inicio de la fase activa. |
| Manos Rápidas | Rebob | Normal | 1 | — | Aumenta la cadencia y acelera la recarga durante una ventana temporal. |
| Retroceso | Rebob | Normal | 3 | — | Controla brevemente un doble para explorar o engañar. El doble carece de daño y el cuerpo real queda expuesto en el origen. |
| Hipertiempo | Rebob | Definitiva | — | 7 | Se mueve a gran velocidad y esquiva un número limitado de impactos de disparo mientras corre. Disparar cancela la protección. Puede recibir daño de zona y deja una estela visible. |

Cada fila define el kit y sus recursos. Las columnas de cargas y costes contienen valores de prueba. El comportamiento incorpora las correcciones del usuario y las soluciones de prototipo discutidas. Las magnitudes y las interacciones sin cerrar se recogen al final.

### Parámetros de habilidades

| entidad | parámetro | valor | unidad | estado |
|---|---|---:|---|---|
| Neblina | duracion | 6 | s | Prueba |
| Ola | duracion_estados | 2 | s | Prueba |
| Cárcel Acuática | cautivos_maximos | 2 | personajes | Acordado |
| Cárcel Acuática | ejecucion_un_cautivo | 3 | s | Prueba |
| Cárcel Acuática | ejecucion_dos_cautivos | 6 | s | Prueba |
| Paso Acuático | duracion | 2 | s | Prueba |
| Embestida Acuática | duracion_maxima | 1,25 | s | Prueba |
| Embestida Acuática | absorcion_vida_maxima | 30 | % | Prueba |
| Embestida Acuática | aturdimiento_choque | 0,4 | s | Prueba |
| Cuerpo Gaseoso | ventana_muerte | 6 | s | Prueba |
| Cuerpo Gaseoso | puntos_reaparicion_maximos | 3 | puntos | Prueba |
| Cuerpo Gaseoso | aviso_vapor | 1 | s | Prueba |
| Cuerpo Gaseoso | vida_maxima_al_volver | 50 | % | Prueba |
| Llamarada | preparacion | 0,7 | s | Prueba |
| Fisión | canalizacion | 2 | s | Prueba |
| Fisión | coste_vida_maxima | 50 | % | Prueba |
| Fisión | vida_minima_al_detonar | 1 | PV | Prueba |
| Fisión | aturdimiento_exterior_relativo_al_intermedio | 50 | % | Prueba |
| Cóctel del Diablo | duracion_fuego | 5 | s | Prueba |
| Fénix | duracion_control_maxima | 4 | s | Prueba |
| Gran Sol | descargas_maximas | 3 | descargas | Prueba |
| Gran Sol | aviso_impacto | 1,2 | s | Prueba |
| Raíces Curativas | curacion_vida_maxima | 25 | % | Prueba |
| Raíces Curativas | duracion_curacion | 2 | s | Prueba |
| Árbol de Sol | escudo_vida_maxima | 25 | % | Prueba |
| Árbol de Sol | regeneracion_vida_maxima_maxima | 20 | % | Prueba |
| Florecer | canalizacion | 2 | s | Prueba |
| Florecer | vida_maxima_al_volver | 50 | % | Prueba |
| Marchitar | observacion_continua | 3 | s | Prueba |
| Marchitar | canalizacion | 1 | s | Prueba |
| Stonehenge | bloques | 3 | bloques | Prueba |
| Tótem | aumento_vida_maxima_previa | 15 | % | Prueba |
| Tótem | escudo_vida_maxima_previa | 15 | % | Prueba |
| Gólem | duracion_maxima | 10 | s | Prueba |
| Gólem | reserva_sobre_vida_maxima | 150 | % | Prueba |
| Gólem | vida_maxima_al_ser_destruido | 50 | % | Prueba |
| Gólem | vida_maxima_al_caducar_tope | 50 | % | Prueba |
| Piedra en el Camino | inmovilizacion | 0,8 | s | Prueba |
| Cañón de Roca | disparos_maximos | 2 | disparos | Prueba |
| Cañón de Roca | ventana_disparo | 8 | s | Prueba |
| Cañón de Roca | paredes_por_disparo_maximas | 1 | pared | Prueba |
| Relámpago | impactos | 2 | impactos | Prueba |
| Relámpago | aviso | 0,35 | s | Prueba |
| Relámpago | aturdimiento_directo | 1,5 | s | Prueba |
| Bala Eléctrica | ventana_activa | 4 | s | Prueba |
| Bala Eléctrica | alcance_por_salto | 2,5 | m | Prueba |
| Gran Trueno | aviso | 0,6 | s | Prueba |
| Gran Trueno | paralisis | 2,5 | s | Prueba |
| Manos Rápidas | duracion | 7 | s | Prueba |
| Retroceso | control_doble_por_uso | 1,5 | s | Prueba |
| Hipertiempo | duracion | 7 | s | Prueba |
| Hipertiempo | impactos_evitables_maximos | 2 | impactos | Prueba |

Cada fila representa una magnitud independiente. Los tiempos pueden cambiar con las pruebas. El mínimo de Fisión es un suelo de supervivencia expresado en PV, mientras que el coste de la habilidad sigue siendo un porcentaje de vida máxima.

### Parámetros adicionales de beta

| entidad | parámetro | valor | unidad | estado |
|---|---|---:|---|---|
| Neblina | radio | 3,5 | m | Prueba |
| Neblina | alcance_colocacion | 16 | m | Prueba |
| Ola | alcance | 10 | m | Prueba |
| Ola | angulo_total_cono | 65 | grados | Prueba |
| Ola | ralentizacion | 25 | % | Prueba |
| Ola | resistencia_trampa | 140 | PV | Prueba |
| Ola | tiempo_colocacion | 0,5 | s | Prueba |
| Cárcel Acuática | alcance | 14 | m | Prueba |
| Cárcel Acuática | radio_captura | 2,1 | m | Prueba |
| Cárcel Acuática | resistencia | 420 | PV | Prueba |
| Paso Acuático | velocidad_adicional | 18 | % | Prueba |
| Paso Acuático | radio_audible_maximo | 4 | m | Prueba |
| Embestida Acuática | velocidad_adicional | 25 | % | Prueba |
| Embestida Acuática | daño_choque | 105 | PV | Prueba |
| Embestida Acuática | empuje | 1,4 | m | Prueba |
| Cuerpo Gaseoso | tiempo_eleccion_tras_caer | 4 | s | Prueba |
| Cuerpo Gaseoso | separacion_puntos_minima | 6 | m | Prueba |
| Llamarada | daño | 440 | PV | Prueba |
| Llamarada | alcance | 45 | m | Prueba |
| Llamarada | anchura_total | 0,6 | m | Prueba |
| Sobrecalentamiento | duracion | 5 | s | Prueba |
| Sobrecalentamiento | cadencia_adicional | 20 | % | Prueba |
| Sobrecalentamiento | cartuchos_temporales | 18 | cartuchos | Prueba |
| Sobrecalentamiento | enfriamiento_sin_disparo | 0,8 | s | Prueba |
| Fisión | resistencia_escudo | 35 | % de vida máxima | Prueba |
| Fisión | radio_central | 1,8 | m | Prueba |
| Fisión | radio_intermedio_exterior | 4,5 | m | Prueba |
| Fisión | radio_maximo | 7 | m | Prueba |
| Fisión | daño_intermedio | 480 | PV | Prueba |
| Fisión | daño_exterior | 240 | PV | Prueba |
| Fisión | aturdimiento_intermedio | 1,6 | s | Prueba |
| Fisión | aturdimiento_exterior | 0,8 | s | Prueba |
| Fisión | mareo_tras_cobertura | 0,4 | s | Prueba |
| Fisión | daño_aliado_relativo | 35 | % | Prueba |
| Cóctel del Diablo | alcance | 18 | m | Prueba |
| Cóctel del Diablo | radio | 3 | m | Prueba |
| Cóctel del Diablo | daño_impacto | 80 | PV | Prueba |
| Cóctel del Diablo | daño_por_pulso | 30 | PV | Prueba |
| Fénix | radio_rastro | 1,1 | m | Prueba |
| Fénix | duracion_rastro | 2,5 | s | Prueba |
| Fénix | daño_por_pulso | 25 | PV | Prueba |
| Fénix | resistencia | 120 | PV | Prueba |
| Fénix | velocidad | 8 | m/s | Prueba |
| Gran Sol | seleccion_maxima | 6 | s | Prueba |
| Gran Sol | separacion_minima_descargas | 0,75 | s | Prueba |
| Gran Sol | radio_impacto_y_fuego | 3 | m | Prueba |
| Gran Sol | daño_impacto | 220 | PV | Prueba |
| Gran Sol | duracion_fuego | 4 | s | Prueba |
| Gran Sol | daño_por_pulso | 35 | PV | Prueba |
| Fuego de Averno | intervalo_pulso | 0,5 | s | Prueba |
| Raíces Curativas | alcance | 12 | m | Prueba |
| Árbol de Sol | alcance | 12 | m | Prueba |
| Árbol de Sol | duracion | 5 | s | Prueba |
| Árbol de Sol | resistencia | 260 | PV | Prueba |
| Florecer | alcance | 2,5 | m | Prueba |
| Raíces Mortífagas | alcance_colocacion | 8 | m | Prueba |
| Raíces Mortífagas | radio_activacion | 1,1 | m | Prueba |
| Raíces Mortífagas | duracion_daño | 3 | s | Prueba |
| Raíces Mortífagas | daño_por_pulso | 32 | PV | Prueba |
| Raíces Mortífagas | intervalo_pulso | 0,5 | s | Prueba |
| Raíces Mortífagas | resistencia | 120 | PV | Prueba |
| Árbol Bajo Eclipse | alcance_colocacion | 10 | m | Prueba |
| Árbol Bajo Eclipse | radio_activacion | 1,2 | m | Prueba |
| Árbol Bajo Eclipse | duracion_elevacion | 2,4 | s | Prueba |
| Árbol Bajo Eclipse | altura_maxima | 2 | m | Prueba |
| Árbol Bajo Eclipse | mareo_caida | 0,5 | s | Prueba |
| Árbol Bajo Eclipse | resistencia | 240 | PV | Prueba |
| Marchitar | alcance | 25 | m | Prueba |
| Stonehenge | alcance_colocacion | 10 | m | Prueba |
| Stonehenge | ancho_por_bloque | 1,5 | m | Prueba |
| Stonehenge | altura_por_bloque | 2,25 | m | Prueba |
| Stonehenge | profundidad_por_bloque | 0,7 | m | Prueba |
| Stonehenge | duracion | 12 | s | Prueba |
| Stonehenge | resistencia_por_bloque | 320 | PV | Prueba |
| Tótem | radio | 4,5 | m | Prueba |
| Tótem | alcance_colocacion | 6 | m | Prueba |
| Tótem | duracion | 9 | s | Prueba |
| Tótem | resistencia | 300 | PV | Prueba |
| Gólem | daño_roca_directo | 230 | PV | Prueba |
| Gólem | radio_salpicadura | 1,8 | m | Prueba |
| Gólem | daño_salpicadura | 95 | PV | Prueba |
| Gólem | cadencia | 0,8 | rocas/s | Prueba |
| Gólem | alcance | 22 | m | Prueba |
| Piedra en el Camino | alcance | 22 | m | Prueba |
| Piedra en el Camino | semiangulo_seleccion | 9 | grados | Prueba |
| Ojo en la Tierra | alcance_colocacion | 18 | m | Prueba |
| Ojo en la Tierra | duracion | 20 | s | Prueba |
| Ojo en la Tierra | resistencia | 100 | PV | Prueba |
| Ojo en la Tierra | alcance_vision | 18 | m | Prueba |
| Ojo en la Tierra | angulo_total_vision | 80 | grados | Prueba |
| Ojo en la Tierra | duracion_marca_ultima_posicion | 1,5 | s | Prueba |
| Cañón de Roca | daño_impacto | 600 | PV | Prueba |
| Cañón de Roca | perdida_penetracion | 35 | % | Prueba |
| Cañón de Roca | espesor_maximo_penetrable | 0,9 | m | Prueba |
| Cañón de Roca | alcance | 45 | m | Prueba |
| Cañón de Roca | aviso_por_disparo | 0,65 | s | Prueba |
| Relámpago | alcance_marcado | 22 | m | Prueba |
| Relámpago | radio_impacto | 1,5 | m | Prueba |
| Relámpago | radio_destello | 9 | m | Prueba |
| Relámpago | semiangulo_mirada | 45 | grados | Prueba |
| Relámpago | duracion_cegado_directo | 1,5 | s | Prueba |
| Relámpago | duracion_cegado_visto | 1 | s | Prueba |
| Gran Trueno | alcance_marcado | 32 | m | Prueba |
| Gran Trueno | radio | 5,5 | m | Prueba |
| Manos Rápidas | cadencia_adicional | 20 | % | Prueba |
| Manos Rápidas | reduccion_tiempo_recarga | 30 | % | Prueba |
| Retroceso | velocidad_doble_relativa | 100 | % | Prueba |
| Hipertiempo | velocidad_adicional | 24 | % | Prueba |
| Movimiento | tope_bonificacion_total | 35 | % | Prueba |
| Recarga | reduccion_total_maxima | 50 | % | Prueba |

Cada fila fija un valor inicial de prueba. Los daños están expresados antes de afinidad, Defensa y protección. Los alcances son distancias máximas, salvo cuando se indica un radio o anchura. Los aumentos de movimiento se suman antes del tope y las reducciones de tiempo de recarga se suman antes de su propio tope.

### Selección de objetivos e interacciones

- **Prisma.** Ola colocada persiste hasta dispararse, romperse o acabar la ronda. Cárcel Acuática fija el reloj al cerrar, admite disparos desde dentro y solo recibe daño de compañeros de los cautivos desde fuera. Si un cautivo muere por otra fuente, el reloj del otro se mantiene. Si se rompe la burbuja, salen los supervivientes.
- **Alca.** Cuerpo Gaseoso registra posiciones válidas recorridas por el personaje, separadas por la distancia de la tabla. Presenta hasta el máximo fijado y descarta puntos ocupados o inválidos al confirmar. Sin punto válido o con elección caducada, se mantiene la baja. El reloj de elección comienza al caer.
- **Ignio.** Los cartuchos de Sobrecalentamiento se añaden temporalmente y se retira el sobrante sin usar al terminar. El disparo vuelve tras el enfriamiento. En Fisión el centro ejecuta a enemigos al descubierto. Para aliados, el centro usa el daño intermedio como base y aplica la reducción de daño aliado. El coste propio se liquida aparte. La rotura del escudo hace vulnerable a Ignio y la muerte cancela la detonación.
- **Averno.** Los rastros y charcos de una misma habilidad refrescan duración en el área solapada. Destruir el Fénix devuelve el control al personaje y mantiene el fuego ya colocado. Gran Sol permite marcar las zonas durante la ventana de selección y resuelve las descargas en orden con la separación mínima indicada.
- **Brote.** Raíces Curativas y Árbol de Sol seleccionan un aliado vivo visible cerca de la mira. Florecer necesita visión del lugar de caída y se interrumpe al morir Brote, al sufrir un estado que impida canalizar o al perder el alcance o la visión.
- **Savia.** Raíces Mortífagas se pueden romper antes o después de adherirse. El Árbol Bajo Eclipse elimina mejoras temporales de habilidades al completar la elevación, excluidas las estadísticas pasivas del equipo y la placa. Marchitar sigue a un blanco marcado por la mira y exige visión directa de su cabeza o torso. Niebla y cobertura sólida interrumpen la observación o canalización. Cambiar de blanco reinicia el progreso.
- **Monolito.** Tótems solapados refrescan el efecto dentro de su cobertura sin acumular ni renovar el escudo agotado. Las rocas de Gólem aplican daño directo al blanco y salpicadura a los demás en radio. El retorno usa la regla porcentual de la tabla, incluso con poca vida inicial.
- **Estrato.** Si dos blancos empatan en distancia a la mira, Piedra en el Camino mantiene la selección previa mientras siga siendo válida. Ojo en la Tierra muestra la vista a Estrato y comparte con el equipo la última posición vista, sin seguimiento tras cobertura. Cañón de Roca solo atraviesa superficies marcadas como penetrables por el mapa y dentro del espesor permitido.
- **Voltio.** Bala Eléctrica exige línea libre entre saltos y recalcula un crítico por nuevo blanco. Relámpago exige visión directa hacia el destello para cegar fuera del impacto. Gran Trueno afecta dentro del área aunque el personaje esté tras cobertura.
- **Rebob.** El doble solo se mueve y observa. La estela visual lo distingue y el cuerpo real conserva su exposición. Hipertiempo consume una esquiva al evitar un disparo que habría impactado mientras corre. En una escopeta, los perdigones de un mismo disparo consumen una sola esquiva. Los daños de área pueden alcanzarle.

## 10. Interfaz y flujo del jugador

- **Sala o lobby.** Invitar amigos, elegir formato, ver los equipos y arrancar la partida. En personalizada se puede mover jugadores entre equipos. El flujo de sala se puede probar con jugadores de prueba mientras se decide la conexión real de invitaciones.
- **Selección.** Mostrar tipo, rol, estadísticas, arma y habilidades. Bloquear el tipo ya elegido por un compañero. La selección queda fija para la partida.
- **Compra.** Mostrar créditos, huecos, placa restante, objetos por gama, fichas y devolución de compras elegibles. Al cerrar el tiempo se entra en combate.
- **HUD de combate.** Vida, placa y escudos, munición, cargas, puntos de definitiva, objetivo y reloj. Mostrar el daño causado al impactar y distinguir críticos con color más vivo y texto resaltado. La cifra usa daño efectivo aplicado a las reservas, incluido lo absorbido por placa y escudo.
- **Señales.** Flecha de Piedra en el Camino, marca y aviso de Marchitar, minimapas para Gran Sol y Gran Trueno, marcado de Relámpago y selección de lugar de Cuerpo Gaseoso.
- **Flujo.** Sala → selección → compra → combate → cierre de ronda → compra siguiente o resultado de partida.

## 11. Requisitos técnicos conocidos

- **Motor y ubicación.** Unity. Guillermo creará el proyecto dentro de la carpeta de trabajo `!ELEMENTALFPS`.
- **Prioridad de beta.** Validar personajes, armas, habilidades, reglas de ronda, mapas y compra en un entorno de prueba. La sala sirve para recorrer el flujo y configurar los equipos.
- **Multijugador.** El diseño admite equipos e invitaciones. El multijugador online real y la integración de invitaciones se planificarán después de validar el combate.
- **Datos.** Las tablas separan valores, unidades y comportamiento. El formato final de datos, la arquitectura de red y las plataformas quedan pendientes.

## 12. PENDIENTE / A DECIDIR

- **Objetivo de plantado.** ¿Qué nombre, aspecto y efecto visual tendrá el dispositivo ficticio que se planta en la partida? Los artefactos de compra ya tienen fichas en la sección de tienda.
- **Plataformas y datos.** ¿Qué plataformas y objetivos de rendimiento se fijan y qué formato de datos e identificadores técnicos se usarán en Unity?

El trasfondo se incorporará en una fase posterior. El multijugador online se abordará después de desarrollar una beta funcional. Los mapas pasan a montaje y pruebas con los planos de la sección de partida.

## 13. Glosario

- **ELEMENTALFPS.** Nombre del proyecto.
- **Elemental.** Personaje jugable con elemento, rol, arma incorporada y habilidades.
- **Elemento.** Agua, Fuego, Naturaleza, Tierra o Rayo.
- **PV.** Puntos de vida. La vida máxima es la referencia de curación porcentual, escudos de habilidad y regresos.
- **Vitalidad, Fuerza, Versatilidad y Crítico.** Estadísticas principales.
- **Defensa.** Modificador porcentual de daño recibido.
- **Daño Elemental.** Puntos porcentuales que refuerzan la ventaja elemental.
- **Artefacto de compra.** Objeto pasivo de gama barata, media o cara que modifica estadísticas.
- **Objetivo de plantado.** Dispositivo ficticio de la ronda que ataque planta y defensa puede desactivar.
- **Placa.** Compra de absorción de daño que agota su propia reserva.
- **Escudo.** Protección concedida por una habilidad.
- **Carga.** Uso disponible de una habilidad normal.
- **Puntos de definitiva.** Recurso acumulable entre rondas para activar la definitiva.
- **Ejecución.** Eliminación al completar la condición de una habilidad.
- **Personajes y habilidades.** Usar los nombres escritos en las secciones de Elementales y tabla maestra. Los identificadores de código están por fijar.

## Riesgos e inconsistencias de balance

- **Vida y placas.** La diferencia entre Voltio y Monolito puede ampliar mucho el número de impactos necesarios. Una placa porcentual y la curación porcentual entregan más PV absolutos al personaje con mayor vida.
- **Curación y regreso.** Tótem, Árbol de Sol y Florecer pueden concentrar demasiado aguante en una misma composición. La relación entre vida adicional, absorción y curación afecta a ese resultado.
- **Ventaja elemental.** Si un enfrentamiento favorece al mismo personaje en el daño que da y recibe, la elección de elemento puede condicionar el duelo antes de comprar o disparar.
- **Críticos.** Las armas lentas producen picos más grandes. El crítico, la mejora de Fuerza y la afinidad pueden coincidir y reducir de golpe el número de impactos necesarios.
- **Cárcel Acuática.** Atrapar a más rivales prolonga la ventana de rescate y también el tiempo durante el que quedan bajo control. La resistencia de la cárcel y las acciones permitidas dentro cambian mucho su valor.
- **Marchitar y Árbol Bajo Eclipse.** El árbol puede garantizar demasiado tiempo de visión. Su resistencia y duración determinarán si el rival tiene una oportunidad efectiva de cortar la ejecución.
- **Gran Trueno y movilidad.** Un aviso corto y una parálisis larga pueden resolver una entrada si el compañero ya estaba colocado. En el extremo opuesto, el equipo puede gastar una definitiva sobre rivales cubiertos y sin forma de capitalizarla.
- **Bala Eléctrica.** Una cadena con el daño completo puede multiplicar mucho el valor de una sola bala contra un grupo cerrado. El radio y la interacción con cobertura son decisivos.
- **Ojo en la Tierra y Cañón de Roca.** Una cámara que dé seguimiento en tiempo real podría convertir la penetración de paredes en bajas demasiado fiables.
- **Gólem y Fisión.** Un retorno fijo en porcentaje puede recompensar perder la forma de Gólem estando antes herido. El suelo de supervivencia de Fisión permite detonar desde muy poca vida y merece una prueba específica.
- **Tienda.** Si una compra cambia sistemáticamente el número de impactos para matar, puede desplazar a opciones de movilidad o crítico aunque sus porcentajes parezcan pequeños.

## Resumen reutilizable

ELEMENTALFPS es un FPS táctico por rondas con estadísticas de RPG y desarrollo en Unity.  
El plantel reúne Agua, Fuego, Naturaleza, Tierra y Rayo, con personajes de roles y estilos propios.  
Cada Elemental lleva un arma incorporada, habilidades normales y una definitiva.  
Vitalidad fija la vida, Fuerza viene del arma, Versatilidad modifica movimiento y recarga, y Crítico se tira por impacto elegible.  
Defensa modifica el daño recibido y Daño Elemental refuerza las ventajas entre tipos.  
Al comienzo de cada ronda se puede comprar equipo pasivo, incluida una placa opcional que ocupa un hueco.  
La coordinación entre armas, personajes, compras y habilidades debe cambiar cómo se juega cada ronda.  
Incluye partidas de equipos y sala personalizada, objetivo de plantado y una economía persistente por rondas.  
La beta prioriza validar el combate y los mapas. La conexión online se planificará después.

# ELEMENTALFPS — Documento de Diseño (GDD)

**Convención de lectura.** Las reglas acordadas se describen en su sección. **Prueba** identifica valores de prototipo ya planteados en la conversación, sujetos a validación. **Propuesta** identifica una opción discutida que requiere confirmación. **Pendiente** indica que falta una decisión. En las tablas, **—** significa que el campo no aplica. Los porcentajes relativos se distinguen de los puntos porcentuales (pp).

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

La partida se juega por rondas. Cada ronda comienza con compra y continúa con una fase activa. La base es una vida por ronda con excepciones de resurrección. Florecer y Cuerpo Gaseoso comparten el límite por personaje indicado en la tabla. Los formatos solicitados para el GDD quedan registrados como candidatos hasta cerrar sus reglas.

| entidad | parámetro | valor | unidad | estado |
|---|---|---:|---|---|
| Formato 2v2 | jugadores_por_equipo | 2 | jugadores | Pendiente |
| Formato 4v4 | jugadores_por_equipo | 4 | jugadores | Pendiente |
| Ronda | vidas_iniciales | 1 | vida por personaje | Base de diseño |
| Ronda | regresos_maximos | 1 | regreso por personaje | Base de diseño |
| Habilidad normal | cargas_por_defecto | 1 | carga por ronda | Prueba |
| Definitiva | puntos_inicio_partida | 0 | puntos | Prueba |
| Definitiva | puntos_base_cierre | 1 | punto por ronda | Prueba |
| Definitiva | puntos_extra_maximos | 1 | punto por ronda | Prueba |
| Definitiva | usos_maximos | 1 | uso por ronda | Prueba |
| Definitiva | ventana_contribucion | 5 | s | Prueba |

La tabla recoge formatos y recursos. Las cargas normales se reponen al comenzar la ronda. Los puntos de definitiva se conservan entre rondas, se abonan al cierre y se acumulan hasta el coste de la habilidad. El extra se propuso para baja, acción de objetivo o contribución directa con una habilidad, como curar al aliado que remata o atrapar al enemigo eliminado. Los puntos se gastan al comprometer la definitiva. Si el rival interrumpe una canalización comprometida, se consumen. En habilidades con apuntado previo se puede cancelar antes de confirmar. Objetivo, victoria y desempate siguen pendientes.

## 4. Sistema de tipos

Los elementos son **Agua, Fuego, Naturaleza, Tierra y Rayo**. Los modificadores se conocen y los emparejamientos concretos quedan por decidir.

| entidad | parámetro | valor | unidad | estado |
|---|---|---:|---|---|
| Elemental con ventaja | daño_infligido_base | +15 | % | Acordado |
| Elemental con ventaja | daño_recibido_base | −15 | % | Acordado |
| Daño Elemental | valor_inicial | 0 | pp | Acordado |

La tabla se lee desde el punto de vista del personaje con ventaja. Sus puntos de Daño Elemental aumentan el bono al infligir daño y la reducción al recibirlo. Si el personaje tiene puntos positivos, el bono ofensivo es la ventaja base más sus puntos y la reducción defensiva es la misma magnitud con signo negativo. Queda por cerrar cómo se combinan ambas ramas cuando se evalúa un impacto concreto.

| Atacante / defensor | Agua | Fuego | Naturaleza | Tierra | Rayo |
|---|---|---|---|---|---|
| Agua | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente |
| Fuego | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente |
| Naturaleza | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente |
| Tierra | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente |
| Rayo | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente |

Cada celda representa un emparejamiento dirigido. El alcance propuesto para la beta incluye habilidades de daño elemental y disparos modificados por poderes como Bala Eléctrica. La aplicación a armas normales requiere confirmación. Las ejecuciones se resuelven al cumplir su condición de habilidad.

## 5. Estadísticas

| Estadística | Definición y cálculo |
|---|---|
| Vitalidad | Determina los PV máximos. Se suman los PV base de fórmula y los PV por punto de Vitalidad. |
| Fuerza | Proviene del arma. Representa el daño base al cuerpo a distancia óptima. Las compras de Fuerza modifican ese daño en porcentaje. En escopetas se distingue daño por perdigón y total con todos los impactos. |
| Versatilidad | Modifica velocidad de movimiento y tiempo de recarga respecto al valor de referencia. Los modificadores se aplican sobre los valores base correspondientes. Tiempo de apuntado y cadencia pertenecen a la ficha del arma. |
| Crítico | Tirada por bala que impacta al cuerpo. En escopetas se tira por disparo y el resultado se aplica al daño de los perdigones que acierten al cuerpo. Los impactos en la cabeza usan el multiplicador del arma. |
| Defensa | Porcentaje inicial neutro. Un valor positivo reduce el daño recibido. Un valor negativo lo aumenta. El factor es la unidad menos Defensa expresada como fracción. |
| Daño Elemental | Puntos porcentuales que refuerzan la ventaja ofensiva y defensiva según la sección de tipos. |

Cada fila define una estadística. Potencia, Precisión y Sigilo como estadísticas independientes se sustituyeron en la revisión del sistema. El sigilo de Alca se expresa en su comportamiento y habilidades.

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

La tabla contiene los parámetros de las fórmulas. Para Versatilidad se multiplica la distancia a la referencia por el cambio por punto. El daño de un crítico equivale al daño elegible multiplicado por la unidad más el bono de crítico. En media, la mejora relativa es la probabilidad por el bono. Las combinaciones excepcionales de crítico pueden superar el límite de compras normales si su coste, ventana o condición compensan la ventaja. Sus reglas aún están abiertas.

Para el daño, Fuerza ajusta el valor base del arma. La zona de impacto, distancia y crítico se determinan según el arma y el impacto. Defensa modifica el daño antes de descontar la placa. Los factores de afinidad, sus límites y el orden completo se cierran en pendientes. Curación, escudos de habilidad y vida al reaparecer se calculan sobre un porcentaje de la vida máxima correspondiente.

## 6. Fase de compra y economía

La fase de compra abre cada ronda. Los huecos son compartidos. Se pueden equipar dos objetos pasivos o una placa y un objeto pasivo. La placa absorbe daño hasta agotarse y ocupa un hueco. Los objetos con habilidades activas se reservan para después de la beta.

| entidad | parámetro | valor | unidad | estado |
|---|---|---:|---|---|
| Tienda | huecos_compartidos | 2 | huecos | Acordado |
| Tienda | placas_maximas | 1 | placa | Acordado |
| Tienda | presupuesto_ronda | Pendiente | moneda | Pendiente |

La tabla fija la capacidad de compra. Se planteó un presupuesto igual por ronda como punto de partida para las pruebas. Ingresos por resultado y ahorro requieren decisión.

| entidad | parámetro | valor | unidad | coste_moneda | estado |
|---|---|---:|---|---|---|
| Placa ligera | absorcion_vida_maxima | 12 | % | Pendiente | Propuesta |
| Placa aislante | absorcion_vida_maxima | 8 | % | Pendiente | Propuesta |
| Placa aislante | reduccion_bono_elemental_recibido | 5 | pp | Pendiente | Propuesta |
| Cargador equilibrado | versatilidad | +1 | punto | Pendiente | Propuesta |
| Munición reforzada | fuerza | +4 | % | Pendiente | Propuesta |
| Mira calibrada | probabilidad_critico | +3 | pp | Pendiente | Propuesta |

Cada fila representa un efecto del catálogo de ejemplo. La protección elemental de la Placa aislante se planteó mientras la placa siga en pie. Estos ejemplos requieren confirmación como catálogo de beta.

## 7. Elementales

Las estadísticas se centralizan aquí. Fuerza remite al arma incorporada y sus valores de daño siguen pendientes. Defensa y Daño Elemental parten de sus valores globales. La tabla conserva los anclajes de vida de la última revisión. Los perfiles anteriores pertenecían a otro sistema y no proporcionan valores definitivos para este.

| Elemental | elemento | rol | vitalidad_puntos | vida_maxima_pv | versatilidad_puntos | critico_pct | arma |
|---|---|---|---:|---:|---:|---:|---|
| Prisma | Agua | Protectora | Pendiente | Pendiente | Pendiente | Pendiente | Escopeta de combate |
| Alca | Agua | Escaramuzador | Pendiente | Pendiente | Pendiente | Pendiente | Subfusil |
| Ignio | Fuego | Asalto | Pendiente | Pendiente | Pendiente | Pendiente | Ametralladora pesada |
| Averno | Fuego | Control | Pendiente | Pendiente | Pendiente | Pendiente | Lanzagranadas |
| Brote | Naturaleza | Soporte | 6 | 840 | Pendiente | Pendiente | Pistola básica |
| Savia | Naturaleza | Emboscadora | Pendiente | Pendiente | Pendiente | Pendiente | Doble revólver |
| Monolito | Tierra | Tanque | 10 | 1100 | Pendiente | Pendiente | Minigun |
| Estrato | Tierra | Tiradora | Pendiente | Pendiente | Pendiente | Pendiente | Rifle de tirador |
| Voltio | Rayo | Iniciador | 2 | 580 | Pendiente | Pendiente | Pistola pesada |
| Rebob | Rayo | Hostigador | Pendiente | Pendiente | Pendiente | Pendiente | Rifle semiautomático |

Cada ficha usa el perfil de su fila. Alca y Rebob se plantearon con Versatilidad alta y Estrato con crítico alto. Monolito representa el extremo de aguante y Voltio el perfil frágil y rápido.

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

| arma | elemental | daño_base_pv | cadencia_disparos_s | apuntado_s | recarga_s | cargador_disparos | alcance_m | multiplicador_cabeza | perfil |
|---|---|---|---|---|---|---|---|---|---|
| Escopeta de combate | Prisma | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente | Alcance medio y cadencia superior a una escopeta normal. |
| Subfusil | Alca | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente | Arma compacta. |
| Ametralladora pesada | Ignio | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente | Ametralladora de estilo militar, referencia M249 SAW. |
| Lanzagranadas | Averno | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente | Arma de lanzamiento. |
| Pistola básica | Brote | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente | Pistola compacta. |
| Doble revólver | Savia | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente | Dos revólveres. |
| Minigun | Monolito | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente | Arma pesada rotatoria. |
| Rifle de tirador | Estrato | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente | Cañón de Roca modifica temporalmente el rifle. |
| Pistola pesada | Voltio | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente | Pistola pesada, referencia Desert Eagle. |
| Rifle semiautomático | Rebob | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente | Pendiente | Rifle semiautomático, referencia Guardian. |

Cada fila identifica el arma incorporada y los campos numéricos por definir. En la escopeta, el daño base se desglosará por perdigón y por disparo completo. La tabla describe armas del juego.

## 9. Tabla maestra de habilidades

| habilidad | elemental | clase | cargas_ronda | coste_definitiva_puntos | comportamiento |
|---|---|---|---:|---:|---|
| Neblina | Prisma | Normal | 1 | — | Esfera de niebla que bloquea la visión de ambos equipos. |
| Ola | Prisma | Normal | 1 | — | Ola en cono que ralentiza y enturbia la visión. Puede dispararse o dejarse colocada para activación remota. La versión colocada es destructible en la propuesta de prueba. |
| Cárcel Acuática | Prisma | Definitiva | — | 8 | Atrapa y acaba ejecutando a los cautivos. Con el máximo de cautivos tarda el doble. Permitir disparar desde dentro y romper la cárcel desde fuera son propuestas de prueba. |
| Paso Acuático | Alca | Normal | 2 | — | Carrera acelerada sobre agua que amortigua las pisadas. Solo se oye de cerca o con poco ruido ambiente. |
| Embestida Acuática | Alca | Normal | 1 | — | Protección rompible alrededor del cuerpo. Puede disparar con dispersión de movimiento. El primer impacto inflige daño, empuja y aturde. Romper la protección deja el movimiento restante. |
| Cuerpo Gaseoso | Alca | Definitiva | — | 8 | Si muere durante la ventana activa, elige un lugar recorrido en la ronda y reaparece allí. El vapor anticipa la aparición en la versión de prueba. |
| Llamarada | Ignio | Normal | 1 | — | Ataque lineal cargado, lento, potente y de largo alcance, con función similar a un disparo de francotirador. |
| Sobrecalentamiento | Ignio | Normal | 1 | — | Aumenta la cadencia y permite disparar más balas. Se planteó una pausa de enfriamiento al terminar. |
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
| Ojo en la Tierra | Estrato | Normal | 1 | — | Coloca una cámara destructible en una superficie visible. Se planteó marcar la última posición vista para su combinación con el cañón. |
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

Cada fila representa una magnitud independiente. Los tiempos pueden cambiar con las pruebas. Los parámetros de daño directo, alcance y resistencia de estructuras que todavía carecen de valor se identifican en pendientes. El mínimo de Fisión es un suelo de supervivencia expresado en PV, mientras que el coste de la habilidad sigue siendo un porcentaje de vida máxima.

## 10. Interfaz y flujo del jugador

- **Compra.** Interfaz al inicio de ronda para elegir placa y objetos pasivos dentro de los huecos compartidos. La ficha de arma va con el personaje y presenta Fuerza, apuntado y cadencia. Las descripciones de tienda indican a qué estadística afectan.
- **HUD.** La mira sirve de referencia para la flecha de Piedra en el Camino. Marchitar muestra la marca de objetivo a Savia al completar la observación y avisa al rival al empezar la ejecución. Se planteó mostrar curaciones tanto en porcentaje como en PV.
- **Mapa y minimapa.** Gran Sol y Gran Trueno usan minimapa para seleccionar impactos o zona. Relámpago marca impactos en el mapa. Cuerpo Gaseoso ofrece lugares recorridos esa ronda al activar el regreso.
- **Flujo conocido.** Compra → fase activa → cierre de ronda y acreditación de puntos → siguiente ronda cuando corresponda. Navegación de menús, indicadores persistentes y pantalla de resultado siguen pendientes.

## 11. Requisitos técnicos conocidos

- **Motor.** Unity.
- **Juego.** Multijugador por equipos, con combate en primera persona y partidas por rondas.
- **Datos.** Las tablas agrupan parámetros por entidad y unidad para su conversión posterior. ScriptableObjects y JSON son formatos mencionados. La elección y el esquema final siguen abiertos.
- **Presentación.** Las señales visuales y sonoras forman parte de la lectura de habilidades. Alca requiere pasos y movimiento acuático discretos. Voltio y Rebob requieren efectos diferenciados de electricidad y velocidad.
- **Plataforma y red.** Plataformas, método de conexión, autoridad de red y objetivos de rendimiento siguen pendientes.

## 12. PENDIENTE / A DECIDIR

### Partida y ambientación

- ¿Cuáles de los formatos de la sección de partida entran en la beta y comparten reglas?
- ¿Qué objetivo tiene cada equipo y qué eventos ganan o terminan una ronda, incluida la eliminación del equipo mientras hay un regreso pendiente?
- ¿Cuántas rondas se juegan, cuánto duran compra y combate, y cómo se resuelve un empate de ronda o partida?
- ¿Cuándo se selecciona o cambia de Elemental y se permiten personajes duplicados por equipo?
- ¿Qué mapas entran en la beta y qué trasfondo común conecta a los Elementales?
- ¿Se confirma el modelo de puntos y qué acciones de objetivo y contribuciones exactas cuentan para el extra?

### Estadísticas, tipos y armas

- ¿Qué pares de elementos tienen ventaja, qué sucede en un espejo o cruce neutral y qué estado tiene el lado desfavorecido?
- ¿La afinidad afecta solo al daño de habilidades y disparos modificados, o también al armamento normal?
- ¿Cómo se resuelve un impacto cuando intervienen a la vez la ventaja ofensiva, la defensiva y la protección de una placa? ¿Qué topes, orden de aplicación y redondeo usa el cálculo final?
- ¿Qué límites tienen Defensa y Daño Elemental, y cómo se aplican sus valores negativos?
- ¿Qué Vitalidad, Versatilidad y Crítico se fijan para cada Elemental? ¿Qué valores mínimos y máximos pueden alcanzar con compras?
- ¿Qué daño base, daño a la cabeza, pérdida por distancia, cadencia, apuntado, recarga, capacidad y alcance tiene cada arma? ¿Cuántos perdigones dispara la escopeta?
- ¿Cómo se aplica el crítico al lanzagranadas, al doble revólver y al daño propagado por Bala Eléctrica?
- ¿Se conserva el tope de velocidad global planteado en el borrador anterior y cómo se acumulan Versatilidad y los aumentos de habilidades?
- ¿Qué combinación excepcional de crítico se quiere probar, cuánto puede subirlo y qué coste o condición tiene?

### Economía

- ¿Qué moneda se usa, cuánto se recibe al comienzo y qué ingresos generan las rondas, bajas u objetivos?
- ¿Se guardan dinero, placas o pasivos entre rondas y qué reglas tienen devolución o sustitución?
- ¿Qué objetos de ejemplo entran en la beta, cuánto cuesta cada uno y se pueden equipar duplicados?
- ¿Cómo se combinan placa, escudos de habilidad y vida temporal? ¿La placa absorbe todos los daños ordinarios y cómo se resuelve el impacto que rompe una Placa aislante?

### Habilidades

- ¿Qué cargas, costes y parámetros de prueba se aprueban para el primer prototipo? ¿Hay pausas entre usos de una misma habilidad con varias cargas?
- **Prisma.** ¿Qué radio tiene Neblina? ¿Qué alcance, ralentización, tiempo de colocación y resistencia tiene Ola? ¿Se puede disparar desde Cárcel Acuática, quién puede romperla y qué pasa si uno de sus cautivos sale o muere antes de completarse?
- **Alca.** ¿Cuánto acelera Paso Acuático y cuál es su radio audible? ¿Qué daño, empuje y velocidad tiene Embestida Acuática? ¿Cómo se registran y validan los puntos para Cuerpo Gaseoso, sobre todo si quedan ocupados o la ronda está terminando?
- **Ignio.** ¿Qué daño, alcance y anchura tiene Llamarada? ¿Cuánto duran y cuánto modifican la cadencia y las balas de Sobrecalentamiento? ¿Qué resistencia tiene el escudo de Fisión, qué radios y daños tiene cada anillo y cuánto daño reciben los aliados?
- **Averno.** ¿Qué daños, radios y duraciones exactas tienen la explosión y el fuego de Cóctel del Diablo, el rastro de Fénix y el impacto y fuego de Gran Sol? ¿Se puede destruir el Fénix y cómo se espacian las descargas de Gran Sol?
- **Brote.** ¿Cómo selecciona receptor Raíces Curativas? ¿Qué alcance, duración y resistencia tiene Árbol de Sol? ¿A qué distancia puede iniciar Florecer y qué interrumpe su canalización?
- **Savia.** ¿Qué daño, duración y resistencia tienen las raíces y el árbol? ¿Qué mejoras conoce y elimina Árbol Bajo Eclipse? ¿Qué cuenta como visión válida de Marchitar cuando hay humo, cobertura parcial o varios rivales a la vista?
- **Monolito.** ¿Qué tamaño, alcance, duración y resistencia tienen los bloques y el Tótem? ¿Cómo interactúan varios tótems? ¿Qué daño y cadencia tienen las rocas del Gólem y cómo se resuelve el caso en que se transforma con muy poca vida?
- **Estrato.** ¿Qué alcance y cono usa la preselección de Piedra en el Camino y cómo se resuelven blancos casi equidistantes de la mira? ¿Cómo se consulta Ojo en la Tierra, cuánto dura y a quién muestra información? ¿Qué daño, alcance, aviso y pérdida por penetración tiene Cañón de Roca, y qué superficies puede atravesar?
- **Voltio.** ¿Qué radios y duraciones tiene el cegado de Relámpago? ¿Qué alcance de lanzamiento y área tiene Gran Trueno y cómo interactúa con cobertura? ¿Puede Bala Eléctrica encadenar a través de obstáculos y qué componente exacto del impacto replica?
- **Rebob.** ¿Cuánto sube Manos Rápidas la cadencia y cuánto acorta la recarga? ¿Qué puede hacer el doble y qué lo delata? ¿Cuánto acelera Hipertiempo y qué impactos consumen una esquiva?

### Interfaz y tecnología

- ¿Qué pantallas, selección de personaje, controles y elementos persistentes de HUD necesita la beta?
- ¿Cómo identifica el HUD el daño crítico, la ventaja elemental, placa, estados, cargas y puntos de definitiva?
- ¿Qué plataformas y dispositivos son objetivo, y qué rendimiento mínimo se busca?
- ¿Qué arquitectura multijugador, autoridad, conexión de partidas y tratamiento de latencia se usarán?
- ¿Se guardarán las fichas como ScriptableObjects, JSON o ambos, y qué identificadores técnicos se usarán para nombres y campos?

## 13. Glosario

- **ELEMENTALFPS.** Nombre del proyecto.
- **Elemental.** Personaje jugable con elemento, rol, arma incorporada y habilidades.
- **Elemento.** Agua, Fuego, Naturaleza, Tierra o Rayo.
- **PV.** Puntos de vida. La vida máxima es la referencia de curación porcentual, escudos de habilidad y regresos.
- **Vitalidad, Fuerza, Versatilidad y Crítico.** Estadísticas principales.
- **Defensa.** Modificador porcentual de daño recibido.
- **Daño Elemental.** Puntos porcentuales que refuerzan la ventaja elemental.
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
Los formatos de partida, la matriz elemental, la economía y las cifras de combate que siguen abiertas se resuelven en el GDD.

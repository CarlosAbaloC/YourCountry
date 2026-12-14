# Your Country — lista ordenada de tareas

Las tareas grandes están ordenadas por dependencias. Completa las subtareas y revisa el criterio de salida antes de empezar la siguiente etapa. `[x]` significa que está implementado o completado según lo confirmado; `[ ]` significa pendiente. Si algo está a medias, no se marca como terminado.

## Orden recomendado

1. Conectar un único país activo con el estado de juego.
2. Consolidar las acciones básicas y el manejo de errores.
3. Completar y probar el ciclo de guardado y carga.
4. Definir el diseño de la primera versión jugable.
5. Implementar la simulación principal.
6. Implementar las decisiones y políticas del jugador.
7. Añadir los sistemas especiales que decidas incluir.
8. Preparar presentación, pruebas, equilibrio y distribución.

No empieces sistemas grandes (espionaje, políticas, investigación) antes de definir el ciclo de turnos y los datos que esos sistemas van a modificar. Si cambias el modelo de estado después, tendrás que adaptar todos esos sistemas.

---

## 1. Conectar el país elegido al estado de partida

**Objetivo:** que interfaz, comandos, guardado y carga trabajen con la misma instancia de país y ciudades.

- [x] Leer datos de países y ciudades desde archivos JSON para mostrarlos en la interfaz.
- [ ] Permitir que el jugador elija el país activo; ahora `YourCountry` se llama con `"Spain"` fijo y la lista mostrada no es el estado de juego.
- [ ] Hacer que el país elegido por la interfaz sea el mismo objeto que usa `GameState`.
- [ ] Retirar los países y ciudades de prueba cuando el estado real de selección esté conectado.
- [ ] Conservar el ID del país dentro del modelo de país/partida, no solo en una variable temporal de la interfaz.
- [ ] Asegurar que `list cities`, `all cities`, búsqueda, creación, guardado y carga consulten el mismo estado activo.
- [ ] Cargar regiones y ciudades de la base mundial de forma controlada, sin reconstruir datos masivos en cada interacción.

**Criterio para avanzar:** elegir un país produce un único estado activo; todos los comandos muestran y modifican ese estado, y el ID del país se obtiene desde ese estado.

---

## 2. Consolidar las acciones básicas del prototipo

**Objetivo:** que las interacciones actuales tengan entradas válidas, resultados comprensibles y comportamiento repetible.

- [x] Crear modelos iniciales de país, ciudad, estado de juego y tiempo.
- [x] Avanzar el día con el comando correspondiente.
- [x] Listar ciudades del país principal y listar ciudades de los países del estado.
- [x] Buscar una ciudad por nombre.
- [x] Crear una ciudad en un país ya incluido en el estado.
- [x] Conectar controles de interfaz para listar, crear, guardar y cargar.
- [ ] Validar campos vacíos, números no válidos y países inexistentes antes de ejecutar acciones.
- [ ] Mostrar errores y resultados al jugador en la interfaz, no solo en la consola.
- [ ] Quitar código temporal de depuración y comentarios obsoletos cuando las funciones estén probadas.
- [ ] Añadir una lista corta de pruebas manuales para las acciones básicas.

**Criterio para avanzar:** se puede elegir/consultar el país activo, buscar y crear ciudades, avanzar el día y recibir mensajes claros ante entradas válidas e inválidas.

---

## 3. Completar el ciclo de guardado y carga

**Objetivo:** restaurar la partida en los mismos objetos de estado que usan los comandos.

- [x] Guardar el día actual de la partida en `user://savegame.json`.
- [x] Cargar el día guardado en el reloj que usa el juego.
- [x] Escribir en el JSON una lista de ciudades con algunos de sus datos actuales.
- [x] Leer y analizar el JSON guardado para empezar el proceso de carga.
- [ ] Validar que el archivo existe y que contiene las claves y tipos esperados antes de acceder a ellos.
- [ ] Restaurar los datos guardados en las instancias de ciudades que ya existen.
- [ ] Identificar correctamente el país de la partida mediante el ID guardado.
- [ ] Mientras se use el nombre como clave provisional, buscar dentro del país correcto y considerar nombres duplicados.
- [ ] Crear y añadir al país las ciudades guardadas que no existan todavía.
- [ ] Evitar duplicar ciudades al cargar más de una vez.
- [ ] Guardar todos los campos necesarios para reconstruir una ciudad, incluida ubicación y las estadísticas que el juego use.
- [ ] Comprobar errores al abrir, leer y escribir el archivo, y mostrarlos de forma clara.
- [ ] Probar guardar, cerrar el juego, volver a abrir y cargar; comprobar día, país y ciudades.

**Criterio para avanzar:** una prueba de ida y vuelta demuestra que, tras reiniciar, se recuperan día, país y ciudades; cargar dos veces no crea duplicados y los listados muestran los datos restaurados.

---

## 4. Definir el diseño de la primera versión jugable

**Objetivo:** acordar qué juego se va a construir antes de codificar varias mecánicas interdependientes.

- [ ] Definir qué hace el jugador en un turno.
- [ ] Definir objetivos de partida y condiciones de victoria, derrota o continuidad.
- [ ] Elegir qué indicadores son esenciales para la primera versión y cuáles se posponen.
- [ ] Definir rangos, valores iniciales y unidades de cada indicador.
- [ ] Definir cómo se relacionan población, economía, salud, educación, tecnología, recursos y presupuesto.
- [ ] Decidir qué escala temporal representa cada turno y cómo afecta a la simulación.
- [ ] Elegir qué ideas opcionales de más abajo entran en la primera versión.

**Criterio para avanzar:** puedes describir un turno de principio a fin, qué decisiones toma el jugador, qué valores cambian y cómo se gana o se pierde.

---

## 5. Implementar la simulación principal

**Objetivo:** que los turnos produzcan cambios coherentes y visibles.

- [ ] Hacer que avanzar el día produzca cambios jugables, no solo incremente el contador.
- [ ] Definir ingresos, gastos, presupuesto y deuda.
- [ ] Implementar una primera actualización de población y economía.
- [ ] Implementar efectos iniciales en salud, educación y tecnología.
- [ ] Mostrar al jugador un resumen de cambios al terminar cada turno.
- [ ] Comprobar que los valores tienen límites y no se vuelven inválidos.

**Criterio para avanzar:** varios turnos seguidos cambian el estado de forma explicable, visible y reproducible, sin valores imposibles ni errores.

---

## 6. Diseñar e implementar políticas de gobierno

**Objetivo:** dar al jugador decisiones directas con coste y consecuencias.

- [ ] Definir políticas disponibles para la primera versión.
- [ ] Definir requisitos, coste, duración y efectos de cada política.
- [ ] Mostrar sus consecuencias inmediatas y a largo plazo.
- [ ] Permitir confirmar una decisión y explicar por qué no se puede ejecutar si faltan requisitos.
- [ ] Probar que las políticas interactúan con la simulación sin romper el equilibrio.

**Criterio para avanzar:** cada política tiene propósito, coste, efecto comprobable y puede usarse dentro de una partida guardada/cargada.

---

## 7. Implementar riqueza de las élites y riesgo de derrocamiento

**Objetivo:** convertir la idea de poder económico y reacción política en reglas jugables.

- [ ] Definir cómo se mide la riqueza y la influencia de las élites.
- [ ] Definir cómo las decisiones económicas y políticas cambian ese poder.
- [ ] Definir señales de riesgo y condiciones que pueden desencadenar oposición.
- [ ] Implementar intentos de derrocamiento y sus consecuencias para la partida.
- [ ] Probar estrategias diferentes y ajustar umbrales para evitar resultados inevitables o triviales.

**Criterio para avanzar:** el riesgo depende de variables y decisiones comprensibles; el resultado no es aleatorio sin explicación.

---

## 8. Diseñar espionaje y grupos de influencia

**Objetivo:** modelar relaciones e intervenciones entre actores nacionales y extranjeros.

- [ ] Definir agentes, organizaciones y países de origen/destino.
- [ ] Permitir relaciones de agentes propios en el extranjero y agentes ajenos en el país.
- [ ] Permitir financiar grupos de influencia propios fuera del país y extranjeros dentro.
- [ ] Definir acciones, costes, probabilidad de éxito, detección y consecuencias.
- [ ] Mostrar información suficiente para que el jugador pueda tomar decisiones.
- [ ] Probar interacciones entre países sin convertirlas en resultados arbitrarios.

**Criterio para avanzar:** una operación tiene actor, objetivo, coste, riesgo, resultado y consecuencias persistentes que se guardan en la partida.

---

## 9. Diseñar investigación y medicamentos

**Objetivo:** añadir progresión tecnológica con costes, duración y consecuencias claras.

- [ ] Definir áreas, costes, duración y resultados de investigación.
- [ ] Permitir que la investigación afecte a capacidades del país.
- [ ] Evaluar la propuesta de investigar medicamentos específicos para mujeres.
- [ ] Definir efectos sanitarios, económicos y posibles reacciones sociales de esa propuesta.
- [ ] Establecer reglas del mundo del juego explícitas para no presentar efectos sociales como automáticos.

**Criterio para avanzar:** la investigación tiene progreso persistente, resultados entendibles y efectos verificables en los indicadores.

---

## 10. Implementar continuidad entre gobiernos

**Objetivo:** permitir que una etapa política herede consecuencias de una anterior.

- [ ] Definir cuándo termina un gobierno o una etapa de partida.
- [ ] Permitir comenzar una nueva etapa heredando el país anterior.
- [ ] Conservar consecuencias relevantes, como deterioro institucional y desconfianza.
- [ ] Mostrar al jugador qué problemas heredó y de dónde vienen.
- [ ] Probar varias sucesiones y evitar que el legado bloquee la nueva partida sin opciones.

**Criterio para avanzar:** se puede iniciar la siguiente etapa y reconocer qué datos se heredaron, sin perder accidentalmente el estado anterior.

---

## 11. Preparar introducción y materiales

**Objetivo:** presentar el juego y comunicar su enfoque sin depender de materiales sin permiso.

- [ ] Decidir el nombre definitivo del juego.
- [ ] Escribir y construir la introducción.
- [ ] Incluir el aviso sobre la diferencia entre simular gestión en un juego y las consecuencias de la gestión real.
- [ ] Revisar las referencias audiovisuales anotadas y decidir si aportan al juego.
- [ ] Comprobar permisos, licencias y atribuciones antes de distribuir cualquier material audiovisual.
- [ ] Redactar una presentación promocional que describa el juego real y sus límites.

**Criterio para avanzar:** la introducción y los materiales están integrados, atribuidos y pueden distribuirse legalmente.

---

## 12. Probar, equilibrar y preparar distribución

**Objetivo:** verificar una versión completa y prepararla para otras personas.

- [ ] Completar una partida de principio a fin sin errores bloqueantes.
- [ ] Probar guardados nuevos, guardados existentes, datos corruptos y archivos ausentes.
- [ ] Probar países y ciudades con nombres duplicados, acentos y valores extremos.
- [ ] Revisar rendimiento al leer la base de datos geográfica.
- [ ] Equilibrar costes, efectos, dificultad y condiciones de victoria/derrota.
- [ ] Preparar instrucciones de instalación y ejecución.
- [ ] Verificar atribuciones y licencias de los datos incluidos.
- [ ] Crear y probar una versión distribuible.

**Criterio de finalización:** una persona distinta puede instalar, iniciar, jugar, guardar, cargar y terminar una partida siguiendo las instrucciones.

---

## Ideas opcionales, todavía sin alcance confirmado

- [ ] Usar «El fin de la historia» como posible nombre; decidirlo en la tarea de nombre final.
- [ ] Usar material audiovisual anotado como referencia para la introducción; sujeto a revisión y permisos.
- [ ] Decidir si espionaje, medicamentos, continuidad y derrocamiento entran en la primera versión o se posponen.

## Reglas para mantener esta lista

- Marcar una subtarea como completada solo cuando esté implementada y probada, o cuando el usuario confirme explícitamente que funciona.
- Si una función solo está empezada, mantenerla sin marcar y describir el siguiente paso concreto.
- Si una tarea no puede completarse porque falta una decisión de diseño, anotar esa decisión como subtarea antes de programar.
- No empezar una etapa si no se cumple su criterio de salida; si se descubre una dependencia nueva, añadirla antes de avanzar.

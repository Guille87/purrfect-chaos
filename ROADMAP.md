# ROADMAP

Ideas y funcionalidades grandes a medio y largo plazo. **No tienen fecha ni hay seguridad de que se hagan.** Cuando una idea pasa a ser una tarea concreta, se mueve a [TODO.md](TODO.md); si se descarta, se anota abajo en *Ideas descartadas*.

Las ideas de esta página que indican "(GDD)" están copiadas tal cual de [Docs/GDD_PurrfectChaos.md](Docs/GDD_PurrfectChaos.md), el documento de diseño original.

## Lo que ya existe

- 5 niveles jugables, pantalla de créditos finales y dos tipos de perros enemigos.
- Tres tipos de vasos con distinta puntuación, pilares, contenedores y cuerdas.
- Vidas, puntuación y vida extra por puntos.
- Menú principal, menú de pausa y opciones de volumen.
- Teclado y mando.
- Editor de niveles con 4 huecos de guardado (crear, jugar, modificar y borrar).
- Publicado gratis en itch.io, en el navegador (WebGL) y descargable para Windows.

Detalle de cada versión en el [CHANGELOG](CHANGELOG.md).

## Ideas

### Contenido

- Número final de niveles: 30 (Intención de hacer 100 niveles). (GDD)
- Más tipos de vasos y enemigos. (GDD)
- Nuevos tipos de enemigos. (GDD)
- Final animado o pantalla de victoria. (GDD)

### Jugabilidad y modos

- Modos de juego alternativos (modo contrarreloj, modo supervivencia, etc.). (GDD)
- Cooperativo local para dos jugadores. (GDD)
- Refinar la IA de los enemigos. (GDD)
- Logro "Velocidad Gatuna": completa el nivel en menos de X segundos. (GDD, logros del nivel 1)

### Progreso y niveles

- Progreso visible: Selección de nivel o desbloqueo progresivo. (GDD)
- Sistema de selección de niveles o guardado avanzado. (GDD)
- Editor de niveles para que los jugadores creen y **compartan** sus propios niveles. (GDD; el editor local ya existe, falta poder compartirlos)

### Personalización y comunidad

- Personalización del personaje (distintos gatos, skins, accesorios). (GDD)
- Rankings online de puntuaciones. (GDD)

### Arte y sonido

- Mejoras en animaciones y efectos. (GDD)
- Mejoras en sonidos y música. (GDD)

### Plataformas y distribución

- Portar el juego a otras plataformas (por ejemplo, Nintendo Switch, móviles, etc.). (GDD)
- Si el feedback es bueno: considerar subir a Steam (tras pulido completo). (GDD)

### Pruebas con jugadores

- A/B test de dificultad: dos versiones del nivel (una con más enemigos o más cuerdas) para ver cuál genera más engagement o retención. (GDD)
- A/B test de marketing: distintos textos en la pantalla de título para ver cuáles captan más atención. (GDD)

## Ideas descartadas

Registro permanente: aquí nunca se borra una idea descartada. Si alguna se retoma, pasa a las ideas activas de arriba y aquí queda la nota.

- **Validar que los vasos de un nivel propio sean alcanzables al guardarlo en el editor** (2026-07-27) — no se hizo para empezar de forma sencilla; es lo mismo que pasa con `Level1`–`Level5`, hechos a mano sin comprobación automática.
- **Campo de texto para ponerle nombre al nivel al guardarlo** (2026-07-27) — se sustituyó por un nombre automático, "Nivel Personalizado N" (N = número de hueco), para no tener que construir una entrada de texto.

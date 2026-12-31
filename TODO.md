# TODO

Solo lo que está abierto. Cuando una tarea se termina **y se prueba**, se borra de aquí: si afecta a quien usa el juego queda en el [CHANGELOG](CHANGELOG.md), y si solo merece recordarse va a [Docs/HISTORIAL.md](Docs/HISTORIAL.md). Las ideas sin tarea concreta viven en el [ROADMAP](ROADMAP.md).

## En proceso / siguiente

- [ ] Ordenar el proyecto: agrupar en carpetas los scripts sueltos de `Assets/Scripts/`, quitar código sin uso, borrar los audios duplicados de `Docs/Assets_de_audio/` (conservando su README) y añadir `.gitattributes`. Hecho cuando el juego compila, los tests pasan y todo funciona igual.
- [ ] Documentar el código de `Assets/Scripts/` con comentarios XML y `[Tooltip]` en los campos del Inspector. Hecho cuando cada clase y método relevante tenga su `<summary>`.
- [ ] Separar vidas y puntuación de `GameManager` y unificar la lógica de los menús, con tests (también para el guardado y las reglas de niveles). Hecho cuando los tests pasan y el juego se comporta igual.

## Por hacer

### Editor de niveles

- [ ] En `Assets/Scenes/Editor.unity`, el objeto `TextMensaje` guarda el texto literal `""` (dos comillas) en vez de un texto vacío; se comprobó el 2026-12-05 y `TextVolverGuardar` está bien (`Volver`). Dejarlo en blanco con un espacio `" "`, como ya se hizo en `MenuPrincipal`. Hecho cuando el `m_text` de `TextMensaje` en el YAML de la escena deje de ser `'""'` y el mensaje de guardado se siga viendo bien al guardar un nivel.

### Integración continua

- [ ] Crear en `.github/workflows/` un flujo de GitHub Actions que ejecute los tests EditMode en cada PR contra `main`, con `game-ci/unity-test-runner` y Unity `6000.7.1f1`. La licencia personal de Unity va como secreto del repositorio (la configura el propietario; nunca en el código ni en los documentos). Hecho cuando un PR muestre el check con los 2 tests en verde.

### Documentación

- [ ] Actualizar `Docs/GDD_PurrfectChaos.md`, que sigue describiendo el proyecto como estaba al empezar:
  - Motor: dice Unity `6000.0.25f1`; ahora es `6000.7.1f1`.
  - Plataforma: dice solo PC; ahora también está en WebGL (navegador) en itch.io.
  - Sistema de guardado: dice que solo se usa `PlayerPrefs`; ahora los niveles propios se guardan en JSON (4 huecos).
  - Editor de niveles: figura como "posible uso futuro"; ya está hecho.
  - Niveles: solo describe el nivel 1; ahora hay 5 niveles.

  Hecho cuando esas secciones reflejen el estado actual del juego.

## Pruebas

- [ ] En `Level1` y en el editor de niveles, abrir y cerrar la pausa tres veces y recorrer el menú y sus submenús. Hecho cuando cada pulsación mueve o selecciona una sola vez.
- [ ] Tras actualizar a Unity 6000.7.1f1: compilar para WebGL y Windows y probar ambas builds, incluido el guardado de niveles propios en WebGL. La compilación de Windows ya termina sin errores, pero no se ha jugado.
- [ ] Jugar con las nuevas velocidades de los perros (`EnemigoPerro1` = 1.6 y `EnemigoPerro2` = 1.3, antes 1.8 y 1.2) en `Level1`–`Level5` y en un nivel propio. Hecho cuando los dos perros se siguen notando distintos y ningún nivel resulta injusto. Cuando se publique una versión con este cambio, se pasa de `[Unreleased]` al CHANGELOG.

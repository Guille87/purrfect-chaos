# TODO

Solo lo que está abierto. Cuando una tarea se termina **y se prueba**, se borra de aquí: si afecta a quien usa el juego queda en el [CHANGELOG](CHANGELOG.md), y si solo merece recordarse va a [Docs/HISTORIAL.md](Docs/HISTORIAL.md). Las ideas sin tarea concreta viven en el [ROADMAP](ROADMAP.md).

## En proceso / siguiente

- Sin tareas en curso.

## Por hacer

### Documentación

- [ ] Actualizar `Docs/GDD_PurrfectChaos.md`, que sigue describiendo el proyecto como estaba al empezar:
  - Motor: dice Unity `6000.0.25f1`; ahora es `6000.7.1f1`.
  - Plataforma: dice solo PC; ahora también está en WebGL (navegador) en itch.io.
  - Sistema de guardado: dice que solo se usa `PlayerPrefs`; ahora los niveles propios se guardan en JSON (4 huecos).
  - Editor de niveles: figura como "posible uso futuro"; ya está hecho.
  - Niveles: solo describe el nivel 1; ahora hay 5 niveles.

  Hecho cuando esas secciones reflejen el estado actual del juego.

## Pruebas

- [ ] Tras los arreglos pequeños: oír el sonido de la cuerda al trepar, ver que las plataformas de los niveles se ven igual y guardar un nivel en el editor. Hecho cuando el sonido suena, no falta ninguna plataforma y no aparecen comillas en el mensaje.
- [ ] Tras actualizar a Unity 6000.7.1f1: compilar para WebGL y Windows y probar ambas builds, incluido el guardado de niveles propios en WebGL. La compilación de Windows ya termina sin errores, pero no se ha jugado.
- [ ] Jugar con las nuevas velocidades de los perros (`EnemigoPerro1` = 1.6 y `EnemigoPerro2` = 1.3, antes 1.8 y 1.2) en `Level1`–`Level5` y en un nivel propio. Hecho cuando los dos perros se siguen notando distintos y ningún nivel resulta injusto. Cuando se publique una versión con este cambio, se pasa de `[Unreleased]` al CHANGELOG.

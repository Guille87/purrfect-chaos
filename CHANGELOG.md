# Changelog

Todos los cambios importantes del juego, versión a versión. Formato basado en [Keep a Changelog](https://keepachangelog.com/es-ES/1.1.0/) y versionado [SemVer](https://semver.org/lang/es/).

Las versiones 0.1 y 0.1.1 se reconstruyeron a partir del historial de git (no existían etiquetas); ver [Docs/HISTORIAL.md](Docs/HISTORIAL.md).

## [Unreleased]

### Changed

- El juego pasa a usar Unity 6000.7.1f1.

### Fixed

- El aviso de slot vacío de *Mis Niveles* ya no se queda en pantalla al cambiar de opción.
- En los menús de pausa, cada pulsación ya no se repite varias veces tras abrir la pausa más de una vez.
- Una partida nueva vuelve a dar la primera vida extra con la puntuación inicial, sin arrastrar la de la partida anterior.
- Los dos tipos de perro tienen ahora velocidades más parecidas: el rápido va un poco más lento y el lento un poco más rápido.

## [0.1.1] - 2026-08-08

### Added

- Niveles 4 y 5.
- **Editor de niveles:** desde el menú principal se puede crear un nivel, guardarlo (hasta 4 huecos), jugarlo, modificarlo y borrarlo (opciones *Editor*, *Mis Niveles* y *Volver*).
- Versión jugable en el navegador (WebGL) en itch.io, además de la de Windows.

### Changed

- Los elementos visuales de los niveles y la alineación de Neko se han ajustado.
- Nuevas animaciones de Neko en la introducción.
- El juego se ha actualizado a Unity 6 (6000.4.0f1) y al nuevo sistema de entrada (Input System).
- Las cuerdas ya no se regeneran mientras se juega.
- El menú del editor y los selectores `>` de los menús quedan alineados con la opción resaltada.

### Fixed

- Las animaciones de los perros ya se muestran correctamente.
- El juego deja de dar errores si falta algún elemento en pantalla.
- La tecla F12 de desarrollo funciona con el nuevo sistema de entrada.

## [0.1] - 2025-05-04

La fecha es la del primer commit de esta versión (`a502936`); la fecha de publicación real está **por confirmar**.

### Added

- Primera versión jugable: Neko corre, sube y baja por cuerdas, y golpea para romper objetos.
- Tres niveles, pantalla de créditos al terminar y transiciones con fundido entre escenas.
- Dos tipos de perros que patrullan, persiguen a Neko y trepan por las cuerdas.
- Tres tipos de vasos con puntuaciones de 100, 200 y 300 puntos, pilares y contenedores que caen y pueden encerrar.
- Vidas, puntuación, vida extra por puntos y pantalla de Game Over.
- Menú principal, menú de pausa y opciones de volumen de música y efectos.
- Escena de introducción con la demostración de controles (solo la primera vez).
- Control con teclado y mando, y paso de un lado de la pantalla al otro.
- Icono del juego.

### Fixed

- Los perros ya no se quedan atascados.
- Las vidas y la puntuación se reinician bien al empezar una segunda partida.
- Neko se mueve en una sola dirección a la vez.
- Un golpe rompe un solo objeto.

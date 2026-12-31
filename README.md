# Purrfect Chaos

Juego 2D de pixel art hecho con Unity. Controlas a **Neko**, un gato travieso que corre por el escenario rompiendo objetos frágiles (vasos y copas) mientras esquiva a los perros guardianes, que patrullan y trepan por las cuerdas para atraparlo.

- **Versión actual:** 0.1.1 (publicada el 2026-08-08)
- **Jugar:** <https://osirisftw.itch.io/purrfect-chaos> (en el navegador o descargando la versión de Windows)
- **Qué ha cambiado en cada versión:** [CHANGELOG.md](CHANGELOG.md)

## Características

- 5 niveles de dificultad creciente y una pantalla de créditos al terminar.
- Neko corre, sube y baja por cuerdas y golpea para romper vasos y pilares.
- Dos tipos de perros, con distinta velocidad, que persiguen al jugador y trepan por las cuerdas.
- Tres tipos de vasos que dan distinta puntuación, con sistema de vidas y vida extra al llegar a cierta puntuación.
- Pilares que se rompen y contenedores que caen y pueden encerrar al jugador o a los perros.
- **Editor de niveles:** crea tu propio nivel, guárdalo (hasta 4 huecos), juégalo, modifícalo o bórralo desde el menú principal.
- Menú principal, menú de pausa y opciones de volumen de música y efectos.
- Teclado y mando.

## Controles

| Acción | Teclado | Mando |
|---|---|---|
| Moverse / navegar por los menús | `W` `A` `S` `D` o flechas | Cruceta |
| Atacar / aceptar en los menús | `Espacio`, `Enter` o `Z` | Botón sur |
| Pausa | `Escape` | `Start` |
| Cancelar / volver en los menús | `Escape` | Botón este |

En el editor de niveles, las teclas de movimiento mueven el cursor por la cuadrícula, `Espacio` cambia el objeto de la casilla y `Escape` abre el menú de pausa (continuar, guardar nivel o volver al menú).

## Ejecutar desde el código

1. Instala **Unity 6000.7.1f1** con Unity Hub.
2. Clona el repositorio y ábrelo desde Unity Hub (la primera apertura tarda mientras se importan los assets).
3. Abre `Assets/Scenes/Intro.unity` y pulsa Play.

Cómo compilar para WebGL y Windows, cómo lanzar los tests y la arquitectura están en la [guía técnica](Docs/GUIA_TECNICA.md).

## Tecnologías

- Unity 6000.7.1f1, 2D con Universal Render Pipeline 17.7.0
- C#
- Input System 6.7.0 (nuevo sistema de entrada)
- TextMeshPro
- Unity Test Framework 1.9.0
- Pixel art hecho con LibreSprite

## Estructura de carpetas

| Carpeta | Contenido |
|---|---|
| `Assets/Scenes/` | Escenas: `Intro`, `MenuPrincipal`, `Level1`–`Level5`, `GameCompleted`, `Editor` y `NivelPersonalizado` |
| `Assets/Scripts/` | Código C#, por áreas (`Player`, `Enemies`, `Breakables`, `Platforms`, `Managers`, `UI`, `LevelEditor`, `Intro`, `Movement`, …) |
| `Assets/Prefabs/`, `Assets/Sprites/`, `Assets/Animations/`, `Assets/Audio/` | Prefabs, sprites, animaciones y sonidos |
| `Assets/Tests/` | Tests automáticos (Unity Test Framework) |
| `Docs/` | Documentación del proyecto (ver abajo) |
| `Video/` | Vídeo de presentación |

## Documentación

| Documento | Para qué sirve |
|---|---|
| [Docs/GUIA_TECNICA.md](Docs/GUIA_TECNICA.md) | Comandos, arquitectura, convenciones y cómo se organiza la documentación |
| [Docs/REGLAS_NIVELES.md](Docs/REGLAS_NIVELES.md) | Reglas para diseñar niveles |
| [TODO.md](TODO.md) | Lo que está abierto: en curso, por hacer y por probar |
| [ROADMAP.md](ROADMAP.md) | Ideas a medio y largo plazo, e ideas descartadas |
| [CHANGELOG.md](CHANGELOG.md) | Lo hecho y publicado, versión a versión |
| [Docs/HISTORIAL.md](Docs/HISTORIAL.md) | Archivo de decisiones y notas que ya no son trabajo abierto |
| [Docs/GDD_PurrfectChaos.md](Docs/GDD_PurrfectChaos.md) | Documento de diseño original del juego |
| [Docs/Assets_de_arte/README.md](Docs/Assets_de_arte/README.md) | Inventario del arte |
| [Docs/Assets_de_audio/README.md](Docs/Assets_de_audio/README.md) | Créditos y licencias del audio |

## Créditos y licencia

Diseño, programación y arte: Guillermo. El audio procede de OpenGameArt.org con licencia CC0 (detalle en [Docs/Assets_de_audio/README.md](Docs/Assets_de_audio/README.md)). El proyecto se distribuye bajo licencia MIT (ver [LICENSE](LICENSE)).

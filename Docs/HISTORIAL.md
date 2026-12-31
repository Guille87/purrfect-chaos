# HISTORIAL

Archivo congelado de decisiones, notas de auditoría y antiguos puntos de TODO que ya no son trabajo abierto. **Solo se añade al final; nunca se reescriben entradas antiguas.** Lo que se quita de otro documento se mueve aquí tal cual.

## 2026-12-05 — Organización de la documentación

Hasta esta fecha el repositorio solo tenía una guía técnica, `Docs/GDD_PurrfectChaos.md` y los READMEs de `Docs/Assets_de_arte` y `Docs/Assets_de_audio`. No existían `README.md`, `TODO.md`, `ROADMAP.md`, `CHANGELOG.md` ni este archivo, y tampoco había etiquetas (tags) de git para las versiones.

### Versiones reconstruidas a partir de git

- **0.1** → todo hasta el commit `a502936` (2025-05-04, primer build commiteado). La fecha de publicación real de la 0.1 está **por confirmar**.
- **0.1.1** → `a502936..4e253ed` (2026-08-08, publicada en itch.io).

### Texto retirado de la guía técnica

Se sustituyó por la descripción actual de los tests (2 tests activos y cómo lanzarlos). Texto original, literal:

> - Tests live in `Assets/Tests/Editor/PlayMode/` (an EditMode/PlayMode NUnit assembly, `PlayModeTests.asmdef`). Currently the only test file (`GameManagerTests.cs`) is entirely commented out — there is no active automated test suite to run.

## 2026-12-05 — Primera ejecución de los tests automáticos

Se ejecutaron por primera vez los 2 tests en modo batch (EditMode). `GameManagerTests` pasaba; `VasoControllerTests.Vaso1_SeRompeYDaPuntosCorrectos` fallaba con `NullReferenceException` en `VasoController.Romper` porque en EditMode Unity no ejecuta `Awake()` y `GameManager.Instance` quedaba a `null`. El test se arregló asignando `GameManager.Instance` a mano y esperando con `LogAssert.Expect` el error "Destroy may not be called from edit mode" que provoca `Romper()`. Resultado final: 2/2 pasan. Esto cierra la tarea de *Pruebas* "Ejecutar los 2 tests automáticos" de `TODO.md`.

## 2026-12-31 — Reescritura del historial

Se reescribió el historial de git y cambiaron los hashes a partir del 2026-07-26. El commit de la 0.1.1 citado arriba como `4e253ed` es ahora `f25168a`; `a502936` (0.1) no cambia.

## 2026-12-31 — Reorganización de scripts comprobada

Se comprobó en el juego que, tras mover los scripts sueltos a `Managers`, `Intro` y `Movement`, funcionan la introducción, el cambio de nivel, el paso de un borde al otro y la vuelta al menú al perder las vidas. Esto cierra la tarea de *Pruebas* correspondiente de `TODO.md`.

## 2026-12-31 — Refactorización de la partida y los menús comprobada

Se comprobó en el juego que, tras separar la partida de `GameManager` y unificar la lógica de los menús, todo funciona. Esto cierra la tarea de *Pruebas* correspondiente de `TODO.md`. Con ella terminan las cuatro fases de la organización: fallos, orden, documentación del código y refactorización con tests.

## 2026-12-31 — Aviso de slot vacío comprobado

Se comprobó en el juego que el aviso de slot vacío de *Mis Niveles* desaparece al cambiar de opción. Esto cierra la tarea de *Pruebas* correspondiente de `TODO.md`.

## 2026-12-31 — Integración continua en marcha

El flujo `.github/workflows/tests.yml` ejecutó los 24 tests EditMode en un PR y pasaron todos. GameCI avisó de que no pudo devolver la plaza de la licencia Personal; si una ejecución posterior falla con "no available seats", se libera en <https://id.unity.com>. Esto cierra la tarea *Integración continua* de `TODO.md`.

## 2026-12-31 — La integración continua pasa a las ramas de versión

Se decidió ejecutar los tests en GitHub Actions solo en las ramas `release/**`, y no en cada PR, para no gastar minutos.

# Guía técnica

Cómo trabajar con el proyecto: comandos, arquitectura y convenciones. Las reglas para diseñar niveles están en [REGLAS_NIVELES.md](REGLAS_NIVELES.md).

## Proyecto

- Unity 6000.7.1f1, 2D con Universal Render Pipeline.
- Entrada: solo el nuevo Input System (*Active Input Handling* = *Input System Package (New)*), con `Assets/InputSystem_Actions.inputactions` y los mapas `Player` y `Menu`.
- Escenas en orden de compilación: `Intro`, `MenuPrincipal`, `Level1`–`Level5`, `GameCompleted`, `Editor`, `NivelPersonalizado`. Las dos del editor van **después** de `GameCompleted` para no mover los índices que usa `GameManager.PasarAlSiguienteNivel`.
- `Intro` solo muestra los controles la primera vez (clave `ControlesMostrados` de `PlayerPrefs`); F12 (`HerramientasDesarrollador.cs`) la reinicia.

## Trabajar en el repositorio

- Las escenas y prefabs se editan desde el Editor de Unity. No edites a mano los archivos `.meta`.
- Carpetas de `Assets/Scripts/`: `Audio`, `Breakables`, `Enemies`, `Intro`, `LevelEditor`, `Managers`, `Movement`, `Obstacles`, `Platforms`, `Player`, `Tools` y `UI`.

### Tests

- Están en `Assets/Tests/Editor/PlayMode/` y se ejecutan como tests **EditMode**.
- Desde el Editor: *Window > General > Test Runner > EditMode > Run All*.
- Por línea de comandos, con el Editor cerrado (código de salida 0 = todo correcto):

```
Unity.exe -batchmode -nographics -projectPath <ruta> -runTests -testPlatform EditMode -testResults <resultados.xml>
```

- Para un solo test, añade `-testFilter "VasoControllerTests.Vaso1_SeRompeYDaPuntosCorrectos"`.
- En EditMode no se ejecuta `Awake()` al usar `AddComponent`, así que los tests asignan `GameManager.Instance` a mano.
- Los tests acceden por reflexión a `vidasText`, `puntosText` y `gameOverPanel` de `GameManager`: si se renombran, hay que actualizarlos.
- Los tests no deben pisar datos del usuario: usan `PreferenciasGuardadas` para restaurar la partida y `PersistenciaNivelesManager.CarpetaAlternativa` para guardar niveles en una carpeta temporal.

### Integración continua

`.github/workflows/tests.yml` ejecuta los tests EditMode con [GameCI](https://game.ci) solo al subir cambios a una rama `release/**` (o a mano desde la pestaña *Actions*). Los PR normales no la lanzan: ejecuta los tests en local antes de fusionar. Necesita tres secretos del repositorio (*Settings > Secrets and variables > Actions*): `UNITY_LICENSE` (contenido de `C:\ProgramData\Unity\Unity_lic.ulf`), `UNITY_EMAIL` y `UNITY_PASSWORD`.

Las acciones y la CLI de GameCI están fijadas a una versión: actualízalas a propósito, no con etiquetas móviles.

### Compilar para itch.io

No hay script de compilación: se hace desde *File > Build Profiles* y se sube a mano a <https://osirisftw.itch.io/purrfect-chaos>.

- Prepara la versión en una rama `release/X.Y.Z` y súbela: la integración continua ejecuta los tests. Publica solo si salen en verde.
- Comprueba antes la lista y el orden de escenas.
- **WebGL:** compresión Gzip y lienzo de 1280x720 ya configurados. Salida en `Builds/WebGL`; comprime el **contenido** de la carpeta (`index.html` en la raíz del zip) y márcalo como jugable en el navegador.
- **Windows:** salida en `Builds/Windows`; comprime la carpeta y súbela como descarga.
- Antes de publicar, sube la versión (*Player Settings > Version*), actualiza el README y el CHANGELOG, y crea la etiqueta `vX.Y.Z`. `Build/` y `Builds/` no se versionan.

## Arquitectura

### Managers

- **`GameManager`:** singleton persistente. Lleva las vidas y la puntuación con `Partida`; al cargar cada escena de `escenasJugables` vuelve a buscar por nombre `TextVidas`, `TextPuntos`, `GameOverPanel` y `MenuManager`; pasa de nivel cuando no quedan vasos.
- **`Partida`:** clase sin Unity (salvo `PlayerPrefs`) con las reglas de vidas, puntos y vida extra.
- **`Preferencias`:** claves de `PlayerPrefs` y volúmenes. No leas ni escribas esas claves fuera de ella.
- **`AudioManager`:** singleton persistente con fuentes de música, efectos e interfaz; volúmenes en `PlayerPrefs`.
- **`PauseManager`:** uno por escena; cambia el mapa de acciones entre `Player` y `Menu` y detiene tiempo y audio.
- **`SceneTransition`:** singleton persistente para los fundidos entre escenas.

Los objetos de escena que necesiten los managers deben seguir esos nombres y buscarse de nuevo en `OnSceneLoaded`, sin guardar referencias entre escenas.

### Juego

- **`PlayerController`:** movimiento, cuerdas, ataque y muerte. El suelo se detecta con raycasts; en las cuerdas la posición se ajusta a la cuadrícula de 1 unidad; `PerformAttack` (evento de animación) golpea el pilar o vaso más cercano.
- **`EnemyController`:** patrulla, detecta atascos y trepa cuerdas cambiando de capa (`EnemyIgnorePlatform`). Necesita un único objeto con la etiqueta `Player`.
- **`VasoController` y `PilarController`:** objetos rompibles; el vaso avisa a `GameManager.VasoRoto()`.
- **`Platforms/`, `ContenedorController`:** cuerdas, plataformas y contenedores (bloquean el descenso de los perros).
- **`UI/`:** menús. Lo común está en `MenuUtil` (índices en círculo, colores y paneles), `AjustesVolumen` (sliders) y `EntradaUtil` (cualquier tecla o botón). Los selectores `>` se colocan con `SelectorUI.Posicionar`, salvo en la pausa de los niveles, que usa posiciones fijas.

### Editor de niveles

- `ContextoNivelPersonalizado` pasa en memoria el hueco a jugar o editar.
- `PersistenciaNivelesManager` guarda en `Application.persistentDataPath/niveles/nivel_slotN.json` (4 huecos).
- `EditorNivelController` mueve el cursor, cambia el objeto de la casilla, añade plataformas de apoyo y elige el prefab de cuerda. Solo permite un punto de inicio, respeta el máximo de enemigos (`maxEnemigos`) y en las columnas X = ±9 solo deja vacío o plataforma. Desactiva `EnemyController` en los perros colocados.
- `CargadorNivelPersonalizadoController` crea el nivel en `Awake()`, antes de que `GameManager` busque los vasos.
- **Atención:** todo `PlayerInput` cuyo script se suscriba a mano (`actions["Move"].performed += ...`) debe tener *Behavior* = **Invoke Unity Events**; con *Send Messages* lanza `MissingMethodException`.

## Convenciones

- Código, nombres, comentarios y mensajes en español.
- Las clases y los métodos con lógica propia llevan comentarios XML (`/// <summary>`); los campos visibles en el Inspector, `[Tooltip]`.
- La física depende de capas (`Player`, `PlayerClimbing`, `Dead`, `Rope`, `Plataforma`, `Container`, `EnemyIgnorePlatform`) y etiquetas (`Player`, `Enemy`, `Plataforma`, `Rope`).
- Usa `FindAnyObjectByType<T>()` y `FindObjectsByType<T>()` sin modo de ordenación.
- Las instancias de `InputSystem_Actions` creadas a mano se liberan en `OnDestroy()` (`Disable()` y `Dispose()`).

## Documentación

Cada tarea o idea vive en un solo sitio. Lo que se quita de un documento se mueve a otro, normalmente a [HISTORIAL.md](HISTORIAL.md). Los datos sin verificar se marcan «por confirmar». Nada de secretos.

| Documento | Contenido |
|---|---|
| `README.md` | Qué es, controles, cómo ejecutarlo, tecnologías y enlaces; versión actual |
| `TODO.md` | Solo lo abierto: *En proceso / siguiente*, *Por hacer* y *Pruebas*, con líneas `- [ ]`. Lo terminado y probado se borra (al CHANGELOG si afecta al jugador; si no, al HISTORIAL) |
| `ROADMAP.md` | Ideas sin fecha y sección permanente *Ideas descartadas* |
| `CHANGELOG.md` | Keep a Changelog y SemVer: `Added`, `Changed`, `Deprecated`, `Removed`, `Fixed`, `Security`, en ese orden y desde el punto de vista del jugador; sin fallos creados y corregidos en la misma versión sin publicar |
| `Docs/HISTORIAL.md` | Archivo; solo se añade al final |

## Git

Commits en español, con verbo en infinitivo, asunto corto y cuerpo que explique el porqué. Trabaja en una rama, un tema por commit, y abre un PR; no se hace push directo a `main`.

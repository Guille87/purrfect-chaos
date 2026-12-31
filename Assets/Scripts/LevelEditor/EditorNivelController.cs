using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Cursor del editor de niveles: se mueve por la cuadrícula y cambia el objeto de cada casilla.
/// </summary>
public class EditorNivelController : MonoBehaviour
{
    /// <summary>
    /// Objeto presente en una casilla del editor.
    /// </summary>
    private class ObjetoColocado
    {
        public TipoObjetoNivel tipo;
        public GameObject instancia;
        public GameObject prefabUsado; // solo relevante para Cuerda (Plataforma vs Continuacion)
    }

    [Header("Límites de la cuadrícula")]
    [Tooltip("Columna izquierda, donde el jugador salta al otro lado.")]
    [SerializeField] private int minX = -9;
    [Tooltip("Columna derecha, donde el jugador salta al otro lado.")]
    [SerializeField] private int maxX = 9;
    [Tooltip("Fila del suelo.")]
    [SerializeField] private int minY = -4;
    [Tooltip("Fila más alta.")]
    [SerializeField] private int maxY = 3;


    [Header("Prefabs de la ruleta")]
    [Tooltip("Marcador del punto de inicio.")]
    [SerializeField] private GameObject playerStartVisualPrefab;
    [Tooltip("Vaso de un golpe.")]
    [SerializeField] private GameObject vaso1Prefab;
    [Tooltip("Vaso de dos golpes.")]
    [SerializeField] private GameObject vaso2Prefab;
    [Tooltip("Vaso de tres golpes.")]
    [SerializeField] private GameObject vaso3Prefab;
    [Tooltip("Pilar.")]
    [SerializeField] private GameObject pilarPrefab;
    [Tooltip("Contenedor.")]
    [SerializeField] private GameObject contenedorPrefab;
    [Tooltip("Primer tipo de perro.")]
    [SerializeField] private GameObject enemigoPerro1Prefab;
    [Tooltip("Segundo tipo de perro.")]
    [SerializeField] private GameObject enemigoPerro2Prefab;
    [Tooltip("Plataforma, colocada o de apoyo.")]
    [SerializeField] private GameObject plataformaPrefab;
    [Tooltip("Tramo inferior de una cuerda.")]
    [SerializeField] private GameObject cuerdaPrefab; // CuerdaPlataforma: segmento base/inferior
    [Tooltip("Tramo que va encima de otra cuerda.")]
    [SerializeField] private GameObject cuerdaContinuacionPrefab; // CuerdaContinuacion: segmentos por encima de otra cuerda

    [Header("Reglas")]
    [Tooltip("Máximo de perros por nivel.")]
    [SerializeField] private int maxEnemigos = 6;

    [Header("Referencias")]
    [Tooltip("Gestor de la pausa del editor.")]
    [SerializeField] private EditorPauseManager editorPauseManager;

    [Header("UI de contadores")]
    [Tooltip("Contador de vasos colocados.")]
    [SerializeField] private TextMeshProUGUI textoContadorVasos;
    [Tooltip("Contador de perros colocados.")]
    [SerializeField] private TextMeshProUGUI textoContadorEnemigos;

    private static readonly TipoObjetoNivel[] ordenFilaSuelo =
    {
        TipoObjetoNivel.Vacio, TipoObjetoNivel.PlayerStart,
        TipoObjetoNivel.Vaso1, TipoObjetoNivel.Vaso2, TipoObjetoNivel.Vaso3,
        TipoObjetoNivel.Pilar, TipoObjetoNivel.Contenedor,
        TipoObjetoNivel.EnemigoPerro1, TipoObjetoNivel.EnemigoPerro2,
        TipoObjetoNivel.Cuerda
    };

    private static readonly TipoObjetoNivel[] ordenFilaNormal =
    {
        TipoObjetoNivel.Vacio, TipoObjetoNivel.Plataforma, TipoObjetoNivel.PlayerStart,
        TipoObjetoNivel.Vaso1, TipoObjetoNivel.Vaso2, TipoObjetoNivel.Vaso3,
        TipoObjetoNivel.Pilar, TipoObjetoNivel.Contenedor,
        TipoObjetoNivel.EnemigoPerro1, TipoObjetoNivel.EnemigoPerro2,
        TipoObjetoNivel.Cuerda
    };

    private PlayerInput playerInput;
    private Vector2Int posicionCursor;
    private Vector2 moveInput;
    private readonly Dictionary<Vector2Int, ObjetoColocado> objetosColocados = new Dictionary<Vector2Int, ObjetoColocado>();
    private readonly Dictionary<Vector2Int, GameObject> plataformasAutomaticas = new Dictionary<Vector2Int, GameObject>();
    private Vector2Int? posicionPlayer;
    private int totalVasos;
    private int totalEnemigos;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        posicionCursor = new Vector2Int(0, minY);
        transform.position = new Vector3(posicionCursor.x, posicionCursor.y, 0f);
    }

    private void Start()
    {
        if (ContextoNivelPersonalizado.slotAEditar != -1)
        {
            DatosNivel datos = PersistenciaNivelesManager.CargarNivel(ContextoNivelPersonalizado.slotAEditar);
            CargarDesdeDatosNivel(datos);
        }

        ActualizarContadoresUI();
    }

    private void OnEnable()
    {
        playerInput.actions["Move"].performed += OnMove;
        playerInput.actions["Move"].canceled += OnMove;
        playerInput.actions["Attack"].performed += OnAttack;
        playerInput.actions["Pause"].performed += OnPause;
    }

    private void OnDisable()
    {
        playerInput.actions["Move"].performed -= OnMove;
        playerInput.actions["Move"].canceled -= OnMove;
        playerInput.actions["Attack"].performed -= OnAttack;
        playerInput.actions["Pause"].performed -= OnPause;
    }

    /// <summary>
    /// Mueve el cursor una casilla por pulsación, en un solo eje.
    /// </summary>
    /// <param name="context">Datos de la acción Move.</param>
    private void OnMove(InputAction.CallbackContext context)
    {
        Vector2 valor = context.ReadValue<Vector2>();

        if (context.canceled || valor == Vector2.zero)
        {
            moveInput = Vector2.zero;
            return;
        }

        // Solo se bloquea un eje por pulsación, igual que el movimiento del jugador
        Vector2 direccion = Mathf.Abs(valor.x) > Mathf.Abs(valor.y)
            ? new Vector2(Mathf.Sign(valor.x), 0)
            : new Vector2(0, Mathf.Sign(valor.y));

        if (direccion != moveInput)
        {
            moveInput = direccion;
            MoverCursor(new Vector2Int((int)direccion.x, (int)direccion.y));
        }
    }

    private void OnAttack(InputAction.CallbackContext context)
    {
        CiclarCasillaActual();
    }

    private void OnPause(InputAction.CallbackContext context)
    {
        if (editorPauseManager != null)
        {
            editorPauseManager.TogglePause();
        }
    }

    /// <summary>
    /// Desplaza el cursor sin salir de la cuadrícula.
    /// </summary>
    /// <param name="direccion">Paso en casillas.</param>
    private void MoverCursor(Vector2Int direccion)
    {
        Vector2Int nueva = posicionCursor + direccion;
        nueva.x = Mathf.Clamp(nueva.x, minX, maxX);
        nueva.y = Mathf.Clamp(nueva.y, minY, maxY);

        posicionCursor = nueva;
        transform.position = new Vector3(posicionCursor.x, posicionCursor.y, 0f);
    }

    /// <summary>
    /// Devuelve el orden de objetos de una fila; la del suelo no admite plataformas sueltas.
    /// </summary>
    /// <param name="y">Fila.</param>
    private TipoObjetoNivel[] OrdenParaFila(int y) => y == minY ? ordenFilaSuelo : ordenFilaNormal;

    /// <summary>
    /// Devuelve lo que hay en una casilla.
    /// </summary>
    /// <param name="pos">Casilla.</param>
    private TipoObjetoNivel ObtenerTipoEnCasilla(Vector2Int pos)
    {
        return objetosColocados.TryGetValue(pos, out ObjetoColocado obj) ? obj.tipo : TipoObjetoNivel.Vacio;
    }

    /// <summary>
    /// Cambia la casilla del cursor al siguiente objeto válido.
    /// </summary>
    private void CiclarCasillaActual()
    {
        TipoObjetoNivel[] orden = OrdenParaFila(posicionCursor.y);
        TipoObjetoNivel actual = ObtenerTipoEnCasilla(posicionCursor);

        int indice = Array.IndexOf(orden, actual);
        if (indice < 0) indice = 0;

        for (int intentos = 0; intentos < orden.Length; intentos++)
        {
            indice = (indice + 1) % orden.Length;
            TipoObjetoNivel candidato = orden[indice];

            if (EsCandidatoValido(candidato, actual))
            {
                ColocarObjeto(posicionCursor, candidato);
                return;
            }
        }
    }

    /// <summary>
    /// Comprueba las reglas: columnas de salto, un solo inicio y máximo de enemigos.
    /// </summary>
    /// <param name="candidato">Tipo que se quiere colocar.</param>
    /// <param name="tipoActualEnCasilla">Tipo que hay ahora.</param>
    private bool EsCandidatoValido(TipoObjetoNivel candidato, TipoObjetoNivel tipoActualEnCasilla)
    {
        // En las columnas de wrap del ScreenWrapper (X -9/9) solo se permite Vacio o Plataforma
        bool esColumnaDeWrap = posicionCursor.x == minX || posicionCursor.x == maxX;
        if (esColumnaDeWrap && candidato != TipoObjetoNivel.Vacio && candidato != TipoObjetoNivel.Plataforma)
        {
            return false;
        }

        if (candidato == TipoObjetoNivel.PlayerStart)
        {
            return !posicionPlayer.HasValue || posicionPlayer.Value == posicionCursor;
        }

        if (candidato == TipoObjetoNivel.EnemigoPerro1 || candidato == TipoObjetoNivel.EnemigoPerro2)
        {
            bool casillaActualEsEsteTipo = tipoActualEnCasilla == candidato;
            return casillaActualEsEsteTipo || totalEnemigos < maxEnemigos;
        }

        return true;
    }

    /// <summary>
    /// Sustituye el contenido de una casilla y actualiza plataforma, cuerda y contadores.
    /// </summary>
    /// <param name="pos">Casilla.</param>
    /// <param name="tipo">Nuevo contenido.</param>
    private void ColocarObjeto(Vector2Int pos, TipoObjetoNivel tipo)
    {
        if (objetosColocados.TryGetValue(pos, out ObjetoColocado existente))
        {
            QuitarObjeto(pos, existente);
        }

        if (tipo != TipoObjetoNivel.Vacio)
        {
            GameObject prefabUsado = tipo == TipoObjetoNivel.Cuerda
                ? PrefabDeCuerdaParaCasilla(pos)
                : ObtenerPrefab(tipo);

            if (prefabUsado == null)
            {
                Debug.LogWarning($"No hay prefab asignado para el tipo {tipo} en EditorNivelController.");
            }
            else
            {
                GameObject instancia = Instantiate(prefabUsado, new Vector3(pos.x, pos.y, 0f), Quaternion.identity);
                objetosColocados[pos] = new ObjetoColocado { tipo = tipo, instancia = instancia, prefabUsado = prefabUsado };

                switch (tipo)
                {
                    case TipoObjetoNivel.PlayerStart:
                        posicionPlayer = pos;
                        break;
                    case TipoObjetoNivel.Vaso1:
                    case TipoObjetoNivel.Vaso2:
                    case TipoObjetoNivel.Vaso3:
                        totalVasos++;
                        break;
                    case TipoObjetoNivel.EnemigoPerro1:
                    case TipoObjetoNivel.EnemigoPerro2:
                        totalEnemigos++;
                        // En el Editor el enemigo es solo un marcador visual: no hay Player
                        // en la escena, así que se desactiva su IA para evitar que busque
                        // el tag "Player" y registre un error en consola.
                        EnemyController enemyController = instancia.GetComponent<EnemyController>();
                        if (enemyController != null) enemyController.enabled = false;
                        break;
                }
            }
        }

        ActualizarPlataformaAutomatica(pos, tipo);

        // La casilla de arriba puede depender de si esta casilla tiene cuerda o no
        ActualizarCuerdaEnCasilla(pos + Vector2Int.up);

        ActualizarContadoresUI();
    }

    /// <summary>
    /// Destruye el objeto de una casilla y ajusta los contadores.
    /// </summary>
    /// <param name="pos">Casilla.</param>
    /// <param name="objeto">Objeto que se quita.</param>
    private void QuitarObjeto(Vector2Int pos, ObjetoColocado objeto)
    {
        if (objeto.instancia != null)
        {
            Destroy(objeto.instancia);
        }

        objetosColocados.Remove(pos);

        switch (objeto.tipo)
        {
            case TipoObjetoNivel.PlayerStart:
                posicionPlayer = null;
                break;
            case TipoObjetoNivel.Vaso1:
            case TipoObjetoNivel.Vaso2:
            case TipoObjetoNivel.Vaso3:
                totalVasos--;
                break;
            case TipoObjetoNivel.EnemigoPerro1:
            case TipoObjetoNivel.EnemigoPerro2:
                totalEnemigos--;
                break;
        }
    }

    /// <summary>
    /// Añade o quita la plataforma de apoyo de una casilla.
    /// </summary>
    /// <param name="pos">Casilla.</param>
    /// <param name="tipo">Contenido de la casilla.</param>
    private void ActualizarPlataformaAutomatica(Vector2Int pos, TipoObjetoNivel tipo)
    {
        bool necesitaPlataforma = pos.y != minY && ReglasNivel.RequierePlataformaAutomatica(tipo);
        bool tienePlataforma = plataformasAutomaticas.ContainsKey(pos);

        if (necesitaPlataforma && !tienePlataforma)
        {
            GameObject instancia = Instantiate(plataformaPrefab, new Vector3(pos.x, pos.y, 0f), Quaternion.identity);
            plataformasAutomaticas[pos] = instancia;
        }
        else if (!necesitaPlataforma && tienePlataforma)
        {
            Destroy(plataformasAutomaticas[pos]);
            plataformasAutomaticas.Remove(pos);
        }
    }

    /// <summary>
    /// Elige el tramo de cuerda según haya o no cuerda debajo.
    /// </summary>
    /// <param name="pos">Casilla.</param>
    private GameObject PrefabDeCuerdaParaCasilla(Vector2Int pos)
    {
        bool hayCuerdaDebajo = ObtenerTipoEnCasilla(pos + Vector2Int.down) == TipoObjetoNivel.Cuerda;
        return hayCuerdaDebajo ? cuerdaContinuacionPrefab : cuerdaPrefab;
    }

    /// <summary>
    /// Cambia el prefab de una cuerda si ha cambiado lo que tiene debajo.
    /// </summary>
    /// <param name="pos">Casilla.</param>
    private void ActualizarCuerdaEnCasilla(Vector2Int pos)
    {
        if (!objetosColocados.TryGetValue(pos, out ObjetoColocado obj) || obj.tipo != TipoObjetoNivel.Cuerda) return;

        GameObject prefabCorrecto = PrefabDeCuerdaParaCasilla(pos);
        if (obj.prefabUsado == prefabCorrecto) return;

        if (obj.instancia != null) Destroy(obj.instancia);
        obj.instancia = Instantiate(prefabCorrecto, new Vector3(pos.x, pos.y, 0f), Quaternion.identity);
        obj.prefabUsado = prefabCorrecto;
    }

    /// <summary>
    /// Devuelve el prefab de un tipo de objeto, o null si no tiene.
    /// </summary>
    /// <param name="tipo">Tipo de objeto.</param>
    private GameObject ObtenerPrefab(TipoObjetoNivel tipo)
    {
        switch (tipo)
        {
            case TipoObjetoNivel.PlayerStart: return playerStartVisualPrefab;
            case TipoObjetoNivel.Vaso1: return vaso1Prefab;
            case TipoObjetoNivel.Vaso2: return vaso2Prefab;
            case TipoObjetoNivel.Vaso3: return vaso3Prefab;
            case TipoObjetoNivel.Pilar: return pilarPrefab;
            case TipoObjetoNivel.Contenedor: return contenedorPrefab;
            case TipoObjetoNivel.EnemigoPerro1: return enemigoPerro1Prefab;
            case TipoObjetoNivel.EnemigoPerro2: return enemigoPerro2Prefab;
            case TipoObjetoNivel.Plataforma: return plataformaPrefab;
            case TipoObjetoNivel.Cuerda: return cuerdaPrefab;
            default: return null;
        }
    }

    /// <summary>
    /// Refresca los contadores de vasos y enemigos.
    /// </summary>
    private void ActualizarContadoresUI()
    {
        if (textoContadorVasos != null)
            textoContadorVasos.text = $"Vasos: {totalVasos}";

        if (textoContadorEnemigos != null)
            textoContadorEnemigos.text = $"Enemigos: {totalEnemigos}/{maxEnemigos}";
    }

    /// <summary>
    /// Indica si el nivel tiene al menos un vaso y el punto de inicio.
    /// </summary>
    public bool PuedeGuardarNivel() => totalVasos >= 1 && posicionPlayer.HasValue;

    /// <summary>
    /// Convierte lo colocado al formato de guardado.
    /// </summary>
    /// <param name="nombre">Nombre del nivel.</param>
    public DatosNivel ExportarADatosNivel(string nombre)
    {
        DatosNivel datos = new DatosNivel
        {
            nombreNivel = string.IsNullOrWhiteSpace(nombre) ? "Nivel sin nombre" : nombre
        };

        foreach (var kvp in objetosColocados)
        {
            datos.objetos.Add(new ObjetoNivelGuardado { x = kvp.Key.x, y = kvp.Key.y, tipo = kvp.Value.tipo });
        }

        return datos;
    }

    /// <summary>
    /// Coloca en el editor los objetos de un nivel guardado.
    /// </summary>
    /// <param name="datos">Nivel cargado; si es null no hace nada.</param>
    public void CargarDesdeDatosNivel(DatosNivel datos)
    {
        if (datos == null) return;

        foreach (ObjetoNivelGuardado obj in datos.objetos)
        {
            ColocarObjeto(new Vector2Int(obj.x, obj.y), obj.tipo);
        }
    }
}

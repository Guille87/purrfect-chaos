using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Menú principal y sus opciones de volumen.
/// </summary>
public class MenuController : MonoBehaviour
{
    [Header("UI Elements")]
    [Tooltip("Opción Jugar.")]
    public TextMeshProUGUI jugarText;
    [Tooltip("Opción Editor.")]
    public TextMeshProUGUI editorText;
    [Tooltip("Opción Mis Niveles.")]
    public TextMeshProUGUI misNivelesText;
    [Tooltip("Opción Opciones.")]
    public TextMeshProUGUI opcionesText;
    [Tooltip("Opción Salir.")]
    public TextMeshProUGUI salirText;
    [Tooltip("Signo \">\" de la opción resaltada.")]
    public TextMeshProUGUI selectorText;

    [Header("Paneles Opciones")]
    [Tooltip("Panel principal.")]
    public CanvasGroup panelMenuPrincipal;
    [Tooltip("Panel de volumen.")]
    public CanvasGroup panelOpciones;
    [Tooltip("Panel de niveles propios.")]
    public CanvasGroup panelMisNiveles;

    [Header("Mis Niveles")]
    [Tooltip("Controlador de los niveles propios.")]
    public MenuMisNivelesController misNivelesController;

    [Header("Opciones UI")]
    [Tooltip("Opción de volumen de música.")]
    public TextMeshProUGUI musicaText;
    [Tooltip("Opción de volumen de efectos.")]
    public TextMeshProUGUI fxText;
    [Tooltip("Opción Volver.")]
    public TextMeshProUGUI volverText;
    [Tooltip("Volumen de música, de 0 a 10.")]
    public Slider musicaSlider;
    [Tooltip("Volumen de efectos, de 0 a 10.")]
    public Slider fxSlider;

    [Header("Audio")]
    [Tooltip("Música del menú.")]
    public AudioClip musicaMenu;

    [Header("SFX")]
    [Tooltip("Sonido al moverse.")]
    public AudioClip sfx_menu_move;
    [Tooltip("Sonido al entrar en un submenú.")]
    public AudioClip sfx_menu_select_in;
    [Tooltip("Sonido al volver o salir.")]
    public AudioClip sfx_menu_select_out;
    [Tooltip("Sonido al empezar a jugar.")]
    public AudioClip sfx_menu_select_play;

    private TextMeshProUGUI[] opcionesTexto;
    private TextMeshProUGUI[] textosOpciones;
    private int opcionSeleccionada;
    private bool enOpciones = false;
    private bool enMisNiveles = false;
    private int opcionOpcionesSeleccionada = 0;

    private const float EspacioSelector = 20f;

    private InputSystem_Actions controls;

    void Awake()
    {
        // Inicializar los controles
        controls ??= new InputSystem_Actions();

        // Activar las acciones del menú
        controls.Menu.Enable();

        AudioListener.pause = false; // Asegurarse de que el audio no esté pausado
    }

    void Start()
    {
        AjustesVolumen.Cargar(musicaSlider, fxSlider);

        if (musicaMenu != null)
        {
            AudioManager.PlayMusic(musicaMenu, musicaSlider.value / 10f); // Normalizado
        }

        // Añadir todos los textos de opciones al array
        opcionesTexto = new TextMeshProUGUI[] { jugarText, editorText, misNivelesText, opcionesText, salirText };
        textosOpciones = new TextMeshProUGUI[] { musicaText, fxText, volverText };

        // Hacer que la primera opción esté seleccionada al inicio
        opcionSeleccionada = 0;

        // Se espera un frame para que el VerticalLayoutGroup calcule las posiciones antes de colocar el selector
        StartCoroutine(InicializarSelectorTrasLayout());
    }

    /// <summary>
    /// Coloca el selector cuando el diseño ya está calculado.
    /// </summary>
    private IEnumerator InicializarSelectorTrasLayout()
    {
        yield return null;
        UpdateSelectorText();
    }

    void OnEnable()
    {
        // Nos aseguramos de que los controles existan aunque OnEnable se dispare antes que Awake
        controls ??= new InputSystem_Actions();

        // Conectar las acciones de navegación y selección
        controls.Menu.Navigate.performed += OnNavigatePerformed;
        controls.Menu.Submit.performed += OnSubmitPerformed;
        controls.Menu.Cancel.performed += OnCancelPerformed;
    }

    void OnDisable()
    {
        // Desconectar las acciones cuando el script se desactiva
        controls.Menu.Navigate.performed -= OnNavigatePerformed;
        controls.Menu.Submit.performed -= OnSubmitPerformed;
        controls.Menu.Cancel.performed -= OnCancelPerformed;
    }

    void OnDestroy()
    {
        controls.Menu.Disable();
        controls.Dispose();
    }

    private void OnNavigatePerformed(InputAction.CallbackContext ctx) => NavegarMenu(ctx.ReadValue<Vector2>());

    private void OnSubmitPerformed(InputAction.CallbackContext ctx) => Seleccionar();

    private void OnCancelPerformed(InputAction.CallbackContext ctx)
    {
        if (enMisNiveles) misNivelesController.Cancelar();
        else if (enOpciones) VolverDelMenuOpciones();
    }

    /// <summary>
    /// Envía la dirección al menú activo.
    /// </summary>
    /// <param name="direccion">Dirección pulsada.</param>
    private void NavegarMenu(Vector2 direccion)
    {
        if (enMisNiveles)
        {
            misNivelesController.Navegar(direccion);
        }
        else if (!enOpciones)
        {
            // Menú principal
            if (direccion.y > 0) CambiarSeleccion(-1);
            else if (direccion.y < 0) CambiarSeleccion(1);
        }
        else
        {
            // Menú de opciones
            if (direccion.y > 0) CambiarSeleccionOpciones(-1);
            else if (direccion.y < 0) CambiarSeleccionOpciones(1);
            else if (direccion.x != 0)
            {
                // Ajuste del slider
                AjustarSlider(direccion.x);
            }
        }
    }

    /// <summary>
    /// Ejecuta la opción resaltada.
    /// </summary>
    private void Seleccionar()
    {
        if (enMisNiveles)
        {
            misNivelesController.Seleccionar();
            return;
        }

        if (enOpciones)
        {
            if (opcionOpcionesSeleccionada == 2) // Volver
            {
                VolverDelMenuOpciones();
            }
            return;
        }

        switch (opcionSeleccionada)
        {
            case 0: Jugar(); break;
            case 1: AbrirEditor(); break;
            case 2: AbrirMisNiveles(); break;
            case 3: Opciones(); break;
            case 4: Salir(); break;
        }
    }

    /// <summary>
    /// Avanza en el menú principal, en círculo.
    /// </summary>
    /// <param name="direccion">-1 sube y 1 baja.</param>
    private void CambiarSeleccion(int direccion)
    {
        opcionSeleccionada = MenuUtil.Envolver(opcionSeleccionada + direccion, opcionesTexto.Length);
        AudioManager.PlaySound(sfx_menu_move);
        UpdateSelectorText();
    }

    /// <summary>
    /// Avanza en las opciones de volumen, en círculo.
    /// </summary>
    /// <param name="direccion">-1 sube y 1 baja.</param>
    private void CambiarSeleccionOpciones(int direccion)
    {
        opcionOpcionesSeleccionada = MenuUtil.Envolver(opcionOpcionesSeleccionada + direccion, textosOpciones.Length);
        AudioManager.PlaySound(sfx_menu_move);
        UpdateSeleccionOpciones();
    }

    /// <summary>
    /// Resalta la opción de volumen actual.
    /// </summary>
    private void UpdateSeleccionOpciones()
    {
        MenuUtil.Resaltar(textosOpciones, opcionOpcionesSeleccionada);
        PosicionarSelector(textosOpciones[opcionOpcionesSeleccionada]);
    }

    /// <summary>
    /// Sube o baja un paso el volumen resaltado y lo guarda.
    /// </summary>
    /// <param name="direccionX">Negativo baja y positivo sube.</param>
    private void AjustarSlider(float direccionX)
    {
        if (opcionOpcionesSeleccionada == 0) // Música
        {
            AjustesVolumen.AjustarMusica(musicaSlider, direccionX);
        }
        else if (opcionOpcionesSeleccionada == 1) // FX
        {
            AjustesVolumen.AjustarEfectos(fxSlider, direccionX);
            AudioManager.PlaySound(sfx_menu_move); // Para oír el nuevo volumen
        }
    }

    /// <summary>
    /// Resalta la opción principal actual.
    /// </summary>
    private void UpdateSelectorText()
    {
        selectorText.text = ">";
        MenuUtil.Resaltar(opcionesTexto, opcionSeleccionada);
        PosicionarSelector(opcionesTexto[opcionSeleccionada]);
    }

    /// <summary>
    /// Coloca el signo "&gt;" junto a un texto.
    /// </summary>
    /// <param name="objetivo">Texto resaltado.</param>
    private void PosicionarSelector(TextMeshProUGUI objetivo)
    {
        SelectorUI.Posicionar(selectorText, objetivo, EspacioSelector);
    }

    /// <summary>
    /// Empieza una partida nueva en el primer nivel.
    /// </summary>
    private void Jugar()
    {
        AudioManager.PlaySound(sfx_menu_select_play);

        // Desactivar el action map del menú
        controls.Menu.Disable();

        // Resetear vidas y puntos
        if (GameManager.Instance != null)
        {
            GameManager.Instance.IniciarNuevaPartida();
        }

        // Transición a la escena de juego
        SceneTransition fader = FindAnyObjectByType<SceneTransition>();
        if (fader != null)
        {
            Debug.Log("Iniciando juego...");
            fader.TransitionToScene("Level1");
        }
    }

    /// <summary>
    /// Abre el editor con un nivel nuevo.
    /// </summary>
    private void AbrirEditor()
    {
        AudioManager.PlaySound(sfx_menu_select_in);

        controls.Menu.Disable();

        ContextoNivelPersonalizado.slotAEditar = -1; // Crear nivel nuevo

        SceneTransition fader = FindAnyObjectByType<SceneTransition>();
        if (fader != null)
        {
            fader.TransitionToScene("Editor");
        }
    }

    /// <summary>
    /// Muestra los niveles propios.
    /// </summary>
    private void AbrirMisNiveles()
    {
        enMisNiveles = true;

        AudioManager.PlaySound(sfx_menu_select_in);

        MenuUtil.MostrarPanel(panelMisNiveles, true);
        MenuUtil.MostrarPanel(panelMenuPrincipal, false);

        misNivelesController.MostrarPanel();
    }

    /// <summary>
    /// Vuelve de los niveles propios al menú principal.
    /// </summary>
    public void VolverDelMenuMisNiveles()
    {
        AudioManager.PlaySound(sfx_menu_select_out);

        enMisNiveles = false;

        MenuUtil.MostrarPanel(panelMenuPrincipal, true);
        MenuUtil.MostrarPanel(panelMisNiveles, false);

        UpdateSelectorText();
    }

    /// <summary>
    /// Muestra las opciones de volumen.
    /// </summary>
    private void Opciones()
    {
        enOpciones = true;

        AudioManager.PlaySound(sfx_menu_select_in);

        MenuUtil.MostrarPanel(panelOpciones, true);
        MenuUtil.MostrarPanel(panelMenuPrincipal, false);

        opcionOpcionesSeleccionada = 0;
        UpdateSeleccionOpciones();
    }

    /// <summary>
    /// Vuelve de las opciones al menú principal.
    /// </summary>
    private void VolverDelMenuOpciones()
    {
        AudioManager.PlaySound(sfx_menu_select_out);

        enOpciones = false;

        MenuUtil.MostrarPanel(panelMenuPrincipal, true);
        MenuUtil.MostrarPanel(panelOpciones, false);

        UpdateSelectorText();
    }

    /// <summary>
    /// Cierra el juego.
    /// </summary>
    private void Salir()
    {
        AudioManager.PlaySound(sfx_menu_select_out);
        // Salir del juego
        Application.Quit();
    }
}

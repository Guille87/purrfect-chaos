using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Menú de pausa de los niveles: reanudar, opciones de volumen o salir.
/// </summary>
public class PauseMenuController : MonoBehaviour
{
    [Header("Menú Pausa")]
    [Tooltip("Opciones principales, en orden.")]
    public TextMeshProUGUI[] textosPausa; // Reanudar, Opciones, Salir
    [Tooltip("Signo \">\" de la opción resaltada.")]
    public TextMeshProUGUI selectorText;
    [Tooltip("Panel de las opciones principales.")]
    public CanvasGroup panelMenuContent;

    [Header("Submenú Opciones")]
    [Tooltip("Panel de volumen.")]
    public CanvasGroup panelOpciones;
    [Tooltip("Música, efectos y volver.")]
    public TextMeshProUGUI[] textosOpciones; // Música, FX, Volver
    [Tooltip("Volumen de música, de 0 a 10.")]
    public Slider musicaSlider;
    [Tooltip("Volumen de efectos, de 0 a 10.")]
    public Slider fxSlider;
    [Tooltip("Posición del signo \">\" en la primera opción de volumen.")]
    public Vector2 posicionBaseSelectorOpciones = new Vector2(820, -435);
    [Tooltip("Separación vertical del signo \">\" entre opciones de volumen.")]
    public float separacionYOpciones = -100f;

    [Header("Audio")]
    [Tooltip("Sonido al moverse.")]
    public AudioClip sfx_menu_move;
    [Tooltip("Sonido al entrar en un submenú.")]
    public AudioClip sfx_menu_select_in;
    [Tooltip("Sonido al volver o salir.")]
    public AudioClip sfx_menu_select_out;
    
    private int opcionSeleccionada = 0;
    private int opcionOpcionesSeleccionada = 0;
    private bool enOpciones = false;

    private Vector2 posicionBaseSelector = new Vector2(820, -435);
    private float separacionY = -100f;

    private InputSystem_Actions controls;

    void Awake()
    {
        controls = new InputSystem_Actions();

        // Se suscribe una sola vez; abrir y cerrar el menú solo activa o desactiva el mapa "Menu".
        controls.Menu.Navigate.performed += OnNavigatePerformed;
        controls.Menu.Submit.performed += OnSubmitPerformed;
    }

    private void OnNavigatePerformed(InputAction.CallbackContext ctx) => Navegar(ctx.ReadValue<Vector2>());

    private void OnSubmitPerformed(InputAction.CallbackContext ctx) => Seleccionar();

    void OnDestroy()
    {
        controls.Menu.Disable();
        controls.Dispose();
    }

    void Start()
    {
        AjustesVolumen.Cargar(musicaSlider, fxSlider);
    }

    /// <summary>
    /// Mueve la selección o ajusta el volumen.
    /// </summary>
    /// <param name="direccion">Dirección pulsada.</param>
    void Navegar(Vector2 direccion)
    {
        if (!enOpciones)
        {
            if (direccion.y > 0) CambiarSeleccion(-1);
            else if (direccion.y < 0) CambiarSeleccion(1);
        }
        else
        {
            if (direccion.y > 0) CambiarSeleccionOpciones(-1);
            else if (direccion.y < 0) CambiarSeleccionOpciones(1);
            else if (direccion.x != 0) AjustarSlider(direccion.x);
        }
    }

    /// <summary>
    /// Ejecuta la opción resaltada.
    /// </summary>
    void Seleccionar()
    {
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
            case 0: Reanudar(); break;
            case 1: Opciones(); break;
            case 2: Salir(); break;
        }
    }

    /// <summary>
    /// Avanza en las opciones principales, en círculo.
    /// </summary>
    /// <param name="direccion">-1 sube y 1 baja.</param>
    void CambiarSeleccion(int direccion)
    {
        opcionSeleccionada = MenuUtil.Envolver(opcionSeleccionada + direccion, textosPausa.Length);
        AudioManager.PlayUISound(sfx_menu_move);
        ActualizarSelectorPrincipal();
    }

    /// <summary>
    /// Avanza en las opciones de volumen, en círculo.
    /// </summary>
    /// <param name="direccion">-1 sube y 1 baja.</param>
    private void CambiarSeleccionOpciones(int direccion)
    {
        opcionOpcionesSeleccionada = MenuUtil.Envolver(opcionOpcionesSeleccionada + direccion, textosOpciones.Length);
        AudioManager.PlayUISound(sfx_menu_move);
        ActualizarSelectorOpciones();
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
            AudioManager.PlayUISound(sfx_menu_move); // Para oír el nuevo volumen
        }
    }

    /// <summary>
    /// Resalta la opción principal actual.
    /// </summary>
    private void ActualizarSelectorPrincipal()
    {
        MenuUtil.Resaltar(textosPausa, opcionSeleccionada);
        selectorText.rectTransform.anchoredPosition = posicionBaseSelector + new Vector2(0, separacionY * opcionSeleccionada);
    }

    /// <summary>
    /// Resalta la opción de volumen actual.
    /// </summary>
    private void ActualizarSelectorOpciones()
    {
        MenuUtil.Resaltar(textosOpciones, opcionOpcionesSeleccionada);
        selectorText.rectTransform.anchoredPosition = posicionBaseSelectorOpciones + new Vector2(0, separacionYOpciones * opcionOpcionesSeleccionada);
    }

    /// <summary>
    /// Activa los controles del menú y muestra las opciones principales de la pausa.
    /// </summary>
    public void MostrarMenuPrincipal()
    {
        controls.Menu.Enable();

        enOpciones = false;

        MenuUtil.MostrarPanel(panelOpciones, false);
        MenuUtil.MostrarPanel(panelMenuContent, true);

        ActualizarSelectorPrincipal();
    }

    /// <summary>
    /// Muestra el submenú de volumen.
    /// </summary>
    private void Opciones()
    {
        enOpciones = true;

        MenuUtil.MostrarPanel(panelMenuContent, false);
        MenuUtil.MostrarPanel(panelOpciones, true);

        opcionOpcionesSeleccionada = 0;
        ActualizarSelectorOpciones();

        AudioManager.PlayUISound(sfx_menu_select_in);
    }

    /// <summary>
    /// Vuelve a las opciones principales.
    /// </summary>
    private void VolverDelMenuOpciones()
    {
        enOpciones = false;

        MenuUtil.MostrarPanel(panelOpciones, false);
        MenuUtil.MostrarPanel(panelMenuContent, true);

        ActualizarSelectorPrincipal();
        AudioManager.PlayUISound(sfx_menu_select_out);
    }

    /// <summary>
    /// Cierra el menú y continúa la partida.
    /// </summary>
    private void Reanudar()
    {
        AudioManager.PlayUISound(sfx_menu_select_out);
        CerrarMenu();
        GameManager.Instance.TogglePause();
    }

    /// <summary>
    /// Desactiva los controles y oculta los paneles.
    /// </summary>
    public void CerrarMenu()
    {
        controls.Menu.Disable();

        MenuUtil.MostrarPanel(panelMenuContent, false);
        MenuUtil.MostrarPanel(panelOpciones, false);
    }

    /// <summary>
    /// Vuelve al menú principal.
    /// </summary>
    private void Salir()
    {
        AudioManager.PlayUISound(sfx_menu_select_out);

        controls.Menu.Disable();

        SceneTransition fader = FindAnyObjectByType<SceneTransition>();
        if (fader != null) fader.TransitionToScene("MenuPrincipal");
    }
}

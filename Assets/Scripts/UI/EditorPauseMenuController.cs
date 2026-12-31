using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Menú de pausa del editor: continuar, guardar el nivel o volver al menú.
/// </summary>
public class EditorPauseMenuController : MonoBehaviour
{
    [Header("Menú Pausa")]
    [Tooltip("Opciones principales, en orden.")]
    public TextMeshProUGUI[] textosPausa; // Continuar, Guardar Nivel, Volver al Menú
    [Tooltip("Signo \">\" de la opción resaltada.")]
    public TextMeshProUGUI selectorText;
    [Tooltip("Panel de las opciones principales.")]
    public CanvasGroup panelMenuContent;

    [Header("Submenú Guardar Nivel")]
    [Tooltip("Panel de los huecos de guardado.")]
    public CanvasGroup panelGuardar;
    [Tooltip("Un texto por hueco.")]
    public TextMeshProUGUI[] textosSlots; // 4 slots
    [Tooltip("Opción \"Volver\" del guardado.")]
    public TextMeshProUGUI textoVolverGuardar;
    [Tooltip("Signo \">\" del guardado.")]
    public TextMeshProUGUI selectorGuardarText;
    [Tooltip("Aviso de guardado o de requisitos.")]
    public TextMeshProUGUI textoMensaje;

    private const float EspacioSelector = 20f;

    [Header("Referencias")]
    [Tooltip("Controlador del nivel que se edita.")]
    public EditorNivelController editorNivelController;
    [Tooltip("Gestor de la pausa.")]
    public EditorPauseManager editorPauseManager;

    [Header("Audio")]
    [Tooltip("Sonido al moverse.")]
    public AudioClip sfx_menu_move;
    [Tooltip("Sonido al entrar en un submenú.")]
    public AudioClip sfx_menu_select_in;
    [Tooltip("Sonido al volver o salir.")]
    public AudioClip sfx_menu_select_out;

    private int opcionSeleccionada = 0;
    private int slotSeleccionado = 0;
    private bool enGuardar = false;

    private InputSystem_Actions controls;

    private void Awake()
    {
        controls = new InputSystem_Actions();

        // Se suscribe una sola vez; abrir y cerrar el menú solo activa o desactiva el mapa "Menu".
        controls.Menu.Navigate.performed += OnNavigatePerformed;
        controls.Menu.Submit.performed += OnSubmitPerformed;
        controls.Menu.Cancel.performed += OnCancelPerformed;
    }

    private void OnNavigatePerformed(InputAction.CallbackContext ctx) => Navegar(ctx.ReadValue<Vector2>());

    private void OnSubmitPerformed(InputAction.CallbackContext ctx) => Seleccionar();

    private void OnCancelPerformed(InputAction.CallbackContext ctx) => Cancelar();

    private void OnDestroy()
    {
        controls.Menu.Disable();
        controls.Dispose();
    }

    /// <summary>
    /// Mueve la selección en el menú activo.
    /// </summary>
    /// <param name="direccion">Dirección pulsada.</param>
    private void Navegar(Vector2 direccion)
    {
        if (!enGuardar)
        {
            if (direccion.y > 0) CambiarSeleccion(-1);
            else if (direccion.y < 0) CambiarSeleccion(1);
        }
        else
        {
            if (direccion.y > 0) CambiarSeleccionSlot(-1);
            else if (direccion.y < 0) CambiarSeleccionSlot(1);
        }
    }

    /// <summary>
    /// Ejecuta la opción resaltada.
    /// </summary>
    private void Seleccionar()
    {
        if (enGuardar)
        {
            if (slotSeleccionado == textosSlots.Length)
            {
                CerrarGuardar();
            }
            else
            {
                IntentarGuardarEnSlot(slotSeleccionado);
            }
            return;
        }

        switch (opcionSeleccionada)
        {
            case 0: Continuar(); break;
            case 1: AbrirGuardar(); break;
            case 2: VolverAlMenuPrincipal(); break;
        }
    }

    /// <summary>
    /// Sale del submenú de guardado.
    /// </summary>
    private void Cancelar()
    {
        if (enGuardar)
        {
            CerrarGuardar();
        }
    }

    /// <summary>
    /// Avanza en las opciones principales, en círculo.
    /// </summary>
    /// <param name="direccion">-1 sube y 1 baja.</param>
    private void CambiarSeleccion(int direccion)
    {
        opcionSeleccionada += direccion;
        if (opcionSeleccionada < 0) opcionSeleccionada = textosPausa.Length - 1;
        if (opcionSeleccionada >= textosPausa.Length) opcionSeleccionada = 0;

        AudioManager.PlayUISound(sfx_menu_move);
        ActualizarSelectorPrincipal();
    }

    /// <summary>
    /// Avanza en los huecos de guardado, en círculo.
    /// </summary>
    /// <param name="direccion">-1 sube y 1 baja.</param>
    private void CambiarSeleccionSlot(int direccion)
    {
        int total = textosSlots.Length + 1;
        slotSeleccionado += direccion;
        if (slotSeleccionado < 0) slotSeleccionado = total - 1;
        if (slotSeleccionado >= total) slotSeleccionado = 0;

        AudioManager.PlayUISound(sfx_menu_move);
        ActualizarSelectorGuardar();
    }

    /// <summary>
    /// Resalta la opción principal actual.
    /// </summary>
    private void ActualizarSelectorPrincipal()
    {
        ColorUtility.TryParseHtmlString("#98FF98", out Color baseColor);

        for (int i = 0; i < textosPausa.Length; i++)
        {
            textosPausa[i].color = (i == opcionSeleccionada) ? Color.yellow : baseColor;
        }

        PosicionarSelector(selectorText, textosPausa[opcionSeleccionada]);
    }

    /// <summary>
    /// Resalta el hueco actual y borra el mensaje.
    /// </summary>
    private void ActualizarSelectorGuardar()
    {
        ColorUtility.TryParseHtmlString("#98FF98", out Color baseColor);

        for (int i = 0; i < textosSlots.Length; i++)
        {
            textosSlots[i].color = (i == slotSeleccionado) ? Color.yellow : baseColor;
        }

        bool volverSeleccionado = slotSeleccionado == textosSlots.Length;
        if (textoVolverGuardar != null) textoVolverGuardar.color = volverSeleccionado ? Color.yellow : baseColor;

        TextMeshProUGUI objetivo = volverSeleccionado ? textoVolverGuardar : textosSlots[slotSeleccionado];
        PosicionarSelector(selectorGuardarText, objetivo);

        if (textoMensaje != null) textoMensaje.text = "";
    }

    private static void PosicionarSelector(TextMeshProUGUI selector, TextMeshProUGUI objetivo)
    {
        SelectorUI.Posicionar(selector, objetivo, EspacioSelector);
    }

    /// <summary>
    /// Activa los controles del menú y muestra las opciones principales de la pausa.
    /// </summary>
    public void MostrarMenuPrincipal()
    {
        controls.Menu.Enable();

        enGuardar = false;
        opcionSeleccionada = 0;

        RefrescarNombresDeSlots();

        panelGuardar.alpha = 0f;
        panelGuardar.interactable = false;
        panelGuardar.blocksRaycasts = false;

        panelMenuContent.alpha = 1f;
        panelMenuContent.interactable = true;
        panelMenuContent.blocksRaycasts = true;

        ActualizarSelectorPrincipal();
    }

    private void Continuar()
    {
        AudioManager.PlayUISound(sfx_menu_select_out);
        CerrarMenu();
        editorPauseManager.TogglePause();
    }

    /// <summary>
    /// Muestra los huecos de guardado.
    /// </summary>
    private void AbrirGuardar()
    {
        enGuardar = true;
        slotSeleccionado = 0;

        panelMenuContent.alpha = 0f;
        panelMenuContent.interactable = false;
        panelMenuContent.blocksRaycasts = false;

        panelGuardar.alpha = 1f;
        panelGuardar.interactable = true;
        panelGuardar.blocksRaycasts = true;

        RefrescarNombresDeSlots();
        ActualizarSelectorGuardar();

        AudioManager.PlayUISound(sfx_menu_select_in);
    }

    /// <summary>
    /// Vuelve a las opciones principales.
    /// </summary>
    private void CerrarGuardar()
    {
        enGuardar = false;

        panelGuardar.alpha = 0f;
        panelGuardar.interactable = false;
        panelGuardar.blocksRaycasts = false;

        panelMenuContent.alpha = 1f;
        panelMenuContent.interactable = true;
        panelMenuContent.blocksRaycasts = true;

        ActualizarSelectorPrincipal();
        AudioManager.PlayUISound(sfx_menu_select_out);
    }

    /// <summary>
    /// Muestra qué hay en cada hueco.
    /// </summary>
    private void RefrescarNombresDeSlots()
    {
        DatosNivel[] slots = PersistenciaNivelesManager.CargarTodosLosSlots();

        for (int i = 0; i < textosSlots.Length && i < slots.Length; i++)
        {
            textosSlots[i].text = slots[i] != null
                ? $"Slot {i + 1}: {slots[i].nombreNivel}"
                : $"Slot {i + 1}: Vacío";
        }
    }

    /// <summary>
    /// Guarda el nivel si cumple los requisitos.
    /// </summary>
    /// <param name="slot">Hueco.</param>
    private void IntentarGuardarEnSlot(int slot)
    {
        if (editorNivelController == null) return;

        if (!editorNivelController.PuedeGuardarNivel())
        {
            if (textoMensaje != null) textoMensaje.text = "Necesitas al menos 1 vaso y colocar al jugador para guardar.";
            return;
        }

        string nombre = $"Nivel Personalizado {slot + 1}";
        DatosNivel datos = editorNivelController.ExportarADatosNivel(nombre);
        PersistenciaNivelesManager.GuardarNivel(slot, datos);

        RefrescarNombresDeSlots();

        if (textoMensaje != null) textoMensaje.text = "¡Nivel guardado!";

        AudioManager.PlayUISound(sfx_menu_select_out);
    }

    /// <summary>
    /// Desactiva los controles y oculta los paneles.
    /// </summary>
    public void CerrarMenu()
    {
        controls.Menu.Disable();

        panelMenuContent.alpha = 0f;
        panelMenuContent.interactable = false;
        panelMenuContent.blocksRaycasts = false;

        panelGuardar.alpha = 0f;
        panelGuardar.interactable = false;
        panelGuardar.blocksRaycasts = false;
    }

    private void VolverAlMenuPrincipal()
    {
        AudioManager.PlayUISound(sfx_menu_select_out);

        controls.Menu.Disable();

        SceneTransition fader = FindAnyObjectByType<SceneTransition>();
        if (fader != null) fader.TransitionToScene("MenuPrincipal");
    }
}

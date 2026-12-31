using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class EditorPauseMenuController : MonoBehaviour
{
    [Header("Menú Pausa")]
    public TextMeshProUGUI[] textosPausa; // Continuar, Guardar Nivel, Volver al Menú
    public TextMeshProUGUI selectorText;
    public CanvasGroup panelMenuContent;

    [Header("Submenú Guardar Nivel")]
    public CanvasGroup panelGuardar;
    public TextMeshProUGUI[] textosSlots; // 4 slots
    public TextMeshProUGUI textoVolverGuardar;
    public TextMeshProUGUI selectorGuardarText;
    public TextMeshProUGUI textoMensaje;

    private const float EspacioSelector = 20f;

    [Header("Referencias")]
    public EditorNivelController editorNivelController;
    public EditorPauseManager editorPauseManager;

    [Header("Audio")]
    public AudioClip sfx_menu_move;
    public AudioClip sfx_menu_select_in;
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

    private void Cancelar()
    {
        if (enGuardar)
        {
            CerrarGuardar();
        }
    }

    private void CambiarSeleccion(int direccion)
    {
        opcionSeleccionada += direccion;
        if (opcionSeleccionada < 0) opcionSeleccionada = textosPausa.Length - 1;
        if (opcionSeleccionada >= textosPausa.Length) opcionSeleccionada = 0;

        AudioManager.PlayUISound(sfx_menu_move);
        ActualizarSelectorPrincipal();
    }

    private void CambiarSeleccionSlot(int direccion)
    {
        int total = textosSlots.Length + 1;
        slotSeleccionado += direccion;
        if (slotSeleccionado < 0) slotSeleccionado = total - 1;
        if (slotSeleccionado >= total) slotSeleccionado = 0;

        AudioManager.PlayUISound(sfx_menu_move);
        ActualizarSelectorGuardar();
    }

    private void ActualizarSelectorPrincipal()
    {
        ColorUtility.TryParseHtmlString("#98FF98", out Color baseColor);

        for (int i = 0; i < textosPausa.Length; i++)
        {
            textosPausa[i].color = (i == opcionSeleccionada) ? Color.yellow : baseColor;
        }

        PosicionarSelector(selectorText, textosPausa[opcionSeleccionada]);
    }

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

using TMPro;
using UnityEngine;

/// <summary>
/// Submenú de niveles propios: elegir hueco y jugarlo, modificarlo o borrarlo.
/// </summary>
public class MenuMisNivelesController : MonoBehaviour
{
    /// <summary>
    /// Pantalla activa del submenú.
    /// </summary>
    private enum Estado { ListaSlots, Acciones, ConfirmarBorrado }

    [Header("Referencias")]
    [Tooltip("Menú principal al que se vuelve.")]
    public MenuController menuController;

    [Header("Lista de Slots")]
    [Tooltip("Panel de los huecos.")]
    public CanvasGroup panelListaSlots;
    [Tooltip("Un texto por hueco.")]
    public TextMeshProUGUI[] textosSlots; // 4 slots
    [Tooltip("Opción Volver de la lista.")]
    public TextMeshProUGUI textoVolverSlots;
    [Tooltip("Signo \">\" de la lista.")]
    public TextMeshProUGUI selectorSlotsText;

    [Header("Submenú Acciones (Jugar / Modificar / Borrar / Volver)")]
    [Tooltip("Panel de acciones.")]
    public CanvasGroup panelAcciones;
    [Tooltip("Jugar, Modificar, Borrar y Volver.")]
    public TextMeshProUGUI[] textosAcciones;
    [Tooltip("Signo \">\" de las acciones.")]
    public TextMeshProUGUI selectorAccionesText;

    [Header("Confirmación de Borrado (Sí / No)")]
    [Tooltip("Panel de confirmación.")]
    public CanvasGroup panelConfirmarBorrado;
    [Tooltip("Sí y No.")]
    public TextMeshProUGUI[] textosConfirmar;
    [Tooltip("Signo \">\" de la confirmación.")]
    public TextMeshProUGUI selectorConfirmarText;

    private const float EspacioSelector = 20f;

    [Header("Mensaje")]
    [Tooltip("Aviso al elegir un hueco vacío.")]
    public TextMeshProUGUI textoMensaje;

    [Header("Audio")]
    [Tooltip("Sonido al moverse.")]
    public AudioClip sfx_menu_move;
    [Tooltip("Sonido al entrar.")]
    public AudioClip sfx_menu_select_in;
    [Tooltip("Sonido al volver.")]
    public AudioClip sfx_menu_select_out;

    private Estado estado = Estado.ListaSlots;
    private int slotSeleccionado = 0;
    private int accionSeleccionada = 0;
    private int confirmarSeleccionado = 0;
    private DatosNivel[] slotsCache;

    /// <summary>
    /// Abre la lista de huecos.
    /// </summary>
    public void MostrarPanel()
    {
        estado = Estado.ListaSlots;
        slotSeleccionado = 0;

        RefrescarSlots();
        MostrarCanvasGroup(panelListaSlots, true);
        OcultarSubPaneles();
        ActualizarSelectorSlots();

        if (textoMensaje != null) textoMensaje.text = "";
    }

    /// <summary>
    /// Muestra u oculta un panel.
    /// </summary>
    /// <param name="grupo">Panel.</param>
    /// <param name="visible">Si debe verse.</param>
    private static void MostrarCanvasGroup(CanvasGroup grupo, bool visible)
    {
        if (grupo == null) return;
        grupo.alpha = visible ? 1f : 0f;
        grupo.interactable = visible;
        grupo.blocksRaycasts = visible;
    }

    /// <summary>
    /// Mueve la selección en la pantalla activa.
    /// </summary>
    /// <param name="direccion">Dirección pulsada.</param>
    public void Navegar(Vector2 direccion)
    {
        if (direccion.y == 0) return;
        int paso = direccion.y > 0 ? -1 : 1;

        switch (estado)
        {
            case Estado.ListaSlots:
                slotSeleccionado = Wrap(slotSeleccionado + paso, textosSlots.Length + 1);
                AudioManager.PlaySound(sfx_menu_move);
                ActualizarSelectorSlots();
                break;
            case Estado.Acciones:
                accionSeleccionada = Wrap(accionSeleccionada + paso, textosAcciones.Length);
                AudioManager.PlaySound(sfx_menu_move);
                ActualizarSelectorAcciones();
                break;
            case Estado.ConfirmarBorrado:
                confirmarSeleccionado = Wrap(confirmarSeleccionado + paso, textosConfirmar.Length);
                AudioManager.PlaySound(sfx_menu_move);
                ActualizarSelectorConfirmar();
                break;
        }
    }

    /// <summary>
    /// Ejecuta la opción resaltada.
    /// </summary>
    public void Seleccionar()
    {
        switch (estado)
        {
            case Estado.ListaSlots:
                if (slotSeleccionado == textosSlots.Length)
                {
                    menuController.VolverDelMenuMisNiveles();
                }
                else if (slotsCache != null && slotSeleccionado < slotsCache.Length && slotsCache[slotSeleccionado] != null)
                {
                    AbrirAcciones();
                }
                else if (textoMensaje != null)
                {
                    textoMensaje.text = "Slot vacío. Usa Editor para crear un nivel.";
                }
                break;
            case Estado.Acciones:
                switch (accionSeleccionada)
                {
                    case 0: Jugar(); break;
                    case 1: Modificar(); break;
                    case 2: AbrirConfirmarBorrado(); break;
                    case 3: VolverAListaSlots(); break;
                }
                break;
            case Estado.ConfirmarBorrado:
                if (confirmarSeleccionado == 0) // Sí
                {
                    PersistenciaNivelesManager.BorrarNivel(slotSeleccionado);
                    RefrescarSlots();
                    VolverAListaSlots();
                }
                else // No
                {
                    VolverAAcciones();
                }
                break;
        }
    }

    /// <summary>
    /// Retrocede una pantalla.
    /// </summary>
    public void Cancelar()
    {
        switch (estado)
        {
            case Estado.ListaSlots:
                menuController.VolverDelMenuMisNiveles();
                break;
            case Estado.Acciones:
                VolverAListaSlots();
                break;
            case Estado.ConfirmarBorrado:
                VolverAAcciones();
                break;
        }
    }

    /// <summary>
    /// Muestra las acciones del nivel elegido.
    /// </summary>
    private void AbrirAcciones()
    {
        estado = Estado.Acciones;
        accionSeleccionada = 0;

        MostrarCanvasGroup(panelListaSlots, false);
        panelAcciones.alpha = 1f;
        panelAcciones.interactable = true;
        panelAcciones.blocksRaycasts = true;

        ActualizarSelectorAcciones();
        AudioManager.PlaySound(sfx_menu_select_in);
    }

    /// <summary>
    /// Vuelve a la lista de huecos.
    /// </summary>
    private void VolverAListaSlots()
    {
        estado = Estado.ListaSlots;

        MostrarCanvasGroup(panelListaSlots, true);
        OcultarSubPaneles();
        ActualizarSelectorSlots();
        AudioManager.PlaySound(sfx_menu_select_out);
    }

    /// <summary>
    /// Pide confirmación antes de borrar; por defecto "No".
    /// </summary>
    private void AbrirConfirmarBorrado()
    {
        estado = Estado.ConfirmarBorrado;
        confirmarSeleccionado = 1; // Por defecto "No"

        panelAcciones.alpha = 0f;
        panelAcciones.interactable = false;
        panelAcciones.blocksRaycasts = false;

        panelConfirmarBorrado.alpha = 1f;
        panelConfirmarBorrado.interactable = true;
        panelConfirmarBorrado.blocksRaycasts = true;

        ActualizarSelectorConfirmar();
    }

    /// <summary>
    /// Vuelve a las acciones del nivel.
    /// </summary>
    private void VolverAAcciones()
    {
        estado = Estado.Acciones;

        panelConfirmarBorrado.alpha = 0f;
        panelConfirmarBorrado.interactable = false;
        panelConfirmarBorrado.blocksRaycasts = false;

        panelAcciones.alpha = 1f;
        panelAcciones.interactable = true;
        panelAcciones.blocksRaycasts = true;

        ActualizarSelectorAcciones();
    }

    /// <summary>
    /// Oculta los paneles de acciones y confirmación.
    /// </summary>
    private void OcultarSubPaneles()
    {
        panelAcciones.alpha = 0f;
        panelAcciones.interactable = false;
        panelAcciones.blocksRaycasts = false;

        panelConfirmarBorrado.alpha = 0f;
        panelConfirmarBorrado.interactable = false;
        panelConfirmarBorrado.blocksRaycasts = false;
    }

    /// <summary>
    /// Empieza una partida en el nivel elegido.
    /// </summary>
    private void Jugar()
    {
        ContextoNivelPersonalizado.slotAJugar = slotSeleccionado;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.IniciarNuevaPartida();
        }

        SceneTransition fader = FindAnyObjectByType<SceneTransition>();
        if (fader != null) fader.TransitionToScene("NivelPersonalizado");
    }

    /// <summary>
    /// Abre el nivel elegido en el editor.
    /// </summary>
    private void Modificar()
    {
        ContextoNivelPersonalizado.slotAEditar = slotSeleccionado;

        SceneTransition fader = FindAnyObjectByType<SceneTransition>();
        if (fader != null) fader.TransitionToScene("Editor");
    }

    /// <summary>
    /// Vuelve a leer los huecos guardados.
    /// </summary>
    private void RefrescarSlots()
    {
        slotsCache = PersistenciaNivelesManager.CargarTodosLosSlots();

        for (int i = 0; i < textosSlots.Length && i < slotsCache.Length; i++)
        {
            textosSlots[i].text = slotsCache[i] != null
                ? $"Slot {i + 1}: {slotsCache[i].nombreNivel}"
                : $"Slot {i + 1}: Vacío";
        }
    }

    /// <summary>
    /// Resalta el hueco actual.
    /// </summary>
    private void ActualizarSelectorSlots()
    {
        ColorUtility.TryParseHtmlString("#98FF98", out Color baseColor);

        for (int i = 0; i < textosSlots.Length; i++)
        {
            textosSlots[i].color = (i == slotSeleccionado) ? Color.yellow : baseColor;
        }

        bool volverSeleccionado = slotSeleccionado == textosSlots.Length;
        if (textoVolverSlots != null) textoVolverSlots.color = volverSeleccionado ? Color.yellow : baseColor;

        TextMeshProUGUI objetivo = volverSeleccionado ? textoVolverSlots : textosSlots[slotSeleccionado];
        PosicionarSelector(selectorSlotsText, objetivo);
    }

    /// <summary>
    /// Resalta la acción actual.
    /// </summary>
    private void ActualizarSelectorAcciones()
    {
        ColorUtility.TryParseHtmlString("#98FF98", out Color baseColor);

        for (int i = 0; i < textosAcciones.Length; i++)
        {
            textosAcciones[i].color = (i == accionSeleccionada) ? Color.yellow : baseColor;
        }

        PosicionarSelector(selectorAccionesText, textosAcciones[accionSeleccionada]);
    }

    /// <summary>
    /// Resalta la respuesta actual.
    /// </summary>
    private void ActualizarSelectorConfirmar()
    {
        ColorUtility.TryParseHtmlString("#98FF98", out Color baseColor);

        for (int i = 0; i < textosConfirmar.Length; i++)
        {
            textosConfirmar[i].color = (i == confirmarSeleccionado) ? Color.yellow : baseColor;
        }

        PosicionarSelector(selectorConfirmarText, textosConfirmar[confirmarSeleccionado]);
    }

    private static void PosicionarSelector(TextMeshProUGUI selector, TextMeshProUGUI objetivo)
    {
        SelectorUI.Posicionar(selector, objetivo, EspacioSelector);
    }

    /// <summary>
    /// Devuelve el índice dando la vuelta en los extremos.
    /// </summary>
    /// <param name="valor">Índice.</param>
    /// <param name="longitud">Número de elementos.</param>
    private static int Wrap(int valor, int longitud)
    {
        if (valor < 0) return longitud - 1;
        if (valor >= longitud) return 0;
        return valor;
    }
}

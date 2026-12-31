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
        float savedMusicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.5f);
        float savedSFXVolume = PlayerPrefs.GetFloat("SFXVolume", 0.5f);

        musicaSlider.value = savedMusicVolume * 10f;
        fxSlider.value = savedSFXVolume * 10f;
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
        opcionSeleccionada += direccion;
        if (opcionSeleccionada < 0) opcionSeleccionada = textosPausa.Length - 1;
        if (opcionSeleccionada >= textosPausa.Length) opcionSeleccionada = 0;

        AudioManager.PlayUISound(sfx_menu_move);
        ActualizarSelectorPrincipal();
    }

    /// <summary>
    /// Avanza en las opciones de volumen, en círculo.
    /// </summary>
    /// <param name="direccion">-1 sube y 1 baja.</param>
    private void CambiarSeleccionOpciones(int direccion)
    {
        opcionOpcionesSeleccionada += direccion;
        if (opcionOpcionesSeleccionada < 0) opcionOpcionesSeleccionada = textosOpciones.Length - 1;
        if (opcionOpcionesSeleccionada >= textosOpciones.Length) opcionOpcionesSeleccionada = 0;

        AudioManager.PlayUISound(sfx_menu_move);
        ActualizarSelectorOpciones();
    }

    /// <summary>
    /// Sube o baja un paso el volumen resaltado y lo guarda.
    /// </summary>
    /// <param name="direccionX">Negativo baja y positivo sube.</param>
    private void AjustarSlider(float direccionX)
    {
        float paso = 1f;

        if (opcionOpcionesSeleccionada == 0) // Música
        {
            musicaSlider.value = Mathf.Clamp(musicaSlider.value + paso * Mathf.Sign(direccionX), 0, 10);
            float normalized = musicaSlider.value / 10f;
            AudioManager.SetMusicVolume(normalized);
            PlayerPrefs.SetFloat("MusicVolume", normalized);
        }
        else if (opcionOpcionesSeleccionada == 1) // FX
        {
            fxSlider.value = Mathf.Clamp(fxSlider.value + paso * Mathf.Sign(direccionX), 0, 10);
            float normalized = fxSlider.value / 10f;
            AudioManager.SetSFXVolume(normalized);
            PlayerPrefs.SetFloat("SFXVolume", normalized);
            AudioManager.PlayUISound(sfx_menu_move);
        }

        PlayerPrefs.Save();
        Debug.Log($"Volumen Música: {musicaSlider.value / 10f}, Volumen FX: {fxSlider.value / 10f}");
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

        Vector2 nuevaPos = posicionBaseSelector + new Vector2(0, separacionY * opcionSeleccionada);
        selectorText.rectTransform.anchoredPosition = nuevaPos;
    }

    /// <summary>
    /// Resalta la opción de volumen actual.
    /// </summary>
    private void ActualizarSelectorOpciones()
    {
        ColorUtility.TryParseHtmlString("#98FF98", out Color baseColor);

        for (int i = 0; i < textosOpciones.Length; i++)
        {
            textosOpciones[i].color = (i == opcionOpcionesSeleccionada) ? Color.yellow : baseColor;
        }

        Vector2 nuevaPos = posicionBaseSelectorOpciones + new Vector2(0, separacionYOpciones * opcionOpcionesSeleccionada);
        selectorText.rectTransform.anchoredPosition = nuevaPos;
    }

    /// <summary>
    /// Activa los controles del menú y muestra las opciones principales de la pausa.
    /// </summary>
    public void MostrarMenuPrincipal()
    {
        controls.Menu.Enable();

        enOpciones = false;

        panelOpciones.alpha = 0f;
        panelOpciones.interactable = false;
        panelOpciones.blocksRaycasts = false;

        panelMenuContent.alpha = 1f;
        panelMenuContent.interactable = true;
        panelMenuContent.blocksRaycasts = true;

        ActualizarSelectorPrincipal();
    }

    /// <summary>
    /// Muestra el submenú de volumen.
    /// </summary>
    private void Opciones()
    {
        enOpciones = true;

        panelMenuContent.alpha = 0f;
        panelMenuContent.interactable = false;
        panelMenuContent.blocksRaycasts = false;

        panelOpciones.alpha = 1f;
        panelOpciones.interactable = true;
        panelOpciones.blocksRaycasts = true;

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

        panelOpciones.alpha = 0f;
        panelOpciones.interactable = false;
        panelOpciones.blocksRaycasts = false;

        panelMenuContent.alpha = 1f;
        panelMenuContent.interactable = true;
        panelMenuContent.blocksRaycasts = true;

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

        // Oculta el panel
        panelMenuContent.alpha = 0f;
        panelMenuContent.interactable = false;
        panelMenuContent.blocksRaycasts = false;

        // Por si acaso, también el submenú
        panelOpciones.alpha = 0f;
        panelOpciones.interactable = false;
        panelOpciones.blocksRaycasts = false;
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

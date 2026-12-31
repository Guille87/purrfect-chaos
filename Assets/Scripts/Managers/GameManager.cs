using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Estado de la partida: vidas, puntuación, avance de niveles y Game Over. Persiste entre escenas.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private UIController uiController;
    private GameObject gameOverPanel;
    private TextMeshProUGUI vidasText;
    private TextMeshProUGUI puntosText;

    [Header("Gameplay")]
    [Tooltip("Vidas al empezar una partida.")]
    public int vidasIniciales = 3;
    [Tooltip("Puntos necesarios para cada vida extra.")]
    public int puntuacionVidaExtra = 2500;
    [Tooltip("Máximo de vidas.")]
    public int maxVidas = 9;

    [Header("Audio")]
    [Tooltip("Música de los niveles.")]
    public AudioClip stagesLoop;
    [Tooltip("Sonido de vida extra.")]
    public AudioClip sfxLevelUp;
    [Tooltip("Sonido al perder una vida.")]
    public AudioClip sfxLoseLife;
    [Tooltip("Música de Game Over.")]
    public AudioClip musicGameOver;
    [Tooltip("Música al completar un nivel; su duración marca la espera.")]
    public AudioClip Victory;
    [Tooltip("Música de los créditos.")]
    public AudioClip musicCredits;

    [Header("Pausa")]
    [Tooltip("Pausa de la escena actual; se vuelve a buscar en cada nivel.")]
    [SerializeField] private PauseManager pauseManager;

    [Tooltip("Nombres de las escenas que son niveles.")]
    [SerializeField] private List<string> escenasJugables;
    private List<VasoController> vasosEnNivel = new List<VasoController>();

    private int vidas;
    private int puntos;
    private int proximaVidaExtra;
    private bool enTransicion = false; // Para evitar reinicios de música

    /// <summary>
    /// Vidas que quedan.
    /// </summary>
    public int Vidas => vidas; // Propiedad para acceder a las vidas desde otros scripts

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Para que no se destruya al cambiar de escena
            SceneManager.sceneLoaded += OnSceneLoaded; // Suscribirse al evento de carga de escena
        }
        else if (Instance != this)
        {
            Destroy(gameObject); // Si ya existe una instancia, destruye la nueva
        }
    }

    /// <summary>
    /// En las escenas jugables vuelve a localizar la interfaz y los vasos, y pone la música.
    /// </summary>
    /// <param name="scene">Escena cargada.</param>
    /// <param name="mode">Modo de carga.</param>
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Si estamos en la escena final de créditos
        if (scene.name == "GameCompleted")
        {
            if (musicCredits != null)
            {
                float volume = PlayerPrefs.GetFloat("MusicVolume", 0.5f);
                AudioManager.PlayMusic(musicCredits, volume);
            }
            return; // Salir sin hacer lo de escenas jugables
        }
        
        // Solo buscar los elementos de UI si estamos en la escena de juego
        if (escenasJugables.Contains(scene.name))
        {
            // Reasigna referencias a los textos
            vidasText = GameObject.Find("TextVidas")?.GetComponent<TextMeshProUGUI>();
            puntosText = GameObject.Find("TextPuntos")?.GetComponent<TextMeshProUGUI>();

            // Busca el panel de Game Over
            gameOverPanel = GameObject.Find("GameOverPanel");

            // Busca el controlador de UI
            uiController = GameObject.Find("MenuManager")?.GetComponent<UIController>();

            vasosEnNivel.Clear();
            vasosEnNivel.AddRange(FindObjectsByType<VasoController>());

            pauseManager = FindAnyObjectByType<PauseManager>();

            if (!enTransicion)
            {
                if (stagesLoop != null)
                {
                    float volume = PlayerPrefs.GetFloat("MusicVolume", 0.5f);
                    AudioManager.PlayMusic(stagesLoop, volume);
                }
                else
                {
                    Debug.LogWarning("El clip de música 'stagesLoop' no está asignado en el GameManager.");
                }
            }

            OcultarGameOverPanel();

            ActualizarUI();
        }
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded; // Desuscribirse del evento al destruir el objeto
    }
    
    /// <summary>
    /// Recupera vidas y puntos guardados.
    /// </summary>
    void Start()
    {
        if (Instance != this) return; // Evita que la instancia duplicada (a punto de ser destruida) haga trabajo de más

        // Cargar las vidas y puntos guardados o establecer valores iniciales
        vidas = PlayerPrefs.GetInt("Vidas", vidasIniciales);
        puntos = PlayerPrefs.GetInt("Puntos", 0);

        // Si no tienes vidas, reiniciar a vidasIniciales
        if (vidas <= 0)
        {
            vidas = vidasIniciales;
            puntos = 0;
            PlayerPrefs.SetInt("Vidas", vidas);
            PlayerPrefs.SetInt("Puntos", puntos);
            PlayerPrefs.Save();
        }
        
        proximaVidaExtra = puntuacionVidaExtra;

        ActualizarUI();
    }

    /// <summary>
    /// Suma puntos y concede una vida al alcanzar el umbral.
    /// </summary>
    /// <param name="cantidad">Puntos ganados.</param>
    public void SumarPuntos(int cantidad)
    {
        puntos += cantidad;

        if (vidas < maxVidas && puntos >= proximaVidaExtra)
        {
            vidas++;
            proximaVidaExtra += puntuacionVidaExtra;

            if (sfxLevelUp != null)
            {
                float volume = PlayerPrefs.GetFloat("SFXVolume", 0.5f);
                AudioManager.PlaySound(sfxLevelUp, volume);
            }
        }

        ActualizarUI();
    }

    /// <summary>
    /// Resta una vida y guarda la partida.
    /// </summary>
    /// <param name="reproducirSonido">False si quien llama ya pone el sonido.</param>
    public void PerderVida(bool reproducirSonido = true)
    {
        if (vidas <= 0) return;

        vidas--;

        if (reproducirSonido && sfxLoseLife != null)
        {
            float volume = PlayerPrefs.GetFloat("SFXVolume", 0.5f);
            AudioManager.PlaySound(sfxLoseLife, volume);
        }

        // Guardar las nuevas vidas y puntos
        PlayerPrefs.SetInt("Vidas", vidas);
        PlayerPrefs.SetInt("Puntos", puntos);
        PlayerPrefs.Save();

        ActualizarUI();
    }

    /// <summary>
    /// Refresca los textos de vidas y puntos.
    /// </summary>
    private void ActualizarUI()
    {
        if (vidasText != null)
            vidasText.text = "Vidas: " + vidas;
        
        if (puntosText != null)
            puntosText.text = "Puntos: " + puntos;
    }

    /// <summary>
    /// Descuenta un vaso y, si era el último, completa el nivel.
    /// </summary>
    /// <param name="vaso">Vaso que se ha roto.</param>
    public void VasoRoto(VasoController vaso)
    {
        // Asegurarnos de que la lista está actualizada
        if (!vasosEnNivel.Contains(vaso))
        {
            vasosEnNivel.Clear();
            vasosEnNivel.AddRange(FindObjectsByType<VasoController>());
        }
        
        vasosEnNivel.Remove(vaso);

        if (vasosEnNivel.Count == 0)
        {
            StartCoroutine(EsperarYPasarNivel());
        }
    }

    /// <summary>
    /// Detiene el juego mientras suena la música de victoria y cambia de nivel.
    /// </summary>
    private IEnumerator EsperarYPasarNivel()
    {
        enTransicion = true;
        
        if (Victory != null)
        {
            float volume = PlayerPrefs.GetFloat("MusicVolume", 0.5f);
            AudioManager.PlayMusic(Victory, volume, loop: false);
        }

        Time.timeScale = 0f;
        if (Victory != null)
            yield return new WaitForSecondsRealtime(Victory.length); // Esperar a que termine la música
        Time.timeScale = 1f;

        PasarAlSiguienteNivel();

        enTransicion = false;
    }

    /// <summary>
    /// Carga la siguiente escena según su índice; desde un nivel propio vuelve al menú.
    /// </summary>
    private void PasarAlSiguienteNivel()
    {
        if (SceneManager.GetActiveScene().name == "NivelPersonalizado")
        {
            Debug.Log("Nivel personalizado completado, volviendo al menú principal.");
            SceneTransition faderNivelPersonalizado = FindAnyObjectByType<SceneTransition>();
            if (faderNivelPersonalizado != null)
            {
                faderNivelPersonalizado.TransitionToScene("MenuPrincipal");
            }
            return;
        }

        int escenaActualIndex = SceneManager.GetActiveScene().buildIndex;
        int siguienteEscenaIndex = escenaActualIndex + 1;

        if (siguienteEscenaIndex < SceneManager.sceneCountInBuildSettings)
        {
            string siguienteEscenaName = System.IO.Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(siguienteEscenaIndex));
            Debug.Log("Cargando siguiente escena: " + siguienteEscenaName);
            SceneTransition fader = FindAnyObjectByType<SceneTransition>();
            if (fader != null)
            {
                fader.TransitionToScene(siguienteEscenaName);
            }
        }
        else
        {
            Debug.Log("¡Has completado todos los niveles!");
            SceneTransition fader = FindAnyObjectByType<SceneTransition>();
            if (fader != null)
            {
                fader.TransitionToScene("GameCompleted");
            }
        }
    }

    /// <summary>
    /// Deja vidas, puntuación y umbral de vida extra como al empezar, y guarda la partida.
    /// </summary>
    public void IniciarNuevaPartida()
    {
        vidas = vidasIniciales;
        puntos = 0;
        proximaVidaExtra = puntuacionVidaExtra;
        
        PlayerPrefs.SetInt("Vidas", vidas);
        PlayerPrefs.SetInt("Puntos", puntos);
        PlayerPrefs.Save();
        
        Debug.Log("Vidas iniciales: " + vidasIniciales);
        Debug.Log("Vidas cargadas: " + vidas);
    }

    /// <summary>
    /// Pausa o reanuda el nivel actual.
    /// </summary>
    public void TogglePause()
    {
        if (pauseManager != null)
        {
            pauseManager.TogglePause();
        }
    }

    /// <summary>
    /// Guarda la partida y recarga el nivel.
    /// </summary>
    public void ReiniciarJuego()
    {
        // Guardar el estado de las vidas y los puntos al morir
        PlayerPrefs.SetInt("Vidas", vidas);
        PlayerPrefs.SetInt("Puntos", puntos);
        PlayerPrefs.Save();
        
        // Cargar la escena de nuevo
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    /// <summary>
    /// Oculta el panel de Game Over.
    /// </summary>
    public void OcultarGameOverPanel()
    {
        if (gameOverPanel != null)
        {
            CanvasGroup cg = gameOverPanel.GetComponent<CanvasGroup>();
            if (cg != null)
            {
                cg.alpha = 0f; // Invisible
                cg.interactable = false;
                cg.blocksRaycasts = false;
            }
        }
    }

    /// <summary>
    /// Muestra el panel de Game Over.
    /// </summary>
    public void MostrarGameOverPanel()
    {
        if (gameOverPanel != null)
        {
            CanvasGroup cg = gameOverPanel.GetComponent<CanvasGroup>();
            if (cg != null)
            {
                cg.alpha = 1f; // Visible
                cg.interactable = true;
                cg.blocksRaycasts = true;
            }
        }
    }

    /// <summary>
    /// Muestra el panel, pone su música y detiene el juego.
    /// </summary>
    public void GameOver()
    {
        if (gameOverPanel != null)
        {
            MostrarGameOverPanel();
        }

        if (musicGameOver != null)
        {
            float volume = PlayerPrefs.GetFloat("MusicVolume", 0.5f);
            AudioManager.PlayMusic(musicGameOver, volume);
        }

        Time.timeScale = 0f;
    }
}

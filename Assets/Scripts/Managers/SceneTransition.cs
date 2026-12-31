using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Fundidos a negro entre escenas. Persiste entre ellas.
/// </summary>
public class SceneTransition : MonoBehaviour
{
    [Tooltip("Panel negro que se funde.")]
    public CanvasGroup fadePanel;
    [Tooltip("Duración de cada fundido, en segundos.")]
    public float fadeDuration = 1f;

    private static SceneTransition instance;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    
    void Start()
    {
        if (instance != this) return; // Evita que la instancia duplicada (a punto de ser destruida) haga trabajo de más

        // Al iniciar la escena, hacer un fade-in
        if (fadePanel != null)
            StartCoroutine(FadeIn());
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (fadePanel != null)
        {
            fadePanel.alpha = 1f;
            StartCoroutine(FadeIn());
        }
    }

    /// <summary>
    /// Funde a negro y carga una escena.
    /// </summary>
    /// <param name="sceneName">Nombre de la escena.</param>
    public void TransitionToScene(string sceneName)
    {
        StartCoroutine(FadeOutAndLoad(sceneName));
    }

    /// <summary>
    /// Aclara la pantalla.
    /// </summary>
    private IEnumerator FadeIn()
    {
        fadePanel.blocksRaycasts = true;
        float timer = 0f;

        while (timer < fadeDuration)
        {
            fadePanel.alpha = 1f - (timer / fadeDuration);
            timer += Time.unscaledDeltaTime;
            yield return null;
        }

        fadePanel.alpha = 0f;
        fadePanel.blocksRaycasts = false;
    }

    /// <summary>
    /// Oscurece la pantalla con el juego detenido y carga la escena.
    /// </summary>
    /// <param name="sceneName">Nombre de la escena.</param>
    private IEnumerator FadeOutAndLoad(string sceneName)
    {
        Time.timeScale = 0f;

        fadePanel.blocksRaycasts = true;
        float timer = 0f;

        while (timer < fadeDuration)
        {
            fadePanel.alpha = timer / fadeDuration;
            timer += Time.unscaledDeltaTime;
            yield return null;
        }

        fadePanel.alpha = 1f;
        yield return null;

        SceneManager.LoadScene(sceneName);
    }
}

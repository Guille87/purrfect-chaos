using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Pausa del editor de niveles: detiene el juego y cambia al mapa de acciones del menú.
/// </summary>
public class EditorPauseManager : MonoBehaviour
{
    [Tooltip("Panel del menú de pausa.")]
    public CanvasGroup pauseCanvasGroup;
    [Tooltip("Controlador de las opciones de pausa.")]
    public EditorPauseMenuController pauseMenuController;
    [Tooltip("PlayerInput del cursor.")]
    public PlayerInput playerInput;

    [Header("Audio Clips")]
    [Tooltip("Sonido al pausar.")]
    public AudioClip pauseInClip;
    [Tooltip("Sonido al reanudar.")]
    public AudioClip pauseOutClip;

    private bool isPaused = false;

    private void Start()
    {
        HidePauseMenu();
    }

    private void OnEnable()
    {
        if (!playerInput.enabled)
            playerInput.enabled = true;
    }

    /// <summary>
    /// Pausa o reanuda.
    /// </summary>
    public void TogglePause()
    {
        if (isPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    /// <summary>
    /// Detiene el juego y muestra el menú.
    /// </summary>
    private void PauseGame()
    {
        if (isPaused) return;

        Time.timeScale = 0f;
        isPaused = true;
        ShowPauseMenu();

        playerInput.SwitchCurrentActionMap("Menu");

        if (pauseInClip != null)
        {
            AudioManager.PlayUISound(pauseInClip);
        }

        AudioManager.PauseMusic();
        AudioListener.pause = true;
    }

    /// <summary>
    /// Reanuda el juego y oculta el menú.
    /// </summary>
    private void ResumeGame()
    {
        if (!isPaused) return;

        Time.timeScale = 1f;
        isPaused = false;
        HidePauseMenu();

        playerInput.SwitchCurrentActionMap("Player");

        if (pauseOutClip != null)
        {
            AudioManager.PlaySound(pauseOutClip);
        }

        AudioManager.ResumeMusic();
        AudioListener.pause = false;
    }

    private void ShowPauseMenu()
    {
        if (pauseCanvasGroup != null)
        {
            pauseCanvasGroup.alpha = 1f;
            pauseCanvasGroup.interactable = true;
            pauseCanvasGroup.blocksRaycasts = true;
        }

        if (pauseMenuController != null)
        {
            pauseMenuController.MostrarMenuPrincipal();
        }
    }

    private void HidePauseMenu()
    {
        if (pauseCanvasGroup != null)
        {
            pauseCanvasGroup.alpha = 0f;
            pauseCanvasGroup.interactable = false;
            pauseCanvasGroup.blocksRaycasts = false;
        }
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Pausa de un nivel: detiene tiempo y audio y cambia al mapa de acciones del menú.
/// </summary>
public class PauseManager : MonoBehaviour
{
    [Tooltip("Panel del menú de pausa.")]
    public CanvasGroup pauseCanvasGroup;
    [Tooltip("Controlador de las opciones de pausa.")]
    public PauseMenuController pauseMenuController;
    [Tooltip("PlayerInput del jugador.")]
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
        if (playerInput != null && !playerInput.enabled)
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
    void PauseGame()
    {
        if (!isPaused)
        {
            Time.timeScale = 0f;
            isPaused = true;
            ShowPauseMenu();
            
            playerInput.SwitchCurrentActionMap("Menu");
            
            // Reproducir el sonido de pausa
            if (pauseInClip != null)
            {
                AudioManager.PlayUISound(pauseInClip);
            }

            AudioManager.PauseMusic();
            AudioListener.pause = true; // Pausar todos los sonidos
        }
    }

    /// <summary>
    /// Reanuda el juego y oculta el menú.
    /// </summary>
    void ResumeGame()
    {
        if (isPaused)
        {
            Time.timeScale = 1f;
            isPaused = false;
            HidePauseMenu();

            playerInput.SwitchCurrentActionMap("Player");

            // Reproducir el sonido de reanudación
            if (pauseOutClip != null)
            {
                AudioManager.PlaySound(pauseOutClip);
            }

            AudioManager.ResumeMusic();
            AudioListener.pause = false; // Reanudar todos los sonidos
        }
    }

    /// <summary>
    /// Hace visible el panel de pausa.
    /// </summary>
    void ShowPauseMenu()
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

    /// <summary>
    /// Oculta el panel de pausa.
    /// </summary>
    void HidePauseMenu()
    {
        if (pauseCanvasGroup != null)
        {
            pauseCanvasGroup.alpha = 0f;
            pauseCanvasGroup.interactable = false;
            pauseCanvasGroup.blocksRaycasts = false;
        }
    }
}

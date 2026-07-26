using UnityEngine;
using UnityEngine.InputSystem;

public class EditorPauseManager : MonoBehaviour
{
    public CanvasGroup pauseCanvasGroup;
    public EditorPauseMenuController pauseMenuController;
    public PlayerInput playerInput;

    [Header("Audio Clips")]
    public AudioClip pauseInClip;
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

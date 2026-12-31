using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

/// <summary>
/// Con el panel de Game Over visible, vuelve al menú al pulsar cualquier tecla o botón.
/// </summary>
public class GameOverInput : MonoBehaviour
{
    private UIController uiController;
    private CanvasGroup gameOverCanvasGroup;
    private bool keyPressed = false;

    void Awake()
    {
        uiController = FindAnyObjectByType<UIController>();
        gameOverCanvasGroup = GetComponent<CanvasGroup>();
    }

    void Update()
    {
        // Solo escuchar la entrada si el panel de Game Over está visible
        if (gameOverCanvasGroup != null && gameOverCanvasGroup.alpha == 1f && !keyPressed)
        {
            if (AnyKeyOrButtonPressed())
            {
                keyPressed = true;
                VolverAlMenu();
            }
        }
    }

    /// <summary>
    /// Indica si se ha pulsado una tecla o un botón del mando en este fotograma.
    /// </summary>
    private bool AnyKeyOrButtonPressed()
    {
        // Detecta cualquier tecla de teclado
        if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
            return true;

        // Detecta cualquier botón de gamepad
        if (Gamepad.current != null)
        {
            foreach (var control in Gamepad.current.allControls)
            {
                // Verifica si el control es un ButtonControl y si fue presionado este frame
                if (control is ButtonControl button && button.wasPressedThisFrame)
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>
    /// Reanuda el tiempo y carga el menú principal.
    /// </summary>
    private void VolverAlMenu()
    {
        if (uiController != null)
        {
            Time.timeScale = 1f;
            uiController.VolverAlMenu();
        }
    }
}

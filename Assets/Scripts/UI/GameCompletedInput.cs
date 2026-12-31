using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

/// <summary>
/// En los créditos, vuelve al menú al pulsar cualquier tecla o botón.
/// </summary>
public class GameCompletedInput : MonoBehaviour
{
    private bool keyPressed = false;

    void Update()
    {
        if (!keyPressed && AnyKeyOrButtonPressed())
        {
            keyPressed = true;
            VolverAlMenu();
        }
    }

    /// <summary>
    /// Indica si se ha pulsado una tecla o un botón del mando en este fotograma.
    /// </summary>
    private bool AnyKeyOrButtonPressed()
    {
        if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
            return true;

        if (Gamepad.current != null)
        {
            foreach (var control in Gamepad.current.allControls)
            {
                if (control is ButtonControl button && button.wasPressedThisFrame)
                    return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Carga el menú principal.
    /// </summary>
    private void VolverAlMenu()
    {
        SceneTransition fader = FindAnyObjectByType<SceneTransition>();
        if (fader != null)
        {
            fader.TransitionToScene("MenuPrincipal");
        }
    }
}

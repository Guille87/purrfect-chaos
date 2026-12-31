using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

/// <summary>
/// Lectura directa de teclado y mando para las pantallas de "pulsa cualquier tecla".
/// </summary>
public static class EntradaUtil
{
    /// <summary>
    /// Indica si se ha pulsado una tecla o un botón del mando en este fotograma.
    /// </summary>
    public static bool CualquierTeclaOBoton()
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
}

using UnityEngine;

/// <summary>
/// Acciones de interfaz disponibles en las escenas de juego.
/// </summary>
public class UIController : MonoBehaviour
{
    /// <summary>
    /// Vuelve al menú principal con un fundido.
    /// </summary>
    public void VolverAlMenu()
    {
        SceneTransition fader = FindAnyObjectByType<SceneTransition>();
        if (fader != null)
        {
            fader.TransitionToScene("MenuPrincipal");
        }
    }
}

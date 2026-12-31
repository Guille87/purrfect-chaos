using UnityEngine;

/// <summary>
/// En los créditos, vuelve al menú al pulsar cualquier tecla o botón.
/// </summary>
public class GameCompletedInput : MonoBehaviour
{
    private bool keyPressed = false;

    void Update()
    {
        if (!keyPressed && EntradaUtil.CualquierTeclaOBoton())
        {
            keyPressed = true;
            VolverAlMenu();
        }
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

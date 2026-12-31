using UnityEngine;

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
            if (EntradaUtil.CualquierTeclaOBoton())
            {
                keyPressed = true;
                VolverAlMenu();
            }
        }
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

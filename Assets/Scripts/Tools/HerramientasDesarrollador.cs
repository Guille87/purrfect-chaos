using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Atajos de desarrollo: F12 hace que la introducción vuelva a mostrar los controles.
/// </summary>
public class HerramientasDesarrollador : MonoBehaviour
{
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current[Key.F12].wasPressedThisFrame)
        {
            PlayerPrefs.DeleteKey(Preferencias.ClaveControlesMostrados);
            PlayerPrefs.Save();
            Debug.Log("Clave 'ControlesMostrados' eliminada.");
        }
    }
}

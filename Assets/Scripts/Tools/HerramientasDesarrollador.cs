using UnityEngine;
using UnityEngine.InputSystem;

public class HerramientasDesarrollador : MonoBehaviour
{
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current[Key.F12].wasPressedThisFrame)
        {
            PlayerPrefs.DeleteKey("ControlesMostrados");
            PlayerPrefs.Save();
            Debug.Log("Clave 'ControlesMostrados' eliminada.");
        }
    }
}

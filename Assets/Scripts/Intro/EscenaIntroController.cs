using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.SceneManagement;

/// <summary>
/// Muestra los controles la primera vez que se abre el juego; después pasa directamente al menú.
/// </summary>
public class EscenaIntroController : MonoBehaviour
{
    [Tooltip("Animator del Neko que corre.")]
    [SerializeField] Animator nekoCorriendoAnimator; // Referencia al Animator del Neko
    [Tooltip("Animator del Neko que trepa.")]
    [SerializeField] Animator nekoEscalandoAnimator; // Referencia al Animator del Neko
    [Tooltip("Animator del Neko que ataca.")]
    [SerializeField] Animator nekoAtacandoAnimator; // Referencia al Animator del Neko
    [Tooltip("Objeto del Neko que corre.")]
    [SerializeField] GameObject nekoCorriendoGO; // Referencia al GameObject que contiene el Neko corriendo
    [Tooltip("Objeto del Neko que trepa.")]
    [SerializeField] GameObject nekoEscalandoGO; // Referencia al GameObject que contiene el Neko escalando
    [Tooltip("Objeto del Neko que ataca.")]
    [SerializeField] GameObject nekoAtacandoGO; // Referencia al GameObject que contiene el Neko atacando
    [Tooltip("Texto que invita a pulsar una tecla.")]
    [SerializeField] TextMeshProUGUI textContinuar; // TextMeshProUGUI para el texto de "Pulsa cualquier tecla"
    [Tooltip("Segundos antes de mostrar el texto de continuar.")]
    [SerializeField] float tiempoEspera = 4f; // Tiempo de espera antes de mostrar "Pulsa cualquier tecla"

    private bool esperaTerminado = false;
    private SceneTransition sceneTransition; // Referencia al SceneTransition para manejar la transición de escenas
    private bool keyPressed = false; // Para asegurarse de que solo se presiona una vez
    private CanvasGroup canvasTextosGroup; // CanvasGroup para los textos

    void Start()
    {
        // Obtener el componente SceneTransition
        sceneTransition = FindAnyObjectByType<SceneTransition>();

        // Obtener los componentes CanvasGroup de los Canvas
        GameObject canvasTextosGO = GameObject.Find("CanvasTextos");
        if (canvasTextosGO == null)
        {
            Debug.LogError("EscenaIntroController no encontró el GameObject 'CanvasTextos' en la escena.");
            return;
        }
        canvasTextosGroup = canvasTextosGO.GetComponent<CanvasGroup>();

        // Asegurarnos de que todo el CanvasTextos esté oculto inicialmente
        canvasTextosGroup.alpha = 0f;
        canvasTextosGroup.interactable = false;
        canvasTextosGroup.blocksRaycasts = false;

        // Asegurarnos de que los GameObjects del Neko estén desactivados al inicio
        nekoCorriendoGO.SetActive(false);
        nekoEscalandoGO.SetActive(false);
        nekoAtacandoGO.SetActive(false);

        // Comenzamos inmediatamente con la lógica de la escena
        StartCoroutine(VerificarPrimeraVezYTransitar());
    }

    /// <summary>
    /// Decide si se muestran los controles o se va al menú.
    /// </summary>
    private IEnumerator VerificarPrimeraVezYTransitar()
    {
        // Esperamos un breve momento para mostrar la pantalla negra
        yield return new WaitForSeconds(0.5f);

        // Verificar si es la primera vez que se muestran los controles
        if (PlayerPrefs.GetInt("ControlesMostrados", 0) == 1)
        {
            // Si ya se han mostrado los controles, cambiamos directamente a MenuPrincipal
            SceneManager.LoadScene("MenuPrincipal");
        }
        else
        {
            // Si es la primera vez, mostramos los controles
            MostrarControles();
            MostrarNeko();
        }
    }

    /// <summary>
    /// Activa las tres demostraciones animadas de Neko.
    /// </summary>
    private void MostrarNeko()
    {
        // Activamos el GameObject del Neko escalando
        if (nekoCorriendoGO != null)
        {
            nekoCorriendoGO.SetActive(true);

            // Activamos la animación de correr
            if (nekoCorriendoAnimator != null)
            {
                nekoCorriendoAnimator.SetBool("isRunning", true);
            }
        }

        // Activamos el GameObject del Neko escalando
        if (nekoEscalandoGO != null)
        {
            nekoEscalandoGO.SetActive(true);

            if (nekoEscalandoAnimator != null)
            {
                // Activamos la animación de escalar
                nekoEscalandoAnimator.SetBool("isClimbing", true);
            }
        }

        // Activamos el GameObject del Neko atacando
        if (nekoAtacandoGO != null)
        {
            nekoAtacandoGO.SetActive(true);

            if (nekoAtacandoAnimator != null)
            {
                // Activamos la animación de atacar
                StartCoroutine(RepetirAtaque());
            }
        }
    }

    /// <summary>
    /// Repite la animación de ataque cada segundo.
    /// </summary>
    private IEnumerator RepetirAtaque()
    {
        while (true)
        {
            // Activamos la animación de atacar
            if (nekoAtacandoAnimator != null)
            {
                nekoAtacandoAnimator.SetTrigger("isAttacking");
            }

            // Esperamos un tiempo antes de repetir el ataque
            yield return new WaitForSeconds(1f); // Tiempo entre ataques
        }
    }

    /// <summary>
    /// Muestra los textos de los controles.
    /// </summary>
    private void MostrarControles()
    {
        // Mostrar el contenido del CanvasTextos
        canvasTextosGroup.alpha = 1f;  // Hacemos visible el CanvasTextos
        canvasTextosGroup.interactable = true;  // Permitimos la interacción
        canvasTextosGroup.blocksRaycasts = true;  // Permitimos que el Canvas reciba raycasts

        // Comenzamos la espera para mostrar el mensaje de "Pulsa cualquier tecla"
        StartCoroutine(MostrarMensajeContinuar());
    }

    // Coroutine para mostrar el mensaje de "Pulsa cualquier tecla"
    /// <summary>
    /// Tras la espera, hace aparecer el aviso para continuar.
    /// </summary>
    private IEnumerator MostrarMensajeContinuar()
    {
        yield return new WaitForSeconds(tiempoEspera); // Esperamos el tiempo especificado antes de mostrar el mensaje

        // Después de esperar, mostramos el texto de continuar gradualmente
        float duracion = 0.5f; // duración del fade-in
        float tiempo = 0f;

        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            float alpha = Mathf.Clamp01(tiempo / duracion);
            textContinuar.alpha = alpha;
            yield return null;
        }

        esperaTerminado = true; // Ahora se puede continuar
    }

    void Update()
    {
        // Verificamos si el jugador presiona cualquier tecla para continuar
        if (esperaTerminado && !keyPressed)
        {
            if (AnyKeyOrButtonPressed())
            {
                keyPressed = true; // Prevenimos que se detecte más de una vez

                // Guardamos que ya se han mostrado los controles para que no aparezcan más
                PlayerPrefs.SetInt("ControlesMostrados", 1);
                PlayerPrefs.Save();

                // Usamos el SceneTransition para cambiar la escena
                if (sceneTransition != null)
                {
                    sceneTransition.TransitionToScene("MenuPrincipal");
                }
            }
        }
    }

    // Detecta si se presionó cualquier tecla del teclado o botón del gamepad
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
}

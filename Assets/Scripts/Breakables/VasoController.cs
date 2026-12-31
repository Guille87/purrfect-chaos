using UnityEngine;

/// <summary>
/// Vaso rompible. El tipo decide cuántos golpes aguanta y cuántos puntos da.
/// </summary>
public class VasoController : MonoBehaviour
{
    /// <summary>
    /// Vaso1: un golpe y 100 puntos; Vaso2: dos y 200; Vaso3: tres y 300.
    /// </summary>
    public enum TipoVaso { Vaso1, Vaso2, Vaso3 }
    [Tooltip("Golpes que aguanta y puntos que da.")]
    public TipoVaso tipoVaso;

    private SpriteRenderer sr;
    private Animator animator;
    private int golpes = 0;

    [Tooltip("Sprite tras el primer golpe (Vaso2 y Vaso3).")]
    public Sprite grieta1;
    [Tooltip("Sprite tras el segundo golpe (solo Vaso3).")]
    public Sprite grieta2;

    [Tooltip("Sonido de un golpe que no rompe el vaso.")]
    public AudioClip sfxGolpe;
    [Tooltip("Sonido al romperse.")]
    public AudioClip sfxRomper;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        if (sr == null)
        Debug.LogError("Falta el SpriteRenderer en " + name);

        if (animator == null)
            Debug.LogError("Falta el Animator en " + name);
        else
            animator.enabled = false; // Desactivamos el animator al inicio
    }

    /// <summary>
    /// Aplica un golpe: agrieta el vaso o lo rompe.
    /// </summary>
    public void Golpear()
    {
        golpes++;

        switch (tipoVaso)
        {
            case TipoVaso.Vaso1:
                Romper(100);
                break;

            case TipoVaso.Vaso2:
                if (golpes == 1)
                {
                    sr.sprite = grieta1;
                    ReproducirGolpe();
                }
                else
                {
                    Romper(200);
                }
                break;

            case TipoVaso.Vaso3:
                if (golpes == 1)
                {
                    sr.sprite = grieta1;
                    ReproducirGolpe();
                }
                else if (golpes == 2)
                {
                    sr.sprite = grieta2;
                    ReproducirGolpe();
                }
                else
                {
                    Romper(300);
                }
                break;
        }
    }

    private void ReproducirGolpe()
    {
        // Reproducir el sonido de golpe
        if (sfxGolpe != null)
            AudioManager.PlaySound(sfxGolpe);
    }

    /// <summary>
    /// Rompe el vaso, suma los puntos y avisa a GameManager.
    /// </summary>
    /// <param name="puntos">Puntos que se suman.</param>
    private void Romper(int puntos)
    {
        if (sfxRomper != null)
            AudioManager.PlaySound(sfxRomper);
        
        if (animator != null)
        {
            animator.enabled = true; // Activamos el animator para la animación de romper
            animator.SetTrigger("Romper");
        }

        GameManager.Instance.SumarPuntos(puntos);
        GameManager.Instance.VasoRoto(this);
        Destroy(gameObject, 0.3f);
    }
}

using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Controles de volumen compartidos por el menú principal y el de pausa. Los sliders van de 0 a 10.
/// </summary>
public static class AjustesVolumen
{
    private const float Maximo = 10f;

    /// <summary>
    /// Coloca los sliders según el volumen guardado.
    /// </summary>
    /// <param name="musica">Slider de música.</param>
    /// <param name="efectos">Slider de efectos.</param>
    public static void Cargar(Slider musica, Slider efectos)
    {
        musica.value = Preferencias.VolumenMusica * Maximo;
        efectos.value = Preferencias.VolumenEfectos * Maximo;
    }

    /// <summary>
    /// Sube o baja un paso el volumen de música, lo aplica y lo guarda.
    /// </summary>
    /// <param name="slider">Slider de música.</param>
    /// <param name="direccion">Negativo baja y positivo sube.</param>
    public static void AjustarMusica(Slider slider, float direccion)
    {
        float volumen = Mover(slider, direccion);
        AudioManager.SetMusicVolume(volumen);
        Preferencias.VolumenMusica = volumen;
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Sube o baja un paso el volumen de efectos, lo aplica y lo guarda.
    /// </summary>
    /// <param name="slider">Slider de efectos.</param>
    /// <param name="direccion">Negativo baja y positivo sube.</param>
    public static void AjustarEfectos(Slider slider, float direccion)
    {
        float volumen = Mover(slider, direccion);
        AudioManager.SetSFXVolume(volumen);
        Preferencias.VolumenEfectos = volumen;
        PlayerPrefs.Save();
    }

    private static float Mover(Slider slider, float direccion)
    {
        slider.value = Mathf.Clamp(slider.value + Mathf.Sign(direccion), 0f, Maximo);
        return slider.value / Maximo;
    }
}

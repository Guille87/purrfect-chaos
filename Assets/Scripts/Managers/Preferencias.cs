using UnityEngine;

/// <summary>
/// Datos guardados en PlayerPrefs. Cambiar una clave hace que se pierda lo ya guardado.
/// </summary>
public static class Preferencias
{
    /// <summary>
    /// Clave de las vidas de la partida.
    /// </summary>
    public const string ClaveVidas = "Vidas";

    /// <summary>
    /// Clave de los puntos de la partida.
    /// </summary>
    public const string ClavePuntos = "Puntos";

    /// <summary>
    /// Clave que indica que la introducción ya mostró los controles.
    /// </summary>
    public const string ClaveControlesMostrados = "ControlesMostrados";

    private const string ClaveVolumenMusica = "MusicVolume";
    private const string ClaveVolumenEfectos = "SFXVolume";
    private const float VolumenPorDefecto = 0.5f;

    /// <summary>
    /// Volumen de la música, de 0 a 1.
    /// </summary>
    public static float VolumenMusica
    {
        get => PlayerPrefs.GetFloat(ClaveVolumenMusica, VolumenPorDefecto);
        set => PlayerPrefs.SetFloat(ClaveVolumenMusica, value);
    }

    /// <summary>
    /// Volumen de los efectos, de 0 a 1.
    /// </summary>
    public static float VolumenEfectos
    {
        get => PlayerPrefs.GetFloat(ClaveVolumenEfectos, VolumenPorDefecto);
        set => PlayerPrefs.SetFloat(ClaveVolumenEfectos, value);
    }
}

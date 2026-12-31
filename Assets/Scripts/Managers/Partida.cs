using UnityEngine;

/// <summary>
/// Vidas, puntos y vidas extra de una partida.
/// </summary>
public class Partida
{
    private readonly int vidasIniciales;
    private readonly int puntuacionVidaExtra;
    private readonly int maxVidas;
    private int proximaVidaExtra;

    /// <summary>
    /// Vidas que quedan.
    /// </summary>
    public int Vidas { get; private set; }

    /// <summary>
    /// Puntos acumulados.
    /// </summary>
    public int Puntos { get; private set; }

    /// <summary>
    /// Crea una partida sin empezar.
    /// </summary>
    /// <param name="vidasIniciales">Vidas al empezar.</param>
    /// <param name="puntuacionVidaExtra">Puntos necesarios para cada vida extra.</param>
    /// <param name="maxVidas">Máximo de vidas.</param>
    public Partida(int vidasIniciales, int puntuacionVidaExtra, int maxVidas)
    {
        this.vidasIniciales = vidasIniciales;
        this.puntuacionVidaExtra = puntuacionVidaExtra;
        this.maxVidas = maxVidas;
        proximaVidaExtra = puntuacionVidaExtra;
    }

    /// <summary>
    /// Deja la partida como al empezar.
    /// </summary>
    public void Reiniciar()
    {
        Vidas = vidasIniciales;
        Puntos = 0;
        proximaVidaExtra = puntuacionVidaExtra;
    }

    /// <summary>
    /// Recupera la partida guardada; si no quedaban vidas, empieza otra y la guarda.
    /// </summary>
    public void Cargar()
    {
        Vidas = PlayerPrefs.GetInt(Preferencias.ClaveVidas, vidasIniciales);
        Puntos = PlayerPrefs.GetInt(Preferencias.ClavePuntos, 0);
        proximaVidaExtra = puntuacionVidaExtra;

        if (Vidas <= 0)
        {
            Reiniciar();
            Guardar();
        }
    }

    /// <summary>
    /// Guarda vidas y puntos.
    /// </summary>
    public void Guardar()
    {
        PlayerPrefs.SetInt(Preferencias.ClaveVidas, Vidas);
        PlayerPrefs.SetInt(Preferencias.ClavePuntos, Puntos);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Suma puntos y concede como mucho una vida al alcanzar el umbral.
    /// </summary>
    /// <param name="cantidad">Puntos ganados.</param>
    /// <returns>True si se ha ganado una vida.</returns>
    public bool SumarPuntos(int cantidad)
    {
        Puntos += cantidad;

        if (Vidas >= maxVidas || Puntos < proximaVidaExtra) return false;

        Vidas++;
        proximaVidaExtra += puntuacionVidaExtra;
        return true;
    }

    /// <summary>
    /// Resta una vida si queda alguna.
    /// </summary>
    /// <returns>True si se ha restado.</returns>
    public bool PerderVida()
    {
        if (Vidas <= 0) return false;

        Vidas--;
        return true;
    }
}

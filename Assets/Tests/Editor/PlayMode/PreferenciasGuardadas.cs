using System;
using UnityEngine;

/// <summary>
/// Aparta la partida guardada de quien ejecuta las pruebas y la restaura al terminar.
/// </summary>
public sealed class PreferenciasGuardadas : IDisposable
{
    private readonly bool habiaVidas = PlayerPrefs.HasKey(Preferencias.ClaveVidas);
    private readonly bool habiaPuntos = PlayerPrefs.HasKey(Preferencias.ClavePuntos);
    private readonly int vidas = PlayerPrefs.GetInt(Preferencias.ClaveVidas);
    private readonly int puntos = PlayerPrefs.GetInt(Preferencias.ClavePuntos);

    public void Dispose()
    {
        Restaurar(Preferencias.ClaveVidas, habiaVidas, vidas);
        Restaurar(Preferencias.ClavePuntos, habiaPuntos, puntos);
        PlayerPrefs.Save();
    }

    private static void Restaurar(string clave, bool habia, int valor)
    {
        if (habia) PlayerPrefs.SetInt(clave, valor);
        else PlayerPrefs.DeleteKey(clave);
    }
}

using TMPro;
using UnityEngine;

/// <summary>
/// Operaciones comunes de los menús.
/// </summary>
public static class MenuUtil
{
    private static readonly Color ColorNormal = new Color32(0x98, 0xFF, 0x98, 0xFF);

    /// <summary>
    /// Devuelve el índice dando la vuelta en los extremos.
    /// </summary>
    /// <param name="indice">Índice tras moverse.</param>
    /// <param name="total">Número de opciones.</param>
    /// <returns>Un índice entre 0 y total - 1.</returns>
    public static int Envolver(int indice, int total)
    {
        if (indice < 0) return total - 1;
        if (indice >= total) return 0;
        return indice;
    }

    /// <summary>
    /// Pone el color de opción resaltada o normal a un texto.
    /// </summary>
    /// <param name="texto">Texto de la opción; si es null no hace nada.</param>
    /// <param name="resaltado">Si es la opción elegida.</param>
    public static void Colorear(TextMeshProUGUI texto, bool resaltado)
    {
        if (texto != null) texto.color = resaltado ? Color.yellow : ColorNormal;
    }

    /// <summary>
    /// Resalta una opción de una lista y deja las demás en el color normal.
    /// </summary>
    /// <param name="textos">Opciones.</param>
    /// <param name="seleccionada">Índice elegido; fuera de la lista no resalta ninguna.</param>
    public static void Resaltar(TextMeshProUGUI[] textos, int seleccionada)
    {
        for (int i = 0; i < textos.Length; i++)
        {
            Colorear(textos[i], i == seleccionada);
        }
    }

    /// <summary>
    /// Muestra u oculta un panel.
    /// </summary>
    /// <param name="grupo">Panel; si es null no hace nada.</param>
    /// <param name="visible">Si debe verse y responder.</param>
    public static void MostrarPanel(CanvasGroup grupo, bool visible)
    {
        if (grupo == null) return;

        grupo.alpha = visible ? 1f : 0f;
        grupo.interactable = visible;
        grupo.blocksRaycasts = visible;
    }
}

using System;
using System.IO;
using UnityEngine;

/// <summary>
/// Guarda, carga y borra los niveles propios en JSON dentro de la carpeta persistente de la aplicación.
/// </summary>
public static class PersistenciaNivelesManager
{
    /// <summary>
    /// Número de huecos de guardado.
    /// </summary>
    public const int MAX_SLOTS = 4;

    /// <summary>
    /// Carpeta que sustituye a la normal; solo la usan las pruebas. Null en el juego.
    /// </summary>
    public static string CarpetaAlternativa { get; set; }

    private static string CarpetaNiveles => CarpetaAlternativa ?? Path.Combine(Application.persistentDataPath, "niveles");

    private static string RutaSlot(int slot) => Path.Combine(CarpetaNiveles, $"nivel_slot{slot}.json");

    /// <summary>
    /// Indica si un hueco tiene un nivel.
    /// </summary>
    /// <param name="slot">Hueco, de 0 a MAX_SLOTS - 1.</param>
    public static bool ExisteNivel(int slot)
    {
        return File.Exists(RutaSlot(slot));
    }

    /// <summary>
    /// Lee el nivel de un hueco, o devuelve null si está vacío.
    /// </summary>
    /// <param name="slot">Hueco.</param>
    public static DatosNivel CargarNivel(int slot)
    {
        string ruta = RutaSlot(slot);
        if (!File.Exists(ruta))
        {
            Debug.LogWarning($"No existe ningún nivel guardado en el slot {slot}.");
            return null;
        }

        string json = File.ReadAllText(ruta);
        return JsonUtility.FromJson<DatosNivel>(json);
    }

    /// <summary>
    /// Guarda un nivel, sustituyendo el que hubiera, y anota la fecha.
    /// </summary>
    /// <param name="slot">Hueco.</param>
    /// <param name="datos">Nivel a guardar.</param>
    public static void GuardarNivel(int slot, DatosNivel datos)
    {
        if (!Directory.Exists(CarpetaNiveles))
        {
            Directory.CreateDirectory(CarpetaNiveles);
        }

        datos.fechaGuardado = DateTime.Now.ToString("o");
        string json = JsonUtility.ToJson(datos, true);
        File.WriteAllText(RutaSlot(slot), json);
    }

    /// <summary>
    /// Borra el nivel de un hueco, si existe.
    /// </summary>
    /// <param name="slot">Hueco.</param>
    public static void BorrarNivel(int slot)
    {
        string ruta = RutaSlot(slot);
        if (File.Exists(ruta))
        {
            File.Delete(ruta);
        }
    }

    /// <summary>
    /// Devuelve todos los huecos; los vacíos son null.
    /// </summary>
    public static DatosNivel[] CargarTodosLosSlots()
    {
        DatosNivel[] slots = new DatosNivel[MAX_SLOTS];
        for (int i = 0; i < MAX_SLOTS; i++)
        {
            slots[i] = ExisteNivel(i) ? CargarNivel(i) : null;
        }
        return slots;
    }
}

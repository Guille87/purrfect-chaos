using System;
using System.IO;
using UnityEngine;

public static class PersistenciaNivelesManager
{
    public const int MAX_SLOTS = 4;

    private static string CarpetaNiveles => Path.Combine(Application.persistentDataPath, "niveles");

    private static string RutaSlot(int slot) => Path.Combine(CarpetaNiveles, $"nivel_slot{slot}.json");

    public static bool ExisteNivel(int slot)
    {
        return File.Exists(RutaSlot(slot));
    }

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

    public static void BorrarNivel(int slot)
    {
        string ruta = RutaSlot(slot);
        if (File.Exists(ruta))
        {
            File.Delete(ruta);
        }
    }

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

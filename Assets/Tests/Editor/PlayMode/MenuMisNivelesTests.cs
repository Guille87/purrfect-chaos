using NUnit.Framework;
using TMPro;
using UnityEngine;

public class MenuMisNivelesTests
{
    private GameObject raiz;

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(raiz);
    }

    private TextMeshProUGUI NuevoTexto()
    {
        var go = new GameObject("Texto");
        go.transform.SetParent(raiz.transform);
        return go.AddComponent<TextMeshProUGUI>();
    }

    /// <summary>
    /// Regresión: el aviso de slot vacío no debe quedarse en pantalla al cambiar de opción.
    /// </summary>
    [Test]
    public void Navegar_BorraElAvisoDeSlotVacio()
    {
        raiz = new GameObject("MisNiveles");
        var menu = raiz.AddComponent<MenuMisNivelesController>();
        menu.textosSlots = new[] { NuevoTexto(), NuevoTexto() };
        menu.textoMensaje = NuevoTexto();
        menu.textoMensaje.text = "Slot vacío. Usa Editor para crear un nivel.";

        menu.Navegar(Vector2.down);

        Assert.IsEmpty(menu.textoMensaje.text);
    }
}

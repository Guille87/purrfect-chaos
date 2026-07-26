using TMPro;
using UnityEngine;

public static class SelectorUI
{
    public static void Posicionar(TextMeshProUGUI selector, TextMeshProUGUI objetivo, float espacio)
    {
        if (selector == null || objetivo == null) return;

        objetivo.ForceMeshUpdate();
        Bounds objetivoBounds = objetivo.textBounds;
        Vector3 bordeIzquierdoLocal = new Vector3(objetivoBounds.center.x - objetivoBounds.extents.x, 0f, 0f);
        Vector3 bordeIzquierdoMundo = objetivo.transform.TransformPoint(bordeIzquierdoLocal);

        // El borde derecho real del selector (">") depende de su propio ancho y de dónde
        // esté su pivote respecto a ese ancho (pivote centrado vs. pivote en la esquina),
        // así que se calcula igual que el borde del texto en vez de asumir un pivote fijo.
        selector.ForceMeshUpdate();
        Bounds selectorBounds = selector.textBounds;
        RectTransform selectorRt = selector.rectTransform;
        float bordeDerechoSelectorLocal = selectorBounds.center.x + selectorBounds.extents.x;
        float desfaseXSelector = bordeDerechoSelectorLocal * selectorRt.lossyScale.x;

        float desfaseY = (selectorRt.pivot.y - 0.5f) * selectorRt.rect.height * selectorRt.lossyScale.y;

        selector.transform.position = new Vector3(
            bordeIzquierdoMundo.x - espacio - desfaseXSelector,
            objetivo.transform.position.y + desfaseY,
            objetivo.transform.position.z);
    }
}

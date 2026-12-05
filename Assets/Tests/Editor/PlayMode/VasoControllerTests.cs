#if UNITY_EDITOR

using System.Collections;
using System.Reflection;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

public class VasoControllerTests
{
    [UnityTest]
    public IEnumerator Vaso1_SeRompeYDaPuntosCorrectos()
    {
        // Crear un GameObject vacío con GameManager y simular instancia
        var gmGO = new GameObject("GameManager");
        var gm = gmGO.AddComponent<GameManager>();
        // En EditMode Unity no ejecuta Awake(), así que asignamos la instancia a mano
        GameManager.Instance = gm;

        // Crear un GameObject para representar el texto de vidas y puntos, y asignarlos por reflexión (campos privados)
        var vidasGO = new GameObject("TextVidas");
        var vidasText = vidasGO.AddComponent<TextMeshProUGUI>();
        var puntosGO = new GameObject("TextPuntos");
        var puntosText = puntosGO.AddComponent<TextMeshProUGUI>();

        typeof(GameManager).GetField("vidasText", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(gm, vidasText);
        typeof(GameManager).GetField("puntosText", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(gm, puntosText);

        // Acceder por reflexión para simular valores privados
        var puntosField = typeof(GameManager).GetField("puntos", BindingFlags.NonPublic | BindingFlags.Instance);
        puntosField.SetValue(gm, 0);

        // Crear un Vaso1
        var vasoGO = new GameObject("Vaso1");

        // Añadir SpriteRenderer
        vasoGO.AddComponent<SpriteRenderer>();

        // Añadir el Animator al GameObject
        var animator = vasoGO.AddComponent<Animator>();

        // Asignamos el AnimatorController desde el Inspector
        var vasoRoturaAnimator = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Animations/Vasos/Vaso_RoturaAnimator.controller");
        animator.runtimeAnimatorController = vasoRoturaAnimator;

        // Crear el VasoController y asignar el tipo de vaso
        var vaso = vasoGO.AddComponent<VasoController>();
        vaso.tipoVaso = VasoController.TipoVaso.Vaso1;

        // En EditMode Destroy() no está permitido: Romper() lo intenta y Unity lo registra como error esperado
        LogAssert.Expect(LogType.Error, new System.Text.RegularExpressions.Regex("Destroy may not be called from edit mode"));

        vaso.Golpear(); // Debería romperse y dar puntos

        yield return null;

        int puntos = (int)puntosField.GetValue(gm);
        Assert.AreEqual(100, puntos);

        Object.DestroyImmediate(vasoGO);
        GameManager.Instance = null;
        Object.DestroyImmediate(gmGO);
        Object.DestroyImmediate(vidasGO);
        Object.DestroyImmediate(puntosGO);
    }
}

#endif

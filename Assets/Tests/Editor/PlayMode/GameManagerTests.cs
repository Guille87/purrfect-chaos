using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using TMPro;

public class GameManagerTests
{
    private GameObject go;
    private GameManager gameManager;

    [SetUp]
    public void SetUp()
    {
        // Crea un GameObject vacío para el GameManager
        go = new GameObject();
        gameManager = go.AddComponent<GameManager>();

        // Crea los objetos UI necesarios para el test y los asigna por reflexión (los campos son privados)
        GameObject vidasTextObject = new GameObject("TextVidas");
        var vidasText = vidasTextObject.AddComponent<TextMeshProUGUI>();
        SetPrivateField("vidasText", vidasText);

        GameObject puntosTextObject = new GameObject("TextPuntos");
        var puntosText = puntosTextObject.AddComponent<TextMeshProUGUI>();
        SetPrivateField("puntosText", puntosText);

        GameObject gameOverPanelObject = new GameObject("GameOverPanel");
        gameOverPanelObject.AddComponent<CanvasGroup>();
        SetPrivateField("gameOverPanel", gameOverPanelObject);

        // Simula valores iniciales en GameManager
        SetPrivateField("vidas", 3);
        SetPrivateField("puntos", 4900);
        SetPrivateField("proximaVidaExtra", 5000);

        gameManager.vidasIniciales = 3;
        gameManager.puntuacionVidaExtra = 5000;
        gameManager.maxVidas = 9;
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(go);
    }

    private void SetPrivateField(string name, object value)
    {
        typeof(GameManager).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance).SetValue(gameManager, value);
    }

    [Test]
    public void SumarPuntos_GanaVidaExtra_SiLlegaALaMeta()
    {
        gameManager.SumarPuntos(200); // debería superar los 5000

        int vidas = (int)typeof(GameManager).GetProperty("Vidas").GetValue(gameManager);
        Assert.AreEqual(4, vidas); // Verifica que se haya ganado una vida extra
    }
}

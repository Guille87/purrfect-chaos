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
        using (new PreferenciasGuardadas())
        {
            gameManager.IniciarNuevaPartida();

            gameManager.SumarPuntos(5000);

            Assert.AreEqual(4, gameManager.Vidas);
        }
    }

    /// <summary>
    /// Regresión: una partida nueva debe volver al primer umbral de vida extra.
    /// </summary>
    [Test]
    public void IniciarNuevaPartida_ReiniciaElUmbralDeVidaExtra()
    {
        using (new PreferenciasGuardadas())
        {
            gameManager.IniciarNuevaPartida();
            gameManager.SumarPuntos(5000); // El umbral sube a 10000

            gameManager.IniciarNuevaPartida();
            gameManager.SumarPuntos(5000);

            Assert.AreEqual(4, gameManager.Vidas);
        }
    }
}

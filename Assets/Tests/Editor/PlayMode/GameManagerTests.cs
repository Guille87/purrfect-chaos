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

    /// <summary>
    /// Regresión: una partida nueva debe volver al primer umbral de vida extra.
    /// Restaura las PlayerPrefs para no pisar la partida guardada de quien ejecuta el test.
    /// </summary>
    [Test]
    public void IniciarNuevaPartida_ReiniciaElUmbralDeVidaExtra()
    {
        bool habiaVidas = PlayerPrefs.HasKey("Vidas");
        bool habiaPuntos = PlayerPrefs.HasKey("Puntos");
        int vidasGuardadas = PlayerPrefs.GetInt("Vidas");
        int puntosGuardados = PlayerPrefs.GetInt("Puntos");

        try
        {
            SetPrivateField("proximaVidaExtra", 15000); // Umbral arrastrado de una partida anterior

            gameManager.IniciarNuevaPartida();
            gameManager.SumarPuntos(5000);

            Assert.AreEqual(4, gameManager.Vidas);
        }
        finally
        {
            if (habiaVidas) PlayerPrefs.SetInt("Vidas", vidasGuardadas);
            else PlayerPrefs.DeleteKey("Vidas");

            if (habiaPuntos) PlayerPrefs.SetInt("Puntos", puntosGuardados);
            else PlayerPrefs.DeleteKey("Puntos");

            PlayerPrefs.Save();
        }
    }
}

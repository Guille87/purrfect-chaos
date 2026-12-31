using NUnit.Framework;
using UnityEngine;

public class PartidaTests
{
    private static Partida NuevaPartida(int maxVidas = 9)
    {
        var partida = new Partida(3, 1000, maxVidas);
        partida.Reiniciar();
        return partida;
    }

    [Test]
    public void SumarPuntos_BajoElUmbral_NoDaVida()
    {
        var partida = NuevaPartida();

        Assert.IsFalse(partida.SumarPuntos(999));
        Assert.AreEqual(3, partida.Vidas);
        Assert.AreEqual(999, partida.Puntos);
    }

    [Test]
    public void SumarPuntos_AlSuperarDosUmbralesDeGolpe_DaUnaSolaVida()
    {
        var partida = NuevaPartida();

        Assert.IsTrue(partida.SumarPuntos(2000));
        Assert.AreEqual(4, partida.Vidas);
    }

    [Test]
    public void SumarPuntos_ConElMaximoDeVidas_NoDaMas()
    {
        var partida = NuevaPartida(maxVidas: 3);

        Assert.IsFalse(partida.SumarPuntos(5000));
        Assert.AreEqual(3, partida.Vidas);
    }

    [Test]
    public void PerderVida_SinVidas_NoBajaDeCero()
    {
        var partida = NuevaPartida();
        for (int i = 0; i < 3; i++) Assert.IsTrue(partida.PerderVida());

        Assert.IsFalse(partida.PerderVida());
        Assert.AreEqual(0, partida.Vidas);
    }

    [Test]
    public void Cargar_RecuperaLoGuardado()
    {
        using (new PreferenciasGuardadas())
        {
            var partida = NuevaPartida();
            partida.PerderVida();
            partida.SumarPuntos(300);
            partida.Guardar();

            var otra = new Partida(3, 1000, 9);
            otra.Cargar();

            Assert.AreEqual(2, otra.Vidas);
            Assert.AreEqual(300, otra.Puntos);
        }
    }

    [Test]
    public void Cargar_SinVidasGuardadas_EmpiezaOtraPartida()
    {
        using (new PreferenciasGuardadas())
        {
            PlayerPrefs.SetInt(Preferencias.ClaveVidas, 0);
            PlayerPrefs.SetInt(Preferencias.ClavePuntos, 700);

            var partida = new Partida(3, 1000, 9);
            partida.Cargar();

            Assert.AreEqual(3, partida.Vidas);
            Assert.AreEqual(0, partida.Puntos);
        }
    }
}

using NUnit.Framework;

/// <summary>
/// Reglas de los niveles propios y de la navegación de los menús.
/// </summary>
public class ReglasTests
{
    [TestCase(TipoObjetoNivel.PlayerStart, true)]
    [TestCase(TipoObjetoNivel.Vaso1, true)]
    [TestCase(TipoObjetoNivel.Contenedor, true)]
    [TestCase(TipoObjetoNivel.EnemigoPerro2, true)]
    [TestCase(TipoObjetoNivel.Vacio, false)]
    [TestCase(TipoObjetoNivel.Plataforma, false)]
    [TestCase(TipoObjetoNivel.Cuerda, false)]
    public void RequierePlataformaAutomatica(TipoObjetoNivel tipo, bool esperado)
    {
        Assert.AreEqual(esperado, ReglasNivel.RequierePlataformaAutomatica(tipo));
    }

    [TestCase(-1, 4, 3)]
    [TestCase(4, 4, 0)]
    [TestCase(2, 4, 2)]
    public void Envolver_DaLaVueltaEnLosExtremos(int indice, int total, int esperado)
    {
        Assert.AreEqual(esperado, MenuUtil.Envolver(indice, total));
    }
}

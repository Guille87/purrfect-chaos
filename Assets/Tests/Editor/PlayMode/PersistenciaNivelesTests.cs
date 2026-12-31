using System.IO;
using NUnit.Framework;

/// <summary>
/// Usa una carpeta temporal para no tocar los niveles guardados por el usuario.
/// </summary>
public class PersistenciaNivelesTests
{
    private string carpeta;

    [SetUp]
    public void SetUp()
    {
        carpeta = Path.Combine(Path.GetTempPath(), "purrfect-chaos-tests-" + Path.GetRandomFileName());
        PersistenciaNivelesManager.CarpetaAlternativa = carpeta;
    }

    [TearDown]
    public void TearDown()
    {
        PersistenciaNivelesManager.CarpetaAlternativa = null;
        if (Directory.Exists(carpeta)) Directory.Delete(carpeta, true);
    }

    [Test]
    public void GuardarYCargar_ConservaLosObjetos()
    {
        var datos = new DatosNivel { nombreNivel = "Prueba" };
        datos.objetos.Add(new ObjetoNivelGuardado { x = -3, y = 2, tipo = TipoObjetoNivel.Cuerda });

        PersistenciaNivelesManager.GuardarNivel(1, datos);
        DatosNivel cargado = PersistenciaNivelesManager.CargarNivel(1);

        Assert.AreEqual("Prueba", cargado.nombreNivel);
        Assert.AreEqual(1, cargado.objetos.Count);
        Assert.AreEqual(-3, cargado.objetos[0].x);
        Assert.AreEqual(2, cargado.objetos[0].y);
        Assert.AreEqual(TipoObjetoNivel.Cuerda, cargado.objetos[0].tipo);
    }

    [Test]
    public void BorrarNivel_DejaElHuecoVacio()
    {
        PersistenciaNivelesManager.GuardarNivel(0, new DatosNivel());

        PersistenciaNivelesManager.BorrarNivel(0);

        Assert.IsFalse(PersistenciaNivelesManager.ExisteNivel(0));
    }

    [Test]
    public void CargarTodosLosSlots_DevuelveNullEnLosVacios()
    {
        PersistenciaNivelesManager.GuardarNivel(2, new DatosNivel());

        DatosNivel[] slots = PersistenciaNivelesManager.CargarTodosLosSlots();

        Assert.AreEqual(PersistenciaNivelesManager.MAX_SLOTS, slots.Length);
        Assert.IsNull(slots[0]);
        Assert.IsNotNull(slots[2]);
    }

    /// <summary>
    /// El JSON guarda el tipo como número: reordenar el enum rompería los niveles ya guardados.
    /// </summary>
    [Test]
    public void TipoObjetoNivel_ConservaSusNumeros()
    {
        Assert.AreEqual(1, (int)TipoObjetoNivel.PlayerStart);
        Assert.AreEqual(5, (int)TipoObjetoNivel.Pilar);
        Assert.AreEqual(10, (int)TipoObjetoNivel.Cuerda);
    }
}

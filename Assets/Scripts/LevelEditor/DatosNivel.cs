using System;
using System.Collections.Generic;

/// <summary>
/// Objetos que puede contener una casilla. El orden se guarda como número en el JSON: añade los nuevos al final.
/// </summary>
public enum TipoObjetoNivel
{
    Vacio,
    PlayerStart,
    Vaso1,
    Vaso2,
    Vaso3,
    Pilar,
    Contenedor,
    EnemigoPerro1,
    EnemigoPerro2,
    Plataforma,
    Cuerda
}

/// <summary>
/// Objeto colocado en una casilla de un nivel guardado.
/// </summary>
[Serializable]
public class ObjetoNivelGuardado
{
    public int x;
    public int y;
    public TipoObjetoNivel tipo;
}

/// <summary>
/// Contenido de un nivel propio tal como se guarda en JSON.
/// </summary>
[Serializable]
public class DatosNivel
{
    public string nombreNivel = "Nivel sin nombre";
    public string fechaGuardado = "";
    public List<ObjetoNivelGuardado> objetos = new List<ObjetoNivelGuardado>();
}

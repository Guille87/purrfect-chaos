using System;
using System.Collections.Generic;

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

[Serializable]
public class ObjetoNivelGuardado
{
    public int x;
    public int y;
    public TipoObjetoNivel tipo;
}

[Serializable]
public class DatosNivel
{
    public string nombreNivel = "Nivel sin nombre";
    public string fechaGuardado = "";
    public List<ObjetoNivelGuardado> objetos = new List<ObjetoNivelGuardado>();
}

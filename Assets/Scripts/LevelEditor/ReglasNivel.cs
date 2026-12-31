/// <summary>
/// Reglas comunes al editor y a la carga de niveles propios.
/// </summary>
public static class ReglasNivel
{
    /// <summary>
    /// Fila del suelo.
    /// </summary>
    public const int FloorY = -4;

    /// <summary>
    /// Indica si un objeto necesita una plataforma debajo cuando no está en el suelo.
    /// </summary>
    /// <param name="tipo">Tipo de objeto.</param>
    public static bool RequierePlataformaAutomatica(TipoObjetoNivel tipo)
    {
        switch (tipo)
        {
            case TipoObjetoNivel.PlayerStart:
            case TipoObjetoNivel.Vaso1:
            case TipoObjetoNivel.Vaso2:
            case TipoObjetoNivel.Vaso3:
            case TipoObjetoNivel.Pilar:
            case TipoObjetoNivel.Contenedor:
            case TipoObjetoNivel.EnemigoPerro1:
            case TipoObjetoNivel.EnemigoPerro2:
                return true;
            default:
                return false;
        }
    }
}

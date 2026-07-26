public static class ReglasNivel
{
    public const int FloorY = -4;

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

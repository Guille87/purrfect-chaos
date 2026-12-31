/// <summary>
/// Pasa del menú a la escena el hueco que se va a jugar o editar. Solo vive en memoria.
/// </summary>
public static class ContextoNivelPersonalizado
{
    /// <summary>
    /// Hueco que se va a jugar.
    /// </summary>
    public static int slotAJugar = -1;
    /// <summary>
    /// Hueco que se va a editar; -1 para un nivel nuevo.
    /// </summary>
    public static int slotAEditar = -1; // -1 = crear nivel nuevo
}

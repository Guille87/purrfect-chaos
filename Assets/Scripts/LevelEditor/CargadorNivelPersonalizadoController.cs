using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Construye el nivel propio elegido con los prefabs del juego.
/// </summary>
public class CargadorNivelPersonalizadoController : MonoBehaviour
{
    [Header("Prefabs")]
    [Tooltip("Jugador.")]
    [SerializeField] private GameObject playerPrefab;
    [Tooltip("Vaso de un golpe.")]
    [SerializeField] private GameObject vaso1Prefab;
    [Tooltip("Vaso de dos golpes.")]
    [SerializeField] private GameObject vaso2Prefab;
    [Tooltip("Vaso de tres golpes.")]
    [SerializeField] private GameObject vaso3Prefab;
    [Tooltip("Pilar.")]
    [SerializeField] private GameObject pilarPrefab;
    [Tooltip("Contenedor.")]
    [SerializeField] private GameObject contenedorPrefab;
    [Tooltip("Primer tipo de perro.")]
    [SerializeField] private GameObject enemigoPerro1Prefab;
    [Tooltip("Segundo tipo de perro.")]
    [SerializeField] private GameObject enemigoPerro2Prefab;
    [Tooltip("Plataforma, colocada o de apoyo.")]
    [SerializeField] private GameObject plataformaPrefab;
    [Tooltip("Tramo inferior de una cuerda.")]
    [SerializeField] private GameObject cuerdaPrefab; // CuerdaPlataforma: segmento base/inferior
    [Tooltip("Tramo que va encima de otra cuerda.")]
    [SerializeField] private GameObject cuerdaContinuacionPrefab; // CuerdaContinuacion: segmentos por encima de otra cuerda

    /// <summary>
    /// Carga el hueco seleccionado e instancia sus objetos antes de que GameManager busque los vasos.
    /// </summary>
    private void Awake()
    {
        DatosNivel datos = PersistenciaNivelesManager.CargarNivel(ContextoNivelPersonalizado.slotAJugar);

        if (datos == null)
        {
            Debug.LogError("No se pudo cargar el nivel personalizado del slot " + ContextoNivelPersonalizado.slotAJugar);
            return;
        }

        HashSet<Vector2Int> celdasConCuerda = new HashSet<Vector2Int>();
        foreach (ObjetoNivelGuardado obj in datos.objetos)
        {
            if (obj.tipo == TipoObjetoNivel.Cuerda)
                celdasConCuerda.Add(new Vector2Int(obj.x, obj.y));
        }

        GameObject jugadorInstanciado = null;

        foreach (ObjetoNivelGuardado obj in datos.objetos)
        {
            Vector2Int pos = new Vector2Int(obj.x, obj.y);

            GameObject prefab = obj.tipo == TipoObjetoNivel.Cuerda
                ? (celdasConCuerda.Contains(pos + Vector2Int.down) ? cuerdaContinuacionPrefab : cuerdaPrefab)
                : ObtenerPrefab(obj.tipo);

            if (prefab != null)
            {
                GameObject instancia = Instantiate(prefab, new Vector3(obj.x, obj.y, 0f), Quaternion.identity);
                if (obj.tipo == TipoObjetoNivel.PlayerStart) jugadorInstanciado = instancia;
            }

            if (obj.y != ReglasNivel.FloorY && ReglasNivel.RequierePlataformaAutomatica(obj.tipo))
            {
                Instantiate(plataformaPrefab, new Vector3(obj.x, obj.y, 0f), Quaternion.identity);
            }
        }

        if (jugadorInstanciado != null)
        {
            PauseManager pauseManager = FindAnyObjectByType<PauseManager>();
            if (pauseManager != null)
            {
                pauseManager.playerInput = jugadorInstanciado.GetComponent<PlayerInput>();
            }
        }
    }

    /// <summary>
    /// Devuelve el prefab de un tipo de objeto, o null si no tiene.
    /// </summary>
    /// <param name="tipo">Tipo guardado.</param>
    private GameObject ObtenerPrefab(TipoObjetoNivel tipo)
    {
        switch (tipo)
        {
            case TipoObjetoNivel.PlayerStart: return playerPrefab;
            case TipoObjetoNivel.Vaso1: return vaso1Prefab;
            case TipoObjetoNivel.Vaso2: return vaso2Prefab;
            case TipoObjetoNivel.Vaso3: return vaso3Prefab;
            case TipoObjetoNivel.Pilar: return pilarPrefab;
            case TipoObjetoNivel.Contenedor: return contenedorPrefab;
            case TipoObjetoNivel.EnemigoPerro1: return enemigoPerro1Prefab;
            case TipoObjetoNivel.EnemigoPerro2: return enemigoPerro2Prefab;
            case TipoObjetoNivel.Plataforma: return plataformaPrefab;
            default: return null;
        }
    }
}

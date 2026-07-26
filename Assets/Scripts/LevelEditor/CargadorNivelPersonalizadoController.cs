using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CargadorNivelPersonalizadoController : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private GameObject vaso1Prefab;
    [SerializeField] private GameObject vaso2Prefab;
    [SerializeField] private GameObject vaso3Prefab;
    [SerializeField] private GameObject pilarPrefab;
    [SerializeField] private GameObject contenedorPrefab;
    [SerializeField] private GameObject enemigoPerro1Prefab;
    [SerializeField] private GameObject enemigoPerro2Prefab;
    [SerializeField] private GameObject plataformaPrefab;
    [SerializeField] private GameObject cuerdaPrefab; // CuerdaPlataforma: segmento base/inferior
    [SerializeField] private GameObject cuerdaContinuacionPrefab; // CuerdaContinuacion: segmentos por encima de otra cuerda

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
            PauseManager pauseManager = FindFirstObjectByType<PauseManager>();
            if (pauseManager != null)
            {
                pauseManager.playerInput = jugadorInstanciado.GetComponent<PlayerInput>();
            }
        }
    }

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

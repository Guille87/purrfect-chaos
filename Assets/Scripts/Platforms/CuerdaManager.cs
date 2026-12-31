#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

/// <summary>
/// Genera una cuerda vertical a partir de sus tramos.
/// </summary>
public class CuerdaManager : MonoBehaviour
{
    [Tooltip("Tramo inferior.")]
    public GameObject cuerdaPlataformaPrefab; // Prefab de la primera cuerda
    [Tooltip("Tramos superiores.")]
    public GameObject cuerdaContinuacionPrefab; // Prefab de las cuerdas de continuación
    [Tooltip("Número de tramos.")]
    public int cantidadCuerdas = 5; // Número de cuerdas a generar
    [Tooltip("Separación vertical entre tramos.")]
    public float alturaCuerda = 1f; // Distancia entre cuerdas

    /// <summary>
    /// Regenera los tramos en el Editor al cambiar un valor.
    /// </summary>
    private void OnValidate()
    {
        if (!Application.isPlaying)
        {
            #if UNITY_EDITOR
            // Verifica si el objeto está dentro de un prefab para evitar errores
            if (PrefabUtility.IsPartOfPrefabAsset(this))
            {
                return;
            }

            EditorApplication.delayCall += () => {
                if (this != null) 
                {
                    GenerarCuerdasEditor();
                }
            };
            #endif
        }
    }

    /// <summary>
    /// Genera los tramos solo si la escena no los trae ya.
    /// </summary>
    void Start()
    {
        // Si ya hay cuerdas en la escena (generadas en el editor), no crear nuevas
        if (transform.childCount == 0)
        {
            GenerarCuerdasRuntime();
        }
    }

    /// <summary>
    /// Borra y vuelve a crear los tramos conservando el vínculo con el prefab.
    /// </summary>
    void GenerarCuerdasEditor()
    {
        #if UNITY_EDITOR
        if (PrefabUtility.IsPartOfPrefabAsset(this))
        {
            return; // Evita instanciar dentro de un prefab
        }

        // Eliminar cuerdas antiguas
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(transform.GetChild(i).gameObject);
        }

        // Crear las cuerdas en el editor
        for (int i = 0; i < cantidadCuerdas; i++)
        {
            GameObject nuevaCuerda;

            if (i == 0)
            {
                nuevaCuerda = PrefabUtility.InstantiatePrefab(cuerdaPlataformaPrefab) as GameObject;
                nuevaCuerda.name = "CuerdaPlataforma";
            }
            else
            {
                nuevaCuerda = PrefabUtility.InstantiatePrefab(cuerdaContinuacionPrefab) as GameObject;
                nuevaCuerda.name = "CuerdaContinuacion_" + i;
            }

            nuevaCuerda.transform.SetParent(transform);
            nuevaCuerda.transform.localPosition = new Vector3(0, i * alturaCuerda, 0);
        }
        #endif
    }

    /// <summary>
    /// Crea los tramos durante la partida.
    /// </summary>
    void GenerarCuerdasRuntime()
    {
        // Eliminar cuerdas antiguas en tiempo de ejecución
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        // Crear las cuerdas en tiempo de ejecución
        for (int i = 0; i < cantidadCuerdas; i++)
        {
            GameObject nuevaCuerda;

            if (i == 0)
            {
                nuevaCuerda = Instantiate(cuerdaPlataformaPrefab, transform);
                nuevaCuerda.name = "CuerdaPlataforma";
            }
            else
            {
                nuevaCuerda = Instantiate(cuerdaContinuacionPrefab, transform);
                nuevaCuerda.name = "CuerdaContinuacion_" + i;
            }

            nuevaCuerda.transform.localPosition = new Vector3(0, i * alturaCuerda, 0);
        }
    }
}

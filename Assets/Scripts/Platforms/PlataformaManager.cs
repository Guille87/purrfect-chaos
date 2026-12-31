#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

/// <summary>
/// Genera una plataforma horizontal a partir de una base y sus extensiones.
/// </summary>
public class PlataformaManager : MonoBehaviour
{
    [Tooltip("Pieza central.")]
    public GameObject plataformaBasePrefab;
    [Tooltip("Pieza de los lados.")]
    public GameObject plataformaExtensionPrefab;
    [Tooltip("Piezas a la izquierda de la base.")]
    public int extensionesIzquierda = 2;  // Cantidad de plataformas a la izquierda
    [Tooltip("Piezas a la derecha de la base.")]
    public int extensionesDerecha = 2;    // Cantidad de plataformas a la derecha
    [Tooltip("Separación entre piezas.")]
    public float distanciaPlataformas = 1f;
    [Tooltip("Sin uso en el código actual.")]
    public float deteccionCuerdaOffset = 0.7f; // Distancia vertical para detectar cuerdas debajo

    /// <summary>
    /// Regenera las piezas en el Editor al cambiar un valor.
    /// </summary>
    private void OnValidate()
    {
        if (!Application.isPlaying)
        {
            #if UNITY_EDITOR
            EditorApplication.delayCall += () => {
                if (this != null)
                {
                    GenerarPlataformasEditor();
                }
            };
            #endif
        }
    }

    /// <summary>
    /// Genera las piezas solo si la escena no las trae ya.
    /// </summary>
    void Start()
    {
        // Si ya hay plataformas en la escena, no crear nuevas
        if (transform.childCount == 0)
        {
            GenerarPlataformasRuntime();
        }
    }

#if UNITY_EDITOR
    /// <summary>
    /// Borra y vuelve a crear las piezas en el Editor.
    /// </summary>
    void GenerarPlataformasEditor()
    {
        if (Application.isPlaying) return; // Evita cambios en runtime

        // Eliminar plataformas antiguas (solo si son instancias en la escena)
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            GameObject child = transform.GetChild(i).gameObject;
            if (!PrefabUtility.IsPartOfPrefabAsset(child)) // Solo destruir si es instancia
            {
                #if UNITY_EDITOR
                DestroyImmediate(child);
                #else
                Destroy(child);
                #endif
            }
        }

        // Crear plataformas SOLO si no hay en la escena
        if (transform.childCount == 0)
        {
            CrearPlataformasEditor();
        }
    }

    /// <summary>
    /// Crea la base y las extensiones.
    /// </summary>
    void CrearPlataformasEditor()
    {
        CrearYConfigurarPlataforma(Vector3.zero, "PlataformaBase");

        for (int i = 1; i <= extensionesIzquierda; i++)
        {
            Vector3 pos = new Vector3(-i * distanciaPlataformas, 0, 0);
            CrearYConfigurarPlataforma(pos, "PlataformaIzquierda_" + i);
        }

        for (int i = 1; i <= extensionesDerecha; i++)
        {
            Vector3 pos = new Vector3(i * distanciaPlataformas, 0, 0);
            CrearYConfigurarPlataforma(pos, "PlataformaDerecha_" + i);
        }
    }
#endif

    /// <summary>
    /// Crea las piezas durante la partida.
    /// </summary>
    void GenerarPlataformasRuntime()
    {
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        CrearYConfigurarPlataforma(Vector3.zero, "PlataformaBase");

        for (int i = 1; i <= extensionesIzquierda; i++)
        {
            Vector3 pos = new Vector3(-i * distanciaPlataformas, 0, 0);
            CrearYConfigurarPlataforma(pos, "PlataformaIzquierda_" + i);
        }

        for (int i = 1; i <= extensionesDerecha; i++)
        {
            Vector3 pos = new Vector3(i * distanciaPlataformas, 0, 0);
            CrearYConfigurarPlataforma(pos, "PlataformaDerecha_" + i);
        }
    }

    /// <summary>
    /// Instancia una pieza como hija.
    /// </summary>
    /// <param name="posicion">Posición local.</param>
    /// <param name="nombre">Nombre; "PlataformaBase" usa el prefab base.</param>
    void CrearYConfigurarPlataforma(Vector3 posicion, string nombre)
    {
        GameObject prefab = nombre == "PlataformaBase" ? plataformaBasePrefab : plataformaExtensionPrefab;
        GameObject plataforma = Instantiate(prefab, transform);
        plataforma.name = nombre;
        plataforma.transform.localPosition = posicion;
    }
}
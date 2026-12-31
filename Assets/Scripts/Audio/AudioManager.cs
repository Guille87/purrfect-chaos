using UnityEngine;

/// <summary>
/// Reproduce la música, los efectos y los sonidos de interfaz. Persiste entre escenas y se usa mediante sus métodos estáticos.
/// </summary>
public class AudioManager : MonoBehaviour
{
    private static AudioManager instance;
    private AudioSource sfxSource;
    private AudioSource musicSource;
    private AudioSource uiSource;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            musicSource = gameObject.AddComponent<AudioSource>();
            sfxSource = gameObject.AddComponent<AudioSource>();
            uiSource = gameObject.AddComponent<AudioSource>();

            musicSource.loop = true;
            uiSource.ignoreListenerPause = true;

            float musicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.5f);
            float sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 0.5f);

            musicSource.volume = musicVolume;
            sfxSource.volume = sfxVolume;
            uiSource.volume = sfxVolume; // Usar el mismo volumen que SFX para UI
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Reproduce un efecto de sonido.
    /// </summary>
    /// <param name="clip">Sonido a reproducir.</param>
    /// <param name="volume">Escala sobre el volumen de efectos.</param>
    public static void PlaySound(AudioClip clip, float volume = 1f)
    {
        if (instance != null && clip != null)
        {
            instance.sfxSource.PlayOneShot(clip, volume);
        }
    }

    /// <summary>
    /// Reproduce un sonido de interfaz, audible aunque el juego esté en pausa.
    /// </summary>
    /// <param name="clip">Sonido a reproducir.</param>
    /// <param name="volume">Escala sobre el volumen de efectos.</param>
    public static void PlayUISound(AudioClip clip, float volume = 1f)
    {
        if (instance != null && clip != null)
        {
            instance.uiSource.PlayOneShot(clip, volume);
        }
    }

    /// <summary>
    /// Sustituye la música actual por otra.
    /// </summary>
    /// <param name="clip">Pista a reproducir.</param>
    /// <param name="volume">Volumen de la música, de 0 a 1.</param>
    /// <param name="loop">Si la pista se repite.</param>
    public static void PlayMusic(AudioClip clip, float volume = 0.5f, bool loop = true)
    {
        Debug.Log($"Reproduciendo música: {clip.name} a volumen: {volume}");
        if (instance != null && clip != null)
        {
            instance.musicSource.loop = loop;
            instance.musicSource.clip = clip;
            instance.musicSource.volume = volume;
            instance.musicSource.Play();
        }
        else
        {
            Debug.LogWarning("No se pudo reproducir música: instancia o clip nulo");
        }
    }

    /// <summary>
    /// Cambia el volumen de efectos e interfaz. No lo guarda.
    /// </summary>
    /// <param name="volume">Volumen de 0 a 1.</param>
    public static void SetSFXVolume(float volume)
    {
        if (instance != null)
        {
            instance.sfxSource.volume = volume;
            instance.uiSource.volume = volume; // Sincronizar volumen de UI con SFX
        }
    }

    /// <summary>
    /// Cambia el volumen de la música. No lo guarda.
    /// </summary>
    /// <param name="volume">Volumen de 0 a 1.</param>
    public static void SetMusicVolume(float volume)
    {
        if (instance != null)
            instance.musicSource.volume = volume;
    }

    /// <summary>
    /// Pausa la música si está sonando.
    /// </summary>
    public static void PauseMusic()
    {
        if (instance != null && instance.musicSource.isPlaying)
        {
            instance.musicSource.Pause();
        }
    }

    /// <summary>
    /// Reanuda la música pausada.
    /// </summary>
    public static void ResumeMusic()
    {
        if (instance != null && instance.musicSource.clip != null && !instance.musicSource.isPlaying)
        {
            instance.musicSource.UnPause();
        }
    }

    /// <summary>
    /// Reproduce un efecto con un tono distinto, usando una fuente temporal.
    /// </summary>
    /// <param name="clip">Sonido a reproducir.</param>
    /// <param name="volume">Volumen de 0 a 1.</param>
    /// <param name="pitch">Tono; 1 es el original.</param>
    public static void PlaySoundWithPitch(AudioClip clip, float volume = 1f, float pitch = 1f)
    {
        if (instance != null && clip != null)
        {
            // Crear un AudioSource temporal
            AudioSource tempSource = instance.gameObject.AddComponent<AudioSource>();
            tempSource.clip = clip;
            tempSource.volume = volume;
            tempSource.pitch = pitch;
            tempSource.Play();

            // Destruir el AudioSource cuando termine
            Destroy(tempSource, clip.length / pitch);
        }
    }
}

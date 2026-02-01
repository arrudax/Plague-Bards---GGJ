using UnityEngine;

public class ActorSFX : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private AudioSource audioSource;

    [Header("Spatial Audio")]
    [SerializeField] private bool use3DSound = true;
    [SerializeField] private float minDistance = 1f;
    [SerializeField] private float maxDistance = 15f;

    private void Awake()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                Debug.LogError($"[ActorSFX] AudioSource não encontrado em {gameObject.name}!");
                return;
            }
        }

        ConfigureSpatialAudio();
        Debug.Log($"[ActorSFX] Configurado em {gameObject.name} - 3D Sound: {use3DSound}");
    }

    private void ConfigureSpatialAudio()
    {
        if (audioSource == null || !use3DSound)
            return;

        audioSource.spatialBlend = 1f;
        audioSource.rolloffMode = AudioRolloffMode.Linear;
        audioSource.minDistance = minDistance;
        audioSource.maxDistance = maxDistance;
        audioSource.dopplerLevel = 0f;

        Debug.Log($"[ActorSFX] Spatial Audio configurado - Min: {minDistance}, Max: {maxDistance}");
    }

    public void PlaySFX(AudioClip clip)
    {
        if (audioSource == null)
        {
            Debug.LogError($"[ActorSFX] AudioSource null em {gameObject.name}");
            return;
        }

        if (clip == null)
        {
            Debug.LogError($"[ActorSFX] AudioClip null em {gameObject.name}");
            return;
        }

        audioSource.PlayOneShot(clip);
        Debug.Log($"[ActorSFX] PlayOneShot: {clip.name}");
    }

    public void PlayLoopingSFX(AudioClip clip)
    {
        if (audioSource == null)
        {
            Debug.LogError($"[ActorSFX] AudioSource null em {gameObject.name}");
            return;
        }

        if (clip == null)
        {
            Debug.LogError($"[ActorSFX] AudioClip null em {gameObject.name}");
            return;
        }

        audioSource.clip = clip;
        audioSource.loop = true;
        audioSource.Play();

        Debug.Log($"[ActorSFX] Playing loop: {clip.name} | Volume: {audioSource.volume} | Mute: {audioSource.mute} | Playing: {audioSource.isPlaying}");
    }

    public void StopSFX()
    {
        if (audioSource != null)
        {
            audioSource.Stop();
            Debug.Log($"[ActorSFX] Som parado em {gameObject.name}");
        }
    }
}
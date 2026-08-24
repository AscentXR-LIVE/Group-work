using UnityEngine;

public class BoneNarrationManager : MonoBehaviour
{
    public static BoneNarrationManager Instance;

    [Header("Audio Source")]
    public AudioSource narrationSource;

    private AudioClip currentClip;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (narrationSource == null)
            narrationSource = GetComponent<AudioSource>();

        if (narrationSource != null)
        {
            narrationSource.playOnAwake = false;
            narrationSource.loop = false;
            narrationSource.Stop();
        }
    }

    public void PlayBoneAudio(AudioClip clip)
    {
        if (clip == null || narrationSource == null)
            return;

        if (narrationSource.isPlaying)
            narrationSource.Stop();

        currentClip = clip;
        narrationSource.clip = currentClip;
        narrationSource.Play();
    }

    public void StopAudio()
    {
        if (narrationSource != null && narrationSource.isPlaying)
            narrationSource.Stop();
    }
}
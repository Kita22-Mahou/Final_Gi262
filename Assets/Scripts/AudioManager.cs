using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip dropClip;
    [SerializeField] private AudioClip pickupClip;
    [SerializeField] private AudioClip shootClip;
    [SerializeField, Range(0f, 1f)] private float shootVolume = 0.3f;
    [SerializeField, Range(0f, 1f)] private float volume = 1f;

    void Awake()
    {
        Instance = this;
    }

    public void PlayDrop() { Play(dropClip); }
    public void PlayPickup() { Play(pickupClip); }
    public void PlayShoot() { Play(shootClip, shootVolume); }

    private void Play(AudioClip clip, float vol = 1f)
    {
        if (clip == null || sfxSource == null) return;
        sfxSource.PlayOneShot(clip, volume * vol);
    }
}
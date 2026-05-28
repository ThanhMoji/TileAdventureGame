using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    private const string MuteKey = "AudioMuted";

    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Clips")]
    [SerializeField] private AudioClip tapClip;
    [SerializeField] private AudioClip matchClip;
    [SerializeField] private AudioClip bgMusicClip;

    public bool IsMuted => PlayerPrefs.GetInt(MuteKey, 0) == 1;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        ApplyMute();
        PlayBGM();
    }

    public void ToggleMute()
    {
        bool newMuted = !IsMuted;

        PlayerPrefs.SetInt(MuteKey, newMuted ? 1 : 0);
        PlayerPrefs.Save();

        ApplyMute();
    }

    private void ApplyMute()
    {
        bool muted = IsMuted;

        bgmSource.mute = muted;
        sfxSource.mute = muted;
    }

    public void PlayTap()
    {
        if (sfxSource != null && tapClip != null)
            sfxSource.PlayOneShot(tapClip);
    }

    public void PlayMatch()
    {
        if (sfxSource != null && matchClip != null)
            sfxSource.PlayOneShot(matchClip);
    }

    private void PlayBGM()
    {
        if (bgmSource == null || bgMusicClip == null)
            return;

        bgmSource.clip = bgMusicClip;
        bgmSource.loop = true;
        bgmSource.Play();
    }
}
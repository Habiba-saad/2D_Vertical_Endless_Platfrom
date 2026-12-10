using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;

    public float MusicVolume { get; private set; }
    public float SFXVolume { get; private set; }

    private const string MusicKey = "MusicVolume";
    private const string SFXKey = "SFXVolume";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        SetMusicVolume(PlayerPrefs.GetFloat(MusicKey, 0.5f));
        SetSFXVolume(PlayerPrefs.GetFloat(SFXKey, 1f));
    }

    public void PlayMusic(AudioClip clip)
    {
        if (clip == null)
            return;

        if (musicSource.clip == clip && musicSource.isPlaying)
            return;

        musicSource.clip = clip;
        musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null)
            return;

        sfxSource.PlayOneShot(clip);
    }

    public void SetMusicVolume(float volume)
    {
        MusicVolume = Mathf.Clamp01(volume);

        audioMixer.SetFloat(
            MusicKey, ConvertToDecibel(MusicVolume)
        );

        PlayerPrefs.SetFloat(MusicKey, MusicVolume);
    }

    public void SetSFXVolume(float volume)
    {
        SFXVolume = Mathf.Clamp01(volume);

        audioMixer.SetFloat(
            SFXKey, ConvertToDecibel(SFXVolume)
        );

        PlayerPrefs.SetFloat(SFXKey, SFXVolume);
    }

    private float ConvertToDecibel(float value)
    {
        return Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f;
    }

    public void SaveSettings()
    {
        PlayerPrefs.Save();
    }
}
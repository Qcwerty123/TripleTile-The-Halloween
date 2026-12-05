using UnityEngine;
using System;

public class AudioManager : MonoBehaviour
{
    public static Action<AudioType> OnPlaySFX;
    public static Action<AudioType> OnPlayMusic;

    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Music Clips")]
    [SerializeField] private AudioClip backgroundMenu;
    [SerializeField] private AudioClip backgroundPlay;

    [Header("SFX Clips")]
    [SerializeField] private AudioClip pickTile;
    [SerializeField] private AudioClip matchingTile;
    [SerializeField] private AudioClip normalButton;
    [SerializeField] private AudioClip close;
    [SerializeField] private AudioClip next;
    [SerializeField] private AudioClip previous;
    [SerializeField] private AudioClip play;
    [SerializeField] private AudioClip win;
    [SerializeField] private AudioClip lose;
    [SerializeField] private AudioClip exit;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        float musicVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);
        float sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);

        musicSource.volume = musicVolume;
        sfxSource.volume = sfxVolume;
    }

    private void OnEnable()
    {
        OnPlaySFX += PlaySFX;
        OnPlayMusic += PlayMusic;
    }

    private void OnDisable()
    {
        OnPlaySFX -= PlaySFX;
        OnPlayMusic -= PlayMusic;
    }

    private AudioClip GetClip(AudioType clipType)
    {
        switch (clipType)
        {
            case AudioType.BackgroundMenu: return backgroundMenu;
            case AudioType.BackgroundPlay: return backgroundPlay;
            case AudioType.PickTile: return pickTile;
            case AudioType.MatchingTile: return matchingTile;
            case AudioType.NormalButton: return normalButton;
            case AudioType.Close: return close;
            case AudioType.Next: return next;
            case AudioType.Previous: return previous;
            case AudioType.Play: return play;
            case AudioType.Win: return win;
            case AudioType.Lose: return lose;
            case AudioType.Exit: return exit;
            default: return null;
        }
    }

    private void PlaySFX(AudioType clipType)
    {
        AudioClip clip = GetClip(clipType);
        if (clip != null)
        {
            Debug.Log($"Playing Music: {clip.name}");
            sfxSource.PlayOneShot(clip);
        }
    }

    private void PlayMusic(AudioType clipType)
    {
        AudioClip clip = GetClip(clipType);
        if (clip != null && musicSource.clip != clip)
        {
            Debug.Log($"Playing SFX: {clip.name}");
            musicSource.clip = clip;
            musicSource.loop = true;
            if(clipType == AudioType.Win || clipType == AudioType.Lose)
            {
                musicSource.PlayOneShot(clip);
            }
            else
            {
                musicSource.Play();
            }
        }
    }

    

}

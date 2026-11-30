using Unity.VisualScripting;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    [Header("Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;
    [Header("Music")]
    public AudioClip menuMusic;
    public AudioClip gameMusic;
    [Header("Player SFX")]
    public AudioClip grassWalk;
    public AudioClip lightLantern;
    [Header("Ambient SFX")]
    public AudioClip wolfHowl;
    public AudioClip twigBreak;
    public AudioClip grassRustling;
    public float MusicVolume 
    {
        get { return musicSource.volume; }
        set { musicSource.volume = Mathf.Clamp01(value); }
    }
    public float SfxVolume 
    {
        get { return sfxSource.volume; }
        set { sfxSource.volume = Mathf.Clamp01(value); }
    }


    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()    
    {
        MusicVolume = 0.5f;
        SfxVolume = 1;
    }

    public void PlayMusic(AudioClip clip) // Stops whatever is being played and plays something a new music clip on repeat
    {
        musicSource.Stop();
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }
    public void PlaySoundEffect(AudioClip clip, string direction)
    {
        switch (direction)
        {
            case "Left":
                sfxSource.panStereo = -1;
                break;
            case "Right":
                sfxSource.panStereo = 1;
                break;
            case "Front":
                sfxSource.panStereo = 0;
                break;
            default:
                break;
        }
        sfxSource.PlayOneShot(clip);
        
    }


    

    

}

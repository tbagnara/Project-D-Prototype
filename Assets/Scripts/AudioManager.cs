using Unity.VisualScripting;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private GameManager gameManager;
    
    [Header("Sources")]
    public AudioSource musicSource;
    public AudioSource playerSfxSource;
    public AudioSource ambientSfxSource;

    [Header("Music")]
    public AudioClip menuMusic;
    public AudioClip gameMusic;
    
    [Header("Player SFX")]
    public AudioClip grassWalk;
    public AudioClip lightLantern;
    public AudioClip stoneThrown;
    
    [Header("Ambient SFX")]
    public AudioClip wolfHowl;
    public AudioClip twigBreak;
    public AudioClip grassRustling;
    public float MusicVolume 
    {
        get { return musicSource.volume; }
        set { musicSource.volume = Mathf.Clamp01(value); }
    }
    public float PlayerSfxVolume 
    {
        get { return playerSfxSource.volume; }
        set { playerSfxSource.volume = Mathf.Clamp01(value); }
    }
    public float AmbientSfxVolume 
    {
        get { return ambientSfxSource.volume; }
        set { ambientSfxSource.volume = Mathf.Clamp01(value); }
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void OnEnable()
    {
        if (gameManager == null) return;
        gameManager.pauseGame += PauseAndPlayMusic;
    }
    void OnDisable()
    {
        if (gameManager == null) return;
        gameManager.pauseGame -= PauseAndPlayMusic;
    }

    void Start()    
    {
        MusicVolume = 0.5f;
        PlayerSfxVolume = 0.15f;
        AmbientSfxVolume = 0.25f;
    }

    void PauseAndPlayMusic() // Pauses and plays the music when paused and unpaused
    {
        musicSource.pitch = Time.timeScale;
        ambientSfxSource.pitch = Time.timeScale;
        playerSfxSource.pitch = Time.timeScale;
    }

    public void PlayMusic(AudioClip clip, float volume) // Sets the music volume, stops whatever is being played and plays something a new music clip on repeat
    {
        MusicVolume = volume;
        musicSource.Stop();
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }
    public void PlayerSoundEffect(AudioClip clip) 
    {
        playerSfxSource.PlayOneShot(clip);
    }

    public void TriggerAmbientSoundEffect()
    {
        float chance = UnityEngine.Random.value; // Determines chance for direciton of sound
        if (chance <= 0.4)  
        {
            ambientSfxSource.panStereo = -1;
        }
        else if (chance <= 0.8)
        {
            ambientSfxSource.panStereo = 1;
        }
        else
        {
            ambientSfxSource.panStereo = 0;
        }

        chance = UnityEngine.Random.value; // Determines chance for audio clip
        if (chance <= 0.4)  
        {
            ambientSfxSource.clip = grassRustling;
        }
        else if (chance <= 0.8)
        {
            ambientSfxSource.clip = twigBreak;
        }
        else
        {
            ambientSfxSource.clip = wolfHowl;
        }

        ambientSfxSource.Play();
    }


    

    

}

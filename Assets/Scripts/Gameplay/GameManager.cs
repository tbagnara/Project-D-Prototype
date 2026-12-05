using System.Collections;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;


public class GameManager : MonoBehaviour
{
    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private TextMeshProUGUI pauseText;
    public event Action<float> SanityChanged;
    public event Action pauseGame;
    private float sanityLevel = 100;
    private bool inLitArea = false;
    private float timeSinceAmbientSound;
    void Start()
    {
        AudioManager.Instance.PlayMusic(AudioManager.Instance.gameMusic, 0.25f);
        Time.timeScale = 1;
    }
    void Update()
    {
        UpdateSanity();
        CheckSanity();
        TogglePauseMenu();
        RunAmbientSound();
    }
    void UpdateSanity()
    {
        if (playerInventory.lanternLightOn() || inLitArea)
        {
            if (sanityLevel < 100)
            {
                sanityLevel += 10 * Time.deltaTime;
                SanityChanged?.Invoke(sanityLevel);
            }
        }
        else
        {
            if (sanityLevel > 0)
            {
                sanityLevel -= 5 * Time.deltaTime;
                SanityChanged?.Invoke(sanityLevel);
            }
        }
    }
    void CheckSanity()
    {
        if (sanityLevel <= 0)
        {
            OpenMenu("Lose");
            StartCoroutine(WaitAndLoad(3f) );
        }
    }
    public float getSanityLevel()
    {
        return sanityLevel;
    }

    public void OnTriggerEnter(Collider other)
    {
        string tag = other.tag;
        switch (tag)
        {
            case "Goal": 
                OpenMenu("Win");
                StartCoroutine(WaitAndLoad(3f) );
                break;
            case "LitArea":
                inLitArea = true;
                break;
        }
        
    }
    public void OnTriggerExit(Collider other)
    {
        string tag = other.tag;
        switch (tag)
        {
            case "LitArea":
                inLitArea = false;
                break;
        }
        
    }

    void TogglePauseMenu()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (pauseMenu.activeSelf) // If already pause
            {
                if (pauseText.text == "- - - Pause - - -")
                {
                    Time.timeScale = 1;
                    pauseMenu.SetActive(false);   
                    pauseGame?.Invoke();
                }
            }
            else    // Not paused
            {
                OpenMenu("Pause");                    
            }
        }
        
    }
    void OpenMenu(string menu)
    {
        Time.timeScale = 0;
        pauseGame?.Invoke();
        pauseMenu.SetActive(true);
        switch (menu)
        {
            case "Pause": 
                pauseText.text = "- - - Pause - - -";
                break;
            case "Lose":
                pauseText.text = "- - You Lost - -";
                break;
            case "Win":
                pauseText.text = "- You Escaped! -";
                break;
        }
    }
    IEnumerator WaitAndLoad(float time)
    {
        yield return new WaitForSecondsRealtime(time);
        SceneManager.LoadScene("MainMenu");
    }

    void RunAmbientSound()
    {
        if (Time.time > timeSinceAmbientSound + 15)
        {
            if (UnityEngine.Random.value <= 0.333f)
            {
                timeSinceAmbientSound = Time.time;
                AudioManager.Instance.TriggerAmbientSoundEffect();
            }
            else
            {
                timeSinceAmbientSound += 5;
            }
        }
    }
}

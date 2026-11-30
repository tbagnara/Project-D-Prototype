using System.Collections;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    [SerializeField] private PlayerInventory playerInventory;
    public event Action<float> SanityChanged;
    private float sanityLevel = 100;
    private bool inLitArea = false;
    void OnEnable()
    {
        playerInventory.OnFail += Lose;
    }
    void OnDisable()
    {
        playerInventory.OnFail -= Lose;
    }
    void Start()
    {
        
    }


    void Update()
    {
        UpdateSanity();
        CheckSanity();
    }
    void UpdateSanity()
    {
        if (playerInventory.flashLightOn() || inLitArea)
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
            Lose();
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
                Win();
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

    void Win()
    {
        SceneManager.LoadScene("MainMenu");
    }

    void Lose()
    {
        SceneManager.LoadScene("MainMenu");
    }
}

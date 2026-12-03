using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private Button openOptionsButton;
    [SerializeField] private Button closeOptionsButton;    
    [SerializeField] private Button openCreditsButton;
    [SerializeField] private Button closeCreditsButton;
    [SerializeField] private GameObject optionsMenu;
    [SerializeField] private GameObject creditsMenu;
    void Start()
    {
        AudioManager.Instance.PlayMusic(AudioManager.Instance.menuMusic, 0.33f);
        HideMenus();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    public void StartGame()
    {
        SceneManager.LoadScene("Gameplay");
    }
    public void OpenMenu(string menuName)
    {
        switch (menuName) 
        {
            case "Options":
                if (!optionsMenu.activeInHierarchy)
                {
                    HideMenus();
                    optionsMenu.SetActive(true);
                }
                else
                {
                    HideMenus();
                }
                break;
            case "Credits":
                if (!creditsMenu.activeSelf)
                {
                    HideMenus();
                    creditsMenu.SetActive(true);
                }
                else
                {
                    HideMenus();
                }
                break;    
        }
    }
    public void CloseMenu()
    {
        HideMenus();
    }

    void HideMenus()
    {
        optionsMenu.SetActive(false);
        creditsMenu.SetActive(false);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class escapemenu : MonoBehaviour
{
    public GameObject menu; // Reference to the main menu
    public GameObject settings; // Reference to the settings menu
    public Button settingsButton; // Reference to the settings button
    public Button backButton; // Reference to the back button in the settings menu

    void Start()
    {
        if (menu != null)
        {
            menu.SetActive(false);
        }

        if (settings != null)
        {
            settings.SetActive(false);
        }

        if (settingsButton != null)
        {
            settingsButton.onClick.AddListener(OpenSettingsMenu);
        }

        if (backButton != null)
        {
            backButton.onClick.AddListener(CloseSettingsMenu);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (menu != null && settings != null)
            {
                if (menu.activeSelf || settings.activeSelf)
                {
                    CloseAllMenus();
                }
                else
                {
                    menu.SetActive(true);
                    Time.timeScale = 0;
                    AudioListener.pause = true; // Pause all audio
                }
            }
        }
    }

    public void OpenSettingsMenu()
    {
        Debug.Log("Settings opened");
        if (menu != null && settings != null)
        {
            menu.SetActive(false);
            settings.SetActive(true);
        }
    }

    public void CloseSettingsMenu()
    {
        if (menu != null && settings != null)
        {
            settings.SetActive(false);
            menu.SetActive(true);
        }
    }

    public void CloseAllMenus()
    {
        if (menu != null && settings != null)
        {
            menu.SetActive(false);
            settings.SetActive(false);
            Time.timeScale = 1;
            AudioListener.pause = false; // Resume all audio
        }
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
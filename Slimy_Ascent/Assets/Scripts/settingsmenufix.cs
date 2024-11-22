using UnityEngine;

public class MenuController : MonoBehaviour
{
    public GameObject playButton;
    public GameObject settingsButton;
    public GameObject settingsMenu;
    public GameObject quitButton;

    public void OpenSettingsMenu()
    {
        // Deactivate play and settings buttons
        playButton.SetActive(false);
        settingsButton.SetActive(false);
        quitButton.SetActive(false);
        // Activate settings menu
        settingsMenu.SetActive(true);
    }

    public void CloseSettingsMenu()
    {
        // Reactivate play and settings buttons
        playButton.SetActive(true);
        settingsButton.SetActive(true);
        quitButton.SetActive(true);
        // Deactivate settings menu
        settingsMenu.SetActive(false);
    }
}

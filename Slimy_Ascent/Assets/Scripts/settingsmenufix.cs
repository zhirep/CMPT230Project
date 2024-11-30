using UnityEngine;

public class MenuController : MonoBehaviour
{
    public GameObject playButton;
    public GameObject settingsButton;
    public GameObject settingsMenu;
    public GameObject quitButton;
    public GameObject levelsButton;
    public GameObject levelsMenu;

    public void OpenSettingsMenu()
    {
        // Deactivate play and settings buttons
        playButton.SetActive(false);
        settingsButton.SetActive(false);
        quitButton.SetActive(false);
        levelsButton.SetActive(false);
        // Activate settings menu
        settingsMenu.SetActive(true);
    }

    public void CloseSettingsMenu()
    {
        // Reactivate play and settings buttons
        playButton.SetActive(true);
        settingsButton.SetActive(true);
        quitButton.SetActive(true);
        levelsButton.SetActive(true);
        // Deactivate settings menu
        settingsMenu.SetActive(false);
    }

    public void OpenLevelMenu()
    {
        //deactive all other buttons
        playButton.SetActive(false);
        settingsButton.SetActive(false);
        quitButton.SetActive(false);
        levelsButton.SetActive(false);
        //activate level select menu
        levelsMenu.SetActive(true);
    }
    public void CloseLevelMenu()
    {
        playButton.SetActive(true);
        settingsButton.SetActive(true);
        quitButton.SetActive(true);
        levelsButton.SetActive(true);
        //deactivate levels menu
        levelsMenu.SetActive(false);
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleScreenManager : MonoBehaviour
{
    // Method to start the game
    public void StartGame()
    {
        SceneManager.LoadScene("Slimy_Ascent");
    }

    // Method to open options
    public void OpenOptions()
    {
        // Implement options logic here
    }

    // Method to exit the game
    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("Exiting");
    }
}
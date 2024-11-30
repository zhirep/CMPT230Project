using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class QuitButton : MonoBehaviour
{
    // Start is called before the first frame update
    public void Start()
    {
        ExitGame();
    }

    // Update is called once per frame
    void Update()
    {
        //ExitGame();
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}

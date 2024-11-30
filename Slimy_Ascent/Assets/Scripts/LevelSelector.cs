using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelector : MonoBehaviour
{
    public GameObject tutorial;
    public GameObject levelOne;
    public GameObject levelTwo;


    public void tutorialLevel()
    {
        SceneManager.LoadScene("Tutorial");
    }
    public void loadLevelOne()
    {
        SceneManager.LoadScene("Slimy_Ascent");
    }
    public void loadLevelTwo()
    {
        SceneManager.LoadScene("Slimy_Ascent 1");
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

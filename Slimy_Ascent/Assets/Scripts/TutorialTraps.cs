using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialTraps : MonoBehaviour
{
    //tracker for if the trigger has already been activated
    private bool used = false;

    public GameObject trap;



    private void OnTriggerEnter2D(Collider2D other)
    {

        //checks if the trigger was already used and if not, will show tutorial
        if (!used && other.CompareTag("Player"))
        {
            trap.SetActive(true);

        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            trap.SetActive(false);
        }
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

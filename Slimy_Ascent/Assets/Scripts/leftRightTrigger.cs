using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class leftRightTrigger : MonoBehaviour
{   
    //tracker for if the trigger has already been activated
    private bool used = false;

    public GameObject leftRight;



    private void OnTriggerEnter2D(Collider2D other)
    {   
        //checks if the trigger was already used and if not, will show tutorial
        if(!used && other.CompareTag("Player"))
        {
            leftRight.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            leftRight.SetActive(false);
        }
    }
    // Start is called before the first frame update
    void Start()
    {
       // if(leftRight != null)
        //{
          //  leftRight.SetActive(true);
        //}
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

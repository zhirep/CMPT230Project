using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIDialogue : MonoBehaviour
{
    [SerializeField] GameObject theCamera;

    void Update()
    {
        transform.position = theCamera.transform.position + new Vector3 (8, 10, 0);
    }
}

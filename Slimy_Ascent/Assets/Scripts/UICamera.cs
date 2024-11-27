using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UICamera : MonoBehaviour
{
    [SerializeField] GameObject theCamera;

    void Update()
    {
        transform.position = theCamera.transform.position + new Vector3 (20, 1, 0);
    }
}
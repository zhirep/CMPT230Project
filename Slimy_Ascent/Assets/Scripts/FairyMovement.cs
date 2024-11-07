using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FairyMovement : MonoBehaviour
{
    [SerializeField] GameObject theSlime;

    void Update()
    {
        transform.position = theSlime.transform.position + new Vector3 (-0.5f, 0.5f, 0);
    }
}

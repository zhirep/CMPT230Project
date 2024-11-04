using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FairyMovement : MonoBehaviour
{
    [SerializeField] GameObject theSlime;

    void Update()
    {
        transform.position = theSlime.transform.position + new Vector3 (-1, 1, 0);
    }
}

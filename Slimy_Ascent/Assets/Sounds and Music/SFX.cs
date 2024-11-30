using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SFX : MonoBehaviour
{
    public AudioSource jumpSFX;
    public AudioSource deathSFX; // Public AudioSource for hitHurt sound

    public void PlayjumpSFX()
    {
        jumpSFX.Play();
    }

    public void PlaydeathSFX()
    {
        deathSFX.Play();
    }
}
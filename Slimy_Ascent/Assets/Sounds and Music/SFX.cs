using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SFX : MonoBehaviour
{
    public AudioSource jump;
    public AudioSource hitHurt; // Public AudioSource for hitHurt sound

    public void PlayJump()
    {
        jump.Play();
    }

    public void PlayHitHurt()
    {
        hitHurt.Play();
    }
}
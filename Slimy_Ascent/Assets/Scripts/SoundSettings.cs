using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SoundSettings : MonoBehaviour
{
    [SerializeField] Slider soundsSlider;
    [SerializeField] AudioMixer masterMixer;

    // Start is called before the first frame update
    private void Start()
    {
        SetVolume((PlayerPrefs.GetFloat("SavedMasterVolume")));
    }
    // setvolume function
    public void SetVolume(float _value)
    {
        if(_value < 1)
        {
            _value = .001f;
        }
        RefreshSlider(_value);
        PlayerPrefs.SetFloat("SavedMasterVolume", _value);
        masterMixer.SetFloat("MasterVolume", Mathf.Log10(_value / 100) * 20f);

    }

    public void SetVolumeFromSlider()
    {
        SetVolume(soundsSlider.value);
    }

    public void RefreshSlider(float _value)
    {
        soundsSlider.value = _value;
    }
        // Update is called once per frame
    void Update()
    {
        
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSlider_UI : MonoBehaviour
{
    public Slider slider;
    public string mixName;
    
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private float multiplier = 20f;
    float volume;
    private void Start()
    {
        SliderValueChanged(slider.value);
    }

    public void SliderValueChanged(float value)
    {
        audioMixer?.SetFloat(mixName, value*multiplier);
    }
}

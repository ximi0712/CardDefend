using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OptionPanel_UI : MonoBehaviour
{
    [SerializeField] private Slider SFXSlider;
    [SerializeField] private Slider BGMSlider;

    private void Awake()
    {
        SFXSlider.value=PlayerPrefs.GetFloat("SfxVolume", 0f);
        BGMSlider.value=PlayerPrefs.GetFloat("BgmVolume", .5f);
    }

    private void Start()
    {
        gameObject.SetActive(false);
    }

    public void ShowPanel()
    {
        AudioManager.Instance.PlaySFX(17);
        gameObject.SetActive(true);
    }

    public void HidePanel()
    { ;
        AudioManager.Instance.PlaySFX(18);
        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        PlayerPrefs.SetFloat("SfxVolume", SFXSlider.value);
        PlayerPrefs.SetFloat("BgmVolume", BGMSlider.value);
    }
}

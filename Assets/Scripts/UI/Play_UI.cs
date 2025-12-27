using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Play_UI : MonoBehaviour,IPointerClickHandler
{
    [SerializeField] private Image image;
    [SerializeField] private Sprite Play;
    [SerializeField] private Sprite Stop;
    
    private void Start()
    {
        GameManager.Instance.OnGamePlay += ChangeImage;
        GameManager.Instance.OnGameStop += ChangeImage;
    }
    

    public void OnPointerClick(PointerEventData eventData)
    {
        GameManager.Instance.ToggleGamePause();
        AudioManager.Instance.PlaySFX(16);
    }

    
    /// <summary>
    /// 切换UI图标：暂停/播放
    /// </summary>
    private void ChangeImage()
    {
        if (image.sprite == Play)
        {
            image.sprite = Stop;
        }
        else
        {
            image.sprite = Play;
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGamePlay -= ChangeImage;
            GameManager.Instance.OnGameStop -= ChangeImage;
        }
    }
}

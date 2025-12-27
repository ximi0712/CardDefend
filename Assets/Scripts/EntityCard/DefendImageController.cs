using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DefendImageController : MonoBehaviour
{
    [SerializeField] private List<SpriteRenderer> Images;

    private void Awake()
    {
        CloseItem();
    }

    private void CloseItem()
    {
        foreach (SpriteRenderer sprite in Images)
        {
            sprite.gameObject.SetActive(false);
        }
    }

    
    public void OpenItem(int Amount)
    {
        CloseItem();
        int realAmount = Math.Min(Amount,Images.Count);
        for (int i = 0; i < realAmount; i++)
        {
            Images[i].gameObject.SetActive(true);
        }
    }
}

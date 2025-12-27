using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MaterialSlot : MonoBehaviour
{
    [SerializeField] private Image Icon;
    [SerializeField] private TextMeshProUGUI Title;
    [SerializeField] private TextMeshProUGUI Amount;

    public void Setup(Sprite icon, string title, int amount)
    {
        Icon.sprite = icon;
        Title.text = title;
        Amount.text ="x"+amount;
        gameObject.SetActive(true);
    }
    
}

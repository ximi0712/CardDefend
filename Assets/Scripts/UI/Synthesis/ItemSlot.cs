using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemSlot : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler
{
    private SynthesisPlan plan;
    private CardData cardData;
    [SerializeField] private Image Icon;
    [SerializeField] private TextMeshProUGUI Title;
    [SerializeField] private Image Bg;
    private Dictionary<CardData, int> _synthesisRequirements=new Dictionary<CardData, int>();
    private RectTransform rectTransform=>GetComponent<RectTransform>();
    
    public void Setup(SynthesisPlan  _plan, CardData _cardData)
    {
        plan = _plan;
        cardData = _cardData;
        InitializeUI();
    }
    /// <summary>
    /// 初始化UI，合成表字典
    /// </summary>
    private void InitializeUI()
    {
        Icon.sprite = cardData.cardIcon;
        Title.text = cardData.cardName;
        Bg.gameObject.SetActive(false);
        foreach (var card in cardData.Synthesis)
        {
            if (_synthesisRequirements.ContainsKey(card))
            {
                _synthesisRequirements[card] += 1;
            }
            else
            {
                _synthesisRequirements.Add(card, 1);
            }
        }
    }

    public void UsePlan()
    {
        plan.ShowPlan(_synthesisRequirements,Input.mousePosition);
        Bg.gameObject.SetActive(true);
    }

    public void DonUsePlan()
    {
        plan.HidePlan();
        Bg.gameObject.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        UsePlan();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        DonUsePlan();
    }
}

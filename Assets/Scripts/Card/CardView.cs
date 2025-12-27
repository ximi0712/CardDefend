using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public enum CardType
{
    Material,
    Building,
    Tool,
}

public class CardView : MonoBehaviour
{
    //卡牌视图
    [Header("数据引用")]
    [SerializeField] public CardData cardData;//卡牌数据
    //UI
    [Header("UI引用")]
    [SerializeField] private TMP_Text cardName;//卡牌名称
    [SerializeField] private SpriteRenderer cardIcon;//卡牌图标
    [SerializeField] private SpriteRenderer Background;//卡牌背景
    private int cardValue;
    private float workingSpeed;
    

    private void Start()
    {
        cardName.text = cardData.cardName;//设置文本UI
        cardIcon.sprite = cardData.cardIcon;//设置图片UI
        Background.color = cardData.color;//设置颜色
        cardValue=cardData.CardValue;//设置售价
        workingSpeed = cardData.WorkingSpeed;//设置工作速度
    }
}

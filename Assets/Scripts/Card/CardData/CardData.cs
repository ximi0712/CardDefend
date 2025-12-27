using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CardData : ScriptableObject
{
    [field: SerializeField]public int CardValue { get; private set; }
    [field:SerializeField]public float WorkingSpeed { get; private set; }
    [field:SerializeField] public  Color color{get;private set;}//卡牌数据 -卡牌背景颜色
    [field:SerializeField] public CardType cardType{get;private set;}//卡牌类型
    [field:SerializeField] public string cardName{get;private set;}//卡片名称
    [field:SerializeField] public Sprite cardIcon{get;private set;}//卡牌图标
    [field: SerializeField] public List<CardData> CanDropCards { get; private set;}//可以堆叠的子卡牌类型

    [field: SerializeField] public List<CardData> Synthesis { get; private set; }//合成所需的材料
    // [field: SerializeField] public int worth{get;private set;}//卖出的金币()
}

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoxCard_Information : CardInformation
{
    BoxCard boxCard;
    private string _name;
    private int maxAmount;
    private int currentAmount;
    private int _value;
    private float speed;
    
    /// <summary>
    /// 初始化卡片信息
    /// </summary>
    protected override void Start()
    {
        boxCard = GetComponent<BoxCard>();
        boxCard.OnAmountChange += OnAmountChange;
        maxAmount = boxCard.GetMaxSize();
        base.Start();
    }

    /// <summary>
    /// 初始化卡片数据
    /// </summary>
    protected override void InitializeCardData()
    {
        _name = boxCard.GetCardView().cardData.cardName;
        _value = boxCard.GetCardView().cardData.CardValue;
    }

    /// <summary>
    /// 刷新卡片显示
    /// </summary>
    protected override void RefreshCardDisplay()
    {
        Title = _name;
        Description = BuildDescriptionText();
        Value = _value.ToString() + "￥";
        base.RefreshCardDisplay();
    }

    /// <summary>
    /// 处理数量变化事件
    /// </summary>
    /// <param name="amount">当前数量</param>
    private void OnAmountChange(int amount)
    {
        currentAmount = amount;
        speed = currentAmount * boxCard.GetWorkingSpeed();
        RefreshCardDisplay();
    }

    /// <summary>
    /// 构建描述文本
    /// </summary>
    /// <returns>完整的描述文本</returns>
    private string BuildDescriptionText()
    {
        return $"{boxCard.description}" +
               "\n" +
               $"\n金币数量:{currentAmount}/{maxAmount}" +
               $"\n生产速度:{speed}";
    }

    /// <summary>
    /// 销毁时清理事件订阅
    /// </summary>
    private void OnDestroy()
    {
        if (boxCard != null)
        {
            boxCard.OnAmountChange -= OnAmountChange;
        }
    }
}